using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Web.MenuManagement
{

    public partial class ButtonActions : System.Web.UI.UserControl
    {
        const int ORDER_TYPE_COLUMN_COUNT = 4;
        const string ORDER_TYPE_CHECKBOX_ID_PREFIX = "chkOrderType_";

        public delegate XmlElement GetButtonNodeEvent();


        public event GetButtonNodeEvent GetButtonNode;

        protected void Page_Load(object sender, EventArgs e)
        {
            iaInclude.GetAttributeParentNode += new ItemAttributesSelector.GetAttributeParentNodeEvent(iaInclude_GetAttributeParentNode);
            iaInclude.Key = "include";
            iaInclude.ShowTestButton = false;

            //Load generic tender filtering controls
            Locations currentLocation = Locations.GetLocation(Session["LocationId"].ToString());
            SetGenericTenderFilterControls(new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, currentLocation));
            SetOrderTypeFilterControls();
        }

        protected void LoyaltyCheckClicked(Object sender, EventArgs e)
        {
            ToggleAllowedLoyaltyIDControls(chkLoyalty.Checked);
        }

        private void ToggleAllowedLoyaltyIDControls(bool visible)
        {
            allowedLoyaltyIDLabel.Visible = visible;
            allowedLoyaltyIDsTextbox.Visible = visible;

            notAllowedLoyaltyIDLabel.Visible = visible;
            notAllowedLoyaltyIDsTextbox.Visible = visible;

            if (!visible) 
            { 
                allowedLoyaltyIDsTextbox.Text = string.Empty;
                notAllowedLoyaltyIDsTextbox.Text = string.Empty;
            }
        }

        XmlElement iaInclude_GetAttributeParentNode(string key)
        {
            //the filter action's item element is the parent to the attributes.
            XmlElement itemsXml = (XmlElement)FilterActionNode.SelectSingleNode("./ITEMFILTER");
            if (itemsXml == null)
            {
                itemsXml = AddNewChildToElement(FilterActionNode, "ITEMFILTER");
            }
            XmlElement includeAttributes = (XmlElement)itemsXml.SelectSingleNode("./INCLUDEATTRIBUTES");
            if (includeAttributes == null)
            {
                includeAttributes = AddNewChildToElement(itemsXml, "INCLUDEATTRIBUTES");
            }
            return includeAttributes;
        }

        private XmlElement ButtonNode
        {
            get
            {
                if (GetButtonNode != null)
                {
                    return GetButtonNode();
                }

                return null;
            }
        }

        private XmlElement FilterActionNode
        {
            get
            {
                XmlElement buttonElement = GetButtonNode();
                XmlElement filterAction = (XmlElement)buttonElement.SelectSingleNode("./ACTION[@type='filter']");
                if (filterAction == null)
                {
                    filterAction = buttonElement.OwnerDocument.CreateElement("ACTION");
                    filterAction.SetAttribute("type", "filter");
                    buttonElement.AppendChild(filterAction);

                    XmlElement itemsXml = AddNewChildToElement(filterAction, "ITEMFILTER");
                    AddNewChildToElement(itemsXml, "INCLUDEATTRIBUTES");
                    AddNewChildToElement(itemsXml, "EXCLUDEATTRIBUTES");
                    AddNewChildToElement(itemsXml, "INCLUDETEXTS");

                    AddNewChildToElement(filterAction, "MENUFILTER");
                    AddNewChildToElement(filterAction, "TENDERFILTER");

                }
                else
                {
                    ValidateFilterChildElements(filterAction);
                }

                return filterAction;
            }
        }

        private XmlElement DICOActionNode
        {
            get
            {
                XmlElement buttonElement = GetButtonNode();
                XmlElement dicoAction = (XmlElement)buttonElement.SelectSingleNode("./ACTION[@type='dico']");
                if (dicoAction == null)
                {
                    dicoAction = buttonElement.OwnerDocument.CreateElement("ACTION");
                    dicoAction.SetAttribute("type", "dico");
                    buttonElement.AppendChild(dicoAction);
                }

                return dicoAction;
            }
        }


        private void ValidateFilterChildElements(XmlElement filterActionNode)
        {
            XmlElement itemsXml = (XmlElement)filterActionNode.SelectSingleNode("./ITEMFILTER");
            if (itemsXml == null)
            {
                AddNewChildToElement(filterActionNode, "ITEMFILTER");
                AddNewChildToElement(itemsXml, "INCLUDEATTRIBUTES");
                AddNewChildToElement(itemsXml, "EXCLUDEATTRIBUTES");
                AddNewChildToElement(itemsXml, "INCLUDETEXTS");
            }

            XmlElement menusXml = (XmlElement)filterActionNode.SelectSingleNode("./MENUFILTER");
            if (menusXml == null)
            {
                AddNewChildToElement(filterActionNode, "MENUFILTER");
            }

            XmlElement tendersXml = (XmlElement)filterActionNode.SelectSingleNode("./TENDERFILTER");
            if (tendersXml == null)
            {
                AddNewChildToElement(filterActionNode, "TENDERFILTER");
            }

        }

        private XmlElement AddNewChildToElement(XmlElement parent, string childElement)
        {
            XmlElement child = parent.OwnerDocument.CreateElement(childElement);
            parent.AppendChild(child);
            return child;
        }

        public bool IsEOS
        {
            get
            {
                return (Page is EOSMenus);
            }
        }

        /// <summary>
        /// loads up the actions
        /// </summary>
        public void Show()
        {
            try
            {
                XmlElement buttonXml = GetButtonNode();
                if (buttonXml == null)
                {
                    return; //bail if no button is current.
                }

                bool showFilter = GetTemplateShowFilterAction();
                bool showDico = false;
                if (buttonXml.Name != "MANYITEMS")
                {
                    showDico = GetTemplateShowDicoAction();
                }


                pnlFilter.Visible = showFilter;
                pnlDico.Visible = showDico;


                //render everything based onthe actions in the xml...
                iaInclude.Visible = false;

                if (showFilter)
                {
                    XmlElement filterActionNode = FilterActionNode;

                    LoadPriceLevels();
                    LoadCustomOrderTypes();

                    //load the attributes
                    iaInclude.Visible = true;
                    iaInclude.Show();

                    txtButtonText.Text = string.Empty;

                    //load the button text
                    XmlElement itemsXml = (XmlElement)filterActionNode.SelectSingleNode("./ITEMFILTER");
                    if (itemsXml != null)
                    {
                        //price is not there in legacy xml
                        string priceLevel = itemsXml.GetAttribute("pricelevel");
                        ListItem priceLevelItem = ddlPriceLevel.Items.FindByValue(priceLevel);
                        if (priceLevelItem != null)
                        {
                            ddlPriceLevel.SelectedValue = priceLevel;
                        }
                        else
                        {
                            ddlPriceLevel.SelectedIndex = 0;
                        }

                        XmlElement includeTexts = (XmlElement)itemsXml.SelectSingleNode("./INCLUDETEXTS");
                        if (includeTexts != null)
                        {
                            XmlElement buttonText = (XmlElement)itemsXml.SelectSingleNode("./TEXT[@texttype = 'BUTTONTEXT']");
                            if (buttonText != null)
                            {
                                txtButtonText.Text = buttonText.GetAttribute("value");
                            }
                        }


                        chkAttributeOnly.Checked = (itemsXml.GetAttribute("attributeonly") == "true");
                    }
                    else
                    {
                        chkAttributeOnly.Checked = false;
                    }

                    //load the tenders up.
                    XmlElement tenderFilter = (XmlElement)filterActionNode.SelectSingleNode("./TENDERFILTER");

                    LoadTenderCheckBox(tenderFilter, chkCash, "cash");
                    LoadTenderCheckBox(tenderFilter, chkCounter, "counter");
                    LoadTenderCheckBox(tenderFilter, chkCoupon, "coupon");
                    LoadTenderCheckBox(tenderFilter, chkCredit, "credit");
                    LoadTenderCheckBox(tenderFilter, chkEmployee, "employee");
                    LoadTenderCheckBox(tenderFilter, chkLoyalty, "loyalty");

                    // shows or hides allowed loyalty IDs based on loyaly checkbox
                    ToggleAllowedLoyaltyIDControls(chkLoyalty.Checked);

                    //Will handle the Loading for the generic tenders using the same funciton used for the hardcoded checkboxes
                    HandleGenericTenderFiltering(tenderFilter, LoadTenderCheckBox);

                    XmlElement menusXml = (XmlElement)FilterActionNode.SelectSingleNode("./MENUFILTER");
                    chkHideAlcohol.Checked = (menusXml.GetAttribute("hidealcohol") == "true");
                    chkHideUpsells.Checked = (menusXml.GetAttribute("hideupsell") == "true");
                    LoadOrderTypeFilter(menusXml);
                }

                if (showDico)
                {
                    XmlElement dicoActionNode = DICOActionNode;

                    string value = dicoActionNode.GetAttribute("value");
                    ddlToGo.SelectedValue = value;
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            if (IsEOS)
            {
                kioskonly.Visible = false;
                pnlDico.Visible = false;
            }
        }

        public void Save()
        {
            try
            {
                XmlElement buttonXml = GetButtonNode();
                if (buttonXml == null)
                {
                    return; //bail if no button is current.
                }

                bool showFilter = GetTemplateShowFilterAction();
                bool showDico = GetTemplateShowDicoAction();

                XmlElement filterActionNode = FilterActionNode;
                XmlElement dicoActionNode = DICOActionNode;
                if (showFilter)
                {
                    //save the tenders
                    XmlElement tenderFilter = (XmlElement)filterActionNode.SelectSingleNode("./TENDERFILTER");
                    if (tenderFilter == null)
                    {
                        tenderFilter = AddNewChildToElement(filterActionNode, "TENDERFILTER");
                    }
                    tenderFilter.RemoveAll();

                    ValidateTenderCheckBox(tenderFilter, chkCash, "cash");
                    ValidateTenderCheckBox(tenderFilter, chkCounter, "counter");
                    ValidateTenderCheckBox(tenderFilter, chkCoupon, "coupon");
                    ValidateTenderCheckBox(tenderFilter, chkCredit, "credit");
                    ValidateTenderCheckBox(tenderFilter, chkEmployee, "employee");
                    ValidateTenderCheckBox(tenderFilter, chkLoyalty, "loyalty");

                    //Will handle the Loading for the generic tenders using the same funciton used for the hardcoded checkboxes
                    HandleGenericTenderFiltering(tenderFilter, ValidateTenderCheckBox);

                    //the item attribute filters are already saved...

                    //save the item texts. TODO: the UI only supports button text, but the code support N nubmer of text values
                    XmlElement itemsXml = (XmlElement)FilterActionNode.SelectSingleNode("./ITEMFILTER");
                    itemsXml.SetAttribute("pricelevel", ddlPriceLevel.SelectedValue);
                    itemsXml.SetAttribute("attributeonly", chkAttributeOnly.Checked.ToString().ToLower());

                    XmlElement includeTexts = (XmlElement)itemsXml.SelectSingleNode("./INCLUDETEXTS");
                    if (includeTexts == null)
                    {
                        includeTexts = AddNewChildToElement(filterActionNode, "INCLUDETEXTS");
                    }
                    includeTexts.RemoveAll();

                    if (txtButtonText.Text.Length > 0)
                    {
                        XmlElement buttonText = AddNewChildToElement(includeTexts, "TEXT");
                        buttonText.SetAttribute("texttype", "BUTTONTEXT");
                        buttonText.SetAttribute("value", txtButtonText.Text);
                    }

                    XmlElement menusXml = (XmlElement)FilterActionNode.SelectSingleNode("./MENUFILTER");
                    menusXml.SetAttribute("hideupsell", chkHideUpsells.Checked.ToString().ToLower());
                    menusXml.SetAttribute("hidealcohol", chkHideAlcohol.Checked.ToString().ToLower());

                    SaveOrderTypeFilter(menusXml);
                }
                else
                {
                    filterActionNode.ParentNode.RemoveChild(filterActionNode);
                }


                if (showDico)
                {
                    //save dico action..
                    if (ddlToGo.SelectedIndex == 0)
                    {
                        dicoActionNode.ParentNode.RemoveChild(dicoActionNode);
                    }
                    else
                    {
                        dicoActionNode.SetAttribute("value", ddlToGo.SelectedValue);
                    }
                }
                else
                {
                    dicoActionNode.ParentNode.RemoveChild(dicoActionNode);
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        /// <summary>
        /// Returns a dictionary of the generic tenders found in the payment-profile.xml file. Will search all profiles, and add in all unique values with a type and a name
        /// </summary>
        /// <param name="paymentProfile">payment-profile.xml file that contains Xml to parse</param>
        /// <param name="kiosks">The kiosk xml needed to determine which payment profiles to use</param>
        /// <returns></returns>
        private Dictionary<string, string> GetGenericTenders(XElement paymentProfile, XElement kiosks)
        {
            Dictionary<string, string> tenders = new Dictionary<string, string>();

            List<string> kioskPaymentProfiles;
            List<XElement> profiles = new List<XElement>();

            try
            {
                //Gather any Kiosk payment profiles that are currently in the kiosk.xml file
                XElement kiosksElement = kiosks.Element("KIOSKS");

                //Have to check XML element casing that was returned. Experienced this element both set as kiosks and KIOSKS
                //Debated about converting everything to lowercase, but info later on down the line could rely on the casing of certain things
                //-At least the display of certain things like the generic tender names
                if (kiosksElement == null)
                {
                    kiosksElement = kiosks.Element("kiosks");
                }

                kioskPaymentProfiles = kiosksElement
                                        .Elements("kiosk")
                                        .Where(k => k.Attribute("pctype").Value == "Kiosk")
                                        .Select(k => k.Attribute("payment-profile").Value)
                                        .ToList();

                //Only pull the payment profiles for any kiosks the revenue center may have
                profiles = paymentProfile
                            .Element("PAYMENTPROFILES")
                            .Elements("PAYMENTPROFILE")
                            .Where(p => kioskPaymentProfiles.Contains(p.Attribute("name").Value))
                            .ToList();

                //Pull the web payment profile as well. 
                XElement webProfile = paymentProfile
                            .Element("PAYMENTPROFILES")
                            .Elements("PAYMENTPROFILE")
                            .Where(p => p.Attribute("name")?.Value?.ToLower() == "web")
                            .FirstOrDefault();

                if(webProfile != null)
                {
                    profiles.Add(webProfile);
                }

                //pull the mobile app payment profile just to be safe. 
                XElement mobileAppProfile = paymentProfile
                            .Element("PAYMENTPROFILES")
                            .Elements("PAYMENTPROFILE")
                            .Where(p => p.Attribute("name")?.Value?.ToLower() == "mobile app")
                            .FirstOrDefault();

                if (mobileAppProfile != null)
                {
                    profiles.Add(mobileAppProfile);
                }

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                kioskPaymentProfiles = new List<string>();
                profiles = new List<XElement>();
            }

            foreach (XElement profile in profiles)
            {
                //Gather all generic tenders that have valid name and paymenttype attributes set
                //-Check if the tender has already been added, and if not put it in the list to display for filtering
                List<XElement> tendersXml = profile.Element("TENDER").Elements("GENERIC")
                                                .Where(t => (!string.IsNullOrWhiteSpace(t.Attribute("name").Value) && !string.IsNullOrWhiteSpace(t.Attribute("paymenttype").Value))
                                                            && t.Attribute("enabled").Value == "true").ToList();

                foreach (XElement tender in tendersXml)
                {
                    KeyValuePair<string, string> currentTender = new KeyValuePair<string, string>(tender.Attribute("paymenttype").Value, tender.Attribute("name").Value);
                    if (!tenders.Contains(currentTender) && !tenders.ContainsKey(currentTender.Key))
                    {
                        tenders.Add(tender.Attribute("paymenttype").Value, tender.Attribute("name").Value);
                    }
                }
            }

            return tenders;
        }

        /// <summary>
        /// Loads the generic tender filtering controls to the view
        /// </summary>
        /// <param name="system">The current configuration. Used to gather the payment-profile.xml information to see which generic tenders are used</param>
        private void SetGenericTenderFilterControls(Common.API.Configuration system)
        {
            XElement systemXml = null;
            XElement paymentProfile = null;
            XElement kiosks = null;

            try
            {
                systemXml = system?.GetXDocument().Element("PROFILE");
                if (systemXml != null)
                {
                    paymentProfile = systemXml.Elements("FILE").FirstOrDefault(f => f.Attribute("name").Value == "payment-profiles.xml");
                    kiosks = systemXml.Elements("FILE").FirstOrDefault(f => f.Attribute("name").Value == "kiosk.xml");
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            if (paymentProfile != null && kiosks != null)
            {
                //Gather the available generic tenders here
                Dictionary<string, string> genericTenders = GetGenericTenders(paymentProfile, kiosks);

                TableRow row = new TableRow();
                int rowLimit = 4; //Limit the number of tenders on each row
                int currentCount = 0; //Keep track of how many check boxes are on the current row

                foreach (KeyValuePair<string, string> tender in genericTenders)
                {
                    currentCount++;

                    if (currentCount > rowLimit)
                    {
                        genericTendersPlaceHolder.Controls.Add(row);
                        row = new TableRow();
                        currentCount = 1;
                    }

                    TableCell cell = new TableCell();
                    CheckBox checkbox = new CheckBox()
                    {
                        ID = $"chk{tender.Key}",
                        Text = tender.Value,
                        CssClass = "dataText"
                    };
                    cell.Controls.Add(checkbox);
                    row.Cells.Add(cell);
                }

                //Add the final row since it won't be caught in the loop
                if (currentCount > 0)
                {
                    genericTendersPlaceHolder.Controls.Add(row);
                }
            }
        }

        /// <summary>
        /// This function will loop over the generic tender controls that were dynamically built and run the passed in function over each one
        /// </summary>
        /// <param name="tenderFilter">The tender filter Xml that will be used by the function for the filter handling</param>
        /// <param name="function">The function that will be ran over each checkbox</param>
        private void HandleGenericTenderFiltering(XmlElement tenderFilter, Action<XmlElement, CheckBox, string> function)
        {
            foreach (Control row in genericTendersPlaceHolder.Controls)
            {
                foreach (Control cell in row.Controls)
                {
                    if (cell.Controls.Count > 0 && cell.Controls[0] is CheckBox)
                    {
                        CheckBox checkbox = (CheckBox)cell.Controls[0];
                        //Remove the first 3 characters for tenderName since we are always prefixing with, 'chk'
                        function(tenderFilter, checkbox, checkbox.ID.Substring(3, checkbox.ID.Length - 3));
                    }
                }
            }
        }

        private void LoadTenderCheckBox(XmlElement tenderNode, CheckBox chk, string tenderName)
        {
            if (tenderNode == null)
            {
                chk.Checked = false;
            }
            else
            {
                XmlElement includeXml = (XmlElement)tenderNode.SelectSingleNode("./INCLUDE[@name = '" + tenderName + "']");
                chk.Checked = (includeXml != null);
                
                if (tenderName.Equals("loyalty") && includeXml != null)
                {
                    allowedLoyaltyIDsTextbox.Text = includeXml.GetAttribute("loyaltyids");
                    notAllowedLoyaltyIDsTextbox.Text = includeXml.GetAttribute("notloyaltyids");
                }
            }
        }

        private void ValidateTenderCheckBox(XmlElement tenderNode, CheckBox chk, string tenderName)
        {
            if (chk.Checked)
            {
                XmlElement includeXml = AddNewChildToElement(tenderNode, "INCLUDE");
                includeXml.SetAttribute("name", tenderName);

                if (tenderName.Equals("loyalty") && allowedLoyaltyIDsTextbox.Text.Length > 0)
                {
                    includeXml.SetAttribute("loyaltyids", allowedLoyaltyIDsTextbox.Text);
                }
                if (tenderName.Equals("loyalty") && notAllowedLoyaltyIDsTextbox.Text.Length > 0)
                {
                    includeXml.SetAttribute("notloyaltyids", notAllowedLoyaltyIDsTextbox.Text);
                }
            }
        }

        private bool GetTemplateShowFilterAction()
        {
            bool showActions = false;
            XmlDocument oDoc = new XmlDocument();

            oDoc.LoadXml(GetTemplateXml());
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNode oNode = oRoot.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + GetTemplateName() + "']");
            if (oNode != null)
            {
                if (oNode.Attributes["showfilteraction"] != null)
                {
                    showActions = Convert.ToBoolean(oNode.Attributes["showfilteraction"].Value);
                }
            }
            return showActions;
        }

        private bool GetTemplateShowDicoAction()
        {
            bool showActions = false;
            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(GetTemplateXml());
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNode oNode = oRoot.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + GetTemplateName() + "']");
            if (oNode != null)
            {
                if (oNode.Attributes["showdicoaction"] != null)
                {
                    showActions = Convert.ToBoolean(oNode.Attributes["showdicoaction"].Value);
                }
            }
            return showActions;
        }

        private string GetTemplateXml()
        {
            if (IsEOS)
            {
                return Session["LoadedEOSTemplatesXml"].ToString();
            }
            else
            {
                return Session["LoadedTemplatesXml"].ToString();
            }
        }

        private string GetTemplateName()
        {
            try
            {
                XmlElement menuNode;
                if (IsEOS)
                {
                    menuNode = (XmlElement)Session["EOSMenuNode"];
                }
                else
                {
                    menuNode = (XmlElement)Session["menuNode"];
                }
                return menuNode.GetAttribute("template");
            }
            catch
            {
                return String.Empty;
            }
        }

        private void LoadPriceLevels()
        {
            //load up any price levels for this location
            ddlPriceLevel.Items.Clear();
            ddlPriceLevel.Items.Add(string.Empty);

            if (CurrentMenuValues.CurrentOrderProcess.PriceLevels.Count > 0)
            {
                foreach (string priceLevelVal in CurrentMenuValues.CurrentOrderProcess.PriceLevels)
                {
                    ddlPriceLevel.Items.Add(priceLevelVal);
                }
                trPriceLevel.Visible = true;
            }
            else
            {
                trPriceLevel.Visible = false;
            }
        }

        private List<OrderTypeRecord> GetCustomOrderTypeRecords(string paymentProfileName = null)
        {
            List<OrderTypeRecord> orderTypeRecords = new List<OrderTypeRecord>();
            XmlElement paymentProfileElem = GetPaymentProfileElement(paymentProfileName);
            Logger.Publish(Log.LogLevel.Debug, $"ButtonActions.GetPaymentProfileElement> paymentProfileElem: {paymentProfileElem?.OuterXml}");
            XmlNode orderTypeNode = paymentProfileElem?.SelectSingleNode("ORDERTYPE");
            if (orderTypeNode != null)
            {
                XmlElement orderTypeElem = orderTypeNode as XmlElement;
                XmlElement orderTypeFiltersElem = orderTypeElem?.SelectSingleNode("ORDERTYPEFILTERS") as XmlElement;
                if (orderTypeFiltersElem?.GetAttribute("enabled") == "true")
                {
                    CollectPrimaryOrderTypes(orderTypeRecords, orderTypeElem);

                    XmlNodeList orderTypeCustomNodes = orderTypeElem.SelectNodes("CUSTOM");
                    foreach (XmlElement customNode in orderTypeCustomNodes)
                    {
                        if (customNode != null && customNode.GetAttribute("enabled").ToString().ToLower().Equals("true"))
                        {
                            string name = customNode.GetAttribute("name").ToString();
                            string orderType = customNode.GetAttribute("ordertype").ToString();
                            orderTypeRecords.Add(new OrderTypeRecord(orderType, name));
                        }
                    }
                }
            }

            return orderTypeRecords;
        }

        private XmlElement GetPaymentProfileElement(string paymentProfileName = null)
        {
            string locationId = (string)Session["LocationId"];
            Locations currentLocation = new Locations(locationId);
            Common.API.Configuration config = new Common.API.Configuration(ConfigurationFileType.TMProfile, currentLocation);
            XmlDocument locationPaymentProfileDoc = config.Get();

            if (locationPaymentProfileDoc.DocumentElement == null)
            {
                Logger.Publish(Log.LogLevel.Informational, "Location's payment profile document has not been created yet.");
                return null;
            }

            string xpath = $"./FILE[@name='payment-profiles.xml']/PAYMENTPROFILES/PAYMENTPROFILE";
            if (!string.IsNullOrEmpty(paymentProfileName))
            {
                xpath += $"[@name='{paymentProfileName}']";
            }

            XmlNodeList paymentProfilesListXml = locationPaymentProfileDoc.DocumentElement.SelectNodes(xpath);
            return paymentProfilesListXml[0] as XmlElement;
        }

        private void LoadCustomOrderTypes()
        {
            foreach (OrderTypeRecord orderType in GetCustomOrderTypeRecords())
            {
                ddlToGo.Items.Add(new ListItem(orderType.Title, orderType.OrderTypeName));
            }
        }

        private void SetOrderTypeFilterControls()
        {
            SetOrderTypeFilterControls(GetCustomOrderTypeRecords("Web"));
        }

        private void CollectPrimaryOrderTypes(List<OrderTypeRecord> orderTypeRecords, XmlElement orderTypeElem)
        {
            if (orderTypeElem.GetAttribute("dineinflag") == "true")
            {
                orderTypeRecords.Add(new OrderTypeRecord(NEXTEPOrderType.DineIn, "Dine In" ));
            }

            if (orderTypeElem.GetAttribute("takeoutflag") == "true")
            {
                orderTypeRecords.Add(new OrderTypeRecord(NEXTEPOrderType.TakeOut, "Take Out"));
            }

            if (orderTypeElem.GetAttribute("deliveryflag") == "true")
            {
                orderTypeRecords.Add(new OrderTypeRecord(NEXTEPOrderType.Delivery, "Delivery"));
            }

            if (orderTypeElem.GetAttribute("drivethruflag") == "true")
            {
                orderTypeRecords.Add(new OrderTypeRecord(NEXTEPOrderType.DriveThru, "Drive Thru"));
            }
        }

        private void SetOrderTypeFilterControls(List<OrderTypeRecord> orderTypeRecords)
        {
            TableRow row = null;
            int columnIndex = 0;
            foreach (OrderTypeRecord orderType in orderTypeRecords)
            {
                if (columnIndex == ORDER_TYPE_COLUMN_COUNT)
                {
                    orderTypePlaceholder.Controls.Add(row);
                    row = null;
                    columnIndex = 0;
                }

                string id = GetOrderTypeCheckboxId(orderType.OrderTypeName);
                CheckBox checkBox = new CheckBox
                {
                    ID = id,
                    Text = orderType.Title,
                    CssClass = "dataText",
                };
                TableCell cell = new TableCell();
                cell.Controls.Add(checkBox);

                if (row == null)
                {
                    row = new TableRow();
                }
                row.Cells.Add(cell);

                columnIndex++;
            }

            bool isEnabled = (row != null);
            divOrderTypeFilter.Visible = isEnabled;
            trOrderTypeFilterTitle.Visible = isEnabled;
            if (isEnabled)
            {
                int columnCount = columnIndex;
                int lastColumnIndex = columnIndex - 1;
                orderTypePlaceholder.Controls.Add(row);
                TableCell lastCell = row.Cells[lastColumnIndex];
                if (columnCount < ORDER_TYPE_COLUMN_COUNT && orderTypePlaceholder.Controls.Count == 1)
                {
                    decimal width = 100m - lastColumnIndex * 100m / ORDER_TYPE_COLUMN_COUNT;
                    int roundedWidth = (int)(width + 0.99m);
                    lastCell.Style.Add("width", $"{roundedWidth}%");
                }
            }
        }

        private string GetOrderTypeCheckboxId(string orderTypeName)
        {
            return $"{ORDER_TYPE_CHECKBOX_ID_PREFIX}{orderTypeName}";
        }

        private void LoadOrderTypeFilter(XmlElement menuFilterElem)
        {
            HashSet<string> selectedOrderTypeNames = GetSelectedOrderTypeNames(menuFilterElem);
            HandleOrderTypeCheckboxes((orderTypeName, checkbox) =>
            {
                checkbox.Checked = selectedOrderTypeNames.Contains(orderTypeName);
            });
        }

        private HashSet<string> GetSelectedOrderTypeNames(XmlElement menuFilterElem)
        {
            HashSet<string> selectedOrderTypes = new HashSet<string>();
            foreach (XmlNode nameNode in menuFilterElem.SelectNodes("ORDERTYPE/@name"))
            {
                selectedOrderTypes.Add(nameNode.Value);
            }

            return selectedOrderTypes;
        }

        private void SaveOrderTypeFilter(XmlElement menuFilterElem)
        {
            ClearOrderTypeXmlElements(menuFilterElem);
            HandleOrderTypeCheckboxes((orderTypeName, checkbox) =>
            {
                XmlElement orderTypeElem;
                if (checkbox.Checked)
                {
                    orderTypeElem = menuFilterElem.OwnerDocument.CreateElement("ORDERTYPE");
                    orderTypeElem.SetAttribute("name", orderTypeName);
                    menuFilterElem.AppendChild(orderTypeElem);
                }
            });
        }

        private void ClearOrderTypeXmlElements(XmlElement menuFilterElem)
        {
            foreach(XmlNode childNode in menuFilterElem.SelectNodes("ORDERTYPE"))
            {
                childNode.ParentNode.RemoveChild(childNode);
            }
        }

        private void HandleOrderTypeCheckboxes(Action<string, CheckBox> callback)
        {
            foreach (Control row in orderTypePlaceholder.Controls)
            {
                foreach (Control cell in row.Controls)
                {
                    if (cell.Controls.Count > 0 && cell.Controls[0] is CheckBox)
                    {
                        CheckBox checkbox = cell.Controls[0] as CheckBox;
                        string orderTypeName = GetOrderTypeName(checkbox.ID);
                        if (!string.IsNullOrEmpty(orderTypeName))
                        {
                            callback.Invoke(orderTypeName, checkbox);
                        }
                    }
                }
            }
        }

        private string GetOrderTypeName(string checkboxId)
        {
            return checkboxId?.Substring(ORDER_TYPE_CHECKBOX_ID_PREFIX.Length).ToLower();
        }

        private class OrderTypeRecord
        {
            const string ORDER_CUSTOM_TYPE_PREFIX = "customtype";
            const string DEFAULT_CUSTOM_TITLE_PREFIX = "Custom ";

            string _orderTypeName;
            string _title;

            public OrderTypeRecord()
            {
            }

            public OrderTypeRecord(NEXTEPOrderType orderType, string title)
                : this(orderType.ToString(), title)
            {
            }

            public OrderTypeRecord(string orderTypeName, string title)
            {
                OrderTypeName = orderTypeName;
                Title = title;
            }

            public string OrderTypeName
            {
                get
                {
                    return _orderTypeName;
                }
                set
                {
                    _orderTypeName = value?.ToLower();
                }
            }

            public string Title
            {
                get
                {
                    return _title;
                }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        _title = value;
                    }
                    else
                    {
                        if (!OrderTypeName.StartsWith(ORDER_CUSTOM_TYPE_PREFIX))
                        {
                            _title = OrderTypeName;
                        }
                        else
                        {
                            string customOrderTypeNumber = OrderTypeName.Substring(ORDER_CUSTOM_TYPE_PREFIX.Length);
                            _title = DEFAULT_CUSTOM_TITLE_PREFIX + customOrderTypeNumber;
                        }
                    }
                }
            }
        }
    }
}