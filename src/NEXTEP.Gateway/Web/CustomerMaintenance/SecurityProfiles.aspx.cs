using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class SecurityProfiles : BaseCompanyMaintPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }


        protected void grdSP_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                grdSP.DataSource = Common.Provider.SecurityProfile.GetSecurityProfiles(base.SelectedCompanyId); 
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void grdSP_InsertCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
                GridEditableItem editedItem = e.Item as GridEditableItem;
                SecurityProfileEdit userControl = (SecurityProfileEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                Common.Provider.SecurityProfile sp = new Common.Provider.SecurityProfile();
                sp.Name = userControl.Name;
                sp.CompanyId = base.SelectedCompanyId;
                sp.IsActive = true;
                sp.Save();
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                e.Canceled = true;
            }
        }

        protected void grdSP_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
                GridEditableItem editedItem = e.Item as GridEditableItem;
                SecurityProfileEdit userControl = (SecurityProfileEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                Common.Provider.SecurityProfile sp = new Common.Provider.SecurityProfile(userControl.SecurityProfileId);
                sp.Name = userControl.Name;
                sp.IsActive = true;
                sp.Save();
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                e.Canceled = true;
            }
        }


        protected void grdSP_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }

                Guid securityProfileId = new Guid((e.Item as GridDataItem).GetDataKeyValue("SecurityProfileId").ToString());
                Common.Provider.SecurityProfile.Delete(securityProfileId);
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                base.HandleException(ex);
            }
        }

        protected void grdSP_CancelCommand(object sender, GridCommandEventArgs e)
        {

        }

        protected void grdSP_ItemCommand(object source, GridCommandEventArgs e)
        {
            try
            {
                switch (Convert.ToString(e.CommandName))
                {

                    case "InitInsert":
                        grdSP.MasterTableView.ClearEditItems();
                        break;

                    case "Edit":
                        e.Item.OwnerTableView.IsItemInserted = false;
                        break;

                    case "CopyProfile":
                        Guid securityProfileId = new Guid((e.Item as GridDataItem).GetDataKeyValue("SecurityProfileId").ToString());
                        Common.Provider.SecurityProfile.CopyFrom(securityProfileId);
                        grdSP.Rebind();
                        break;

                    case "EditRoles":
                        Session["CustomerMaintenance_SecurityProfileId"] = (e.Item as GridDataItem).GetDataKeyValue("SecurityProfileId").ToString();
                        Session["CustomerMaintenance_UserName"] = null;
                        Response.Redirect("~/Web/CustomerMaintenance/UserRoles.aspx?s=true");
                        break;

                    case "ReportExemptions":
                        Session["CustomerMaintenance_SecurityProfileId"] = (e.Item as GridDataItem).GetDataKeyValue("SecurityProfileId").ToString();
                        Session["CustomerMaintenance_UserName"] = null;
                        Response.Redirect("~/Web/CustomerMaintenance/ReportExceptions.aspx");
                        break;
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

    }
}