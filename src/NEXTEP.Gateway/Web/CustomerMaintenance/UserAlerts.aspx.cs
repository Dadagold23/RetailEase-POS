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

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class UserAlerts : BasePage
    {
        #region \\\\\ PAGE LOAD \\\\\
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (User.IsInRole("CustomerMaintenance"))
            {
                if (Session["CustomerMaintenance_CompanyId"] == null)
                {
                    Response.Redirect("~/Web/CustomerMaintenance/Default.aspx");
                }
                if (!Page.IsPostBack)
                {
                    API.Users oUser = new API.Users(Session["CustomerMaintenance_UserName"].ToString());
                    base.MasterPage.SetCurrentSiteMapNodeTitle("Alerts for " + oUser.FirstName + " " + oUser.LastName);
                    oUser.Dispose();
                    BindAlerts();
                    dgAlerts.Sort("Description", SortDirection.Ascending);
                }
            }
        }
        #endregion

        #region \\\\\ FUNCTION: POPULATE USER ALERTS \\\\\
        private void PopulateUserAlerts()
        {
            foreach(GridViewRow oRow in dgAlerts.Rows)
            {
                if (oRow.RowType == DataControlRowType.DataRow)
                {
                    API.UserAlerts oUserAlert = new API.UserAlerts();
                    CheckBox oCheckBox = (CheckBox)oRow.Cells[0].FindControl("chkUserAlert");
                    oCheckBox.Checked = oUserAlert.UserAlertExists(Convert.ToInt32(dgAlerts.DataKeys[oRow.RowIndex].Value.ToString()), Session["CustomerMaintenance_UserName"].ToString());
                    oUserAlert.Dispose();
                }
            }
        }
        #endregion

        #region \\\\\ FUNCTION: BIND USER ALERTS \\\\\
        private void BindAlerts()
        {
            AlertsDataSource.DataBind();
        }
        #endregion

        #region \\\\\ BTNSEARCH: CLICK \\\\\
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            ViewState["SearchFor"] = txtSearch.Text.Replace("'", "''");
            AlertsDataSource.FilterExpression = "AlertName Like '%" + ViewState["SearchFor"].ToString() + "%'";
            AlertsDataSource.DataBind();
        }
        #endregion

        #region \\\\\ DGALERTS: PRE RENDER \\\\\
        protected void dgAlerts_PreRender(object sender, EventArgs e)
        {
            PopulateUserAlerts();
        }
        #endregion

        #region \\\\\ CHKUSERALERT: CLICKED \\\\\
        public void chkUserAlert_Clicked(Object sender, EventArgs e)
        {
            CheckBox oCheckBox = (CheckBox)sender;
            GridViewRow oRow = (GridViewRow)oCheckBox.NamingContainer;
            API.UserAlerts oUserAlert = new API.UserAlerts();
            bool alertToggled = oUserAlert.ToggleUserAlert(Session["CustomerMaintenance_UserName"].ToString(), Convert.ToInt32(dgAlerts.DataKeys[oRow.RowIndex].Value.ToString()));
            oUserAlert.Dispose();
            if (alertToggled)
                PopulateUserAlerts();
        }
        #endregion

        #region \\\\\ CHKALLUSERLOCATIONS: CLICKED \\\\\
        public void chkAllCompanyReports_Clicked(Object sender, EventArgs e)
        {
            //API.Company oCompany = new API.Company(Session["CustomerMaintenance_CompanyId"].ToString());
            //CheckBox oCheckBox = (CheckBox)sender;
            //API.CompanyReports oCompanyReport = new CompanyReports();
            //bool reportToggled = oCompanyReport.ToggleAllCompanyReports(oCompany.Name, oCheckBox.Checked);
            //if (reportToggled)
            //    PopulateUserLocations();
        }
        #endregion

        #region \\\\\ ALERTSDATASOURCE: SELECTING \\\\\
        protected void AlertsDataSource_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
        {
            if (ViewState["SearchFor"] != null)
                AlertsDataSource.FilterExpression = "AlertName Like '%" + ViewState["SearchFor"].ToString() + "%'";
        }
        #endregion

        protected override string RequiredRoleForView
        {
            get { return "CustomerMaintenance"; }
        }
    }
}
