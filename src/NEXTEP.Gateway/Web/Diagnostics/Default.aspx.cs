using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.Diagnostics
{
    public partial class Default : BasePage
    {
        bool _requireBind = false;

        public override bool AllowCompanyChange
        {
            get
            {
                return true;
            }
        }
       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Page.Request.QueryString["comp"] != null)
                {
                    Common.API.Company comp = Common.API.Company.GetCompanyFromCompanyIdentifier(Page.Request.QueryString["comp"]);
                    if (comp != null)
                    {
                        CompanyId = comp.CompanyId;
                    }

                    if (Page.Request.QueryString["loc"] != null)
                    {
                        Common.API.Locations loc = Common.API.Locations.GetLocation(comp.CompanyId, Page.Request.QueryString["loc"]);
                        if (loc != null)
                        {
                            LocationId = loc.LocationId;
                        }
                    }
                }

                SetParameters();
                BindDiagnostics();
                Common.API.Users.SetLastModule(User.Identity.Name, "Diagnostics");
                Session["diagnosticsStartDate"] = txtStartDate.Text;
                Session["diagnosticsEndDate"] = txtEndDate.Text;
                grdDiag.Rebind();
            }
            if (_requireBind)
            {
                DoBind();
            }
        }

        protected void grdDiag_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                if (CompanyId != null && CompanyId.Length > 0 && LocationId != null && LocationId.Length > 0 && CurrentUser != null)
                {

                    DataSet ds;
                    Guid userId = new Guid(CurrentUser.UserId);
                    Guid companyId = new Guid(CompanyId);
                    Guid locationId = new Guid(LocationId);
                    DateTime startDate = DateTime.Now.AddDays(-1);
                    DateTime endDate = DateTime.Now;

                    DateTime.TryParse(txtStartDate.Text, out startDate);
                    DateTime.TryParse(txtEndDate.Text, out endDate);

                    ds = Common.API.Diagnostics.GetDeviceDiagnosticSummaries(companyId, locationId, startDate, endDate);
                    grdDiag.DataSource = ds;
                }
                else
                {
                    _requireBind = true; //rebind on render because the comp or loc where not set.
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        
        private void DoBind()
        {
            grdDiag.Rebind();
        }

        public override void CompanyChanged()
        {
            DoBind();
        }

        public override void LocationChanged()
        {
            grdDiag.MasterTableView.ClearEditItems();
            grdDiag.Rebind();
        }

        private void SetParameters()
        {
            try
            {
                //set highest date
                validStartDate3.ValueToCompare = DateTime.Now.ToShortDateString();

                //set text
                if (txtStartDate.Text == String.Empty)
                    txtStartDate.Text = DateTime.Now.Subtract(TimeSpan.FromDays(6)).ToShortDateString();

                //set highest date
                validEndDate4.ValueToCompare = DateTime.Now.ToShortDateString();

                //set text
                if (txtEndDate.Text == String.Empty)
                    txtEndDate.Text = DateTime.Now.Subtract(TimeSpan.FromDays(0)).ToShortDateString();
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                //base.HandleError(ex);
            }
        }

        private void BindDiagnostics()
        {
            _requireBind = true;
        }

        protected void btnSelect_Click(object sender, EventArgs e)
        {
            grdDiag.MasterTableView.ClearEditItems();
            Session["diagnosticsStartDate"] = txtStartDate.Text;
            Session["diagnosticsEndDate"] = txtEndDate.Text;
            grdDiag.Rebind();
        }

        protected void dgDiagnostics_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            BindDiagnostics();
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Diagnostics_Access; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {

        }

    }
}
