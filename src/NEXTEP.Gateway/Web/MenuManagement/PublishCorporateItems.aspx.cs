using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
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
using System.Xml;
using System.Threading.Tasks;
using System.Text;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class PublishCorporateItems : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                HandlePanel(pnlEditor);

                lblTitle.Text = string.Format(lblTitle.Text, CurrentMenuValues.CurrentOrderProcess.Name);
                lblInstructions.Text = string.Format(lblInstructions.Text, CurrentMenuValues.CurrentOrderProcess.Name, RevenueCenterLabeltextPlural);

                if (CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_AllowCorpPriceToOverrideLocalPrice) == Common.Enumerations.PermissionRights.Full)
                {
                    chkOverrideLocalPricing.Visible = true;
                }
                else
                {
                    chkOverrideLocalPricing.Visible = false;
                }
            }
        }

        public PublishCorporateItems() { }

        protected void HandlePanel(Panel showPanel)
        {
            pnlEditor.Visible = false;
            pnlSuccess.Visible = false;

            showPanel.Visible = true;
        }

        protected void btnOK_Click(object sender, EventArgs e)
        {
            try
            {

                Company company = Company.GetCompany(CurrentMenuValues.CurrentOrderProcess.CurrentCompany.CompanyId.ToString());

                Logger.Publish(Log.LogLevel.Informational, string.Format("Start publishing corporate item list for customer: {0}, OP Id: {1}",
                                    company.CompanyIdentifier,
                                    CurrentMenuValues.CurrentOrderProcess.OrderProcessId));

                bool atLeastOnePublished = false;

                //move the corporate changes to the live and remove saved copy. This will remove the saved copy for the corporate items
                OrderProcess.OrderProcess.CopySavedToLiveForCorporate(CurrentMenuValues.CurrentOrderProcess.CurrentCompany, CurrentMenuValues.CurrentOrderProcess.OrderProcessId);

                OrderProcess.OrderProcess corpOP = new OrderProcess.OrderProcess(company, string.Empty)
                {
                    ThemeId = CurrentMenuValues.CurrentOrderProcess.ThemeId,
                    OrderProcessId = CurrentMenuValues.CurrentOrderProcess.NonSavedCopyOrderProcess.OrderProcessId,
                    ParentOrderProcess = CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess,
                    PriceLevels = CurrentMenuValues.CurrentOrderProcess.PriceLevels,
                    WillOverrideLocalPrices = CheckIfWeWillOverrideLocalPricing()
                };

                if (corpOP.WillOverrideLocalPrices)
                {
                    LogPublishData("Corporate Items will override local pricing", null, corpOP);
                }

                if (CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess != null)
                {
                    corpOP.ParentOrderProcessId = CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess.OrderProcessId;
                }
                corpOP.LoadAbstractOrderProcess(true, false);


                //need to loop through all child order processes.
                atLeastOnePublished = PublishOrderProcess(corpOP, company);

                if (!atLeastOnePublished)
                {
                    LogPublishData("No " + RevenueCenterLabeltextPlural + " are tied to this Corporate item list. Nothing was published.", null, corpOP);
                }

                LogPublishData("Finished publishing changes to all " + RevenueCenterLabeltextPlural, null, corpOP);

                if (!atLeastOnePublished)
                {
                    LoadSuccessText(corpOP);
                }
                litPublish.Text = _publishData.ToString();

                HandlePanel(pnlSuccess);
            }
            catch (Exception ex)
            {
                AddNotificationError(Resources.ErrorMessages.PageError_UnkownError);
                base.HandleError(ex);
            }
        }

        private bool CheckIfWeWillOverrideLocalPricing()
        {

            if (chkOverrideLocalPricing.Checked && CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_AllowCorpPriceToOverrideLocalPrice) == Common.Enumerations.PermissionRights.Full)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void ClearParentCorporateOverrides(OrderProcess.OrderProcess corpOP)
        {
            if (corpOP.ParentOrderProcess != null)
            {
                foreach (OrderProcess.Item.Item item in corpOP.ParentOrderProcess.Items.Values)
                {
                    if (!corpOP.Items.ContainsKey(item.Identifier))
                    {
                        item.IsOverridden = false;
                    }
                }


                if (corpOP.ParentOrderProcess.ParentOrderProcess != null)
                {
                    ClearParentCorporateOverrides(corpOP.ParentOrderProcess);
                }
            }
        }

        /// <summary>
        /// publish a corporate order process down. this will publish to each location that uses the order process
        /// </summary>
        private bool PublishOrderProcess(OrderProcess.OrderProcess corpOP, Company company)
        {
            string locationName = string.Empty;
            string locationIdentifier = string.Empty;
            string locationId = string.Empty;
            string themeName = string.Empty;
            string locationMenuId = string.Empty;
            OrderProcess.OrderProcess locationOrderProcess = null;
            string itemsXml;
            XmlElement corpCombos = Combo.GetCombosXmlFromString(corpOP.CombosXml);
            bool ret = false;
            //get all locations tied to this order process
            DataTable locationsTable = OrderProcess.OrderProcess.GetOrderProcessLocations(corpOP.CurrentCompany, corpOP.OrderProcessId);

            LogPublishData("Start publishing changes to all " + RevenueCenterLabeltextPlural + " for Corporate Item List: " + corpOP.Name, null, corpOP);
            Locations location;

            string itemClassXml = null ;

            foreach (DataRow locationRow in locationsTable.Rows)
            {
                try
                {
                    //skip rows that have pending changes
                    if (locationRow["PendingChange"] != DBNull.Value)
                    {
                        continue;
                    }

                    ret = true;

                    locationId = Convert.ToString(locationRow["LocationId"]);
                    locationIdentifier = Convert.ToString(locationRow["LocationIdentifier"]);
                    themeName = Convert.ToString(locationRow["ThemeName"]);
                    locationName = Convert.ToString(locationRow["Name"]);
                    location = Locations.GetLocation(locationId);
                    locationMenuId = Convert.ToString(locationRow["LocationMenuId"]);
                    System.Web.HttpContext.Current.Session["LocationMenuId"] = locationMenuId;

                    LogPublishData("Start Publishing items to " + RevenueCenterLabeltext + " menu id: " + locationMenuId, locationId, corpOP);

                    if (itemClassXml == null)
                    {
                        itemClassXml = ItemClass.GetItemClassesXml(location.CompanyId, location.LocationIdentifier);
                    }

                    //clear the override flag each time before the next location is loaded.
                    foreach (OrderProcess.Item.Item item in corpOP.Items.Values)
                    {
                        item.IsOverridden = false;
                    }

                    ClearParentCorporateOverrides(corpOP);

                    string locationCombosXml = Combo.MergeCombosXml(Combo.GetLocationCombosXml(location.CompanyId, location.LocationId), corpCombos, true);

                    //get the items via the order process and serialize with the corporate items
                    locationOrderProcess = new OrderProcess.OrderProcess(company, locationMenuId)
                    {
                        LocationId = new Guid(locationId),
                        IsSavedCopy = false,
                        ParentOrderProcess = corpOP,
                        ParentOrderProcessId = corpOP.OrderProcessId,
                        PriceLevels = corpOP.PriceLevels,
                        CombosXml = locationCombosXml
                    };

                    locationOrderProcess.LoadLocationOrderProcess(true, false);
                    LogPublishData("Local " + RevenueCenterLabeltext + " item count: " + locationOrderProcess.Items.Count, locationId, corpOP);

                    locationOrderProcess.SaveOrderProcessRecord();

                    OverrideLocationOrderProcessPricing(corpOP, locationId, locationOrderProcess);

                    itemsXml = locationOrderProcess.Items.Serialize();
                    locationOrderProcess.Dispose();
                    locationOrderProcess = null;

                    Audit audit = new Audit(company.CompanyId, Audit.AuditAction.Publish, "LocationMenus", new Guid(locationId), "Corporate item change for: " + corpOP.Name);
                    audit.AddDetail(Audit.AuditAction.Update, "itemsxml", string.Empty);
                    audit.AddDetail(Audit.AuditAction.Update, "combosxml", "OrderProcess Publish");
                    audit.Save();

                    //set the live item xml 
                    Common.API.MenuManagement.SaveLocationItemXmlToLive(company, locationId, itemsXml, audit.AuditId, locationMenuId) ;

                    if (!Common.API.MenuManagement.SavedDataExists(company, locationId, locationMenuId))
                    {
                        Common.API.MenuManagement.UpdateWaitingFlag(location, locationMenuId, true, Common.API.MenuManagement.WaitingFlagSetReasons.Publish, DateTime.Now);
                    }

                    //send the SAVEADMIN command with just the items and itemclasses
                    StringBuilder sb = new StringBuilder();
                    XmlWriterSettings settings = new XmlWriterSettings
                    {
                        OmitXmlDeclaration = true
                    };
                    XmlWriter writer = XmlWriter.Create(sb, settings);
                    writer.WriteStartElement("SAVEADMIN");
                    writer.WriteAttributeString("locationid", locationIdentifier);
                    writer.WriteAttributeString("locationmenuid", locationMenuId);
                    writer.WriteAttributeString("source", "0"); //0 source is for mynextep
                    writer.WriteAttributeString("sourcetext", "Corporate Item Publish: " + corpOP.Name + ", by user: " + CurrentUser.UserName);

                    writer.WriteRaw(itemsXml);
                    writer.WriteRaw(locationCombosXml);

                    if (itemClassXml != null)
                    {
                        writer.WriteRaw(itemClassXml);
                    }

                    Common.API.MenuManagement mm = new Common.API.MenuManagement(location.Company, location.LocationId, locationMenuId, Common.API.MenuManagement.MenuManagementSource.LastPublished);

                    string tempMenuBoards = Common.API.MenuManagement.FormatMenuBoardXML(location.LocationId.ToString(), mm.MenuBoardsXml, itemsXml, locationMenuId);
                    if (tempMenuBoards != string.Empty)
                    {
                        writer.WriteRaw(tempMenuBoards);
                    }

                    string tmpMenus = Common.API.MenuManagement.FormatMenusXml(location.LocationId.ToString(), mm.MenusXml, itemsXml, locationMenuId);
                    if (!string.IsNullOrWhiteSpace(tmpMenus))
                    {
                        writer.WriteRaw(tmpMenus);
                    }

                    tmpMenus = Common.API.MenuManagement.FormatMenusXml(location.LocationId.ToString(), mm.EOSMenusXml, itemsXml, locationMenuId);
                    if (!string.IsNullOrWhiteSpace(tmpMenus))
                    {
                        writer.WriteRaw("<EOSMENUS>" + tmpMenus + "</EOSMENUS>");
                    }

                    writer.WriteEndElement();
                    writer.Close();

                    string xml = sb.ToString();
                    Common.Utilities.LicensingUtility.SendCommand(location, "SAVEADMIN", xml);

                    LogPublishData("Finished Publishing items", locationId, corpOP);
                }
                catch (Exception ex)
                {
                    LogPublishData("An error has occurred while trying to publish: " + ex.Message, locationId, corpOP);
                    AddNotificationError("An error has occurred while trying to publish to " + RevenueCenterLabeltext + " : " + locationIdentifier + "  - " + locationName);
                    Common.API.Logger.Publish(ex);
                }
            };

            //get all child corporate items tied to this corporate item list and start the process again
            DataTable opTable = OrderProcess.OrderProcess.GetChildOrderProcesses(corpOP.CurrentCompany, corpOP.OrderProcessId, true);

            LogPublishData("Number of child corporate item lists: " + opTable.Rows.Count.ToString(), null, corpOP);

            foreach (DataRow opRow in opTable.Rows)
            {
                //clear out the overrides each time
                foreach (OrderProcess.Item.Item item in corpOP.Items.Values)
                {
                    item.IsOverridden = false;
                }

                ClearParentCorporateOverrides(corpOP);

                OrderProcess.OrderProcess childAbstractOrderProcess = new OrderProcess.OrderProcess(company, string.Empty)
                {
                    //childAbstractOrderProcess.CompanyId = corpOP.CompanyId;
                    ThemeId = corpOP.ThemeId,
                    OrderProcessId = new Guid(opRow["OrderProcessId"].ToString()),
                    ParentOrderProcess = corpOP,
                    ParentOrderProcessId = corpOP.OrderProcessId,
                    PriceLevels = corpOP.PriceLevels
                };
                childAbstractOrderProcess.LoadAbstractOrderProcess(true, false);

                childAbstractOrderProcess.CheckIfCorpListNeedsToUpdateItsCombosXml(corpCombos);

                if (corpOP.WillOverrideLocalPrices)
                {
                    childAbstractOrderProcess.WillOverrideLocalPrices = true;
                    corpOP.OverrideChildItemPrices(childAbstractOrderProcess, true);
                    if (childAbstractOrderProcess.ChangedItems.Count > 0)
                    {
                        UpdateChildOrderProcessItemPricesToCorpPrice(childAbstractOrderProcess);
                    }
                }

                bool childRet = PublishOrderProcess(childAbstractOrderProcess, company);
                if (childRet)
                {
                    ret = true;
                }
            }

            return ret;
        }

        private void OverrideLocationOrderProcessPricing(OrderProcess.OrderProcess corpOP, string locationId, OrderProcess.OrderProcess locationOrderProcess)
        {
            if (corpOP.WillOverrideLocalPrices)
            {
                locationOrderProcess.WillOverrideLocalPrices = true;

                LogPublishData("Overriding location item pricing with corporate pricing", locationId, corpOP);

                corpOP.OverrideChildItemPrices(locationOrderProcess, false);

                if (locationOrderProcess.ChangedItems.Count > 0)
                {
                    LogPublishData($"Number of local price values overriden: {locationOrderProcess.ChangedItems.Count}", locationId, corpOP);
                    UpdateChildOrderProcessItemPricesToCorpPrice(locationOrderProcess);
                }
            }
            if (locationOrderProcess.ChangedItems != null)
                locationOrderProcess.ChangedItems.Clear();
        }

        public void UpdateChildOrderProcessItemPricesToCorpPrice(OrderProcess.OrderProcess childOrderProcess)
        {
            foreach (OrderProcess.Item.Item changedItem in childOrderProcess.ChangedItems)
            {
                if (changedItem.IntId != null)
                {
                    childOrderProcess.DeleteOrderProcessItemPrice(changedItem.IntId);
                }
                else
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, $"Unable to retrieve intId for POSID: {changedItem.POSId}. IntId is null.");
                }
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/MenuManagement/Default.aspx");
        }

        private void LoadSuccessText(OrderProcess.OrderProcess corpOP)
        {
            LogPublishData("The changes made will be available to each " + RevenueCenterLabeltext + " within the next few minutes.", null, corpOP);
        }

        System.Text.StringBuilder _publishData;
        private void LogPublishData(string text, string locationId, OrderProcess.OrderProcess corpOP)
        {
            if (_publishData == null)
            {
                _publishData = new System.Text.StringBuilder();
            }
            
            if (locationId != null)
            {
                Common.API.Locations loc = Common.API.Locations.GetLocation(locationId);
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Publish Corporate Items: " + corpOP.Name + " to " + RevenueCenterLabeltext + ": " + loc.LocationIdentifier + ". Message: " + text);
            }
            else
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Publish Corporate Items: " + corpOP.Name + ". Message: " + text);
            }

            System.Text.StringBuilder sbData = new System.Text.StringBuilder();

            _publishData.Append("<TR>");
            _publishData.Append("<TD nowrap='nowrap'>");
            _publishData.Append(DateTime.Now.ToString("hh:mm:ss"));
            _publishData.Append("</TD>");
            _publishData.Append("<TD nowrap='nowrap'>");
            _publishData.Append("&nbsp;");
            _publishData.Append("&nbsp;");
            if (locationId != null)
            {
                _publishData.Append(Common.API.Locations.GetLocation(locationId).Name);
                _publishData.Append("&nbsp;");
                _publishData.Append("&nbsp;");
                _publishData.Append("&nbsp;");
            }
            _publishData.Append("</TD>");
            _publishData.Append("<TD nowrap='nowrap'>");
            _publishData.Append(text);
            _publishData.Append("</TD>");
            _publishData.Append("</TR>");
        }


        protected void btnContinue_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/MenuManagement/Default.aspx");
        }
 

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.MenuManagement_CorporateItems; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }

        public override bool CanViewInReadyOnly
        {
            get
            {
                //must have rull rights to view this page
                return false;
            }
        }
    }
}
