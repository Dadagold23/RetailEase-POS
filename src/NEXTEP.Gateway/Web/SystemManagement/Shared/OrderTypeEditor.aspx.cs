using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API;
using System.Xml;
using NEXTEP.Common.Enumerations;
using System.Text;

namespace NEXTEP.Gateway.Web.SystemManagement.Shared
{
    public partial class OrderTypeEditor : BasePage
    {
        List<OrderType> orderTypes;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                LoadPOSButtons();
            }
            if (!CurrentUser.IsNEXTEPUser)
            {
                if (CurrentUser.GetRights(Common.Enumerations.Permissions.MySystem_OrderTypeEditor) == Common.Enumerations.PermissionRights.ReadOnly)
                {
                    btnSave.Visible = false;
                    btnResetXML.Visible = false;
                }
            }
        }

        #region BasePage methods implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get 
            {
                if (CurrentUser.IsNEXTEPUser)
                {
                    return Common.Enumerations.Permissions.SystemManagement_Access;
                }
                else
                {
                    return Common.Enumerations.Permissions.MySystem_OrderTypeEditor;
                }
            }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
        }

        private void LoadPOSButtons()
        {
            DropDownList ddlCurrent;
            orderTypes = OrderType.EditOrderTypesByLocation(this.CurrentCompany.CompanyId, this.CurrentLocation.LocationId);
            for (int i = 1; i < 5; i++)
            {
                ddlCurrent = (DropDownList)FindControl("ctl00$cph$ddlPOSButton" + i);
                ddlCurrent.Items.Add(new ListItem(string.Empty, string.Empty));
                ddlCurrent.Items.Add(new ListItem("Dine In", "dinein"));
                ddlCurrent.Items.Add(new ListItem("Take Out", "takeout"));
                ddlCurrent.Items.Add(new ListItem("Delivery", "delivery"));
                ddlCurrent.Items.Add(new ListItem("Drive Thru", "drivethru"));
                foreach (OrderType ordertype in orderTypes)
                {
                    if (ordertype.LocationDescription.Length != 0 
                        && !ordertype.LocationDescription.Replace(" ", string.Empty).Equals(ordertype.OrderTypeId.ToString())
                        )
                    {
                        ddlCurrent.Items.Add(new ListItem(ordertype.LocationDescription, ordertype.OrderTypeId.ToString().ToLower()));
                    }
                }
            }
            Common.API.Configuration locationPaymentProfileConfig = new Common.API.Configuration(ConfigurationFileType.TMProfile, CurrentLocation);
            XmlDocument locationPaymentProfileDoc = locationPaymentProfileConfig.Get();
            XmlElement firstPaymentProfile = (XmlElement)locationPaymentProfileDoc.DocumentElement.SelectSingleNode($"./FILE[@name='payment-profiles.xml']/PAYMENTPROFILES/PAYMENTPROFILE/ORDERTYPE");
            string posButtonLayout = firstPaymentProfile.GetAttribute("posbuttonpositionids");
            if (posButtonLayout.Length > 0)
            {
                Char delimiter = '|';
                string[] posButtonPosition = posButtonLayout.Split(delimiter);
                if (posButtonPosition.Length > 0 && posButtonPosition[0].Length > 0)
                {
                    ddlPOSButton1.SelectedIndex = SetPOSButtonPosition(posButtonPosition[0]);
                }
                if (posButtonPosition.Length > 1 && posButtonPosition[1].Length > 0)
                {
                    ddlPOSButton2.SelectedIndex = SetPOSButtonPosition(posButtonPosition[1]);
                }
                if (posButtonPosition.Length > 2 && posButtonPosition[2].Length > 0)
                {
                    ddlPOSButton3.SelectedIndex = SetPOSButtonPosition(posButtonPosition[2]);
                }
                if (posButtonPosition.Length > 3 && posButtonPosition[3].Length > 0)
                {
                    ddlPOSButton4.SelectedIndex = SetPOSButtonPosition(posButtonPosition[3]);
                }
            }
        }
        private int SetPOSButtonPosition(string ordertype)
        {
            switch (ordertype)
            {
                case "dinein":
                    return 1;
                case "takeout":
                    return 2;
                case "delivery":
                    return 3;
                case "drivethru":
                    return 4;
                case "customtype1":
                case "customtype2":
                case "customtype3":
                case "customtype4":
                case "customtype5":
                case "customtype6":
                case "customtype7":
                case "customtype8":
                case "customtype9":
                case "customtype10":
                    NEXTEPOrderType buttonType = 0;
                    Enum.TryParse(ordertype, true, out buttonType);
                    return ((int)buttonType)-96;
                default:
                    return 0;
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (SaveOrderTypes())
            {
                if (Request.QueryString["mySystem"] == "true")
                    Response.Redirect("~/Web/mySystem/Default.aspx");
                else
                    Response.Redirect("~/Web/SystemManagement/Menu.aspx");
            }
        }

        private bool SaveOrderTypes()
        {
            try
            {
                string errorMsg = string.Empty;
                Common.API.Configuration locationPaymentProfileConfig = new Common.API.Configuration(ConfigurationFileType.TMProfile, CurrentLocation);
                Common.API.Configuration locationSystemConfig = new Common.API.Configuration(ConfigurationFileType.SystemXml, CurrentLocation);

                XmlDocument locationPaymentProfileDoc = locationPaymentProfileConfig.Get();
                XmlDocument locationSystemConfigDoc = locationSystemConfig.Get();

                if (locationPaymentProfileDoc.OuterXml.Length == 0)
                {
                    errorMsg = "SaveOrderTypes: Unable to retrieve Payment Profile configuration XML for LocationId: " + CurrentLocation.LocationId;
                    Logger.Publish(Log.LogLevel.Debug, errorMsg);
                    AddNotificationError(errorMsg);
                    return false;
                }
                if (locationSystemConfigDoc.OuterXml.Length == 0)
                {
                    errorMsg = "SaveOrderTypes: Unable to retrieve system configuration XML for LocationId: " + CurrentLocation.LocationId;
                    Logger.Publish(Log.LogLevel.Debug, errorMsg);
                    AddNotificationError(errorMsg);
                    return false;
                }

                XmlNodeList paymentProfilesListXml = (XmlNodeList)locationPaymentProfileDoc.DocumentElement.SelectNodes($"./FILE[@name='payment-profiles.xml']/PAYMENTPROFILES/PAYMENTPROFILE");

                bool ret = false;
                foreach (GridDataItem item in OrderTypeEditorGrid.Items)
                {
                    string ordertypeId = item["OrderTypeId"].Text;
                    if (ordertypeId.StartsWith("Custom Type"))
                    {
                        ordertypeId = ordertypeId.Replace("Custom Type ", "CustomType");
                    }

                    NEXTEPOrderType gridOrderTypeId = (NEXTEPOrderType)Enum.Parse(typeof(NEXTEPOrderType), ordertypeId);
                    string gridOrderTypeIdLower = gridOrderTypeId.ToString().ToLower();

                    TextBox txtLocalDescription = item["txtLocationDescription"].FindControl("txtLocationDescription") as TextBox;
                    string gridOrderTypeDescription = txtLocalDescription.Text;

                    ret = OrderType.UpdateOrderTypesbyLocation(this.CurrentCompany.CompanyId, this.LocationId, gridOrderTypeId, gridOrderTypeDescription);
                    if (!ret)
                    {
                        errorMsg = "SaveOrderTypes: Unable to update Order Types in the location database";
                        Logger.Publish(Log.LogLevel.Debug, errorMsg);
                        AddNotificationError(errorMsg);
                        return false;
                    }
                    if (gridOrderTypeIdLower.StartsWith("customtype"))
                    {
                        if (locationSystemConfigDoc.DocumentElement.SelectSingleNode("CUSTOMORDERTYPES") == null)
                        {
                            XmlElement elmCustomOrderTypes = locationSystemConfigDoc.CreateElement("CUSTOMORDERTYPES");
                            locationSystemConfigDoc.DocumentElement.AppendChild(elmCustomOrderTypes);
                        }
                        XmlNode ordertypeNode = (XmlNode)locationSystemConfigDoc.DocumentElement.SelectSingleNode("CUSTOMORDERTYPES/ORDERTYPE[@ordertype='" + gridOrderTypeIdLower + "']");
                        if (ordertypeNode == null)
                        {
                            XmlDocumentFragment fragment = locationSystemConfigDoc.CreateDocumentFragment();
                            fragment.InnerXml = "<ORDERTYPE ordertype=\"\" enabled=\"false\" name=\"\"  />";
                            XmlNode rootNode = (XmlNode)locationSystemConfigDoc.DocumentElement.SelectSingleNode("CUSTOMORDERTYPES");
                            ordertypeNode = rootNode.AppendChild(fragment);
                        }
                        ordertypeNode.Attributes["ordertype"].Value = gridOrderTypeIdLower;
                        ordertypeNode.Attributes["name"].Value = gridOrderTypeDescription;
                        string currentOrderTypeDescription = ordertypeNode.Attributes["name"].Value;

                        foreach (XmlElement paymentProfile in paymentProfilesListXml)
                        {
                            SetButtonPositionId(paymentProfile);
                            XmlNode orderTypeCustomNode = (XmlNode)paymentProfile.SelectSingleNode("ORDERTYPE/CUSTOM[@ordertype='" + gridOrderTypeIdLower + "']");
                            if (orderTypeCustomNode == null)
                            {
                                XmlDocumentFragment fragment = locationPaymentProfileDoc.CreateDocumentFragment();
                                fragment.InnerXml = "<CUSTOM ordertype=\"\" enabled=\"false\" name=\"\" />";
                                XmlNode paymentProfileTenderNode = (XmlNode)paymentProfile.SelectSingleNode("ORDERTYPE");
                                orderTypeCustomNode = paymentProfileTenderNode.AppendChild(fragment);
                                orderTypeCustomNode.Attributes["ordertype"].Value = gridOrderTypeIdLower;
                            }
                            orderTypeCustomNode.Attributes["name"].Value = gridOrderTypeDescription;
                            currentOrderTypeDescription = orderTypeCustomNode.Attributes["name"].Value;
                        }
                        if (gridOrderTypeDescription == null || !gridOrderTypeDescription.Equals(currentOrderTypeDescription))
                        {
                            ordertypeNode.Attributes["name"].Value = gridOrderTypeDescription;
                            foreach (XmlNode paymentProfile in paymentProfilesListXml)
                            {
                                XmlNode paymentTenderNode = (XmlNode)paymentProfile.SelectSingleNode("CUSTOMORDERTYPE/CUSTOM[@ordertype='" + gridOrderTypeIdLower + "']");
                                paymentTenderNode.Attributes["name"].Value = gridOrderTypeDescription;
                            }
                        }
                    }
                } //Next Grid Item (Custom Order Type)

                int retVal = 0;
                retVal = locationPaymentProfileConfig.Update(locationPaymentProfileDoc);
                if (retVal == 0)
                {
                    errorMsg = "SaveOrderTypes: Unable to update Order Types in payment profile XML";
                    Logger.Publish(Log.LogLevel.Debug, errorMsg);
                    AddNotificationError(errorMsg);
                    return false;
                }

                retVal = locationSystemConfig.Update(locationSystemConfigDoc);
                if (retVal == 0)
                {
                    errorMsg = "SaveOrderTypes: Unable to update Order Types in system configuration XML";
                    Logger.Publish(Log.LogLevel.Debug, errorMsg);
                    AddNotificationError(errorMsg);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                base.HandleError(ex);
                return false;
            }
        }

        private void SetButtonPositionId(XmlNode currentNode)
        {
            XmlElement ordertypeElement;
            StringBuilder sb = new StringBuilder();

            ordertypeElement = (XmlElement)currentNode.SelectSingleNode("ORDERTYPE");
            if (ddlPOSButton1.SelectedIndex > 0)
            {
                sb.Append(ddlPOSButton1.SelectedValue + "|");
            }
            if (ddlPOSButton2.SelectedIndex > 0)
            {
                sb.Append(ddlPOSButton2.SelectedValue + "|");
            }
            if (ddlPOSButton3.SelectedIndex > 0)
            {
                sb.Append(ddlPOSButton3.SelectedValue + "|");
            }
            if (ddlPOSButton4.SelectedIndex > 0)
            {
                sb.Append(ddlPOSButton4.SelectedValue + "|");
            }
            string posButtonLayout = sb.ToString();
            if (posButtonLayout.Length > 0)
            {
                ordertypeElement.SetAttribute("posbuttonpositionids", posButtonLayout.Substring(0, posButtonLayout.Length - 1));
            }
            else
            {
                ordertypeElement.SetAttribute("posbuttonpositionids", string.Empty);
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["mySystem"] == "true")
                Response.Redirect("~/Web/mySystem/Default.aspx");
            else
                Response.Redirect("~/Web/SystemManagement/Menu.aspx", false);
        }

        protected void OrderTypeEditorGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            //List<OrderType> orderTypes = OrderType.EditOrderTypesByLocation(this.CurrentCompany.CompanyId, this.CurrentLocation.LocationId);
            if (orderTypes == null)
            {
                orderTypes = new List<OrderType>();
            }
            for (int ordertypeId = 101; ordertypeId < 111; ordertypeId++)
            {
                OrderType currentOrderType = orderTypes.Find(ot => ot.OrderTypeId == (NEXTEPOrderType)ordertypeId);
                if (currentOrderType == null)
                {
                    OrderType missingOrderType = new OrderType();
                    missingOrderType.CustomerDescription = string.Empty; // "Custom Type " + (ordertypeId - 100).ToString();
                    missingOrderType.OrderTypeId = (NEXTEPOrderType)ordertypeId;
                    missingOrderType.IsGeneric = true;
                    orderTypes.Add(missingOrderType);
                }
            }
            OrderTypeEditorGrid.DataSource = orderTypes;
        }

        protected void OrderTypeEditorGrid_ItemDataBound(object sender, GridItemEventArgs e)
        {
         
        }
        #endregion

        protected void btnResetXML_Click(object sender, EventArgs e)
        {
            foreach (GridDataItem item in OrderTypeEditorGrid.Items)
            {
                (item["txtLocationDescription"].FindControl("txtLocationDescription") as TextBox).Text = "";
            }
        }
    }
}
