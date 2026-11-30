using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway.Web.NextepForms
{
    public partial class SupportRequest : BasePage
    {
        private List<string> _productTypes = new List<string>
        {
            "Kiosk",
            "POS",
            "Online Ordering",
            "Menu Board",
            "Drive Thru",
            "Back of House"
        };
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblLocation.Text = RevenueCenterLabeltext + ":";

                PopulateControls();
            }
        }

        private void PopulateControls()
        {
            foreach (var item in _productTypes)
            {
                ddlProductType.Items.Add(item);
            }
            ddlProductType.Items.Insert(0, new ListItem("Select a Product Type", "-1"));

            UserLocations.BindLocationDropdown(ddlLocation, CompanyId);

            if (ddlLocation.Items.Count != 1)
            {
                ddlLocation.Items.Insert(0, new ListItem("Select a " + RevenueCenterLabeltext, "-1"));
            }

            txtFirstName.Text = CurrentUser.FirstName;
            txtLastName.Text = CurrentUser.LastName;
            txtPhoneNumber.Text = CurrentUser.Phone;
            txtEmail.Text = CurrentUser.LoweredUserName;
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Support_Access; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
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

                ThreadPool.QueueUserWorkItem(obj => SendSupportRequestEmail());

                pnlEditor.Visible = false;
                pnlSuccess.Visible = true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private void SendSupportRequestEmail()
        {
            try
            {
                var revenueCenter = ddlLocation.SelectedItem.Text;
                var productType = ddlProductType.SelectedItem.Text;
                var description = txtDescription.Text;
                var firstName = txtFirstName.Text;
                var lastName = txtLastName.Text;
                var phoneNumber = txtPhoneNumber.Text;
                var email = txtEmail.Text;

                string emailTemplate = EmailTemplateManager.GetTemplate(EmailTemplate.SupportRequest).ToString();
                emailTemplate = emailTemplate.Replace("[REVENUECENTER]", revenueCenter);
                emailTemplate = emailTemplate.Replace("[PRODUCTTYPE]", productType);
                emailTemplate = emailTemplate.Replace("[DESCRIPTION]", description);
                emailTemplate = emailTemplate.Replace("[FIRSTNAME]", firstName);
                emailTemplate = emailTemplate.Replace("[LASTNAME]", lastName);
                emailTemplate = emailTemplate.Replace("[PHONENUMBER]", phoneNumber);
                emailTemplate = emailTemplate.Replace("[EMAIL]", email);

                string nextepSupportEmail = string.IsNullOrEmpty(ConfigurationManager.AppSettings["nextepSupportEmail"]?.ToString())
                    ? "nextepsupport@globalpay.com"
                    : ConfigurationManager.AppSettings["nextepSupportEmail"].ToString();

                Email.SendEmail("noreply@nextepsystems.com", nextepSupportEmail, "Support Request from Nextep", emailTemplate);

                Logger.Publish(Log.LogLevel.Informational, $"Support Request from Nextep. user name: {firstName} {lastName}, revenue center: {revenueCenter}, product type: {productType}, and description: {description}");
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, $"SendSupportRequestEmail Failed: {ex}");
            }
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            ClearControls();

            pnlEditor.Visible = true;
            pnlSuccess.Visible = false;
        }

        private void ClearControls()
        {
            ddlLocation.SelectedIndex = 0;
            ddlProductType.SelectedIndex = 0;
            txtDescription.Text = string.Empty;
        }
    }
}