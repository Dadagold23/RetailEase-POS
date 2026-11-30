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
using System.Net.Mail;

namespace NEXTEP.Gateway.Web.Supplies
{
    public partial class Default : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            StateProvinceDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

            if (!IsPostBack)
            {
                lblLocation.Text = RevenueCenterLabeltext + ":";

                PopulateControls();

                if (Request.QueryString["seq"] != null)
                {
                    btnBack.Visible = true;
                    ViewState["seq"] = Request.QueryString["seq"];
                    ViewState["cat"] = Request.QueryString["cat"];
                }
                else
                {
                    btnBack.Visible = false;
                    
                }
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("../Support/Default.aspx?seq=" + (ViewState["seq"] ?? "").ToString() + "&cat=" + (ViewState["cat"] ?? "0").ToString());
        }


        private void PopulateControls()
        {
            for (int i = 1; i <= 100; i++)
            {
                ddlCases.Items.Add(i.ToString());
            }
            Common.API.Users user = (Common.API.Users)Session["User"];

            ddlLocationStateProvince.DataBind();
            ddlLocationStateProvince.Items.Insert(0, new ListItem("Select a State", "-1"));

            Common.API.UserLocations.BindLocationDropdown(ddlLocation, base.CompanyId);

            if (ddlLocation.Items.Count != 1)
            {
                ddlLocation.Items.Insert(0, new ListItem("Select a " + RevenueCenterLabeltext, "-1"));
            }
            else
            {
                PopulateLocationData();
            }
            txtFirstName.Text = CurrentUser.FirstName;
            txtLastName.Text = CurrentUser.LastName;
            txtPhoneNumber.Text = CurrentUser.Phone;
            txtEmail.Text = CurrentUser.LoweredUserName;

        }



        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Supplies_Access; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {

        }

        protected void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                Validate();

                if (!Page.IsValid)
                {
                    return;
                }

                //save the record away and send the email.
                Common.API.PaperSupply paperSupply = new NEXTEP.Gateway.Common.API.PaperSupply();



                paperSupply.Location = Common.API.Locations.GetLocation(ddlLocation.SelectedValue);
                paperSupply.LocationAddress1= txtLocationAddressLine1.Text;
                paperSupply.LocationAddress2 = txtLocationAddressLine2.Text;
                paperSupply.LocationCity = txtLocationCity.Text;
                paperSupply.LocationPostalCode = txtLocationPostalCode.Text;
                paperSupply.LocationState = ddlLocationStateProvince.SelectedItem.Value;
                paperSupply.NumberOfCases = int.Parse(ddlCases.SelectedItem.Text);
                paperSupply.PaperType = NEXTEP.Gateway.Common.API.PaperSupply.PaperTypes.Standard;
                paperSupply.PONumber = txtPO.Text;
                paperSupply.Comments = this.txtComments.Text;
                paperSupply.IsExpressShipping = this.chkExpressShipping.Checked;
                paperSupply.FirstName = this.txtFirstName.Text ;
                paperSupply.LastName = this.txtLastName.Text ;
                paperSupply.PhoneNumber = this.txtPhoneNumber.Text;
                paperSupply.Email = this.txtEmail.Text;

                if (paperSupply.Create())
                {
                    paperSupply.EmailOrder( base.CurrentUser);
                }

              
                pnlEditor.Visible = false;
                pnlSuccess.Visible = true;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

      

        protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateLocationData();
        }


        private void PopulateLocationData()
        {
            if (ddlLocation.SelectedValue != "-1")
            {
                //on location change, load up the location and fill the address data if it exists.
               Common.API.Locations loc = new NEXTEP.Gateway.Common.API.Locations(ddlLocation.SelectedValue);

                txtLocationAddressLine1.Text = loc.AddressLine1;
                txtLocationAddressLine2.Text = loc.AddressLine2;
                txtLocationCity.Text = loc.City;
                ddlLocationStateProvince.SelectedIndex = 0;
                ListItem stateProvince = ddlLocationStateProvince.Items.FindByValue(loc.State);
                if (stateProvince != null)
                    ddlLocationStateProvince.SelectedValue = stateProvince.Value;

                txtLocationPostalCode.Text = loc.PostalCode;
            }
            else
            {
                txtLocationAddressLine1.Text = string.Empty;
                txtLocationAddressLine2.Text = string.Empty;
                txtLocationCity.Text = string.Empty;
                ddlLocationStateProvince.SelectedIndex = 0;
                txtLocationPostalCode.Text = string.Empty;
            }
        }


        private void ClearControls()
        {
            txtLocationAddressLine1.Text = string.Empty;
            txtLocationAddressLine2.Text = string.Empty;
            txtLocationCity.Text = string.Empty;
            ddlLocationStateProvince.SelectedIndex = 0;
            ddlLocation.SelectedIndex = 0;
            ddlCases.SelectedIndex = 0;
            txtLocationPostalCode.Text = string.Empty;
            chkExpressShipping.Checked = false;

            if (ddlLocation.Items.Count == 1)
            {
                PopulateLocationData();
            }
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            ClearControls();


            pnlEditor.Visible = true;
            pnlSuccess.Visible = false;
        }
    }
}
