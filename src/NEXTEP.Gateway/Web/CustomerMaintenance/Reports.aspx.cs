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
using Telerik.Web.UI;
using System.Web.Services;
using System.Web.Script.Services;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
	public partial class Reports : BaseCompanyMaintPage
	{

		public DataTable AvailableReports
		{
			get
			{
				DataSet ds = CompanyReports.GetAllReports(Session["CustomerMaintenance_CompanyId"].ToString());
				return ds.Tables[0];
			}
		}

		protected void Page_Load(object sender, EventArgs e)
		{

			if (!Page.IsPostBack)
			{
				BindReports();
			}

		}

		private void BindReports()
		{
			DataView dv = AvailableReports.DefaultView;

			string filter = "";

			if (ViewState["SearchFor"] != null)
			{
                filter = "[ReportGroupDisplayName] Like '%" + ViewState["SearchFor"].ToString() + "%' OR [ReporgGroupDescription] Like '%" + ViewState["SearchFor"].ToString() + "%'";
			}

			dv.RowFilter = filter;

			dgCompanyReports2.DataSource = dv;
			dgCompanyReports2.DataBind();

		}

		protected void btnSearch_Click(object sender, EventArgs e)
		{
			string test = Session["CustomerMaintenance_CompanyId"].ToString();
			ViewState["SearchFor"] = txtSearch.Text.Replace("'", "''");
			BindReports();
		}

		[WebMethod(true)]
		[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
		public static void ToggleCompanyReport(string reportName)
		{
			CompanyReports.ToggleCompanyReport(HttpContext.Current.Session["CustomerMaintenance_CompanyId"].ToString(), reportName);
		}

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{

		}

		protected void btnAllReports_Command(object sender, CommandEventArgs e)
		{
			if (IsReadOnly) return;

			bool AllorNone = e.CommandArgument.ToString() == "All";

			bool trainingMaterialsToggled = CompanyReports.ToggleAllCompanyReports(Session["CustomerMaintenance_CompanyId"].ToString(), AllorNone);

			BindReports();
		}
	}
}
