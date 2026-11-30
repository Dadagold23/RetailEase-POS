using System;
using System.Collections.Generic;
using System.Linq;

namespace NEXTEP.Gateway.Web.Reporting
{
	public partial class EmailReportSuccess : BasePage
	{
		protected override Common.Enumerations.Permissions RequiredPermissionForView => Common.Enumerations.Permissions.Reporting_Access;

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights) {/*Not implemented*/}

		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				lblEmailReportSuccess.Text = Session["EmailReportSuccessMessage"].ToString();

				List<string> emails = Session["EmailReportEmails"].ToString().Split(',').Select(email => email.Trim()).ToList();

				lvEmails.DataSource = emails;
				lvEmails.DataBind();
			}
			catch(Exception ex)
			{
				base.HandleException(ex);
			}
		}

		protected void btnDone_Click(object sender, EventArgs e)
		{
			if(Session["EmailReportSuccessMessage"] != null)
			{
				Session.Remove("EmailReportSuccessMessage");
			}

			if(Session["EmailReportEmails"] != null)
			{
				Session.Remove("EmailReportEmails");
			}

			Response.RedirectPermanent("Default.aspx", true);
		}
	}
}