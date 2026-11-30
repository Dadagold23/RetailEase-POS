using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.LocationMaintenance
{
    public partial class SurveysManagement : BasePage
    {
        public IList<SavedSurvey> SavedSurveys
        {
            get
            {
                object obj = ViewState["SavedSurveys"];
                if (obj == null)
                {
                    obj = new List<SavedSurvey>();
                }
                return (IList<SavedSurvey>)obj;
            }
            set { ViewState["SavedSurveys"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Common.API.Users.SetLastModule(User.Identity.Name, "LocationSavedSurveys");

                SavedSurveys = Common.API.LocationSurvey
                    .GetLocationSurveysByLocation(CurrentCompany.CompanyId, CurrentLocation.LocationId)
                    .Select(x => new SavedSurvey
                    {
                        SurveyId = x.SurveyId.ToString(),
                        SurveyName = x.SurveyName,
                        IsEnabled = x.IsEnabled,
                        //ActiveOnKiosk = x.ActiveOnKiosk,
                        ActiveOnKiosk = false,//Hide the kiosk option temporarily, until FST-842 release
                        ActiveOnMobile = x.ActiveOnMobile,
                        ActiveOnOnline = x.ActiveOnOnline
                    })
                    .ToList();
                grdSurveys.DataSource = SavedSurveys;
                grdSurveys.DataBind();
            }
        }

        protected override Permissions RequiredPermissionForView
        {
            get
            {
                return Permissions.LocationMaintenance_Access;
            }
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {
        }

        protected void grdSurveys_ItemCommand(object sender, GridCommandEventArgs e)
        {
            var currentSurveyId = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "Enable":
                    ImageButton btnEnableItem = (ImageButton)e.Item.FindControl("btnEnableItem");

                    if (btnEnableItem.AlternateText.ToLower() == "true")
                    {
                        SetSavedSurveyEnabled(currentSurveyId, false);
                    }
                    else
                    {
                        if (IsDataValid(currentSurveyId))
                        {
                            SetSavedSurveyEnabled(currentSurveyId, true);
                        }
                    }
                    break;

                case "Remove":
                    var currentSurvey = SavedSurveys.FirstOrDefault(x => x.SurveyId == currentSurveyId);
                    if (currentSurvey != null)
                    {
                        SavedSurveys.Remove(currentSurvey);
                    }
                    Common.API.LocationSurvey.DeleteLocationSurvey(CurrentCompany.CompanyId, currentSurveyId);
                    break;
                default:
                    break;
            }

            GridViewRebind();
        }

        protected void grdSurveys_PreRender(object sender, EventArgs e)
        {
            foreach (GridDataItem row in grdSurveys.Items)
            {
                ImageButton btnEnableItem = (ImageButton)row["EnableItem"].FindControl("btnEnableItem");
                ImageButton btnRemoveItem = (ImageButton)row["RemoveItem"].FindControl("btnRemoveItem");

                if (btnEnableItem != null)
                {
                    if (btnEnableItem.AlternateText.ToLower() == "true")
                    {
                        btnEnableItem.ImageUrl = "~/Images/enable.png";
                        btnEnableItem.ToolTip = "On";
                    }
                    else
                    {
                        btnEnableItem.ImageUrl = "~/Images/Disable.png";
                        btnEnableItem.ToolTip = "Off";
                    }
                }

                if (btnRemoveItem != null)
                {
                    btnRemoveItem.OnClientClick = "return confirm('Are you sure you want to delete this record?');";
                }
            }
        }

        protected void btnCreateSurvey_Click(object sender, EventArgs e)
        {
            Response.Redirect("CreateSurvey.aspx");
        }

        protected void EditSurvey(object sender, EventArgs e)
        {
            try
            {
                var link = sender as LinkButton;
                var surveyId = link.CommandArgument.ToString();
                Response.Redirect($"CreateSurvey.aspx?surveyId={surveyId}");
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnReturn_Click(object sender, EventArgs e)
        {
            Response.Redirect("RevenueCenter.aspx");
        }

        private void GridViewRebind()
        {
            grdSurveys.DataSource = SavedSurveys;
            grdSurveys.Rebind();
        }

        private void SetSavedSurveyEnabled(string surveyId, bool isEnabled)
        {
            foreach (SavedSurvey survey in SavedSurveys)
            {
                if (survey.SurveyId == surveyId)
                {
                    survey.IsEnabled = isEnabled;
                    break;
                }
            }
            Common.API.LocationSurvey.UpdateLocationSurveyStatus(CurrentCompany.CompanyId, CurrentUser.UserId, surveyId, isEnabled);
        }

        private bool IsDataValid(string surveyIdString)
        {
            bool hasValidationError = false;
            var selectedSurveyId = new Guid(surveyIdString);
            var allSurveysInDB = Common.API.LocationSurvey
                .GetLocationSurveysByLocation(CurrentCompany.CompanyId, CurrentLocation.LocationId);

            var selectedSurvey = allSurveysInDB.Single(x => x.SurveyId == selectedSurveyId);

            if (!selectedSurvey.ActiveOnKiosk
                    && !selectedSurvey.ActiveOnOnline
                    && !selectedSurvey.ActiveOnMobile)
            {
                hasValidationError = true;
                AddNotificationError($"'{selectedSurvey.SurveyName}' must be active on at least one device.");
            }
            else
            {
                var activeOnKioskSurvey = allSurveysInDB.FirstOrDefault(x => x.ActiveOnKiosk && x.IsEnabled && x.SurveyId != selectedSurveyId);
                if (selectedSurvey.ActiveOnKiosk && activeOnKioskSurvey != null)
                {
                    hasValidationError = true;
                    AddNotificationError($"'{selectedSurvey.SurveyName}' cannot be enabled. '{activeOnKioskSurvey.SurveyName}' is currently enabled for Kiosk.");
                }

                var activeOnOnlineSurvey = allSurveysInDB.FirstOrDefault(x => x.ActiveOnOnline && x.IsEnabled && x.SurveyId != selectedSurveyId);
                if (selectedSurvey.ActiveOnOnline && activeOnOnlineSurvey != null)
                {
                    hasValidationError = true;
                    AddNotificationError($"'{selectedSurvey.SurveyName}' cannot be enabled. '{activeOnOnlineSurvey.SurveyName}' is currently enabled for Online Ordering.");
                }

                var activeOnMobileSurvey = allSurveysInDB.FirstOrDefault(x => x.ActiveOnMobile && x.IsEnabled && x.SurveyId != selectedSurveyId);
                if (selectedSurvey.ActiveOnMobile && activeOnMobileSurvey != null)
                {
                    hasValidationError = true;
                    AddNotificationError($"'{selectedSurvey.SurveyName}' cannot be enabled. '{activeOnMobileSurvey.SurveyName}' is currently enabled for Mobile.");
                }
            }

            if (!GetSurveyQuestionsFromXml(selectedSurvey.QuestionsForRatingXml).Any(x => !string.IsNullOrWhiteSpace(x.SurveyQuestionTitle))
                && !GetSurveyQuestionsFromXml(selectedSurvey.QuestionsForFreeFormXml).Any(x => !string.IsNullOrWhiteSpace(x.SurveyQuestionTitle)))
            {
                hasValidationError = true;
                AddNotificationError($"Please add at least one survey question to '{selectedSurvey.SurveyName}'.");
            }

            return !hasValidationError;
        }

        private List<SurveyQuestion> GetSurveyQuestionsFromXml(string questionsXml)
        {
            if (string.IsNullOrWhiteSpace(questionsXml))
            {
                return new List<SurveyQuestion>();
            }

            var menuElements = XDocument.Load(new StringReader(questionsXml));
            var questions = (from el in menuElements.Root.Elements("QUESTION")
                             select new SurveyQuestion
                             {
                                 SurveyQuestionNumber = (string)el.Attribute("questionnumber"),
                                 SurveyQuestionTitle = (string)el.Attribute("questiontitle")
                             }).ToList();
            return questions;
        }
    }

    [Serializable]
    public class SavedSurvey
    {
        private const string GUID_ZERO = "00000000-0000-0000-0000-000000000000";
        public SavedSurvey()
        {
            SurveyId = GUID_ZERO;
        }

        public bool IsNew()
        {
            return SurveyId == GUID_ZERO;
        }

        public string SurveyNumber { get; set; }

        public string SurveyId { get; set; }

        public string SurveyName { get; set; }

        public bool IsEnabled { get; set; }

        public bool ActiveOnKiosk { get; set; }

        public bool ActiveOnOnline { get; set; }

        public bool ActiveOnMobile { get; set; }

        public string ActiveOn
        {
            get
            {
                var result = string.Empty;
                if (ActiveOnKiosk)
                {
                    result = "Kiosk";
                }

                if (ActiveOnOnline)
                {
                    if (string.IsNullOrEmpty(result))
                    {
                        result = "Online Ordering";
                    }
                    else
                    {
                        result = "Kiosk - Online Ordering";
                    }
                }

                if (ActiveOnMobile)
                {
                    if (string.IsNullOrEmpty(result))
                    {
                        result = "Mobile";
                    }
                    else
                    {
                        result = $"{result} - Mobile";
                    }
                }

                return result;
            }
        }
    }

    [Serializable]
    public class CreateEditSurvey : SavedSurvey
    {
        public CreateEditSurvey()
        {
            IsEnabled = false;
            ActiveOnKiosk = false;
            ActiveOnMobile = false;
            ActiveOnOnline = false;
            SurveyQuestionForRating = new List<SurveyQuestion>();
            SurveyQuestionForFreeForm = new List<SurveyQuestion>();
        }

        public List<SurveyQuestion> SurveyQuestionForRating { get; set; }
        public List<SurveyQuestion> SurveyQuestionForFreeForm { get; set; }
    }

    [Serializable]
    public class SurveyQuestion
    {
        public string SurveyQuestionNumber { get; set; }

        public string SurveyQuestionTitle { get; set; }
    }
}