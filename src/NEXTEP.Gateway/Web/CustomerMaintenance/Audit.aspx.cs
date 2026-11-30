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
using System.Collections.Generic;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class Audit : BasePage 
    {
		
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["pageTitle"] != null && Request.QueryString["pageTitle"].Length > 0)
            {
                Title = Request.QueryString["pageTitle"];
            }
            else
            {
                Title = "Audit";
            }

            if (!IsPostBack)
            {
                string url = String.Empty;
                if (Request.UrlReferrer != null)
                {
                    url = Request.UrlReferrer.AbsoluteUri;
                }
                else if (Request.QueryString["refferrer"] != null)
                {
                    url = Request.QueryString["refferrer"];
                }
                else
                {
                    url = SiteMap.CurrentNode.ParentNode.Url;
                }

                if (url.Length > 0)
                {
                    int grikey = url.IndexOf("gridkey");
                    if (grikey > 0)
                    {
                        //strip out this value (assumming it's always last)
                        url = url.Substring(0, grikey -1);
                    }

                    ViewState["refferrer"] = url + "?gridkey=" + Request.QueryString["tableKey"];
                }

				Session["AuditCompareList"] = null;

				gvAudit.Columns[0].Visible = Request.QueryString["TableName"].ToString() == "ConfigurationXml";
				btnCompare.Visible = false;

                if (Request.QueryString["TableName"] != null && Request.QueryString["TableName"].ToString() == "LocationMenus")
                {
					#region location lock

					Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();

					pnlList.Visible = true;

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

								pnlList.Visible = false;

								return;
							}
						}
						else
						{
							AddNotificationError(Resources.ErrorMessages.Locking_FailedToGetLock);
							return;
						}
					}
					#endregion
				}
			}

			
        }

		private List<Guid> AuditList
		{
			get
			{
				if (Session["AuditCompareList"] == null)
				{
					Session["AuditCompareList"] = new List<Guid>();
				}

				return (List<Guid>)Session["AuditCompareList"];
			}

			set
			{
				Session["AuditCompareList"] = value;
			}
		}


        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.CustomerMaintenance_Access; }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect(ViewState["refferrer"].ToString());
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
			
        }

		protected void btnCompare_Click(object sender, EventArgs e)
		{
			if (AuditList.Count > 2)
			{
				AddNotificationError("Please Select Only 2 Publishes");
			}
			else if (AuditList.Count < 2)
			{
				AddNotificationError("Please Select Only 2 Audits For Comparison!");
			}
			else
			{
				if (Request.QueryString["TableName"] == "ConfigurationXml")
				{
					bool valid = true;
					if (!Common.API.Configuration.AuditHasBackups(AuditList[0].ToString(), CurrentCompany.CompanyId))
					{
						valid = false;
						DateTime audit1timestamp = Common.API.Audit.GetAuditHeader(CurrentCompany.CompanyId, AuditList[0]).TimeStamp;
						AddNotificationError(string.Format("Audit from {0} doesn't have any files to compare.", audit1timestamp));
					}

					if (!Common.API.Configuration.AuditHasBackups(AuditList[1].ToString(), CurrentCompany.CompanyId))
					{
						valid = false;
						DateTime audit1timestamp = Common.API.Audit.GetAuditHeader(CurrentCompany.CompanyId, AuditList[1]).TimeStamp;
						AddNotificationError(string.Format("Audit from {0} doesn't have any files to compare.", audit1timestamp));
					}

					if (valid)
					{
						Response.Redirect("Compare/ConfigurationXml.aspx");
					}
				}
			}
		}

		protected void compareChk_CheckedChanged(object sender, EventArgs e)
		{
			List<Guid> auditList = AuditList;
			CheckBox checkbox = (CheckBox)sender;

			if (AuditList.Contains(new Guid(checkbox.Text)))
			{
				if (!checkbox.Checked)
				{
					AuditList.Remove(new Guid(checkbox.Text));
				}
			}
			else
			{
				if (checkbox.Checked)
				{
					AuditList.Add(new Guid(checkbox.Text));
				}
			}

			if (auditList.Count > 2)
			{
				AddNotificationError("Please Select Only 2 Audits For Comparison!");
			}
			btnCompare.Visible = auditList.Count == 2;
			AuditList = auditList;
		}

    }
}
