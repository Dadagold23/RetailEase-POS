using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate;
using NEXTEP.Gateway.Common.Utilities;
using System.Data.SqlClient;
using System.IO;
using Telerik.Web.UI;
using System.Collections.Generic;
using System.Xml;
using System.Linq;
using static NEXTEP.Gateway.Common.API.MenuManagement;
using System.Xml.Linq;
using NEXTEP.Gateway.Web.PublishedMenuItems;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class Publish : BasePage
    {
        private string afterSynchronizationRedirectToMenu = "AfterSynchronizationRedirectToMenu";
        private string synchronizationPublish = "SynchronizationPublish";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[synchronizationPublish] != null && Session[synchronizationPublish].ToString() == "true")
            {
                //If we are loading due to a synchronization, we want to show the success panel
                Session[synchronizationPublish] = "false";
                LoadSuccessText(DateTime.Now.ToShortDateString());
                HandlePanel(pnlSuccess);
                Session[afterSynchronizationRedirectToMenu] = "true";
            }
            else
            {
                if (Session[afterSynchronizationRedirectToMenu] != null && Session[afterSynchronizationRedirectToMenu].ToString() == "true")
                {
                    //If we arrived to this page due to a synchronization, we want to go to the menu.
                    Session[afterSynchronizationRedirectToMenu] = "false";
                    CurrentMenuValues.ClearCurrentMenus();
                    Response.Redirect("Menu.aspx");
                }

                if (!Page.IsPostBack)
                {
                    HandleInitialVisuals();

                    BindLocationGroupsAndLocations();

                    HandlePanel(pnlEditor);

                    BindCompanyDropDown();

                    if (Session["SavedItemsXml"] == null)
                    {
                        Response.Redirect("Menu.aspx");
                    }

                    //bail out of here if trying to publish a menu for a location that isn't loaded.
                    if (base.CurrentLocation.LocationId != CurrentMenuValues.LocationId)
                    {
                        Locations pubLoc = Locations.GetLocation(CurrentMenuValues.LocationId);
                        //TOOO: error log
                        Logger.Publish(Log.LogLevel.Informational, string.Format("The " + RevenueCenterLabeltext + " to publish is {0}/{1}, but the selected " + RevenueCenterLabeltext + " id {2}/{3}. This publish will not be processed. The user's location changed after the menus were loaded.",
                                                       pubLoc.CompanyIdentifier, pubLoc.LocationIdentifier, base.CurrentLocation.CompanyIdentifier, base.CurrentLocation.LocationIdentifier));

                        Response.Redirect("Menu.aspx");
                    }

                    //lblInstructions.Text = string.Format(Resources.NotificationMessages.Menus_PublishConfirmation, CurrentLocation.Name, (CurrentLocation.City ?? string.Empty), (CurrentLocation.State ?? string.Empty));
                    lblInstructions.Text = string.Format(Resources.NotificationMessages.Menus_PublishConfirmation, HttpContext.Current.Session["CurrentMenuName"], (CurrentLocation.City ?? string.Empty), (CurrentLocation.State ?? string.Empty));
                }

                Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();
                NEXTEP.Gateway.Common.API.Locking myLock = Locking.GetLockByLocationId(LocationId);

                if (status.IsLocked && CurrentUser.UserId != myLock.LockedByUser.ToString())
                {
                    Response.Redirect("Menu.aspx");
                }
            }
        }

        //Methods
        private void ProcessPublish()
        {
            SendMenuLockingPublishNotification(false);
            
            //If cross publish checked follow only cross publish logic. 
            if (rbCross.Checked)
            {
                try
                {
                    if (!ddlLocation.SelectedValue.Contains("Select") && !ddlCompanies.SelectedValue.Contains("Select"))
                    {
                        Locations destinationLocation = Locations.GetLocation(ddlLocation.SelectedValue);
                        CrossPublish(CurrentLocation, destinationLocation);
                    }
                    else
                    {
                        AddNotificationError("Please select a Company and Revenue Center");
                    }
                }
                catch (Exception ex)
                {
                    AddNotificationError(Resources.ErrorMessages.PageError_UnkownError);
                    Logger.Publish(ex);
                }
            }
            else if (rbPartial.Checked) //if partial publish checked only do partial publish.
            {
                try
                {
                    PartialPublish();
                }
                catch(Exception ex)
                {
                    Logger.Publish(ex);
                }
            }
            else
            {
                //ELSE follow normal logic. 
                try
                {
                    FullPublish();
                }
                catch(Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            SendMenuLockingPublishNotification(true);

            base.MasterPage.LoadMenu();
        }

        private void FullPublish()
        {
            List<string> locationIds = new List<string>();
            Locking myLock = null;

            try
            {
                if (base.CurrentLocation.LocationId != CurrentMenuValues.LocationId)
                {
                    AddNotificationError(Resources.ErrorMessages.PageError_UnkownError);
                    Locations pubLoc = Locations.GetLocation(CurrentMenuValues.LocationId);
                    //TOOO: error log
                    Logger.Publish(Log.LogLevel.Informational, string.Format("The location to publish is {0}/{1}, but the selected location id {2}/{3}. This publish will not be processed. The user's location changed after the menus were loaded.",
                                                   pubLoc.CompanyIdentifier, pubLoc.LocationIdentifier, base.CurrentLocation.CompanyIdentifier, base.CurrentLocation.LocationIdentifier));

                    return;
                }

                //get list of locations that will be published to
                BuilLocationListToPublish(locationIds);

                if (chkUnlockMenu.Checked)
                {
                    myLock = Locking.GetLockByLocationId(LocationId);
                }

                NEXTEP.Gateway.OrderProcess.OrderProcess opFromXml = new NEXTEP.Gateway.OrderProcess.OrderProcess(CurrentCompany, string.Empty);
                opFromXml.Items.Deserialize(Session["SavedItemsXml"].ToString());
                // gets dayPartsXml from default location
                string defaultdayParts = Session["SavedDayPartsXml"].ToString();
                string locationMenuId;

                // Process each location.
                for (int i = 0; i < locationIds.Count; i++)
                {
                    try
                    {
                        Locations location = Locations.GetLocation(locationIds[i]);
                        if (location == null)
                        {
                            continue;
                        }

                        Company company = Company.GetCompany(location.CompanyId);
                        Themes theme = new Themes(location.ThemeId);

                        // Only publish this if the themes match.
                        if (location.ThemeId == CurrentLocation.ThemeId)
                        {
                            try
                            {
                                // No need to re-save the default location. It was already saved by the items or menus page.
                                if (CurrentLocation.LocationId != location.LocationId)
                                {

                                    locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(CurrentCompany, location.LocationId);
                                    // gets daypart xml for the location where menu is published
                                    string currentDayParts = Common.API.MenuManagement.GetDaypartsForLocation(CurrentCompany, location.LocationId, locationMenuId);

                                    try
                                    {
                                        //Standard Publish
                                        Session["SavedDayPartsXml"] = defaultdayParts;
                                        GetAllXmlFiles(locationMenuId, location.LocationId, opFromXml);                                        
                                    }
                                    catch (Exception ex)
                                    {
                                        AddNotificationError(Resources.ErrorMessages.PageError_UnkownError);
                                        throw new Exception("Unable to save location menus " + i.ToString() + " " + location.LocationIdentifier + ex.Message, ex);
                                    }
                                }
                                else
                                {
                                    locationMenuId = Common.API.MenuManagement.GetCurrentLocationMenuId();
                                    // Restore the session for daysParts from existing default location.
                                    Session["SavedDayPartsXml"] = defaultdayParts;
                                }

                                try
                                {
    
                                    //publish the update down to the kiosk.
                                    PublishToLocation(location, locationMenuId);

                                }
                                catch (Exception ex)
                                {
                                    AddNotificationError(Resources.ErrorMessages.PageError_UnkownError);
                                    throw new Exception("Unable to publish menus " + " " + i.ToString() + location.LocationIdentifier + ex.Message, ex);
                                }
                            }
                            catch (Exception ex)
                            {
                                AddNotificationError(Resources.ErrorMessages.PageError_UnkownError);
                                throw new Exception(i.ToString() + location.LocationIdentifier + " " + ex.Message, ex);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        AddNotificationError(Resources.ErrorMessages.PageError_UnkownError);
                        throw new Exception(" 2 " + ex.Message, ex);
                    }
                }

                if (locationIds.Count > 0)
                {
                    // Close sessions.
                    Web.MenuManagement.CurrentMenuValues.ClearCurrentMenus();

                    HandlePanel(pnlSuccess);
                    LoadSuccessText(txtEffectiveDate.Text);

                    if (chkUnlockMenu.Checked)
                    {
                        if (myLock != null)
                        {
                            if (!myLock.Unlock())
                            {
                                AddNotificationError(Resources.ErrorMessages.Locking_FailedToUnlock);
                            }
                            else
                            {
                                NEXTEP.Gateway.Web.SignalR.LockOutHub.UnLockMenus(CurrentUser.UserName, CurrentCompany.CompanyId, CurrentLocation.LocationId, "MenuManagement");
                            }
                        }
                        else
                        {
                            AddNotificationError(Resources.ErrorMessages.Locking_FailedToGetLock);
                        }
                    }
                }
                else
                {
                    AddNotificationError(Resources.ErrorMessages.Publish_LocationMustBeSelected);
                }
            }
            catch (Exception ex)
            {
                AddNotificationError(Resources.ErrorMessages.PageError_UnkownError);
                Logger.Publish(ex);
            }
        }

        private void PartialPublish()
        {

            List<string> locationIds = new List<string>();
            List<string> errorList = new List<string>();
            string publishPieces = string.Empty;
            string itemsXml = Session["SavedItemsXml"].ToString();
            string locationMenuId;

            //Build Location List from checked. 
            BuilLocationListToPublish(locationIds);
            if (base.CurrentLocation.LocationId != CurrentMenuValues.LocationId)
            {
                AddNotificationError(Resources.ErrorMessages.PageError_UnkownError);
                Locations pubLoc = Locations.GetLocation(CurrentMenuValues.LocationId);
                Logger.Publish(Log.LogLevel.Informational, string.Format("The location to publish is {0}/{1}, but the selected location id {2}/{3}. This publish will not be processed. The user's location changed after the menus were loaded.",
                                               pubLoc.CompanyIdentifier, pubLoc.LocationIdentifier, base.CurrentLocation.CompanyIdentifier, base.CurrentLocation.LocationIdentifier));

                return;
            }

            if(!cbCombo.Checked && !cbDayParts.Checked && !cbDMD.Checked && !cbKioskMenu.Checked && !cbMenuBoards.Checked && !cbPosMenu.Checked)
            {
                AddNotificationError("Please make at least one publish selection for partial publish.");
                return;
            }

            if(cbItems.Checked && (!cbKioskMenu.Checked || !cbPosMenu.Checked || !cbMenuBoards.Checked || !cbCombo.Checked))
            {
                errorList.Add($"You have selected to publish items. To continue with this selection you must also have selected Kiosk Menus, POS Menus, Combos and Menu Boards.");
            }
            
            if (locationIds.Count > 0 && errorList.Count == 0)
            {
                Logger.Publish(Log.LogLevel.Informational, $"Starting Partial Publish Validation. Publish From Location {CurrentLocation.Name} ");
                //Menu Vars These will be the same for all the locations since they are going to publish down to them eventually. 
                //In a effort to save time they will only process if that menu is going to be published and only process once. 
                List<string> posPosIds = new List<string>();
                if (cbPosMenu.Checked)
                {
                    publishPieces += " POS Menus,";
                    string posMenu = Session["SavedEOSMenusXml"].ToString();
                    if (!string.IsNullOrWhiteSpace(posMenu))
                    {
                        posPosIds = GetMenuPosIds(posMenu, MenuType.Pos);
                    }
                    else
                    {
                        errorList.Add($"{CurrentLocation.Name}: POS Menu Not Found.");
                    }
                }

                List<string> kioskPosIds = new List<string>();
                List<string> kioskPcIds = new List<string>();
                if (cbKioskMenu.Checked)
                {
                    publishPieces += " Kiosk Menus,";
                    string kioskMenu = Session["SavedMenusXml"].ToString();
                    if (!string.IsNullOrWhiteSpace(kioskMenu))
                    {
                        kioskPosIds = GetMenuPosIds(kioskMenu, MenuType.Kiosk, kioskPcIds);
                    }
                    else
                    {
                        errorList.Add($"{CurrentLocation.Name}: KIOSK Menu Not Found.");
                    }
                }

                List<string> menuBoardPosIds = new List<string>();
                if (cbMenuBoards.Checked)
                {
                    publishPieces += " MenuBoards,";
                    string menuBoard = Session["SavedMenuBoardsXml"].ToString();
                    if (!string.IsNullOrWhiteSpace(menuBoard))
                    {
                        menuBoardPosIds = GetMenuPosIds(menuBoard, MenuType.MenuBoard);
                    }
                    else
                    {
                        errorList.Add($"{CurrentLocation.Name}: Menu Boards Not Found.");
                    }
                }

                List<string> dmdPcIds = new List<string>();
                List<string> dmdBoardIds = new List<string>();
                if (cbDMD.Checked)
                {
                    publishPieces += " DMDs,";
                    string dmd = Session["SavedDDMDXml"].ToString();
                    if (!string.IsNullOrWhiteSpace(dmd))
                    {
                        dmdPcIds = GetPcids(dmd);
                        dmdBoardIds = GetMenuBoardIds(dmd, true);
                    }
                    else
                    {
                        errorList.Add($"{CurrentLocation.Name}: DMD Not Found.");
                    }     

                   
                }

                List<string> comboPosIds = new List<string>();
                if (cbCombo.Checked)
                {
                    publishPieces += " Combos,";
                    string combo = Session["LoadedCombosXml"].ToString();
                    if (!string.IsNullOrWhiteSpace(combo))
                    {
                        comboPosIds = GetComboPosIds(combo);
                    }
                    else
                    {
                        errorList.Add($"{CurrentLocation.Name}: Combos Found.");
                    }
                }

                if (errorList.Count == 0)
                {
                    //loop to validate the correct locations.
                    for (int i = 0; i < locationIds.Count; i++)
                    {                        
                        //Load the Location
                        Locations location = Locations.GetLocation(locationIds[i]);
                        Logger.Publish(Log.LogLevel.Informational, $"Validating To Location: {location.Name}");

                        //if Location is null. Add the error in the error list. 
                        if (location == null)
                        {
                            errorList.Add($"Location: {locationIds[i]} not found. ");
                            continue;
                        }

                        //Load Company and Theme. Theme Must match.
                        Company company = Company.GetCompany(location.CompanyId);
                        Themes theme = new Themes(location.ThemeId);

                        // Only publish this if the themes match.
                        if (location.ThemeId == CurrentLocation.ThemeId)
                        {
                            locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(CurrentCompany, location.LocationId);
                            Common.API.MenuManagement mm = new Common.API.MenuManagement(company, location.LocationId, locationMenuId, MenuManagementSource.LastPublished);

                            List<string> destinationPosIds = GetItemXmlPosIds(mm.ItemsXml);


                            //Day Parts check. 
                            string defaultDayParts = Session["SavedDayPartsXml"].ToString();
                            string desinationLocationDayParts = Common.API.MenuManagement.GetDaypartsForLocation(CurrentCompany, location.LocationId, locationMenuId);
                            //Only Validate Dayparts if the daypart box is not checked. 
                            if (!cbDayParts.Checked)
                            {
                                ValidateDayParts(defaultDayParts, desinationLocationDayParts, errorList, location.Name);
                            }


                            List<string> destinationLocationPcid = new List<string>();
                            if (cbKioskMenu.Checked || cbDMD.Checked)
                            {
                                destinationLocationPcid = GetLocationPcids(location);
                            }

                            if (cbPosMenu.Checked)
                            {
                                //Validate Item(POSID) For Menu   
                                if (!cbItems.Checked)
                                {
                                    ValidateList(posPosIds, destinationPosIds, errorList, location.Name, "pos id");
                                }
                            }

                            if (cbKioskMenu.Checked)
                            {
                                //Validate Item(POSID) 
                                if (!cbItems.Checked)
                                {
                                    ValidateList(kioskPosIds, destinationPosIds, errorList, location.Name, "pos id");
                                }

                                //Filter Check for devices
                                ValidateList(kioskPcIds, destinationLocationPcid, errorList, location.Name, "pc id");
                            }

                            if (cbMenuBoards.Checked)
                            {
                                //Validate Item(POSID)
                                if (!cbItems.Checked)
                                {
                                    ValidateList(menuBoardPosIds, destinationPosIds, errorList, location.Name, "pos id");
                                }
                            }

                            if (cbDMD.Checked)
                            {
                                //Device Check                            
                                ValidateList(dmdPcIds, destinationLocationPcid, errorList, location.Name, "device");                                

                                //MenuBoard Id's
                                if (!cbMenuBoards.Checked)
                                {
                                    List<string> menuBoardIds = GetMenuBoardIds(mm.MenuBoardsXml, false);
                                    ValidateList(dmdBoardIds, menuBoardIds, errorList, location.Name, "menu board id");
                                }
                            }

                            if (cbCombo.Checked)
                            {
                                //Validate Item(POSID)
                                if (!cbItems.Checked)
                                {
                                    ValidateList(comboPosIds, destinationPosIds, errorList, location.Name, "combo");
                                }
                            }
                        }
                        else
                        {
                            //Add Theme error to error list. 
                            errorList.Add($"{location.Name}: Theme does not match. ");
                        }

                        if (errorList.Count > 100) break;
                    }
                }
            }
            else
            {
                if (locationIds.Count == 0)
                {
                    errorList.Add("At least one location must be selected.");
                }
            }
            Logger.Publish(Log.LogLevel.Informational, "Partial Publish Validation Complete.");
            if (errorList.Count > 0)
            {
                Logger.Publish(Log.LogLevel.Informational, $"Total Incompatibilies {errorList.Count}");
                string errors = "We are unable to process your publish due to the following incompatibilities: <br />";
                foreach (string error in errorList.Take(20))
                {
                    errors += error + "<br />";
                }
                if(errorList.Count > 20)
                {
                    int remainingErrorCount = errorList.Count - 20;
                    errors += $"there are an additional {remainingErrorCount} incompatibilities.";
                }
                AddNotificationMsg("Publish Issues", errors);
            }
            else
            {
                for (int i = 0; i < locationIds.Count; i++)
                {
                    //publish each location.
                    try
                    {
                        Locations location = Locations.GetLocation(locationIds[i]);
                        locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(CurrentCompany, location.LocationId);
                        PartialPublishToLocation(location, locationMenuId);
                        Logger.Publish(Log.LogLevel.Informational, $"Partial Publish To {location.Name} from Current Location{base.CurrentLocation.LocationIdentifier} pieces:{publishPieces}");
                    }
                    catch (Exception ex)
                    {                        
                        Logger.Publish(Log.LogLevel.Informational, $"Partial Publish To {locationIds[i]} from Current Location{base.CurrentLocation.LocationIdentifier} Failure.");
                        Logger.Publish(ex);
                    }

                }


                pnlSuccess.Visible = true;
                lblSuccessTitle.Text = "Partial Publish";
                LoadSuccessText(txtEffectiveDate.Text);
                pnlEditor.Visible = false;
            }
        }

        private List<string> GetComboPosIds(string comboXml)
        {
            List<string> posIds = new List<string>();
            XDocument combosXmlDoc = XDocument.Parse(comboXml);
            XElement combosXmlElement = combosXmlDoc.Root;
            IEnumerable<XElement> comboElements = combosXmlElement.Elements("COMBO");
            
            foreach (XElement combo in comboElements)
            {
                XElement comboItems = combo.Element("COMBOITEMS");
                IEnumerable<XElement> comboItem = comboItems.Elements("COMBOITEM");
                foreach (XElement item in comboItem)
                {
                    string posId = item.Attribute("posid")?.Value;
                    if(!string.IsNullOrWhiteSpace(posId) && !posIds.Contains(posId))
                    {
                        posIds.Add(posId);
                    }

                }
            }
            return posIds;
        }

        private List<string> GetLocationPcids(Locations location)
        {
            List<string> pcids = new List<string>();
            XmlDocument kioskDoc;
            Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DeviceXml, location);
            kioskDoc = config.Get();
            if (kioskDoc.ChildNodes.Count == 0)
            {
                //try to pull from licensing if failed to get from config settings.
                string oldKioskXml = Preview.Utility.GetMediaFile(string.Empty, "kiosk.xml", true);
                if (oldKioskXml.Length > 0)
                {
                    kioskDoc = new XmlDocument();
                    kioskDoc.LoadXml(oldKioskXml);
                }
            }


            if (kioskDoc.ChildNodes.Count > 0)
            {
                XmlNodeList kioskList = kioskDoc.DocumentElement.SelectNodes("kiosk");
                for (int i = 0; i < kioskList.Count; i++)
                {
                    XmlNode kioskItem = kioskList.Item(i);
                    pcids.Add(kioskItem.Attributes["pcid"].Value);
                }
            }

            return pcids;
        }

        private List<string> GetPcids(string xml)
        {
            List<string> pcIds = new List<string>();
            XDocument displayXmlDoc = XDocument.Parse(xml);
            XElement displayXmlElement = displayXmlDoc.Root;
            IEnumerable<XElement> displays = displayXmlElement.Elements("DISPLAY");
            foreach (XElement display in displays)
            {
                string pcid = display.Attribute("pcid")?.Value;
                if (!string.IsNullOrWhiteSpace(pcid))
                {
                    if (!pcIds.Contains(pcid))
                    {
                        pcIds.Add(pcid);
                    }
                }
            }
            return pcIds;
        }

        private List<string> GetMenuPosIds(string menuXml, MenuType menuType, List<string> kioskPcids = null)
        {
            List<string> posIds = new List<string>();
            XDocument menusXmlDoc = XDocument.Parse(menuXml);
            XElement menusXmlElement = menusXmlDoc.Root;
            IEnumerable<XElement> menusItems;
            if (menuType == MenuType.MenuBoard)
            {
                menusItems = menusXmlElement.Elements("MENUBOARD");
            }
            else
            {
                menusItems = menusXmlElement.Elements("MENU");
            }
            foreach (XElement menusItem in menusItems)
            {
                IEnumerable<XElement> menu = menusItem.Elements("MENUITEM");
                foreach (XElement menuItem in menu)
                {
                    string buttonType = menuItem.Attribute("buttontype")?.Value.ToString();                    
                    if (!String.IsNullOrWhiteSpace(buttonType))
                    {
                        if (buttonType.ToLower() == "blank") continue;
                        if (buttonType.ToLower() == "menubutton") continue;

                        XElement button = menuItem.Element(buttonType.ToUpper());
                        if(button != null)
                        {
                            if ((buttonType.ToLower() == "selectne") || (buttonType.ToLower() == "lessmore"))
                            {
                                string posid1 = button.Attribute("posid1")?.Value;
                                string posid2 = button.Attribute("posid2")?.Value;
                                string posid3 = button.Attribute("posid3")?.Value;

                                if (!String.IsNullOrWhiteSpace(posid1))
                                {
                                    if (!posIds.Contains(posid1))
                                    {
                                        posIds.Add(posid1);
                                    }
                                }
                                if (!String.IsNullOrWhiteSpace(posid2))
                                {
                                    if (!posIds.Contains(posid2))
                                    {
                                        posIds.Add(posid2);
                                    }
                                }
                                if (!String.IsNullOrWhiteSpace(posid3))
                                {
                                    if (!posIds.Contains(posid3))
                                    {
                                        posIds.Add(posid3);
                                    }
                                }

                            }
                            else
                            {
                                string posid = button.Attribute("posid")?.Value;

                                if (!String.IsNullOrWhiteSpace(posid))
                                {
                                    if (!posIds.Contains(posid))
                                    {
                                        posIds.Add(posid);
                                    }
                                }
                            }

                            if(kioskPcids != null && menuType == MenuType.Kiosk)
                            {
                                XElement visibility = button.Element("VISIBILITY");
                                if(visibility != null)
                                {
                                    string deviceFilter = visibility.Attribute("devicenamefilter")?.Value;
                                    if (!string.IsNullOrWhiteSpace(deviceFilter) && !kioskPcids.Contains(deviceFilter))
                                    {
                                        kioskPcids.Add(deviceFilter);
                                    }
                                }
                            }

                        }                        
                    }
                }
            }
            return posIds;            
        }

        private List<string> GetMenuBoardIds(string xml, bool isDmd)
        {
            List<string> menuBoardIds = new List<string>();
            XDocument menuBoardXmlDoc = XDocument.Parse(xml);
            XElement menusBoardXmlElement = menuBoardXmlDoc.Root;
            if (isDmd)
            {
                IEnumerable<XElement> menuBoards = menusBoardXmlElement.Elements("DISPLAY");
                foreach (XElement menuBoard in menuBoards)
                {
                    IEnumerable<XElement> sections = menusBoardXmlElement.Elements("SECTION");
                    foreach (XElement section in sections)
                    {
                        string menuBoardId = section.Attribute("id")?.Value;
                        if (!string.IsNullOrWhiteSpace(menuBoardId) && !menuBoardIds.Contains(menuBoardId))
                        {
                            menuBoardIds.Add(menuBoardId);
                        }
                    }
                }
            }
            else
            {
                IEnumerable<XElement> menuBoards = menusBoardXmlElement.Elements("MENUBOARD");
                foreach (XElement menuBoard in menuBoards)
                {
                    string menuBoardId = menuBoard.Attribute("id")?.Value;
                    if(!string.IsNullOrWhiteSpace(menuBoardId) && !menuBoardIds.Contains(menuBoardId))
                    {
                        menuBoardIds.Add(menuBoardId);
                    }
                }
            }
            return menuBoardIds;
        }

        private List<string> GetItemXmlPosIds(string itemsXml)
        {
            List<string> posIds = new List<string>();
            XDocument itemXmlDoc = XDocument.Parse(itemsXml);
            XElement itemXmlElement = itemXmlDoc.Root;
            IEnumerable<XElement> items = itemXmlElement.Elements("ITEM");
            foreach (XElement item in items)
            {
                if(!String.IsNullOrWhiteSpace(item.Attribute("posid")?.ToString()))
                {
                    posIds.Add(item.Attribute("posid").Value.ToString());
                }                
            }
            return posIds;
        }

        private void ValidateList(List<string> publishList, List<string> destinationList, List<string> errorList, string locationName, string type)
        {
            foreach (string listItem in publishList)
            {
                if (!destinationList.Contains(listItem))
                {
                    errorList.Add($"{locationName}: Missing {type} {listItem}.");
                }
            }
        }

        private void CrossPublish(Locations sourceLocation, Locations destLocation)
        {

            Common.API.MenuManagement sourceMM = new Common.API.MenuManagement(sourceLocation.Company, sourceLocation.LocationId, Common.API.MenuManagement.MenuManagementSource.LastPublished);

            Common.API.MenuManagement destMM = new Common.API.MenuManagement(sourceLocation.Company, sourceLocation.LocationId, Common.API.MenuManagement.MenuManagementSource.LastPublished);
            string destLocationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(destLocation.Company, destLocation.LocationId);
            try
            {
                //save source XML to the dest XML
                Common.API.Audit audit = new Audit(destLocation.CompanyId, Audit.AuditAction.Publish, "LocationMenus", new Guid(destLocation.LocationId), $"Cross Publish from location: { sourceLocation.CompanyIdentifier} / { sourceLocation.LocationIdentifier }");
                audit.Save();

                Common.API.MenuManagement.SaveToLive(destLocationMenuId, false, DateTime.Now, destLocation.CompanyIdentifier, destLocation.LocationIdentifier,
                                    sourceMM.MenusXml, sourceMM.ItemsXml, sourceMM.DayPartsXml, sourceMM.UDFXml, Common.API.MenuManagement.GetSystemXml(destLocation), sourceMM.MenuBoardsXml,
                                    sourceMM.PriceLevelsXml, sourceMM.EOSMenusXml, sourceMM.DDMDXml, new Guid(CurrentUser.UserId), audit.AuditId, true);

                SaveLiveOrderProcessCombos(destLocation.LocationId, destLocationMenuId, CurrentMenuValues.CurrentOrderProcess.CombosXml);

                //Order Process for Corp Items
                NEXTEP.Gateway.OrderProcess.OrderProcess opFromXml = new NEXTEP.Gateway.OrderProcess.OrderProcess(sourceLocation.Company, string.Empty);
                opFromXml.Items.Deserialize(Session["LoadedItemsXml"].ToString());
                NEXTEP.Gateway.OrderProcess.OrderProcess locOp = new OrderProcess.OrderProcess(destLocation.Company, new Guid(destLocation.LocationId), destLocationMenuId, false, true, new Guid(destLocation.CompanyId));
                locOp.MergeOrderProcess(opFromXml);
                locOp.SaveTrackedItems(false);

                Logger.Publish(Log.LogLevel.Informational, $"Cross Publish Complete by {CurrentUser.FirstName} {CurrentUser.LastName} FROM: Company:{CurrentCompany.Name} Location:{CurrentLocation.Name} TO: Company:{destLocation.Company.Name} Location:{destLocation.Name}");
                pnlSuccess.Visible = true;
                lblSuccessTitle.Text = "Cross Publish";
                lblMessage.Text = "Cross Publish Complete.";
                pnlEditor.Visible = false;
            }
            catch (Exception ex)
            {
                AddNotificationMsg("Cross Publish", "Cross Publish Error Please Check Logs For Exception.");
                Logger.Publish(ex);
            }
        }

        private void PublishToLocation(Locations location, string locationMenuId)
        {
            DateTime effectiveDate = Convert.ToDateTime(txtEffectiveDate.Text);
            bool removeDeviceNameFilters = false;

            try
            {
                if (location.LocationId != CurrentLocation.LocationId)
                {
                    //publishing to a different location. 
                    //if menu filtering is enabled then check dest. if dest has no devices then clear them now

                    bool checkForDevices = false;
                    XmlDocument menusDoc = CurrentMenuValues.GetLoadedMenus(false);
                    if (menusDoc != null)
                    {
                        XmlNodeList visNodes = menusDoc.DocumentElement.SelectNodes("//VISIBILITY[@devicenamefilter]");
                        foreach (XmlElement visXml in visNodes)
                        {
                            if (visXml.GetAttribute("devicenamefilter").Length > 0)
                            {
                                checkForDevices = true;
                                break;
                            }
                        }
                    }

                    if (checkForDevices)
                    {
                        //check if any devices exist in dest... if none do then don't copy over device filtering
                        XmlDocument kioskDoc = null;

                        Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DeviceXml, location);
                        kioskDoc = config.Get();
                        if (kioskDoc.ChildNodes.Count == 0)
                        {
                            //try to pull from licensing if failed to get from config settings.
                            string oldKioskXml = Preview.Utility.GetMediaFile(string.Empty, "kiosk.xml", true);
                            if (oldKioskXml.Length > 0)
                            {
                                kioskDoc = new XmlDocument();
                                kioskDoc.LoadXml(oldKioskXml);

                            }
                        }

                        if (kioskDoc == null || kioskDoc.DocumentElement == null
                            || kioskDoc.DocumentElement.ChildNodes.Count == 0)
                        {
                            Logger.Publish(Log.LogLevel.Informational, $"The source location {CurrentLocation.LocationIdentifier} has device filter but the destination location {location.LocationIdentifier} does NOT have devices. removing the device filtering from the publish");
                            removeDeviceNameFilters = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }


            Guid locationId = new Guid(location.LocationId);
            Common.API.MenuManagement.ChangedXmlFiles changedFiles = Common.API.MenuManagement.GetChangedXml(location.Company, locationId, locationMenuId);

            Logger.Publish(Log.LogLevel.Informational, $"Publish to location. Location {base.CurrentLocation.LocationIdentifier}, Item Edit Mode {CurrentMenuValues.ItemEditMode}, OP Id: {CurrentMenuValues.CurrentOrderProcess.OrderProcessId}, " +
                $"LocationId: {CurrentMenuValues.LocationId}, LocationMenuId: {locationMenuId}");

            string notes = "Publish from " + CurrentLocation.LocationIdentifier + " to " + location.LocationIdentifier + " with effective date: " + effectiveDate.ToShortDateString() + ". Menu: " +
                HttpContext.Current.Session["CurrentMenuName"].ToString() + " (" + locationMenuId + ")";

            //save the audit
            Common.API.Audit audit = new Audit(location.CompanyId, Audit.AuditAction.Publish, "LocationMenus", locationId, notes);
            if (changedFiles.MenusXml)
                audit.AddDetail(Audit.AuditAction.Update, "MenusXml", null);
            if (changedFiles.ItemsXml)
                audit.AddDetail(Audit.AuditAction.Update, "ItemsXml", null);
            if (changedFiles.DayPartsXml)
                audit.AddDetail(Audit.AuditAction.Update, "DayPartsXml", null);
            if (changedFiles.MenuBoardsXml)
                audit.AddDetail(Audit.AuditAction.Update, "MenuBoardsXml", null);
            if (changedFiles.DDMDXml)
                audit.AddDetail(Audit.AuditAction.Update, "DDMDXml", null);
            if (changedFiles.EOSMenusXml)
                audit.AddDetail(Audit.AuditAction.Update, "EOSMenusXml", null);

            if (audit.Details.Count == 0)
            {
                // No real changes are being published... just add a bogus detail for now.
                audit.AddDetail(Audit.AuditAction.Informational, null, "No differences found.");
            }

            string eosMenusXml = null;
            string menusXml = null;
            string menuBoards = null;
            string ddmdXml = null;
            string priceLevelsXml = null;

            string publishMenuBoards = null;
            string publishMenus = null;
            string publishEOSMenus = null;

            string itemsXml = Session["SavedItemsXml"].ToString();

            if (Session["SavedMenuBoardsXml"] != null)
            {
                menuBoards = Session["SavedMenuBoardsXml"].ToString();
                publishMenuBoards = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenuBoardXML(locationId.ToString(), menuBoards, itemsXml, locationMenuId);
                if (String.IsNullOrEmpty(publishMenuBoards))
                {
                    publishMenuBoards = menuBoards;
                }
            }

            if (Session["SavedMenusXml"] != null)
            {
                menusXml = Session["SavedMenusXml"].ToString();
                publishMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(locationId.ToString(), menusXml, itemsXml, locationMenuId, removeDeviceNameFilters);
                if (String.IsNullOrEmpty(publishMenus))
                {
                    publishMenus = menusXml;
                }

            }
            if (Session["SavedEOSMenusXml"] != null)
            {
                eosMenusXml = Session["SavedEOSMenusXml"].ToString();
                publishEOSMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(locationId.ToString(), eosMenusXml, itemsXml, locationMenuId, removeDeviceNameFilters);
                if (String.IsNullOrEmpty(publishEOSMenus))
                {
                    publishEOSMenus = eosMenusXml;
                }
            }
            if (Session["SavedDDMDXml"] != null)
            {
                ddmdXml = Session["SavedDDMDXml"].ToString();
            }
            if (Session["LoadedPriceLevelsXml"] != null)
            {
                priceLevelsXml = Session["LoadedPriceLevelsXml"].ToString();
            }

            //remove the saved copy, and put everything in the live...
            Locations defaultLocation = Locations.GetLocation(Session["LocationId"].ToString());

            // Only publish this if the themes match.
            if (location.ThemeId == CurrentLocation.ThemeId)
            {

                Common.API.MenuManagement.SaveToLive(locationMenuId, false, effectiveDate, location.CompanyIdentifier, location.LocationIdentifier,
                             menusXml,
                             Session["SavedItemsXml"].ToString(),
                             Session["SavedDayPartsXml"].ToString(),
                             Session["LoadedUDFXml"].ToString(),
                             Session["LoadedSystemXml"].ToString(),
                             menuBoards,
                             priceLevelsXml,
                             eosMenusXml,
                             ddmdXml,
                             new Guid(CurrentUser.UserId),
                             audit.AuditId,
                             false);

                SaveLiveOrderProcessCombos(location.LocationId, locationMenuId, CurrentMenuValues.CurrentOrderProcess.CombosXml);
                PublishAvailableLocationMenuItems(Session["SavedItemsXml"].ToString(), menusXml, location.CompanyId, new Guid(location.LocationId));

            }
            audit.Save();

            // Send the command down to the kiosk with the new xml
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            System.Xml.XmlWriter writer = System.Xml.XmlTextWriter.Create(sb, settings);


            writer.WriteStartElement("SAVEADMIN");
            writer.WriteAttributeString("locationid", location.LocationIdentifier);
            writer.WriteAttributeString("locationmenuid", locationMenuId);
            writer.WriteAttributeString("source", "0"); //0 source is for mynextep
            writer.WriteAttributeString("sourcetext", "Location Publish by user: " + CurrentUser.UserName);

            if (!string.IsNullOrWhiteSpace(publishMenus))
            {
                writer.WriteRaw(publishMenus);
            }

            if (!string.IsNullOrEmpty(publishMenuBoards))
            {
                writer.WriteRaw(publishMenuBoards);
            }

            //There was a wierd senario were a corporate publish happened with in 60 seconds of a location publish ultimately breaking the location menu.
            //Items that were off were showing on from the corporate list. 
            //The only way to recover was a full publish. This is an easy way to prevent that in the future by doing a standard full publish instead of a delta publish. 
            OrderProcess.OrderProcess op = new OrderProcess.OrderProcess(location.Company, new Guid(location.LocationId), locationMenuId, false, false, new Guid(location.Company.CompanyId));
            bool isCorpLocation = false;
            if(op.ParentOrderProcessId != Guid.Empty)
            {
                isCorpLocation = true;
            }
            
            if (WillPerformDeltaPublish(location) && !pnlAdvanced.Visible && !isCorpLocation)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, $"Delta Publishing Items for Location: {location.Name} Number: {location.LocationIdentifier}");
                List<string> deltaItems = HttpContext.Current.Session["DeltaItemsXml"] as List<string>;
                writer.WriteStartElement("ITEMS");
                writer.WriteAttributeString("deltapublish", "true");
                foreach (string itemXml in deltaItems)
                {
                    writer.WriteRaw(itemXml);
                }
                writer.WriteEndElement();
            }
            else
            {
                Log.Logger.Publish(Log.LogLevel.Informational, $"Standard Publishing Items for Location: {location.Name} Number: {location.LocationIdentifier}");
                writer.WriteRaw(Session["SavedItemsXml"].ToString());
            }

            HttpContext.Current.Session["DeltaItemsXml"] = null;

            writer.WriteRaw(Session["SavedDayPartsXml"].ToString());
            writer.WriteRaw(Session["LoadedPriceLevelsXml"].ToString());

            if (Session["LoadedCombosXml"] != null && (string.IsNullOrEmpty(Session["LoadedCombosXml"].ToString()) == false))
            {
                writer.WriteRaw(Combo.RetrieveEnabledCombosXml(Session["LoadedCombosXml"].ToString()));
            }
            else
            {
                writer.WriteRaw("<COMBOS />");
            }
            if (Session["SavedDDMDXml"] != null && Session["SavedDDMDXml"].ToString().Length > 0)
            {
                writer.WriteRaw(Session["SavedDDMDXml"].ToString());
            }

            if (!string.IsNullOrWhiteSpace(publishEOSMenus))
            {
                writer.WriteRaw("<EOSMENUS>" + publishEOSMenus + "</EOSMENUS>");
            }

            //write out the item classes as well in the publish
            writer.WriteRaw(ItemClass.GetItemClassesXml(location.CompanyId, location.LocationIdentifier));

            writer.WriteEndElement();
            writer.Close();
            System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
            doc.LoadXml(sb.ToString());


            //if this is a future publish then set the available data on the command
            DateTime? cmdAvailable = null;
            if (effectiveDate > DateTime.Now)
            {
                if (location.CurrentTimeZone != null)
                {
                    TimeZoneInfo timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(location.CurrentTimeZone.FullName);
                    cmdAvailable = TimeZoneInfo.ConvertTimeToUtc(effectiveDate, timeZoneInfo);
                }
                else
                {
                    cmdAvailable = effectiveDate;
                }
            }

            //send via command processor
            Common.Utilities.LicensingUtility.SendCommand(location, "SAVEADMIN", sb.ToString(), cmdAvailable);
            Common.API.MenuManagement.UpdateIsActiveFlag(location.Company, location.LocationId.ToString(), locationMenuId);
        }

        private bool WillPerformDeltaPublish(Locations location)
        {
            return HttpContext.Current.Session["DeltaItemsXml"] != null && CurrentMenuValues.CurrentOrderProcess.CanPublishDeltas(location.CompanyId, location.LocationIdentifier);
        }

        private static void PublishAvailableLocationMenuItems(string itemsXml, string menusXml, string companyId, Guid locationId)
        {
            try
            {
                if (!IsDeli(companyId))
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, $"Starting build of published menu items for Location:{locationId}");
                    PublishedLocationMenuItems menusToSave = new PublishedLocationMenuItems();
                    menusToSave.MenuXml = new XmlDocument();
                    menusToSave.MenuXml.LoadXml(menusXml);
                    menusToSave.ItemsXml = new XmlDocument();
                    menusToSave.ItemsXml.LoadXml(itemsXml);
                    menusToSave.SaveActiveMenuItemsByLocation();
                    menusToSave.PublishMenuItemsForItemLookup(locationId, companyId);
                    Log.Logger.Publish(Log.LogLevel.Informational, $"Completing build of published menu items for Location:{locationId}");
                }
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }

        private static bool IsDeli(string companyId)
        {
            bool result = false;
            Modules.DataBaseType dbType = NEXTEP.Gateway.Common.API.Modules.GetDataBaseType(companyId);
            if (dbType == Modules.DataBaseType.Deli)
            {
                result = true;
            }
            return result;
        }

        private void DeleteSavedCopy(string locationMenuId, string companyIdentifier, string locationIdentifier, string menusXml, string itemsXml, string daypartsXml, string menuboardsXml, bool isCrossPublish)
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetConnectionForMyMenus(Company.GetCompanyFromCompanyIdentifier(companyIdentifier).CompanyId);
            ChangedXmlFiles ret = new ChangedXmlFiles();
            try
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, $"MenuManagement.DeleteSave2 has been called for Company: {companyIdentifier}, Location: {locationIdentifier}, LocationMenuId: {locationMenuId}");
                
                if (ret.NoDifferences || isCrossPublish)
                {
                    SqlParameter[] oSqlParameter = new SqlParameter[3];
                    oSqlParameter[0] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 10);
                    oSqlParameter[0].Value = companyIdentifier;
                    oSqlParameter[1] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar, 10);
                    oSqlParameter[1].Value = locationMenuId;

                    oSqlParameter[2] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                    oSqlParameter[2].Value = locationIdentifier;

                    //this will also delete the saved copy order process
                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenuSaves_DeleteLocationMenusByIdentifier", oSqlParameter);

                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, $"MenuManagement.DeleteSave2 has deleted files correctly for Company: {companyIdentifier}, Location: {locationIdentifier}, LocationMenuId: {locationMenuId}");
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private void DeleteSavedCopy(string locationMenuId, string companyIdentifier, string locationIdentifier)
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetConnectionForMyMenus(Company.GetCompanyFromCompanyIdentifier(companyIdentifier).CompanyId);
            ChangedXmlFiles ret = new ChangedXmlFiles();
            try
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, $"MenuManagement.DeleteSave2 has been called for Company: {companyIdentifier}, Location: {locationIdentifier}, LocationMenuId: {locationMenuId}");

                if (ret.NoDifferences)
                {
                    SqlParameter[] oSqlParameter = new SqlParameter[3];
                    oSqlParameter[0] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 10);
                    oSqlParameter[0].Value = companyIdentifier;
                    oSqlParameter[1] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar, 10);
                    oSqlParameter[1].Value = locationMenuId;

                    oSqlParameter[2] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                    oSqlParameter[2].Value = locationIdentifier;

                    //this will also delete the saved copy order process
                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenuSaves_DeleteLocationMenusByIdentifier", oSqlParameter);

                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, $"MenuManagement.DeleteSave2 has deleted files correctly for Company: {companyIdentifier}, Location: {locationIdentifier}, LocationMenuId: {locationMenuId}");
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }


        private void PartialPublishToLocation(Locations location, string locationMenuId)
        {
            DateTime effectiveDate = Convert.ToDateTime(txtEffectiveDate.Text);

            Guid locationId = new Guid(location.LocationId);

            Company company = Company.GetCompany(location.CompanyId);
            Common.API.MenuManagement mm = new Common.API.MenuManagement(company, location.LocationId, locationMenuId, MenuManagementSource.LastPublished);


            Logger.Publish(Log.LogLevel.Informational, $"Publish to location. Location {base.CurrentLocation.LocationIdentifier}, Item Edit Mode {CurrentMenuValues.ItemEditMode}, OP Id: {CurrentMenuValues.CurrentOrderProcess.OrderProcessId}, " +
                $"LocationId: {CurrentMenuValues.LocationId}, LocationMenuId: {locationMenuId}");

            string notes = "Publish from " + CurrentLocation.LocationIdentifier + " to " + location.LocationIdentifier + " with effective date: " + effectiveDate.ToShortDateString() + ". Menu: " +
                HttpContext.Current.Session["CurrentMenuName"].ToString() + " (" + locationMenuId + ")";

            //save the audit
            //Add check boxes checked. 
            Common.API.Audit audit = new Audit(location.CompanyId, Audit.AuditAction.Publish, "LocationMenus", locationId, notes);
            if (cbKioskMenu.Checked) audit.AddDetail(Audit.AuditAction.Update, "MenusXml", "MenusXml");
            if (cbDayParts.Checked) audit.AddDetail(Audit.AuditAction.Update, "DayPartsXml", "DayPartsXml");
            if (cbMenuBoards.Checked) audit.AddDetail(Audit.AuditAction.Update, "MenuBoardsXml", "MenuBoardsXml");
            if (cbDMD.Checked) audit.AddDetail(Audit.AuditAction.Update, "DDMDXml", "DDMDXml");
            if (cbPosMenu.Checked) audit.AddDetail(Audit.AuditAction.Update, "EOSMenusXml", "EOSMenusXml");
            if (cbItems.Checked) audit.AddDetail(Audit.AuditAction.Update, "ItemsXml", "ItemsXml");

            string eosMenusXml = null;
            string menusXml = null;
            string menuBoards = null;
            string ddmdXml = null;
            string publishDayParts = null;
            string publishMenuBoards = null;
            string publishMenus = null;
            string publishEOSMenus = null;
            string publishItemsXml = null;

            if(Session["SavedItemsXml"] != null && cbItems.Checked)
            {
                publishItemsXml = Session["SavedItemsXml"].ToString();
            }
            
            if (Session["SavedMenuBoardsXml"] != null && cbMenuBoards.Checked)
            {
                menuBoards = Session["SavedMenuBoardsXml"].ToString();
                publishMenuBoards = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenuBoardXML(locationId.ToString(), menuBoards, mm.ItemsXml, locationMenuId);
                if (String.IsNullOrEmpty(publishMenuBoards))
                {
                    publishMenuBoards = menuBoards;
                }
            }

            if (Session["SavedMenusXml"] != null && cbKioskMenu.Checked)
            {
                menusXml = Session["SavedMenusXml"].ToString();
                publishMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(locationId.ToString(), menusXml, mm.ItemsXml, locationMenuId);
                if (String.IsNullOrEmpty(publishMenus))
                {
                    publishMenus = menusXml;
                }

            }
            if (Session["SavedEOSMenusXml"] != null && cbPosMenu.Checked)
            {
                eosMenusXml = Session["SavedEOSMenusXml"].ToString();
                publishEOSMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(locationId.ToString(), eosMenusXml, mm.ItemsXml, locationMenuId);
                if (String.IsNullOrEmpty(publishEOSMenus))
                {
                    publishEOSMenus = eosMenusXml;
                }
            }
            if (Session["SavedDDMDXml"] != null && cbDMD.Checked)
            {
                ddmdXml = Session["SavedDDMDXml"].ToString();
            }

            if (Session["SavedDayPartsXml"] != null && cbDayParts.Checked)
            {
                publishDayParts = Session["SavedDayPartsXml"].ToString();
            }

            //remove the saved copy, and put everything in the live...
            Locations defaultLocation = Locations.GetLocation(Session["LocationId"].ToString());

            // Only publish this if the themes match.
            if (location.ThemeId == CurrentLocation.ThemeId)
            {

                Common.API.MenuManagement.SaveToLive(
                             locationMenuId, 
                             false, 
                             effectiveDate, 
                             location.CompanyIdentifier, 
                             location.LocationIdentifier,
                             menusXml,
                             publishItemsXml, //items only published if all menus and combos published
                             publishDayParts,
                             null,//UDF XML always null in partial
                             null, //system xml always null in partial. 
                             menuBoards,
                             null, //price levels xml null in partial. 
                             eosMenusXml,
                             ddmdXml,
                             new Guid(CurrentUser.UserId),
                             audit.AuditId,
                             false);

                SaveLiveOrderProcessCombos(location.LocationId, locationMenuId, CurrentMenuValues.CurrentOrderProcess.CombosXml);

                PublishAvailableLocationMenuItems(publishItemsXml, menusXml, location.CompanyId, new Guid(location.LocationId));

            }
            audit.Save();

            // Send the command down to the kiosk with the new xml
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            System.Xml.XmlWriter writer = System.Xml.XmlTextWriter.Create(sb, settings);


            writer.WriteStartElement("SAVEADMIN");
            writer.WriteAttributeString("locationid", location.LocationIdentifier);
            writer.WriteAttributeString("locationmenuid", locationMenuId);
            writer.WriteAttributeString("source", "0"); //0 source is for mynextep
            writer.WriteAttributeString("sourcetext", "Location Publish by user: " + CurrentUser.UserName);

            //KIOSK MENU
            if (!string.IsNullOrWhiteSpace(publishMenus) && cbKioskMenu.Checked)
            {
                writer.WriteRaw(publishMenus);
            }

            //MENU BOARD
            if (!string.IsNullOrEmpty(publishMenuBoards) && cbMenuBoards.Checked)
            {
                writer.WriteRaw(publishMenuBoards);
            }

            //DAY PARTS
            if (!string.IsNullOrEmpty(publishDayParts) && cbDayParts.Checked)
            {
                writer.WriteRaw(publishDayParts);
            }
            
            //COMBO Partial
            if (cbCombo.Checked)
            {
                if (Session["LoadedCombosXml"] != null && (string.IsNullOrEmpty(Session["LoadedCombosXml"].ToString()) == false))
                {
                    writer.WriteRaw(Combo.RetrieveEnabledCombosXml(Session["LoadedCombosXml"].ToString()));
                }
                else
                {
                    writer.WriteRaw("<COMBOS />"); // I believe this is written in both methods to prevent combo XML from ever being blank. 
                }
            }

            //DMD Partial
            if (Session["SavedDDMDXml"] != null && Session["SavedDDMDXml"].ToString().Length > 0 && cbDMD.Checked)
            {
                writer.WriteRaw(Session["SavedDDMDXml"].ToString());
            }

            //POS Menu Partial 
            if (!string.IsNullOrWhiteSpace(publishEOSMenus) && cbPosMenu.Checked)
            {
                writer.WriteRaw("<EOSMENUS>" + publishEOSMenus + "</EOSMENUS>");
            }

            if(!string.IsNullOrWhiteSpace(publishItemsXml) && cbItems.Checked)
            {
                writer.WriteRaw(publishItemsXml);
            }

            writer.WriteEndElement();
            writer.Close();
            System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
            doc.LoadXml(sb.ToString());


            //if this is a future publish then set the available data on the command
            DateTime? cmdAvailable = null;
            if (effectiveDate > DateTime.Now)
            {
                cmdAvailable = effectiveDate;
            }

            //send via command processor
            Common.Utilities.LicensingUtility.SendCommand(location, "SAVEADMIN", sb.ToString(), cmdAvailable);
            Common.API.MenuManagement.UpdateIsActiveFlag(location.Company, location.LocationId.ToString(), locationMenuId);
        }

        private void BuilLocationListToPublish(List<string> locationIds)
        {
            if (pnlAdvanced.Visible)
            {
                SortedList selectedLocations = (SortedList)ViewState["SelectedCheckBoxItems"];

                if (selectedLocations == null)
                {
                    selectedLocations = new SortedList();
                }

                if (rgLocationGroups != null)
                {
                    CheckBox oCheckBox = null;
                    foreach (GridDataItem gvr in rgLocationGroups.Items)
                    {
                        oCheckBox = (CheckBox)gvr.FindControl("chkSelected");

                        if (oCheckBox != null)
                        {
                            if (oCheckBox.Checked == true || chkSelectAll.Checked == true)
                            {
                                if (selectedLocations.Contains(gvr.Attributes["ID"].ToString()) == false)
                                {
                                    selectedLocations.Add(gvr.Attributes["ID"].ToString(), gvr.Attributes["ID"].ToString());
                                }
                            }
                        }
                    }
                }

                // Need to create a collection to store the location ids in.
                // Then add each item value to the collection if it is a location.
                // If it is a LocationGroup then get a list of locations for that
                // group and add each to the collection if it does not already exist.
                // Finally loop through each item in the collection and publish the menu.

                // Loop through all selected locations.
                foreach (string locationInfo in selectedLocations.Values)
                {
                    //oCheckBox = (CheckBox)gvr.FindControl("chkSelected");

                    try
                    {
                        Locations oLocations = new Locations(locationInfo);

                        string ID = locationInfo;
                        //Locations oLocations = new Locations(ID);

                        // Make sure the item is not already in the array
                        if (locationIds.Contains(ID) == false)
                        {
                            // make sure we only publish to active locations
                            if (oLocations.SupportState == SupportStateType.Active)
                            {
                                locationIds.Add(ID);
                            }
                        }
                    }
                    catch (Exception)
                    {
                        // This is not a locatioId it is a LocationGroupId so we need to
                        // get a list of all locations in the group and add each to the
                        // array list.

                        DataSet dsLocations;
                        string ID = locationInfo;

                        dsLocations = GetLocationsFromLocationGroup(ID);

                        if (dsLocations != null)
                        {
                            if (dsLocations.Tables.Contains("Table") == true)
                            {
                                foreach (DataRow dr in dsLocations.Tables["Table"].Rows)
                                {
                                    string locationId = dr["LocationId"].ToString();

                                    Locations loc = Locations.GetLocation(locationId);

                                    if (loc != null && loc.SupportState == SupportStateType.Active)
                                    {
                                        // Make sure the item is not already in the array
                                        if (locationIds.Contains(locationId) == false)
                                        {
                                            locationIds.Add(locationId);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                //using basic settings. always just use the default location
                locationIds.Add(CurrentLocation.LocationId);
            }
        }

        /// <summary>
        /// Returns the list of Names in a dapPartXml
        /// </summary>
        /// <param name="dayParts"></param>
        /// <returns></returns>
        private List<string> GetDayPartList(string dayParts)
        {
            try
            {
                List<string> dlist = new List<string>();
                XmlDocument doc = new XmlDocument();

                doc.LoadXml(dayParts);
                XmlElement root = doc.DocumentElement;
                XmlNodeList list = root.SelectNodes("/DAYPARTS/DAYPART");
                foreach (XmlNode node in list)
                {
                    String name = node.Attributes["name"].Value;
                    dlist.Add(name);
                }

                return dlist;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Compares two two daypartXmls and returns true if names are identical in both files.
        /// </summary>
        /// <param name="dayPartsXml1"></param>
        /// <param name="dayPartsXml2"></param>
        /// <returns></returns>
        private void ValidateDayParts(string defaultDayParts, string destinationDayparts, List<string> errorList, string locationName)
        {            
            List<string> defaultList = GetDayPartList(defaultDayParts);
            List<string> destinationList = GetDayPartList(destinationDayparts);
            foreach (string dayPart in defaultList)
            {
                if (!destinationList.Contains(dayPart))
                {
                    errorList.Add($"{locationName}: Missing day part {dayPart}.");
                }
            }                

            //// Compare both lists for names and add in another list, the third list contains only the names that are identical
            //var result = (from name in defaultList
            //              from name2 in destinationList
            //              where string.Equals(name.ToUpper(), name2.ToUpper()) //, StringComparison.InvariantCultureIgnoreCase)
            //              select name).ToList();
            //// if the count for third list is different, then return false, otherwise returns true
            //if (result.Count != defaultList.Count)
            //{
            //    return false;
            //}
            //else
            //{
            //    return true;
            //}
        }

        private void GetAllXmlFiles(string locationMenuId, string locationId, NEXTEP.Gateway.OrderProcess.OrderProcess opFromXml)
        {

            try
            {
                OrderProcess.OrderProcess opSaved = new NEXTEP.Gateway.OrderProcess.OrderProcess(CurrentCompany, new Guid(locationId), locationMenuId, true, true);
                opSaved.MergeOrderProcess(opFromXml);
                opSaved.SaveTrackedItems();
                opSaved.Dispose();
                opSaved = null;
                string eosmenusxml = null;
                string menuboardxml = null;
                string ddmdxml = null;

                if (Session["SavedEOSMenusXml"] != null)
                {
                    eosmenusxml = Session["SavedEOSMenusXml"].ToString();
                }
                if (Session["SavedDDMDXml"] != null)
                {
                    ddmdxml = Session["SavedDDMDXml"].ToString();
                }
                if (Session["SavedMenuBoardsXml"] != null)
                {
                    menuboardxml = Session["SavedMenuBoardsXml"].ToString();
                }


                //Over write the menu in locationmenusaves
                Common.API.MenuManagement.SaveToSavedCopy(CurrentCompany, locationMenuId, locationId,

                   Session["SavedMenusXml"].ToString(),
                   Session["SavedItemsXml"].ToString(),
                   Session["SavedDayPartsXml"].ToString(),
                   Session["LoadedUDFXml"].ToString(),
                   Session["LoadedSystemXml"].ToString(), Session["LoadedPriceLevelsXml"].ToString()
                   , menuboardxml, eosmenusxml, ddmdxml, null);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private void SendMenuLockingPublishNotification(bool bIsFinished)
        {
            Locations loc = Locations.GetLocation(base.CurrentLocation.LocationId);

            if (loc != null)
            {
                Common.API.Locations.LocationMenuStatus status = loc.GetLocationMenuStatus();

                if (status.IsLocked)
                {
                    Locking menuLock = Locking.GetLockByLocationId(base.CurrentLocation.LocationId);

                    if (menuLock != null)
                    {
                        NEXTEP.Gateway.Web.SignalR.LockOutHub.NotifyUserAboutPublish(menuLock, CurrentUser.UserName, bIsFinished);
                    }
                }
            }
        }

        //Databinds / Updates
        protected void ddl_UpdateLocation(object sender, EventArgs e)
        {
            try
            {
                Company comp = Company.GetCompany(ddlCompanies.SelectedValue);
                ddlLocation.DataSource = Common.API.Locations.GetAllLocationsForCompany(comp).OrderBy(o => o.Name);
                ddlLocation.DataValueField = "LocationId";
                ddlLocation.DataTextField = "Name";
                ddlLocation.DataBind();
            }
            catch
            {
                ddlLocation.Items.Clear();
                ddlLocation.Items.Insert(0, "Select A Company First");
            }
        }

        private void SelectDefaultItem()
        {
            CheckBox oCheckBox;

            foreach (GridDataItem gvr in rgLocationGroups.Items)
            {
                if (gvr.Attributes["ID"].ToString() == Session["LocationId"].ToString())
                {

                    oCheckBox = (CheckBox)gvr.FindControl("chkSelected");

                    if (oCheckBox != null)
                    {
                        oCheckBox.Checked = true;
                    }

                    break;
                }
            }
        }

        private DataSet GetLocationsFromLocationGroup(string LocationGroupId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds;
            Locations oLocations = new Locations(Session["LocationId"].ToString());

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationGroupId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(LocationGroupId);
                prm[1] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(CurrentUser.UserId);

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetGroupLocations", prm);

                return ds;
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private void BindLocationGroupsAndLocations()
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds;
            Locations oLocations = new Locations(Session["LocationId"].ToString());

            //TODO: Find a more elegant solution to this, currently forcing any nextep user to skip the location groups and go right to
            //      manually selecting locations from the list. We don't want to add nextep user permissions to every location group.
            //      So we just force them to have the "Show All Locations" checkbox checked.
            //      
            //      This is a TEMPORARY (10/1/2014) fix
            if (CurrentUser.IsNEXTEPUser)
            {
                chkShowAll.Checked = true;
            }

            try
            {
                // Run the right stored procedure based on mode.
                if (CurrentUser.HasCustomerMaintenanceAccess() == true)
                {

                    if (chkShowAll.Checked == true)
                    {
                        SqlParameter[] prm = new SqlParameter[2];
                        prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
                        prm[0].Value = oLocations.CompanyId;
                        prm[1] = new SqlParameter("@ThemeId", SqlDbType.VarChar, 256);
                        prm[1].Value = oLocations.ThemeId;

                        ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationGroupLocationsAndLocations", prm);
                    }
                    else
                    {
                        SqlParameter[] prm = new SqlParameter[3];
                        prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
                        prm[0].Value = oLocations.CompanyId;
                        prm[1] = new SqlParameter("@LocationId", SqlDbType.VarChar, 256);
                        prm[1].Value = Session["LocationId"].ToString();
                        prm[2] = new SqlParameter("@ThemeId", SqlDbType.VarChar, 256);
                        prm[2].Value = oLocations.ThemeId;

                        ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationGroupsAndLocations", prm);
                    }
                }
                else
                {
                    if (chkShowAll.Checked == true)
                    {
                        SqlParameter[] prm = new SqlParameter[3];
                        prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
                        prm[0].Value = oLocations.CompanyId;
                        prm[1] = new SqlParameter("@UserName", SqlDbType.NVarChar, 256);
                        prm[1].Value = User.Identity.Name;
                        prm[2] = new SqlParameter("@ThemeId", SqlDbType.VarChar, 256);
                        prm[2].Value = oLocations.ThemeId;

                        ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationGroupLocationsAndLocationsByUserAndTheme", prm);
                    }
                    else
                    {
                        SqlParameter[] prm = new SqlParameter[4];
                        prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
                        prm[0].Value = oLocations.CompanyId;
                        prm[1] = new SqlParameter("@UserName", SqlDbType.NVarChar, 256);
                        prm[1].Value = User.Identity.Name;
                        prm[2] = new SqlParameter("@ThemeId", SqlDbType.VarChar, 256);
                        prm[2].Value = oLocations.ThemeId;
                        prm[3] = new SqlParameter("@LocationId", SqlDbType.VarChar, 256);
                        prm[3].Value = Session["LocationId"].ToString();

                        ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationGroupsAndLocationsByUserAndTheme", prm);
                    }
                }

                if (rgLocationGroups != null)
                {
                    foreach (DataRow dr in ds.Tables["Table"].Rows)
                    {
                        if (dr["Id"].ToString() == Session["LocationId"].ToString())
                        {
                            dr["Type"] = "Selected Location";
                            break;
                        }
                    }

                    //This will make sure the datagrid only shows active locations. This was creating issue for advanced publish and really had issues for publish that would have never been caught. 
                    for (int i = ds.Tables["Table"].Rows.Count - 1; i >= 0; i--)
                    {
                        DataRow dr = ds.Tables["Table"].Rows[i];
                        string locationId = dr["Id"].ToString();
                        Locations loc = Locations.GetLocation(locationId);
                        if (loc != null && loc.SupportState == SupportStateType.Active)
                        {
                            continue;
                        }
                        else
                        {
                            dr.Delete();
                        }
                        

                    }

                    ds.Tables["Table"].DefaultView.Sort = ("Type DESC, Name ASC");

                    rgLocationGroups.DataSource = ds.Tables["Table"].DefaultView;
                    rgLocationGroups.DataBind();
                    //dgLocationGroups.Sort("Type", SortDirection.Descending);
                }

                SelectDefaultItem();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        //Datagrid Controls
        protected void rgLocationGroups_PageIndexChanged(object sender, GridPageChangedEventArgs e)
        {
            SortedList sl;

            if (ViewState["SelectedCheckBoxItems"] != null)
            {
                sl = (SortedList)ViewState["SelectedCheckBoxItems"];
            }
            else
            {
                sl = new SortedList();
            }

            if (rgLocationGroups != null)
            {
                CheckBox oCheckBox;

                foreach (GridDataItem gvr in rgLocationGroups.Items)
                {
                    oCheckBox = (CheckBox)gvr.FindControl("chkSelected");

                    if (oCheckBox != null)
                    {
                        if (oCheckBox.Checked == true)
                        {
                            if (sl.Contains(gvr.Attributes["ID"].ToString()) == false)
                            {
                                sl.Add(gvr.Attributes["ID"].ToString(), gvr.Attributes["ID"].ToString());
                            }
                        }
                    }
                }

                ViewState["SelectedCheckBoxItems"] = sl;

                rgLocationGroups.CurrentPageIndex = e.NewPageIndex;
                BindLocationGroupsAndLocations();
                //SelectDefaultItem();

                if (ViewState["SelectedCheckBoxItems"] != null)
                {
                    sl = (SortedList)ViewState["SelectedCheckBoxItems"];

                    foreach (GridDataItem gvr in rgLocationGroups.Items)
                    {
                        if (sl.Contains(gvr.Attributes["ID"].ToString()) == true)
                        {
                            oCheckBox = (CheckBox)gvr.FindControl("chkSelected");
                            oCheckBox.Checked = true;
                        }
                    }
                }
            }
        }

        protected void rgLocationGroups_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
            {
                DataRowView drv = e.Item.DataItem as DataRowView;

                e.Item.Attributes["ID"] = drv["Id"].ToString();
                e.Item.Attributes["Name"] = drv["Name"].ToString();
                e.Item.Attributes["LocationIdentifier"] = drv["LocationIdentifier"].ToString();
            }
        }

        protected void rgLocationGroups_SortCommand(object sender, GridSortCommandEventArgs e)
        {
            DataTable dataTable = rgLocationGroups.DataSource as DataTable;

            if (dataTable != null)
            {
                DataView dataView = new DataView(dataTable);
                dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.NewSortOrder);

                rgLocationGroups.DataSource = dataView;
                rgLocationGroups.DataBind();
            }
        }

        private string ConvertSortDirectionToSql(GridSortOrder sortDireciton)
        {
            string newSortDirection = String.Empty;

            switch (sortDireciton)
            {
                case GridSortOrder.Ascending:
                    newSortDirection = "ASC";
                    break;

                case GridSortOrder.Descending:
                    newSortDirection = "DESC";
                    break;
            }

            return newSortDirection;
        }

        //Button Clicks
        protected void btnContinue_Click(object sender, EventArgs e)
        {
            if (Session["SourcePage"] != null)
            {
                if (Session["SourcePage"].ToString().ToUpper() == "PRICEMANAGEMENT")
                {
                    Response.Redirect("~/Web/PriceManagement/Items.aspx");
                }
                else
                {
                    Response.Redirect("~/Web/MenuManagement/Menu.aspx");
                }
            }
            else
            {
                Response.Redirect("~/Web/MenuManagement/Menu.aspx");
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            if (Session["SourcePage"] != null)
            {
                if (Session["SourcePage"].ToString().ToUpper() == "PRICEMANAGEMENT")
                {
                    Response.Redirect("~/Web/PriceManagement/Items.aspx");
                }
                else
                {
                    Response.Redirect("~/Web/MenuManagement/Menu.aspx");
                }
            }
            else
            {
                Response.Redirect("~/Web/MenuManagement/Menu.aspx");
            }
        }

        protected void lnkAdvanced_Click(object sender, EventArgs e)
        {
            if (pnlAdvanced.Visible)
            {
                pnlAdvanced.Visible = false;
                pnlBasic.Visible = true;
            }
            else
            {
                pnlAdvanced.Visible = true;
                pnlBasic.Visible = false;
            }
        }

        protected void chkShowAll_CheckedChanged(object sender, EventArgs e)
        {
            chkSelectAll.Checked = false;
            BindLocationGroupsAndLocations();
        }

        protected void chkSelected_CheckedChanged(object sender, EventArgs e)
        {
            // Put some code here.
            if (((CheckBox)sender).Checked == false)
            {
                chkSelectAll.Checked = false;
            }
        }

        protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox oCheckBox;

            foreach (GridDataItem gvr in rgLocationGroups.Items)
            {
                oCheckBox = (CheckBox)gvr.FindControl("chkSelected");

                if (oCheckBox != null)
                {
                    oCheckBox.Checked = chkSelectAll.Checked;
                }
            }

            SelectDefaultItem();
        }

        protected void btnOK_Click(object sender, EventArgs e)
        {
            ProcessPublish();

            Session.Remove("import_changeposid");
        }

        //Visuals
        private void HandleInitialVisuals()
        {
            rbFull.Checked = true;
            StandardPublishControls(true);
            CrossPublishControls(false);
            PartialPublishControls(false);

            bool canLockMenus = CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_MenuLocking) == Common.Enumerations.PermissionRights.Full;

            lblLocations.Text = RevenueCenterLabeltextPlural + ":";

            if (CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_AdvancedPublishing) == Common.Enumerations.PermissionRights.Full)
            {
                lnkAdvanced.Visible = true;
            }
            else
            {
                lnkAdvanced.Visible = false;
            }

            if (CurrentUser.IsSuperUser
                || CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_CrossMenuPublish) == Common.Enumerations.PermissionRights.Full
                || CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_CrossMenuPublish) == Common.Enumerations.PermissionRights.ReadOnly)
            {
                rbCross.Visible = true;
            }
            else
            {
                rbCross.Visible = false;
            }

            if (CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_PartialPublish) == Common.Enumerations.PermissionRights.Full)
            {
                rbPartial.Visible = true;
            }
            else
            {
                rbPartial.Visible = false;
            }

            if (!rbPartial.Visible && !rbCross.Visible == false)
            {
                rbFull.Visible = false;
            }

            chkUnlockMenu.Visible = false;
            chkUnlockMenu.Checked = false;

            if (!string.IsNullOrEmpty(CurrentMenuValues.LocationId))
            {
                if (Locking.HasExistingLock(CurrentMenuValues.LocationId) && canLockMenus)
                {
                    chkUnlockMenu.Visible = true;
                }
            }

            txtEffectiveDate.Text = DateTime.Now.ToShortDateString();
            cvEffectiveDate2.ValueToCompare = DateTime.Now.ToShortDateString();
        }

        protected void rdButton_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCross.Checked)
            {
                StandardPublishControls(false);
                CrossPublishControls(true);
                PartialPublishControls(false);
            }

            if (rbPartial.Checked)
            {
                StandardPublishControls(true);
                CrossPublishControls(false);
                PartialPublishControls(true);
            }

            if (rbFull.Checked)
            {
                StandardPublishControls(true);
                CrossPublishControls(false);
                PartialPublishControls(false);
            }

        }

        private void CrossPublishControls(bool show)
        {
            ddlCompanies.Visible = show;
            lblCompanies.Visible = show;
            lblLocation.Visible = show;
            ddlLocation.Visible = show;
            pnlPartial.Visible = show;            
        }

        private void PartialPublishControls(bool show)
        {
            cbCombo.Visible = show;
            cbDayParts.Visible = show;
            cbDMD.Visible = show;
            cbKioskMenu.Visible = show;
            cbMenuBoards.Visible = show;
            cbPosMenu.Visible = show;
            lblPartial.Visible = show;
            pnlPartial.Visible = show;
        }

        private void StandardPublishControls(bool show)
        {
            rgLocationGroups.Visible = show;
            lblLocations.Visible = show;
            chkSelectAll.Visible = show;
            chkShowAll.Visible = show;
            lblEffectiveDate.Visible = show;
            txtEffectiveDate.Visible = show;
            imgEffectiveDate.Visible = show;
            pnlDate.Visible = show;
            pnlRevenueCenter.Visible = show;
        }

        protected void chkItem_CheckedChanged(object sender, EventArgs e)
        {
            bool enable = true;
            if (cbItems.Checked)
            {
                enable = false;
                cbKioskMenu.Checked = cbItems.Checked;
                cbPosMenu.Checked = cbItems.Checked;
                cbMenuBoards.Checked = cbItems.Checked;
                cbCombo.Checked = cbItems.Checked;
            }

            lblItemWarning1.Visible = cbItems.Checked;
            lblItemWarning2.Visible = cbItems.Checked;
            lblItemWarning3.Visible = cbItems.Checked;
            lblItemWarning4.Visible = cbItems.Checked;

            cbKioskMenu.Enabled = enable;
            cbPosMenu.Enabled = enable;
            cbMenuBoards.Enabled = enable;
            cbCombo.Enabled = enable;
        }

        private void BindCompanyDropDown()
        {
            string dbtype = Modules.GetDataBaseType(CurrentCompany.CompanyId).ToString().ToLower();
            DataSet companies = Company.GetAllCompanies();
            DataTable nextepCompanies = companies.Tables[0];
            //if super user or given full access cross publish permission then allow all for db type, else filter down the list of companies to nextep only
            if (CurrentUser.IsSuperUser || CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_CrossMenuPublish) == Common.Enumerations.PermissionRights.Full)
            {
                nextepCompanies = nextepCompanies.AsEnumerable().Where(w => Modules.GetDataBaseType(w.Field<Guid>("CompanyId").ToString()).ToString().ToLower() == dbtype).CopyToDataTable();
            }
            else
            {
                nextepCompanies = nextepCompanies.AsEnumerable().Where(w => w.Field<bool>("IsNextep") == true
                                                                             && Modules.GetDataBaseType(w.Field<Guid>("CompanyId").ToString()).ToString().ToLower() == dbtype).CopyToDataTable();
            }

            ddlCompanies.DataSource = nextepCompanies;
            ddlCompanies.DataValueField = "CompanyId";
            ddlCompanies.DataTextField = "Name";
            ddlCompanies.DataBind();

            if (nextepCompanies.Rows.Count > 1)
            {
                ddlCompanies.Items.Insert(0, "Select A Company");
                ddlLocation.Items.Insert(0, "Select A Company First");
            }
            else
            {
                ddl_UpdateLocation(null, null);
            }
            
        }

        private void LoadSuccessText(string effectiveDate)
        {
            if (effectiveDate == DateTime.Now.ToShortDateString())
            {
                //delete save (removed for now)
                //API.MenuManagement.DeleteLocationMenuSaves(Session["LocationId"].ToString());
                lblMessage.Text = "The changes made will be available within the next few minutes.";
            }
            else
            {
                lblMessage.Text = "The changes made will be available at midnight on " + effectiveDate + ".";
            }
        }

        protected void HandlePanel(Panel showPanel)
        {
            pnlEditor.Visible = false;
            pnlSuccess.Visible = false;
            showPanel.Visible = true;
        }

        //Enumerations
        public enum MenuType
        {
            Pos = 1, 
            Kiosk = 2,
            MenuBoard = 3
        }

        //Permissions
        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {

        }

        protected override Common.Enumerations.Permissions[] AllPermissionForView
        {
            get
            {
                Common.Enumerations.Permissions[] perms = new Common.Enumerations.Permissions[2];
                perms[0] = Common.Enumerations.Permissions.MenuManagement_Access;
                perms[1] = Common.Enumerations.Permissions.MenuManagement_PriceManagement;
                return perms;
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get
            {
                return Common.Enumerations.Permissions.MenuManagement_Access;
            }
        }

        public override bool CanViewInReadyOnly
        {
            get
            {
                return false;
            }
        }

        //commit the combo changes (if any) to the live order process record for the destination order process
        private void SaveLiveOrderProcessCombos(string locationId, string locationMenuId, string combosXml)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(combosXml))
                {
                    return;
                }

                Locations loc = Locations.GetLocation(locationId);
                OrderProcess.OrderProcess opLive = new OrderProcess.OrderProcess(CurrentCompany, new Guid(locationId), locationMenuId, false, false);
                if ( opLive.CombosXml != combosXml)
                {
                    Gateway.Common.API.Logger.Publish(Log.LogLevel.Informational, $"Publish.SaveLiveOrderProcessCombos - combos have changed and will be updated for company:{CurrentCompany.CompanyIdentifier}, location:{loc.LocationIdentifier}, opid:{opLive.OrderProcessId}, locationmenuid:{locationMenuId}, new combo xml: {combosXml} ");
                    opLive.CombosXml = combosXml;
                    opLive.SaveOrderProcessRecord(true);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }
    }
}
