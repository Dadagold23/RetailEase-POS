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

namespace NEXTEP.Gateway.Web.Account
{
    public partial class SoftwareLicensing : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                
                if (!IsPostBack)
                {
                    BindLocations();
                }
                if (!IsPostBack)
                {
                    //< asp:Label ID = "lblWarning" runat = "server" Text = "Software maintenance will soon expire or has expired for the location(s) below. Please contact NEXTEP for more information" CssClass = "toolbarText" ></ asp:Label >

                    //                                   < asp:Label ID = "lblGood" runat = "server" Text = "Software maintenance is up to date for all listed locations." CssClass = "toolbarText" ></ asp:Label >
                    lblWarning.Text = $"Software maintenance will soon expire or has expired for the {RevenueCenterLabeltext}(s) below. Please contact NEXTEP for more information";
                    lblGood.Text = $"Software maintenance is up to date for all listed {RevenueCenterLabeltextPlural}.";
                    dgLocations.EmptyDataText = $"No {RevenueCenterLabeltextPlural} Found!";
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }


        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                if (base.CurrentUser.AreLocationsExpiring)
                {
                    //show message that locatoins are expiring
                    lblWarning.Visible = true;
                    lblGood.Visible = false;
                }
                else
                {
                    //show the all good message
                    lblWarning.Visible = false;
                    lblGood.Visible = true;
                }
            }
        }

        private void BindLocations()
        {
            dgLocations.DataSource =Common.API.Users.GetAllUserLocations(base.CurrentUser.UserId);
            dgLocations.DataBind();
        }

        
        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.None; }
        }


        protected string GetExipirationDate(object obj)
        {
            if (obj == null || obj == DBNull.Value)
            {
                return "";
            }

            DateTime date = DateTime.Parse(obj.ToString());

            
            if (DateTime.Now > date)
            {
                return "Expired on " + date.ToShortDateString();
            }
            else if (DateTime.Now.AddDays(NEXTEP.Gateway.Properties.Settings.Default.Location_Support_Expiration_Days) > date)
            {
                return date.ToShortDateString();
            }
            else
            {
                return date.ToShortDateString();
            }
        }


        protected string GetExipirationCss(object obj)
        {
            if (obj == null || obj == DBNull.Value)
            {
                return "rowData";
            }

            DateTime date = DateTime.Parse(obj.ToString());


            if (DateTime.Now > date)
            {
                return "rowDataAlert";
            }
            else if (DateTime.Now.AddDays(NEXTEP.Gateway.Properties.Settings.Default.Location_Support_Expiration_Days) > date)
            {
                return "rowDataAlert";
            }
            else
            {
                return "rowData";
            }
        }

        protected void dgLocations_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {

        }

        protected void dgLocations_PageIndexChanged(object sender, EventArgs e)
        {

        }





        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
         
        }
    }
}
