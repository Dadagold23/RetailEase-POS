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
    public partial class TrainingRequest : BasePage
    {
        private const string EmptyPlaceHolder = "-";
        private List<string> _trainingSubjects = new List<string>
        {
            "Nextep",
            "Hardware",
            "Browser Ordering",
            "Mobile App"
        };

        private List<ListItem> _timeZones = new List<ListItem>
        {
            new ListItem("Eastern Time (ET)", "Eastern Standard Time"),
            new ListItem("Central Time (CT)", "Central Standard Time"),
            new ListItem("Mountain Time (MT)", "Mountain Standard Time"),
            new ListItem("Pacific Time (PT)", "Pacific Standard Time")
        };

        private List<string> _trainingTimes = new List<string>
        {
            "Morning",
            "Lunch",
            "Afternoon"
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblLocation.Text = RevenueCenterLabeltext + ":";

                PopulateControls();
                RegisterStartupScript();
            }
        }

        private void PopulateControls()
        {
            foreach (var item in _trainingSubjects)
            {
                ddlTrainingSubject.Items.Add(item);
            }
            ddlTrainingSubject.Items.Insert(0, new ListItem("Select a Training Subject", "-1"));

            foreach (var item in _trainingTimes)
            {
                ddlPreferredTrainingTime.Items.Add(item);
            }
            ddlPreferredTrainingTime.Items.Insert(0, new ListItem("Select Preferred Training Time", "-1"));

            foreach (var item in _timeZones)
            {
                ddlYourTimeZone.Items.Add(item);
            }
            ddlYourTimeZone.Items.Insert(0, new ListItem("Select Your Time Zone", "-1"));

            UserLocations.BindLocationDropdown(ddlLocation, CompanyId);

            if (ddlLocation.Items.Count != 1)
            {
                ddlLocation.Items.Insert(0, new ListItem("Select a " + RevenueCenterLabeltext, "-1"));
            }
            ddlLocation.SelectedValue = LocationId;
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.TrainingMaterials_Access; }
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

                ThreadPool.QueueUserWorkItem(obj => SendTrainingRequestEmails());

                pnlEditor.Visible = false;
                pnlSuccess.Visible = true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private void SendTrainingRequestEmails()
        {
            try
            {
                var revenueCenter = ddlLocation.SelectedItem.Text;
                var trainingSubject = ddlTrainingSubject.SelectedItem.Text;
                var timeZone = ddlYourTimeZone.SelectedItem.Text;
                var trainingTime = ddlPreferredTrainingTime.SelectedIndex != 0
                    ? ddlPreferredTrainingTime.SelectedItem.Text
                    : EmptyPlaceHolder;
                var comments = !string.IsNullOrWhiteSpace(txtComments.Text)
                    ? txtComments.Text
                    : EmptyPlaceHolder;
                var currentDate = DateTimeHelper.ConvertUTCToLocal(DateTime.UtcNow, ddlYourTimeZone.SelectedItem.Value).ToString("MMM dd, yyyy");

                // send email to nexteptraining@globalpay.com
                string emailTemplate = EmailTemplateManager.GetTemplate(EmailTemplate.TrainingRequest).ToString();
                emailTemplate = FillTrainingRequest(revenueCenter, trainingSubject, timeZone, trainingTime, comments, currentDate, emailTemplate);

                string nextepTrainingEmail = string.IsNullOrEmpty(ConfigurationManager.AppSettings["nextepTrainingEmail"]?.ToString())
                    ? "nexteptraining@globalpay.com"
                    : ConfigurationManager.AppSettings["nextepTrainingEmail"].ToString();

                Email.SendEmail("noreply@nextepsystems.com", nextepTrainingEmail, "Training Request from Nextep", emailTemplate);

                // send email to logged in user
                emailTemplate = EmailTemplateManager.GetTemplate(EmailTemplate.YourTrainingRequest).ToString();
                emailTemplate = emailTemplate.Replace("[FIRSTNAME]", CurrentUser.FirstName);
                emailTemplate = FillTrainingRequest(revenueCenter, trainingSubject, timeZone, trainingTime, comments, currentDate, emailTemplate);

                Email.SendEmail("noreply@nextepsystems.com", CurrentUser.LoweredUserName, "Your Training Request from Nextep", emailTemplate);

                Logger.Publish(Log.LogLevel.Informational, $"Training Request from Nextep. user name: {CurrentUser.FirstName} {CurrentUser.LastName}," +
                    $" revenue center: {revenueCenter}, training subject: {trainingSubject}, and time zone: {timeZone}," +
                    $" preferred training time: {trainingTime}, additional comments or requests: {comments}");
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, $"SendTrainingRequestEmails Failed: {ex}");
            }
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            ddlLocation.SelectedValue = LocationId;
            ddlPreferredTrainingTime.SelectedIndex = 0;
            ddlTrainingSubject.SelectedIndex = 0;
            ddlYourTimeZone.SelectedIndex = 0;
            txtComments.Text = string.Empty;

            pnlEditor.Visible = true;
            pnlSuccess.Visible = false;

            RegisterStartupScript();
        }

        private string FillTrainingRequest(string revenueCenter, string trainingSubject, string timeZone,
            string trainingTime, string comments, string currentDate, string emailTemplate)
        {
            emailTemplate = emailTemplate.Replace("[EMAILSENTDATE]", currentDate);
            emailTemplate = emailTemplate.Replace("[REVENUECENTER]", revenueCenter);
            emailTemplate = emailTemplate.Replace("[TIMEZONE]", timeZone);
            emailTemplate = emailTemplate.Replace("[TRAININGTIME]", trainingTime);
            emailTemplate = emailTemplate.Replace("[TRAININGSUBJECT]", trainingSubject);
            emailTemplate = emailTemplate.Replace("[COMMENTS]", comments);
            emailTemplate = emailTemplate.Replace("[NAME]", CurrentUser.FirstName);
            emailTemplate = emailTemplate.Replace("[EMAIL]", CurrentUser.LoweredUserName);
            emailTemplate = emailTemplate.Replace("[COMPANY]", CurrentUser.Company.Name);
            return emailTemplate;
        }

        private void RegisterStartupScript()
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "selectInit", "selectInit();", true);
        }
    }
}