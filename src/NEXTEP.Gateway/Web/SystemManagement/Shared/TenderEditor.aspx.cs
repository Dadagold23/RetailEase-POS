using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API;
using System.Xml;

namespace NEXTEP.Gateway.Web.SystemManagement.Shared
{
    public partial class TenderEditor : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            btnResetXML.Visible = false;

            if (!CurrentUser.IsNEXTEPUser)
            {
                if (CurrentUser.GetRights(Common.Enumerations.Permissions.MySystem_TenderEditor) == Common.Enumerations.PermissionRights.ReadOnly)
                {
                    btnSave.Visible = false;                    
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
                    return Common.Enumerations.Permissions.MySystem_TenderEditor;
                }
            }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (SaveTenders())
            {
                if(Request.QueryString["mySystem"] == "true")
                    Response.Redirect("~/Web/mySystem/Default.aspx", false);
                else
                    Response.Redirect("~/Web/SystemManagement/Menu.aspx", false);
            }
        }

        private bool SaveTenders()
        {
            try
            {
                NEXTEP.Gateway.Common.API.Configuration locationPaymentProfileConfig = new NEXTEP.Gateway.Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, CurrentLocation);
                NEXTEP.Gateway.Common.API.Configuration locationSystemConfig = new NEXTEP.Gateway.Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.SystemXml, CurrentLocation);

                XmlDocument locationPaymentProfileDoc = locationPaymentProfileConfig.Get();
                XmlDocument locationSystemConfigDoc = locationSystemConfig.Get();

                if (locationPaymentProfileDoc.OuterXml.Length == 0)
                {
                    Logger.Publish(Log.LogLevel.Debug, "Unable to retrieve Payment Profile configuration XML for LocationId: " + CurrentLocation.LocationId);
                    AddNotificationError("Unable to retrieve Payment Profile configuration XML for LocationId: " + CurrentLocation.LocationId);
                    return false;
                }
                if (locationSystemConfigDoc.OuterXml.Length == 0)
                {
                    Logger.Publish(Log.LogLevel.Debug, "Unable to retrieve system configuration XML for LocationId: " + CurrentLocation.LocationId);
                    AddNotificationError("Unable to retrieve system configuration XML for LocationId: " + CurrentLocation.LocationId);
                    return false;
                }

                XmlNodeList paymentProfilesListXml = (XmlNodeList)locationPaymentProfileDoc.DocumentElement.SelectNodes($"./FILE[@name='payment-profiles.xml']/PAYMENTPROFILES/PAYMENTPROFILE");

                bool ret = false;
                foreach (GridDataItem item in TenderEditorGrid.Items)
                {
                    string paymentTypeId = item["PaymentTypeId"].Text;
                    if (paymentTypeId.StartsWith("Generic Tender"))
                    {
                        paymentTypeId = paymentTypeId.Replace("Generic Tender ", "GenericTender");
                    }

                    NEXTEP.Common.Enumerations.PaymentType gridPaymentTypeId = (NEXTEP.Common.Enumerations.PaymentType)Enum.Parse(typeof(NEXTEP.Common.Enumerations.PaymentType), paymentTypeId);
                    string gridPaymentTypeIdLower = gridPaymentTypeId.ToString().ToLower();

                    TextBox txtLocalDescription = item["txtLocationDescription"].FindControl("txtLocationDescription") as TextBox;
                    string gridPaymentDescription = txtLocalDescription.Text;

                    ret = Common.API.PaymentType.UpdateTenderbyLocation(this.CurrentCompany.CompanyId, this.LocationId, gridPaymentTypeId, gridPaymentDescription);
                    if (!ret)
                    {
                        Logger.Publish(Log.LogLevel.Debug, "Unable to update Generic Tenders in location database");
                        AddNotificationError("Unable to update Generic Tenders in location database");
                        return false;
                    }
                    if (gridPaymentTypeIdLower.StartsWith("generictender"))
                    {
                        XmlNode genericTenderNode = (XmlNode)locationSystemConfigDoc.DocumentElement.SelectSingleNode("TENDERS/GENERICTENDER[@type='" + gridPaymentTypeIdLower + "']");

                        if (genericTenderNode == null)
                        {
                            XmlDocumentFragment fragment = locationSystemConfigDoc.CreateDocumentFragment();
                            fragment.InnerXml = "<GENERICTENDER type=\"\" final=\"false\" name=\"\" preauth=\"false\" validate=\"false\" validateasset=\"keyboard\" maxlength=\"5\" opendrawer=\"true\" />";
                            XmlNode tendersNode = (XmlNode)locationSystemConfigDoc.DocumentElement.SelectSingleNode("TENDERS");
                            genericTenderNode = tendersNode.AppendChild(fragment);
                            genericTenderNode.Attributes["type"].Value = gridPaymentTypeIdLower;
                            genericTenderNode.Attributes["name"].Value = gridPaymentDescription;
                        }
                        string currentGenericTenderDescription = genericTenderNode.Attributes["name"].Value;

                        String currentPaymentTenderDescription = "";
                        foreach (XmlNode paymentProfile in paymentProfilesListXml)
                        {
                            XmlNode paymentProfileGenericNode = (XmlNode)paymentProfile.SelectSingleNode("TENDER/GENERIC[@paymenttype='" + gridPaymentTypeIdLower + "']");
                            if (paymentProfileGenericNode == null)
                            {
                                XmlDocumentFragment fragment = locationPaymentProfileDoc.CreateDocumentFragment();
                                fragment.InnerXml = "<GENERIC paymenttype=\"\" enabled=\"false\" name=\"\" />";
                                XmlNode paymentProfileTenderNode = (XmlNode)paymentProfile.SelectSingleNode("TENDER");
                                paymentProfileGenericNode = paymentProfileTenderNode.AppendChild(fragment);
                                paymentProfileGenericNode.Attributes["paymenttype"].Value = gridPaymentTypeIdLower;
                            }
                            paymentProfileGenericNode.Attributes["name"].Value = gridPaymentDescription;
                            currentGenericTenderDescription = paymentProfileGenericNode.Attributes["name"].Value;
                        }

                        if (gridPaymentDescription == null || !gridPaymentDescription.Equals(currentPaymentTenderDescription) || !gridPaymentDescription.Equals(currentGenericTenderDescription))
                        {
                            genericTenderNode.Attributes["name"].Value = gridPaymentDescription;

                            foreach (XmlNode paymentProfile in paymentProfilesListXml)
                            {
                                XmlNode paymentTenderNode = (XmlNode)paymentProfile.SelectSingleNode("TENDER/GENERIC[@paymenttype='" + gridPaymentTypeIdLower + "']");
                                paymentTenderNode.Attributes["name"].Value = gridPaymentDescription;
                            }
                        }
                    }
                }

                int retVal = 0;

                retVal = locationPaymentProfileConfig.Update(locationPaymentProfileDoc);
                if (retVal == 0)
                {
                    Logger.Publish(Log.LogLevel.Debug, "Unable to update Generic Tenders in payment profile XML");
                    AddNotificationError("Unable to update Generic Tenders in payment profile XML");
                    return false;
                }

                retVal = locationSystemConfig.Update(locationSystemConfigDoc);
                if (retVal == 0)
                {
                    Logger.Publish(Log.LogLevel.Debug, "Unable to update Generic Tenders in system configuration XML");
                    AddNotificationError("Unable to update Generic Tenders in system configuration XML");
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

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            if(Request.QueryString["mySystem"] == "true")
                Response.Redirect("~/Web/mySystem/Default.aspx", false);
            else
                Response.Redirect("~/Web/SystemManagement/Menu.aspx", false);
        }

        protected void TenderEditorGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            List<NEXTEP.Gateway.Common.API.PaymentType> paymentTypes = NEXTEP.Gateway.Common.API.PaymentType.EditTendersByLocation(this.CurrentCompany.CompanyId, this.CurrentLocation.LocationId);

            
            NEXTEP.Gateway.Common.API.Configuration locationSystemConfig = new NEXTEP.Gateway.Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.SystemXml, CurrentLocation);
            XmlDocument locationSystemConfigDoc = locationSystemConfig.Get();

            for (int paymentTypeId = 51; paymentTypeId < 81; paymentTypeId++)
            {
                PaymentType currentPaymentType = paymentTypes.Find(pt => pt.PaymentTypeId == (NEXTEP.Common.Enumerations.PaymentType)paymentTypeId);
                if (currentPaymentType == null && paymentTypeId <= 60)
                {
                    NEXTEP.Gateway.Common.API.PaymentType missingPaymentType = new NEXTEP.Gateway.Common.API.PaymentType();
                    missingPaymentType.CustomerDescription = "External Tender " + (paymentTypeId - 50).ToString();
                    missingPaymentType.PaymentTypeId = (NEXTEP.Common.Enumerations.PaymentType)paymentTypeId;
                    missingPaymentType.IsGeneric = true;
                    paymentTypes.Add(missingPaymentType);
                }
                else
                {
                    if (paymentTypeId > 60)
                    {
                        NEXTEP.Common.Enumerations.PaymentType gridPaymentTypeId = (NEXTEP.Common.Enumerations.PaymentType)paymentTypeId;
                        string gridPaymentTypeIdLower = gridPaymentTypeId.ToString().ToLower();
                        XmlNode tenderNode = locationSystemConfigDoc.DocumentElement.SelectSingleNode("TENDERS/GENERICTENDER[@type='" + gridPaymentTypeIdLower + "']");

                        if (tenderNode == null)
                        {
                            paymentTypes.Remove(currentPaymentType);
                            continue;
                        }
                    }
                }
            }
            TenderEditorGrid.DataSource = paymentTypes;
        }

        protected void TenderEditorGrid_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = (GridDataItem)e.Item;
                TextBox txtLocationDescription = (TextBox)item.FindControl("txtLocationDescription");
                if (txtLocationDescription.Text == string.Empty)
                {
                    Label lblCustomerDescription = (Label)item.FindControl("lblCustomerDescription");
                    if (lblCustomerDescription.Text != string.Empty)
                    {
                        txtLocationDescription.Text = lblCustomerDescription.Text;
                    }
                }
                string paymentTypeId = item["PaymentTypeId"].Text.ToString();
                item["PaymentTypeId"].Text = paymentTypeId.Replace("GenericTender", "Generic Tender ");

            }
        }
        #endregion

        protected void btnResetXML_Click(object sender, EventArgs e)
        {
            //Remove Generic Tenders in PaymentProfile XML, System XML, and PaymentTypeLocation table for current location
            NEXTEP.Gateway.Common.API.Configuration locationPaymentProfileConfig = new NEXTEP.Gateway.Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, CurrentLocation);
            XmlDocument locationPaymentProfileDoc = locationPaymentProfileConfig.Get();
            XmlNodeList paymentProfilesListXml = (XmlNodeList)locationPaymentProfileDoc.DocumentElement.SelectNodes($"./FILE[@name='payment-profiles.xml']/PAYMENTPROFILES/PAYMENTPROFILE");

            foreach (XmlNode paymentProfile in paymentProfilesListXml)
            {
                XmlNodeList paymentProfileGenericTendersList = (XmlNodeList)paymentProfile.SelectNodes("TENDER/GENERIC");
                for (int i = paymentProfileGenericTendersList.Count - 1; i >= 0; i--)
                {
                    //if (i > 4)
                    //{
                        paymentProfileGenericTendersList[i].ParentNode.RemoveChild(paymentProfileGenericTendersList[i]);
                    //}
                    
                }
            }

            int retVal = locationPaymentProfileConfig.Update(locationPaymentProfileDoc);
            if (retVal == 0)
            {
                AddNotificationError("Unable to remove Generic Tenders in payment profile XML");
            }

            NEXTEP.Gateway.Common.API.Configuration locationSystemConfig = new NEXTEP.Gateway.Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.SystemXml, CurrentLocation);
            XmlDocument locationSystemConfigDoc = locationSystemConfig.Get();
            XmlNodeList systemConfigGenericTendersListXml = (XmlNodeList)locationSystemConfigDoc.DocumentElement.SelectNodes("TENDERS/GENERICTENDER");

            for (int i = systemConfigGenericTendersListXml.Count - 1; i >= 0; i--)
            {
                //if (i > 4)
                //{
                    systemConfigGenericTendersListXml[i].ParentNode.RemoveChild(systemConfigGenericTendersListXml[i]);
                //}
            }

            retVal = locationSystemConfig.Update(locationSystemConfigDoc);
            if (retVal == 0)
            {
                AddNotificationError("Unable to remove Generic Tenders in system config XML");
            }

            //bool ret = false;
            //ret = Common.API.PaymentType.DeleteAllGenericTendersbyLocation(this.CurrentCompany.CompanyId, this.LocationId);
            //if (!ret)
            //{
            //    Logger.Publish(Log.LogLevel.Debug, "Unable to delete all Generic Tenders in PaymentTypeLocation table");
            //    AddNotificationError("Unable to delete all Generic Tenders in PaymentTypeLocation table");
            //}
        }
    }
}
