using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using System.Web.Services;
using System.Web.Script.Services;

namespace NEXTEP.Gateway.Web.Account
{
	public partial class Approvals : BasePage
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				//load up the grid! 
				rgApproval.Rebind();
                ViewState["EditFormApprovalId"] = string.Empty;
            }

			if (this.CurrentUser.IsNEXTEPUser)
			{
				this.btnApproveAll.Visible = true;
				this.btnDenyAll.Visible = true;
			}
		}

		protected void btnSearch_Click(object sender, EventArgs e)
		{
			try
			{
				 rgApproval.Rebind();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void rgApproval_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			try
			{
				Common.API.Approval.ApprovalResult result = Common.API.Approval.ApprovalResult.Pending;
				Enum.TryParse<Common.API.Approval.ApprovalResult>(ddlStatus.SelectedValue, out result);

				rgApproval.DataSource = Common.API.Approval.GetApprovalsForUser(CurrentUser, Common.API.Approval.ApprovalType.Location, result);
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void rgApproval_UpdateCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				if (this.IsReadOnly)
				{
					e.Canceled = true;
					return;
				}

				GridEditableItem editedItem = e.Item as GridEditableItem;
				ApprovalEdit userControl = (ApprovalEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

				string error = userControl.GetValidationError();
				if (error.Length > 0)
				{
					base.AddNotificationError(error);
					e.Canceled = true;
					return;
				}

				string reason = userControl.Reason;

                if (!Common.API.Approval.IsCompanyDomainByApprovalId(userControl.ApprovalId) && reason.Length == 0)
                {
                    base.AddNotificationError("Comments are required for approving or denying a user with an unlisted email domain");
                    e.Canceled = true;
                    return;
                }

                Common.API.Approval.ApprovalResult result = Common.API.Approval.ApprovalResult.Approved;
				if (e.CommandArgument.ToString() == "Deny")
				{
					result = Common.API.Approval.ApprovalResult.Denied;
				}

				//set the new approval status
				Common.API.Approval.UpdateApproval(userControl.ApprovalId, CurrentUser, result, userControl.Reason);
			}
			catch (Exception ex)
			{
				e.Canceled = true;
				HandleException(ex);
			}
		}

		protected void rgApproval_CancelCommand(object sender, GridCommandEventArgs e)
		{

		}

		protected void rgApproval_ItemCreated(object sender, GridItemEventArgs e)
		{

        }
        
		protected void rgApproval_ItemCommand(object source, GridCommandEventArgs e)
		{
			try
			{
                switch (Convert.ToString(e.CommandName))
				{
                    case "Edit":
                        GridDataItem item = (GridDataItem)e.Item;
                        Guid approvalId = (Guid)item.GetDataKeyValue("ApprovalId");

                        //close the edit form if it is already open
                        if (ViewState["EditFormApprovalId"].ToString().CompareTo(approvalId.ToString()) == 0)
                        {
                            e.Canceled = true;
                            rgApproval.EditIndexes.Clear();
                            rgApproval.Rebind();
                            ViewState["EditFormApprovalId"] = string.Empty;
                        }
                        else
                        {
                            //remember the approvalid of the currently open edit form
                            ViewState["EditFormApprovalId"] = approvalId.ToString();
                        }
                        break;
				    case "Cancel":
				        break;
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

        protected void rgApproval_PreRender(object sender, EventArgs e)
		{

		}

        protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
            get { return Common.Enumerations.Permissions.None; }
		}

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{
			
		}

		internal override void ValidateRoleForView()
		{
			base.ValidateRoleForView();

			//must be an approval user to use this page
			if (!CurrentUser.IsApprovalUser)
			{
				Response.Redirect("~/NotAuthorized.aspx?role=approvaluser");
			}
		}

		protected void btnApproveAll_Click(object sender, EventArgs e)
		{
            Common.API.Approval.ApprovalResult result = Common.API.Approval.ApprovalResult.Pending;

            foreach (GridDataItem item in rgApproval.SelectedItems)
            {
                Guid approvedId = (Guid)item.GetDataKeyValue("ApprovalId");

                foreach (DataRow x in Common.API.Approval.GetApprovalsForUser(CurrentUser, Common.API.Approval.ApprovalType.Location, result).Rows)
                {
                    //only approve the datarow matching the current item in the SelectedItems loop
                    if (approvedId.CompareTo((Guid)x["ApprovalId"]) == 0)
                    {
                        Common.API.Approval.UpdateApproval((Guid)x["ApprovalId"], CurrentUser, Common.API.Approval.ApprovalResult.Approved, reason.Value);
                    }
                }
            }

            rgApproval.Rebind();
		}

		protected void btnDenyAll_Click(object sender, EventArgs e)
		{
			Common.API.Approval.ApprovalResult result = Common.API.Approval.ApprovalResult.Pending;

            foreach (GridDataItem item in rgApproval.SelectedItems)
            {
                Guid approvedId = (Guid)item.GetDataKeyValue("ApprovalId");

                foreach (DataRow x in Common.API.Approval.GetApprovalsForUser(CurrentUser, Common.API.Approval.ApprovalType.Location, result).Rows)
                {
                    //only deny the datarow matching the current item in the SelectedItems loop
                    if (approvedId.CompareTo((Guid)x["ApprovalId"]) == 0)
                    {
                        Common.API.Approval.UpdateApproval((Guid)x["ApprovalId"], CurrentUser, Common.API.Approval.ApprovalResult.Denied, reason.Value);
                    }
                }
            }

			rgApproval.Rebind();
		}

        protected void rgApproval_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = (GridDataItem)e.Item;
                Guid approvalId = (Guid)item.GetDataKeyValue("ApprovalId");

                if (!Common.API.Approval.IsCompanyDomainByApprovalId(approvalId))
                {
                    (item["imgWarning"].Controls[0] as Image).ImageUrl = "~/Images/Warning.png";
                }
                else
                {
                    item["imgWarning"].Controls[0].Visible = false;
                }
            }
        }
    }
}