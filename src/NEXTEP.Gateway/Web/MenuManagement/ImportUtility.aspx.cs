using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Xml;
using System.Web;
using NEXTEP.Common.Extensions;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Web.SignalR;
using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Import;
using NEXTEP.Import.Exceptions;
using NEXTEP.Log;
using Logger = NEXTEP.Gateway.Common.API.Logger;
using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class ImportUtility : BaseItemsPage
    {
        protected override Permissions RequiredPermissionForView => Permissions.MenuManagement_Access;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                HandlePanel(pnlImportFile);

                ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = (ThirdPartyMenuSyncSettings)Session["ThirdPartySyncSettings"] ?? new ThirdPartyMenuSyncSettings(CompanyId, CurrentLocation.LocationId); 

                //abstract items or locations that inherit from abstract items cannot do a replace all -- too risky!
                if (CurrentMenuValues.CurrentOrderProcess.IsAbstract || (CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess != null && CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess.IsAbstract) || thirdPartyMenuSyncSettings.SyncIsEnabled)
                {
                    rblImportMethod.Items.RemoveAt(3);  //remove "Replace All" option
                }

                if (thirdPartyMenuSyncSettings.SyncIsEnabled)
                {
                    ddImportType.Items.RemoveAt(1); //remove "Change POSIDs" option if 3rd party sync is enabled
                }

                if (!CurrentMenuValues.CurrentOrderProcess.IsAbstract && !Modules.AllowLocationItemAdds(CompanyId))
                {
                    rblImportMethod.Items.RemoveAt(0);  //remove "Add and Update" option
                    rblImportMethod.Items.RemoveAt(0);  //remove "Add Only" option
                }

                if (CurrentMenuValues.CurrentOrderProcess.IsAbstract)
                {
                    lblImportUtilityTitle.Text = string.Format("Import Corporate Items From Flat-File For {0}", CurrentMenuValues.CurrentOrderProcess.Name);
                }

                lblImportType.Visible = false;
                ddImportType.Visible = false;
                if (CurrentUser.IsNEXTEPUser && 
                    CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_ImportChangePOSID) == Common.Enumerations.PermissionRights.Full &&
                    !CurrentMenuValues.CurrentOrderProcess.IsAbstract)
                {
                    lblImportType.Visible = true;
                    ddImportType.Visible = true;
                }

                UpdatePanels();

                Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();

                if (status.IsLocked)
                {
                    Locking menuLock = Locking.GetLockByLocationId(LocationId);

                    if (menuLock != null)
                    {
                        if (menuLock.LockedByUser != new Guid(UserId)
                            && DateTime.Now > menuLock.LockedDate)
                        {
                            string message = String.Format(Resources.NotificationMessages.Location_NA_MenuLockedWaiting, menuLock.lockedByUserName);

                            AddNotificationMsg(Resources.NotificationMessages.Location_NA_Title, message, status.IsLocked);

                            pnlImportFile.Visible = false;
                        }
                    }
                    else
                    {
                        AddNotificationError(Resources.ErrorMessages.Locking_FailedToGetLock);
                    }
                }
            }

            ((MynextepPage)MasterPage).MasterScriptManager.Services.Add(new ServiceReference("~/Web/MenuManagement/MenuManagement.asmx"));
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            if (IsReadOnly)
            {
                return;
            }

            Validate();
            if (!Page.IsValid)
            {
                return;
            }

            HandlePanel(pnlImportProgress);

            blImportErrors.Items.Clear();
            lblImportProgress.Text = @"Processing...";
            Session["myMenus_Saving"] = "true";

            if (fileUpload.HasFile)
            {

                //get the name of the file to upload.
                string fileName = fileUpload.FileName;
                ItemParser parser = null;
                string currentLocationName = CurrentMenuValues.CurrentOrderProcess.IsAbstract ? string.Format("Corporate Item List: {0}", CurrentMenuValues.CurrentOrderProcess.Name) : CurrentLocation.Name;

                Logger.Publish(LogLevel.Informational, string.Format("ImportUtility - Importing file: {0} for {1}", fileName, currentLocationName));

                //create temp directory
                string path = Path.GetRandomFileName();
                string tempDir = Path.Combine(Common.Process.TempFileCleanUp.GetProcess().GetTempFolderPath(), path);
                Directory.CreateDirectory(tempDir);

                //upload file
                string importFileOnServer = string.Format("{0}\\{1}", tempDir, fileName);
                Logger.Publish(LogLevel.Informational, $"ImportUtility - Saving file to disk as {importFileOnServer}");
                fileUpload.SaveAs(importFileOnServer);

                //get import format
                SourceFileType sourceFileType = (SourceFileType)Convert.ToInt32(rblImportFormat.SelectedValue);

                //import file
                Logger.Publish(LogLevel.Informational, $"ImportUtility - Loading Xml");
                XmlDocument items = new XmlDocument();
                items.LoadXml(CurrentMenuValues.CurrentOrderProcess.IsAbstract ? CurrentMenuValues.CurrentOrderProcess.Items.Serialize() : Session["LoadedItemsXml"].ToString());
                UpdatePOSIDResult updatePOSIDResult = null;

                try
                {
                    int totalSteps = 4;
                    int step = 1;
                    Common.API.Audit audit = new Audit(CurrentLocation.CompanyId, Audit.AuditAction.Update, "LocationMenus", CurrentMenuValues.CurrentOrderProcess.LocationId, 
                        $"Import { (CurrentMenuValues.CurrentOrderProcess.IsAbstract ? "Corporate" : "") } Item List to { currentLocationName } ({Session["LocationMenuId"].ToString()})");
                    if (ddImportType.SelectedValue.ToLower() == "changeposids")
                    {
                        totalSteps = 5;
                        ImportHub.InitProgress(Context.User.Identity.Name, totalSteps);
                        ImportHub.ProgressUpdate(Context.User.Identity.Name, step++, "Parsing file import file");
                        // changing the POSIDs is handle within in myNEXTEP, instead of by the import engine
                        ChangePOSID changePOSID = new ChangePOSID(CurrentCompany, CurrentLocation, Session["LocationMenuId"].ToString());
                        if (changePOSID.ParseImportFile(importFileOnServer, sourceFileType))
                        {
                            ImportHub.ProgressUpdate(Context.User.Identity.Name, step++, "Validating import data");
                            if (changePOSID.IsValid())
                            {
                                ImportHub.ProgressUpdate(Context.User.Identity.Name, step++, "Locking out users");
                                // lock out other users
                                LockoutUsers();

                                ImportHub.ProgressUpdate(Context.User.Identity.Name, step++, "Importing POSIDs");
                                // import the new POSIDs
                                updatePOSIDResult = changePOSID.Update();
                                if (updatePOSIDResult.Items != null)
                                {
                                    items = updatePOSIDResult.Items;
                                }
                            }
                        }
                    }
                    else
                    {
                        //get import method
                        ConflictResolution importMethod = (ConflictResolution)Convert.ToInt32(rblImportMethod.SelectedValue);
                        parser = new ItemParser(sourceFileType, CurrentLocation, importFileOnServer);

                        Importer import = new Importer(ImportType.Items, sourceFileType, importFileOnServer, Server.MapPath("~"), null, parser);

                        ImportHub.InitProgress(Context.User.Identity.Name, totalSteps);
                        ImportHub.ProgressUpdate(Context.User.Identity.Name, step++, "Converting import data");
                        Logger.Publish(LogLevel.Informational, $"ImportUtility - Running import convert");
                        import.Convert();

                        ImportHub.ProgressUpdate(Context.User.Identity.Name, step++, "Validating import data");
                        Logger.Publish(LogLevel.Informational, $"ImportUtility - Running import validate");
                        import.Validate();

                        ImportHub.ProgressUpdate(Context.User.Identity.Name, step++, "Importing data");
                        Logger.Publish(LogLevel.Informational, $"ImportUtility - Running import merge");
                        import.Merge(importMethod, items);

                        //Check if numericPOSIDS are required from the modules table. 
                        string numericPosIdsValuesOnly = NEXTEP.Gateway.Common.API.Modules.GetSettingByCompanyId(CurrentCompany.CompanyId, "NumericPosid", "false");

                        if (import.ConvertedData != null && numericPosIdsValuesOnly.Trim().ToLower() == "true")
                        {
                            Logger.Publish(LogLevel.Informational, $"ImportUtility - Check for numeric POSID");

                            XmlNodeList upcItems = items.DocumentElement.SelectNodes("./ITEM");
                            List<string> posIdWarnings = new List<string>();

                            foreach (XmlElement attributeXml in upcItems)
                            {
                                string posId = attributeXml.GetAttribute("posid");
                                int posIdInt = -1;
                                bool isNumeric = int.TryParse(posId, out posIdInt);
                                if (!isNumeric || posIdInt < 0)
                                {
                                    posIdWarnings.Add($"{posId} is not numeric or is not a positive number");
                                }
                                if (posIdWarnings.Count > 20)
                                {
                                    break; // If more then 20 errors break out of loop. 
                                }

                            }

                            if (posIdWarnings.Count > 0)
                            {
                                throw new ValidationException("Non-Numeric POSIDS", posIdWarnings.ToArray());
                            }
                        }

                        // check if any UPC values are even being imported
                        bool hasUPC = false;
                        if (import.ConvertedData != null)
                        {
                            int upcCheckCount = 0;
                            foreach (XmlElement item in import.ConvertedData.DocumentElement.ChildNodes)
                            {
                                if (item != null)
                                {
                                    upcCheckCount++;
                                    foreach (XmlAttribute attr in item.Attributes)
                                    {
                                        if (attr.Name.StartsWith("attr-name"))
                                        {
                                            if (attr.Value.ToUpper() == "UPC")
                                            {
                                                hasUPC = true;
                                                break;
                                            }
                                        }
                                    }
                                }

                                if (upcCheckCount > 100 || hasUPC)
                                {
                                    break;//sanity... if first 100 rows don't have a upc none of them will.
                                }
                            }
                        }

                        if (hasUPC)
                        {
                            //Check for duplicate UPC(s) in the item list
                            Logger.Publish(LogLevel.Informational, $"ImportUtility - Check for duplicate UPCs");

                            XmlNodeList upcItems = items.DocumentElement.SelectNodes("./ITEM/ATTRIBUTE[@name = 'UPC']");
                            Dictionary<string, string> upcs = new Dictionary<string, string>();
                            List<string> nonUniqueUpcWarnings = new List<string>();

                            foreach (XmlElement attributeXml in upcItems)
                            {
                                string upcString = attributeXml.GetAttribute("value");
                                string[] parts = upcString.Split('|');
                                foreach (string upc in parts)
                                {
                                    if (upc.Trim().Length > 0)
                                    {
                                        if (upcs.ContainsKey(upc))
                                        {
                                            string posid = upcs[upc];
                                            nonUniqueUpcWarnings.Add($"Item {posid} is already using UPC [{upc}]");
                                        }
                                        else
                                        {
                                            upcs.Add(upc, attributeXml.ParentNode.Attributes["posid"].Value);
                                        }
                                    }
                                }
                            }

                            if (nonUniqueUpcWarnings.Count > 0)
                            {
                                throw new ValidationException("Non-Unique UPC(s)", nonUniqueUpcWarnings.ToArray());
                            }
                        }


                        //Validate Valid Characters for Import of Attributes
                        List<string> invalidChars = new List<string> { "'", "\"", "<", ">", "&" };
                        List<string> attributeWarnings = new List<string>();
                        foreach (XmlElement item in import.ConvertedData.DocumentElement.ChildNodes)
                        {
                            if (item != null)
                            {
                                foreach (XmlAttribute attr in item.Attributes)
                                {
                                
                                    foreach (string character in invalidChars)
                                    {
                                        if (attr.Name.StartsWith("attr-name"))
                                        {
                                            if (attr.Value.Contains(character))
                                            {
                                                string message = $"Attribute {attr.Value} - Attribute name can not contain {character}";
                                                if (!attributeWarnings.Contains(message))
                                                {
                                                    attributeWarnings.Add(message);
                                                }
                                            }

                                        }

                                        if (attr.Name.StartsWith("attr-value"))
                                        {
                                            if (attr.Value.Contains(character))
                                            {
                                                string message = $"Attribute {attr.Value} - Attribute value can not contain {character}";
                                                if (!attributeWarnings.Contains(message))
                                                {
                                                    attributeWarnings.Add(message);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        if (attributeWarnings.Count > 0)
                        {
                            throw new ValidationException("Invalid Attribute Character(s)", attributeWarnings.ToArray());
                        }

                    }

                    audit.AddDetail(Audit.AuditAction.Update, ddImportType.SelectedValue, null);

                    ImportHub.ProgressUpdate(Context.User.Identity.Name, step++, "Saving Items");
                    //set current items xml to new items xml
                    Logger.Publish(LogLevel.Informational, $"ImportUtility - Running Saving Items ");
                    CurrentMenuValues.SaveItemsXml(items);

                    OrderProcess.OrderProcess opFromXml = CurrentMenuValues.CurrentOrderProcess.IsAbstract ? new OrderProcess.OrderProcess(CurrentCompany, string.Empty) : new OrderProcess.OrderProcess(CurrentCompany, new Guid(CurrentMenuValues.LocationId), CurrentMenuValues.CurrentOrderProcess.LocationMenuId, false, false);

                    opFromXml.Items.Deserialize(items.OuterXml);

                    Logger.Publish(LogLevel.Informational, $"ImportUtility - Merging Order Process");
                    CurrentMenuValues.CurrentOrderProcess.MergeOrderProcess(opFromXml);

                    Logger.Publish(LogLevel.Informational, $"ImportUtility - Running Saving Items Again");
                    CurrentMenuValues.SaveItemsXml(CurrentMenuValues.CurrentOrderProcess.Items.Serialize(true));

                    //update the current item list before saving
                    HttpContext.Current.Session["ItemDataSource"] = CurrentMenuValues.CurrentOrderProcess.GetItemsDataTable(false, null, null);

                    Logger.Publish(LogLevel.Informational, string.Format("Importing complete for file: {0} for {1}", fileName, currentLocationName));

                    //re-direct to items page
                    Logger.Publish(LogLevel.Informational, $"ImportUtility - Redirecting to Items Page");
                    audit.AddDetail(Audit.AuditAction.Update, null, "ItemsXML");

                    bool mulitpleMenusExist = false;
                    if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.LocalItemEdit
                        && !String.IsNullOrEmpty(HttpContext.Current.Session["MM_LocationId"].ToString()))
                    {
                        DataTable menuTable = Common.API.MenuManagement.GetLocationMenuIdsForLocation(CurrentCompany, HttpContext.Current.Session["MM_LocationId"].ToString());
                        if (menuTable.Rows.Count > 1 &&
                            CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_SaveAllMenus) == Common.Enumerations.PermissionRights.Full)
                        {
                            mulitpleMenusExist = true;
                        }
                    }

                    // items.aspx needs to know that POSIDs were changed to prevent the import POSIDs updating saved menus; to update each saved menu a separate import needs to be performed.
                    Session["import_changeposid"] = (ddImportType.SelectedValue.ToLower() == "changeposids").ToString();

                    if ((updatePOSIDResult != null) &&
                        ((updatePOSIDResult.PromotionsUpdated) ||
                        (updatePOSIDResult.DiscountsUpdated) ||
                        (updatePOSIDResult.CombosUpdated) ||
                        mulitpleMenusExist))
                    {                        
                        Session["promotionsXML"] = null;
                        Session["discountsXML"] = null;
                        // display a warning message to the user to let them know Promotions, Discounts, and/or Combos have been updated
                        StringBuilder warningMsg = new StringBuilder();
                        if ((updatePOSIDResult.PromotionsUpdated) ||
                            (updatePOSIDResult.DiscountsUpdated) ||
                            (updatePOSIDResult.CombosUpdated))
                        {
                            warningMsg.Append("<b>WARNING</b><br/>The following have been updated and need to be published after the Items are published. If the changes<br/>to update the POSIDs is rolled back you will need to manually fix these.<br/>");
                            if (updatePOSIDResult.PromotionsUpdated)
                            {
                                warningMsg.Append("<b>Promotions</b><br/>");
                                audit.AddDetail(Audit.AuditAction.Update, "PromotionsXML", null);
                            }
                            if (updatePOSIDResult.DiscountsUpdated)
                            {
                                warningMsg.Append("<b>Discounts</b><br/>");
                                audit.AddDetail(Audit.AuditAction.Update, "DiscountsXML", null);
                            }
                            if (updatePOSIDResult.CombosUpdated)
                            {
                                warningMsg.Append("<b>Combos</b><br/>");
                                audit.AddDetail(Audit.AuditAction.Update, "Combos", null);
                            }
                        }

                        if(mulitpleMenusExist)
                        {
                            warningMsg.Append("<b>Saved menus exists</b> - To update the other saved menus an import needs to be performed against each menu separately.<br/>");
                        }    

                        lblImportProgress.Text = warningMsg.ToString();

                        btnContinue.Visible = false;
                        btnDone.Visible = true;
                    }
                    else
                    {
                        string redirectURL = CurrentMenuValues.CurrentOrderProcess.IsAbstract ? @"~/Web/MenuManagement/Items.aspx?corp=true" : @"~/Web/MenuManagement/Items.aspx";
                        Response.Redirect(redirectURL, false);
                        Context.ApplicationInstance.CompleteRequest();
                    }

                    audit.AddDetail(Audit.AuditAction.Update, null, CurrentMenuValues.CurrentOrderProcess.IsAbstract ? "CorporateItems" : "Items");
                    audit.Save();
                }
                catch (ValidationException ex)
                {
                    //show errors
                    lblImportProgress.Text = @"The following error(s) occurred:";

                    blImportErrors.Items.Clear();
                    foreach (string error in ex.Errors)
                    {
                        blImportErrors.Items.Add(error);
                    }
                }
                catch (ThreadAbortException)
                {
                }
                catch (Exception ex)
                {
                    Logger.Publish(LogLevel.Informational, string.Format("Failed to import items xml:{0}{1}", Environment.NewLine, items.OuterXml));
                    HandleException(ex);
                }
                finally
                {
                    //clean-up
                    try
                    {
                        File.Delete(importFileOnServer);
                    }
                    catch
                    {
                        //Do nothing - In the case of IIS Express, the import file in the temp directory
                        //			   will be locked and trying to delete the file and directory (cascading)
                        //			   will throw an exception. This exception does not affect the application
                        //			   and can be safely ignored.
                    }

                    if (parser != null)
                    {
                        parser.Dispose();
                    }
                }
            }
            else
            {
                //show errors
                lblImportProgress.Text = @"The following error(s) occurred:";

                blImportErrors.Items.Clear();

                blImportErrors.Items.Add(@"The file could not be found.");                
            }

            Session["myMenus_Saving"] = null;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect(CurrentMenuValues.CurrentOrderProcess.IsAbstract ? @"~/Web/MenuManagement/Items.aspx?corp=true" : @"~/Web/MenuManagement/Menu.aspx");
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            HandlePanel(pnlImportFile);
        }

        protected void btnDone_Click(object sender, EventArgs e)
        {
            Response.Redirect(CurrentMenuValues.CurrentOrderProcess.IsAbstract ? @"~/Web/MenuManagement/Items.aspx?corp=true" : @"~/Web/MenuManagement/Items.aspx");
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {
            btnOk.Visible = (rights != PermissionRights.ReadOnly);
            btnContinue.Visible = (rights != PermissionRights.ReadOnly);
        }

        private void HandlePanel(Control showPanel)
        {
            pnlImportFile.Visible = false;
            pnlImportProgress.Visible = false;
            showPanel.Visible = true;
        }

        private void UpdatePanels()
        {
            try
            {

                pnlImportMethod.Visible = false;
                pnlActiveUsers.Visible = false;
                pnlPOSIDMessage.Visible = false;
                pnlPOSWarning.Visible = false;

                if (ddImportType.SelectedValue.ToLower() == "changeposids")
                {
                    pnlPOSIDMessage.Visible = true;
                    pnlPOSWarning.Visible = false;

                    // get affected users that will be locked out
                    List<UserPageActivityUsers> affectedUsers = GetAffectedUsers("MenuManagement");
                    if (affectedUsers.Count > 0)
                    {
                        pnlActiveUsers.Visible = true;
                        rptAffectedUsers.DataSource = affectedUsers;
                        rptAffectedUsers.DataBind();
                    }

                    // determine if a 3rd party POS is being used.
                    Common.API.Configuration tmProfile = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, CurrentLocation);
                    XmlDocument tmProfileXml = tmProfile.Get();
                    if (tmProfileXml.DocumentElement != null)
                    {
                        XmlElement posInterface = (XmlElement)tmProfileXml.DocumentElement.SelectSingleNode("./FILE/configuration/pos-interface");
                        if (posInterface != null)
                        {
                            if (!(posInterface.GetAttribute("type").ToLower().Contains("nextep.pop.server.posinterface.nexteppos")))
                            {
                                pnlPOSWarning.Visible = true;
                                lblThirdPartyPOS.Text = GetPOSInterfaceName(posInterface.GetAttribute("type"));
                            }
                        }
                    }
                }
                else
                {
                    pnlImportMethod.Visible = true;
                }
            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private string GetPOSInterfaceName(string posInterface)
        {
            string posInterfaceName = posInterface;
            try
            {
                if (posInterfaceName.Contains("MICROS7900"))
                {
                    posInterfaceName = "MICROS 9700";
                }
                else if (posInterfaceName.Contains("MICROS3700"))
                {
                    posInterfaceName = "MICROS 3700";
                }
                else if (posInterfaceName.Contains("MICROSSimphony"))
                {
                    posInterfaceName = "MICROS Simphony";
                }
                else if (posInterfaceName.Contains("POSitouch"))
                {
                    posInterfaceName = "POSiTouch";
                }
                else if (posInterfaceName.Contains("SpeedLine"))
                {
                    posInterfaceName = "Speed Line";
                }
                else if (posInterfaceName.Contains("Aloha"))
                {
                    posInterfaceName = "Aloha";
                }
                else if (posInterfaceName.Contains("InfoGenesis"))
                {
                    posInterfaceName = "InfoGenesis";
                }
                else if (posInterfaceName.Contains("NetPOS"))
                {
                    posInterfaceName = "NetPOS";
                }
                else if (posInterfaceName.Contains("WFM"))
                {
                    posInterfaceName = "Whole Foods Market";
                }
                else if (posInterfaceName.Contains("Epicor"))
                {
                    posInterfaceName = "Epicor";
                }
                else if (posInterfaceName.Contains("PixelPoint"))
                {
                    posInterfaceName = "Pixel Point";
                }
                else if (posInterfaceName.Contains("Vivonet"))
                {
                    posInterfaceName = "Vivonet Halo";
                }
                else if (posInterfaceName.Contains("Subway"))
                {
                    posInterfaceName = "Subway SPM";
                }
                else if (posInterfaceName.Contains("Xoikos"))
                {
                    posInterfaceName = "Xoikos";
                }
                else if (posInterfaceName.Contains("Xoikos"))
                {
                    posInterfaceName = "Xoikos";
                }
                else if (posInterfaceName.Contains("Xpient"))
                {
                    posInterfaceName = "Xpient";
                }
                else if (posInterfaceName.Contains("IBM4690"))
                {
                    posInterfaceName = "IBM 4690";
                }
                else
                {
                    // return just the class name
                    string[] posNamespace = posInterfaceName.Split('.');
                    posInterfaceName = posNamespace[posNamespace.Length - 1];
                }
            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
            }

            return posInterfaceName;
        }

        protected void ddImportType_Changed(object sender, EventArgs e)
        {
            UpdatePanels();
        }

        private List<UserPageActivityUsers> GetAffectedUsers(string folder)
        {
            Guid userId = new Guid(CurrentUser.UserId);

            List<UserPageActivityUsers> affectedUsers = UserPageActivity.GetFolderActivity(CurrentCompany.CompanyId, CurrentLocation.LocationId, folder);

            affectedUsers = affectedUsers.Where(u => u.UserId != userId).ToList<UserPageActivityUsers>();

            return affectedUsers;
        }

        private void LockoutUsers()
        {
            int delay = 0;
            List<UserPageActivityUsers> affectedUsers = new List<UserPageActivityUsers>();

            // We need to attempt to claim the lock.
            Locking loOld = Locking.GetLockByLocationId(CurrentLocation.LocationId);
            Locking myLock = new Locking("MyMenus", delay, new Guid(LocationId), new Guid(UserId));

            if (loOld != null)
            {
                myLock.IsStolen = true;
                myLock.StolenLockingId = loOld.LockingId;
            }

            affectedUsers = GetAffectedUsers("MenuManagement");

            if (affectedUsers.Count > 0)
            {
                foreach (UserPageActivityUsers lu in affectedUsers)
                {
                    myLock.AddAffectedUser(lu.UserId);
                }
            }

            if (!myLock.Create())
            {
                AddNotificationError(Resources.ErrorMessages.Locking_FailedToCreate);
            }
            else
            {
                NEXTEP.Gateway.Web.SignalR.LockOutHub.LockOutLocations(CurrentUser.UserName, CurrentCompany.CompanyId, CurrentLocation.LocationId, "MenuManagement", delay, false);
            }
        }
    }
}