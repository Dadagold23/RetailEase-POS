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

namespace NEXTEP.Gateway.WebControls
{
    public delegate void CompanySelectedEvent(string companyId);

    public partial class CompanyDropdown : BaseUserControl
    {
        /// <summary>
        /// Risen when the company changes. Handle this to populate locations, etc.
        /// </summary>
        public event CompanySelectedEvent CompanySelected;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (BasePage.CurrentUser.HasCustomerMaintenanceAccess())
                {
                    this.Visible = BasePage.CurrentUser.HasCustomerMaintenanceAccess();
                }
                else
                {
                    this.Visible = false;
                }
               
                btnSelect.Attributes.Add("style", "visibility:hidden;position:absolute;top:1; left:1");
            }
            else
            {
                if (Request.Form.HasKeys() && Request.Form["__EVENTTARGET"] != null && Request.Form["__EVENTTARGET"] == btnSelect.ClientID)
                {
                    if (CurrentCompany != null && CurrentCompany.Name != txtCompany.Text)
                    {
                        DoClick();
                    }
                }
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            //don't allow changing if the page doesn't support it! 
            txtCompany.Enabled = base.BasePage.AllowCompanyChange;
            btnSelect.Enabled = base.BasePage.AllowCompanyChange;
           // imgEditNotes.Enabled = base.BasePage.AllowCompanyChange;

            if (this.Visible && !base.BasePage.AllowCompanyChange)
            {
                this.Visible = base.BasePage.ShowCompanyChange;
            }

           
            // Only render if it is visible.
            if (this.Visible)
            {
                if (CurrentCompany != null)
                {
                    txtCompany.Text = CurrentCompany.Name;
                }
                Page.ClientScript.RegisterStartupScript(this.GetType(), "CompanyDropDown.btSelect", "var _cdd_btnSelectId ='" + btnSelect.ClientID + "'; var _cdd_companyId='" + txtCompany.ClientID + "'; CompanyDropDown_SaveCurrent();", true);
            }


        }

        protected void DoClick()
        {
            try
            {
                //don't allow posting a different company if this control isn't enabled.
                if (!this.Visible)
                {
                    return;
                }


                if (txtCompany.Text.Length > 0)
                {
                    NEXTEP.Gateway.WebServices.AutoComplete ac = new NEXTEP.Gateway.WebServices.AutoComplete();
                    string[] results = ac.GetCompanies(txtCompany.Text, 1);
                    if (results != null && results.Length > 0)
                    {
                        txtCompany.Text = results[0];
                        Common.API.Company comp = Common.API.Company.GetCompanyByName(txtCompany.Text);
                        if (comp != null)
                        {
                            Session["CompanyId"] = comp.CompanyId;
                            ChangeCompany();
                        }
                        else
                        {
                            txtCompany.Text = CurrentCompany.Name;
                        }
                    }
                    else
                    {
                        txtCompany.Text = CurrentCompany.Name;
                    }
                }
                else
                {
                    txtCompany.Text = CurrentCompany.Name;
                }

                if (!Common.Utilities.URLHelper.IsMobile(Request))
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "CompanyDropDown.txtCompany", "CompanyDropDown_SetFocus('" + txtCompany.ClientID + "');", true);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }


        protected void btnSelect_Click(object sender, EventArgs e)
        {
            DoClick();
        }

        private void ChangeCompany()
        {
            //txtCompany.Text = ddlCompanySelector.SelectedItem.Text;
            //Session["CompanyId"] = ddlCompanySelector.SelectedValue;
            CurrentUser.SetLastCompanyId(CompanyId);
            //Common.API.Users.SetLastCompanyId(Context.User.Identity.Name, CompanyId);

            if (this.Page is BasePage)
            {
                //revalidate if the company changed, done because of stupid rule when using NEX, etc
                ((BasePage)Page).ValidateRoleForView();
            }

            Session["MM_LocationSearch"] = null;
            if (CompanySelected != null)
            {
                CompanySelected(CompanyId);
            }

        }
    }
}
