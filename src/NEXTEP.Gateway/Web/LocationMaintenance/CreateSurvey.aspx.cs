using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.LocationMaintenance
{
    public partial class CreateSurvey : BasePage
    {
        public CreateEditSurvey CreateEditSurveyModel
        {
            get
            {
                object obj = ViewState["CreateEditSurvey"];
                if (obj == null)
                {
                    obj = new CreateEditSurvey();
                }
                return (CreateEditSurvey)obj;
            }
            set { ViewState["CreateEditSurvey"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CreateEditSurveyModel = new CreateEditSurvey();
                if (Request.QueryString["surveyId"] != null)
                {
                    // Edit Survey
                    var surveyId = Request.QueryString["surveyId"].ToString();
                    var currentSurvey = Common.API.LocationSurvey.GetLocationSurveyBySurveyId(CurrentCompany.CompanyId, surveyId);
                    SetCreateEditSurveyModel(surveyId, currentSurvey);

                    lblCreateSurvey.Text = "Edit Survey";
                    MasterPage.SetCurrentSiteMapNodeTitle("Edit Survey");
                }
                else
                {
                    MasterPage.SetCurrentSiteMapNodeTitle("Create Survey");
                }

                InitControls();
            }

            // Add confirmations to breadcrumb.
            SiteMapPath oSiteMapPath = (SiteMapPath)this.Master.FindControl("SiteMapPath");
            int i = 0;
            while (i < 5)
            {
                SiteMapNodeItem oBreadCrumb = (SiteMapNodeItem)oSiteMapPath.Controls[i];
                if (i == 2)
                {
                    oBreadCrumb.Attributes.Add("onclick", "return confirm('Cancel changes and return to the main menu without saving?');");
                }
                else
                {
                    oBreadCrumb.Attributes.Add("onclick", "return confirm('Cancel changes and return to the surveys page without saving?');");
                }

                i += 2;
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

        protected void grdRating_OnRowDrop(object sender, GridDragDropEventArgs e)
        {
            if (e.DestDataItem == null)
            {
                return;
            }

            RetrievePageDataForRating();
            List<SurveyQuestion> tmpSurveys = CreateEditSurveyModel.SurveyQuestionForRating;
            SurveyQuestion survey = GetSurveyQuestionByNumber(tmpSurveys, (string)e.DestDataItem.GetDataKeyValue("SurveyQuestionNumber"));
            int destinationIndex = tmpSurveys.IndexOf(survey);

            if (e.DropPosition == GridItemDropPosition.Above && e.DestDataItem.ItemIndex > e.DraggedItems[0].ItemIndex)
            {
                destinationIndex -= 1;
            }
            if (e.DropPosition == GridItemDropPosition.Below && e.DestDataItem.ItemIndex < e.DraggedItems[0].ItemIndex)
            {
                destinationIndex += 1;
            }

            List<SurveyQuestion> surveysToMove = new List<SurveyQuestion>();
            foreach (GridDataItem draggedItem in e.DraggedItems)
            {
                SurveyQuestion tmpOrder = GetSurveyQuestionByNumber(tmpSurveys, (string)draggedItem.GetDataKeyValue("SurveyQuestionNumber"));
                if (tmpOrder != null)
                {
                    surveysToMove.Add(tmpOrder);
                }
            }

            foreach (SurveyQuestion surveyToMove in surveysToMove)
            {
                tmpSurveys.Remove(surveyToMove);
                tmpSurveys.Insert(destinationIndex, surveyToMove);
            }

            for (int i = 0; i < tmpSurveys.Count; i++)
            {
                tmpSurveys[i].SurveyQuestionNumber = (i + 1).ToString();
            }

            CreateEditSurveyModel.SurveyQuestionForRating = tmpSurveys;
            GridViewRatingRebind();
        }

        protected void grdRating_ItemCommand(object sender, GridCommandEventArgs e)
        {
            var currentQuestionNumber = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "Remove":
                    RetrievePageDataForRating();
                    var currentQuestion = CreateEditSurveyModel.SurveyQuestionForRating
                        .FirstOrDefault(x => x.SurveyQuestionNumber == currentQuestionNumber);
                    if (currentQuestion != null)
                    {
                        CreateEditSurveyModel.SurveyQuestionForRating.Remove(currentQuestion);
                        ReOrderSurveyQuestionsForRating();
                        SetAddRatingButtonStatus();
                    }
                    break;
                default:
                    break;
            }

            GridViewRatingRebind();
        }

        protected void grdFreeForm_OnRowDrop(object sender, GridDragDropEventArgs e)
        {
            if (e.DestDataItem == null)
            {
                return;
            }

            RetrievePageDataForFreeForm();
            List<SurveyQuestion> tmpSurveys = CreateEditSurveyModel.SurveyQuestionForFreeForm;
            SurveyQuestion survey = GetSurveyQuestionByNumber(tmpSurveys, (string)e.DestDataItem.GetDataKeyValue("SurveyQuestionNumber"));
            int destinationIndex = tmpSurveys.IndexOf(survey);

            if (e.DropPosition == GridItemDropPosition.Above && e.DestDataItem.ItemIndex > e.DraggedItems[0].ItemIndex)
            {
                destinationIndex -= 1;
            }
            if (e.DropPosition == GridItemDropPosition.Below && e.DestDataItem.ItemIndex < e.DraggedItems[0].ItemIndex)
            {
                destinationIndex += 1;
            }

            List<SurveyQuestion> surveysToMove = new List<SurveyQuestion>();
            foreach (GridDataItem draggedItem in e.DraggedItems)
            {
                SurveyQuestion tmpOrder = GetSurveyQuestionByNumber(tmpSurveys, (string)draggedItem.GetDataKeyValue("SurveyQuestionNumber"));
                if (tmpOrder != null)
                {
                    surveysToMove.Add(tmpOrder);
                }
            }

            foreach (SurveyQuestion surveyToMove in surveysToMove)
            {
                tmpSurveys.Remove(surveyToMove);
                tmpSurveys.Insert(destinationIndex, surveyToMove);
            }

            for (int i = 0; i < tmpSurveys.Count; i++)
            {
                tmpSurveys[i].SurveyQuestionNumber = (i + 1).ToString();
            }

            CreateEditSurveyModel.SurveyQuestionForFreeForm = tmpSurveys;
            GridViewFreeFormRebind();
        }

        protected void grdFreeForm_ItemCommand(object sender, GridCommandEventArgs e)
        {
            var currentQuestionNumber = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "Remove":
                    RetrievePageDataForFreeForm();
                    var currentQuestion = CreateEditSurveyModel.SurveyQuestionForFreeForm
                        .FirstOrDefault(x => x.SurveyQuestionNumber == currentQuestionNumber);
                    if (currentQuestion != null)
                    {
                        CreateEditSurveyModel.SurveyQuestionForFreeForm.Remove(currentQuestion);
                        ReOrderSurveyQuestionsForFreeForm();
                        SetAddFreeFormButtonStatus();
                    }
                    break;
                default:
                    break;
            }

            GridViewFreeFormRebind();
        }

        protected void grdFreeForm_PreRender(object sender, EventArgs e)
        {
            grdFreeForm.CssClass = grdFreeForm.Items.Count == 0 ? "" : "margin-top30";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!IsDataValid())
            {
                return;
            }

            var locationSurvey = new Common.API.LocationSurvey
            {
                LocationId = new Guid(CurrentLocation.LocationId),
                SurveyId = new Guid(CreateEditSurveyModel.SurveyId),
                SurveyName = CreateEditSurveyModel.SurveyName,
                IsEnabled = CreateEditSurveyModel.IsEnabled,
                ActiveOnKiosk = CreateEditSurveyModel.ActiveOnKiosk,
                ActiveOnMobile = CreateEditSurveyModel.ActiveOnMobile,
                ActiveOnOnline = CreateEditSurveyModel.ActiveOnOnline,
                QuestionsForRatingXml = GetSurveyQuestionsXml(CreateEditSurveyModel.SurveyQuestionForRating),
                QuestionsForFreeFormXml = GetSurveyQuestionsXml(CreateEditSurveyModel.SurveyQuestionForFreeForm),
                SaveDate = DateTime.UtcNow,
                UserId = new Guid(CurrentUser.UserId)
            };

            if (CreateEditSurveyModel.IsNew()
                ? locationSurvey.CreateLocationSurvey(CurrentCompany.CompanyId)
                : locationSurvey.UpdateLocationSurvey(CurrentCompany.CompanyId))
            {
                Response.Redirect("SurveysManagement.aspx");
            }
        }

        protected void btnReturn_Click(object sender, EventArgs e)
        {
            Response.Redirect("SurveysManagement.aspx");
        }

        protected void btnAddRating_Click(object sender, EventArgs e)
        {
            RetrievePageDataForRating();
            var ratingCount = CreateEditSurveyModel.SurveyQuestionForRating.Count;
            if (ratingCount < 5)
            {
                CreateEditSurveyModel.SurveyQuestionForRating.Add(
                    new SurveyQuestion
                    {
                        SurveyQuestionNumber = (ratingCount + 1).ToString()
                    });

                grdRating.DataSource = CreateEditSurveyModel.SurveyQuestionForRating;
                grdRating.Rebind();
            }
            SetAddRatingButtonStatus();
        }

        protected void btnEnableItem_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (btnEnableItem.AlternateText.ToLower() == "true")
            {
                btnEnableItem.AlternateText = false.ToString();
                btnEnableItem.ImageUrl = "~/Images/Disable.png";
                btnEnableItem.ToolTip = "Off";
            }
            else
            {
                btnEnableItem.AlternateText = true.ToString();
                btnEnableItem.ImageUrl = "~/Images/enable.png";
                btnEnableItem.ToolTip = "On";
            }
        }

        protected void btnAddFreeForm_Click(object sender, EventArgs e)
        {
            RetrievePageDataForFreeForm();
            var freeFormCount = CreateEditSurveyModel.SurveyQuestionForFreeForm.Count;
            if (freeFormCount < 5)
            {
                CreateEditSurveyModel.SurveyQuestionForFreeForm.Add(
                    new SurveyQuestion
                    {
                        SurveyQuestionNumber = (freeFormCount + 1).ToString()
                    });

                grdFreeForm.DataSource = CreateEditSurveyModel.SurveyQuestionForFreeForm;
                grdFreeForm.Rebind();
            }
            SetAddFreeFormButtonStatus();
        }

        private void SetCreateEditSurveyModel(string surveyId, Common.API.LocationSurvey currentSurvey)
        {
            CreateEditSurveyModel.SurveyId = surveyId;
            CreateEditSurveyModel.SurveyName = currentSurvey.SurveyName;
            CreateEditSurveyModel.IsEnabled = currentSurvey.IsEnabled;
            //CreateEditSurveyModel.ActiveOnKiosk = currentSurvey.ActiveOnKiosk;
            CreateEditSurveyModel.ActiveOnKiosk = false;  //Hide the kiosk option temporarily, until FST-842 release
            CreateEditSurveyModel.ActiveOnMobile = currentSurvey.ActiveOnMobile;
            CreateEditSurveyModel.ActiveOnOnline = currentSurvey.ActiveOnOnline;
            CreateEditSurveyModel.SurveyQuestionForRating = GetSurveyQuestionsFromXml(currentSurvey.QuestionsForRatingXml);
            CreateEditSurveyModel.SurveyQuestionForFreeForm = GetSurveyQuestionsFromXml(currentSurvey.QuestionsForFreeFormXml);
        }

        private void InitControls()
        {
            grdRating.DataSource = CreateEditSurveyModel.SurveyQuestionForRating;
            grdRating.DataBind();

            grdFreeForm.DataSource = CreateEditSurveyModel.SurveyQuestionForFreeForm;
            grdFreeForm.DataBind();

            txtSurveyTitle.Text = CreateEditSurveyModel.SurveyName;
            chkKiosk.Visible = false; //Hide the kiosk option temporarily, until FST-842 release
            chkKiosk.Checked = CreateEditSurveyModel.ActiveOnKiosk;
            chkMobile.Checked = CreateEditSurveyModel.ActiveOnMobile;
            chkOnline.Checked = CreateEditSurveyModel.ActiveOnOnline;

            if (CreateEditSurveyModel.IsEnabled)
            {
                btnEnableItem.AlternateText = true.ToString();
                btnEnableItem.ImageUrl = "~/Images/enable.png";
                btnEnableItem.ToolTip = "On";
            }
            else
            {
                btnEnableItem.AlternateText = false.ToString();
                btnEnableItem.ImageUrl = "~/Images/Disable.png";
                btnEnableItem.ToolTip = "Off";
            }

            SetAddRatingButtonStatus();
            SetAddFreeFormButtonStatus();
        }

        private bool IsDataValid()
        {
            bool hasValidationError = false;
            RetrievePageData();
            var surveyModel = CreateEditSurveyModel;
            var surveyId = new Guid(surveyModel.SurveyId);

            if (string.IsNullOrWhiteSpace(surveyModel.SurveyName))
            {
                hasValidationError = true;
                AddNotificationError("Please enter a title for your survey and click save.");
            }

            var allSurveysInDB = Common.API.LocationSurvey
                .GetLocationSurveysByLocation(CurrentCompany.CompanyId, CurrentLocation.LocationId);
            if (allSurveysInDB.Any(x => x.SurveyName == surveyModel.SurveyName
                && x.SurveyId != surveyId))
            {
                hasValidationError = true;
                AddNotificationError("Please choose a unique survey title.");
            }

            if (surveyModel.IsEnabled)
            {
                if (!surveyModel.ActiveOnKiosk
                    && !surveyModel.ActiveOnOnline
                    && !surveyModel.ActiveOnMobile)
                {
                    hasValidationError = true;
                    AddNotificationError("Survey must be active on at least one device.");
                }
                else
                {
                    var activeOnKioskSurvey = allSurveysInDB.FirstOrDefault(x => x.ActiveOnKiosk && x.IsEnabled && x.SurveyId != surveyId);
                    if (surveyModel.ActiveOnKiosk && activeOnKioskSurvey != null)
                    {
                        hasValidationError = true;
                        AddNotificationError($"This survey cannot be enabled. '{activeOnKioskSurvey.SurveyName}' is currently enabled for Kiosk.");
                    }

                    var activeOnOnlineSurvey = allSurveysInDB.FirstOrDefault(x => x.ActiveOnOnline && x.IsEnabled && x.SurveyId != surveyId);
                    if (surveyModel.ActiveOnOnline && activeOnOnlineSurvey != null)
                    {
                        hasValidationError = true;
                        AddNotificationError($"This survey cannot be enabled. '{activeOnOnlineSurvey.SurveyName}' is currently enabled for Online Ordering.");
                    }

                    var activeOnMobileSurvey = allSurveysInDB.FirstOrDefault(x => x.ActiveOnMobile && x.IsEnabled && x.SurveyId != surveyId);
                    if (surveyModel.ActiveOnMobile && activeOnMobileSurvey != null)
                    {
                        hasValidationError = true;
                        AddNotificationError($"This survey cannot be enabled. '{activeOnMobileSurvey.SurveyName}' is currently enabled for Mobile.");
                    }
                }

                if (!surveyModel.SurveyQuestionForRating.Any(x => !string.IsNullOrWhiteSpace(x.SurveyQuestionTitle))
                    && !surveyModel.SurveyQuestionForFreeForm.Any(x => !string.IsNullOrWhiteSpace(x.SurveyQuestionTitle)))
                {
                    hasValidationError = true;
                    AddNotificationError("Please add at least one survey question.");
                }
            }

            return !hasValidationError;
        }

        private void RetrievePageData()
        {
            CreateEditSurveyModel.SurveyName = txtSurveyTitle.Text;
            CreateEditSurveyModel.ActiveOnKiosk = chkKiosk.Checked;
            CreateEditSurveyModel.ActiveOnOnline = chkOnline.Checked;
            CreateEditSurveyModel.ActiveOnMobile = chkMobile.Checked;
            CreateEditSurveyModel.IsEnabled = btnEnableItem.AlternateText.ToLower() == "true";

            RetrievePageDataForRating();
            RetrievePageDataForFreeForm();
        }

        private void RetrievePageDataForRating()
        {
            CreateEditSurveyModel.SurveyQuestionForRating.Clear();
            foreach (GridDataItem item in grdRating.Items)
            {
                var surveyQuestion = new SurveyQuestion();
                SetSurveyQuestion(item, surveyQuestion);

                CreateEditSurveyModel.SurveyQuestionForRating.Add(surveyQuestion);
            }
        }

        private void RetrievePageDataForFreeForm()
        {
            CreateEditSurveyModel.SurveyQuestionForFreeForm.Clear();
            foreach (GridDataItem item in grdFreeForm.Items)
            {
                var surveyQuestion = new SurveyQuestion();
                SetSurveyQuestion(item, surveyQuestion);

                CreateEditSurveyModel.SurveyQuestionForFreeForm.Add(surveyQuestion);
            }
        }

        private void SetSurveyQuestion(GridDataItem gridDataItem, SurveyQuestion surveyQuestion)
        {
            TextBox txtSurveyQuestionTitle = (TextBox)gridDataItem.FindControl("txtSurveyQuestionTitle");
            if (txtSurveyQuestionTitle != null)
            {
                surveyQuestion.SurveyQuestionTitle = txtSurveyQuestionTitle.Text;
            }

            HiddenField hfSurveyQuestionNumber = (HiddenField)gridDataItem.FindControl("hfSurveyQuestionNumber");
            if (hfSurveyQuestionNumber != null)
            {
                surveyQuestion.SurveyQuestionNumber = hfSurveyQuestionNumber.Value;
            }
        }

        private void GridViewRatingRebind()
        {
            grdRating.DataSource = CreateEditSurveyModel.SurveyQuestionForRating;
            grdRating.Rebind();
        }

        private void GridViewFreeFormRebind()
        {
            grdFreeForm.DataSource = CreateEditSurveyModel.SurveyQuestionForFreeForm;
            grdFreeForm.Rebind();
        }

        private SurveyQuestion GetSurveyQuestionByNumber(IEnumerable<SurveyQuestion> surveyQuestions, string surveyQuestionNumber)
        {
            foreach (SurveyQuestion survey in surveyQuestions)
            {
                if (survey.SurveyQuestionNumber == surveyQuestionNumber)
                {
                    return survey;
                }
            }
            return null;
        }

        private void ReOrderSurveyQuestionsForRating()
        {
            for (int i = 0; i < CreateEditSurveyModel.SurveyQuestionForRating.Count; i++)
            {
                CreateEditSurveyModel.SurveyQuestionForRating[i].SurveyQuestionNumber = (i + 1).ToString();
            }
        }

        private void ReOrderSurveyQuestionsForFreeForm()
        {
            for (int i = 0; i < CreateEditSurveyModel.SurveyQuestionForFreeForm.Count; i++)
            {
                CreateEditSurveyModel.SurveyQuestionForFreeForm[i].SurveyQuestionNumber = (i + 1).ToString();
            }
        }

        private void SetAddRatingButtonStatus()
        {
            btnAddRating.Enabled = CreateEditSurveyModel.SurveyQuestionForRating.Count < 5;
        }

        private void SetAddFreeFormButtonStatus()
        {
            btnAddFreeForm.Enabled = CreateEditSurveyModel.SurveyQuestionForFreeForm.Count < 5;
        }

        private string GetSurveyQuestionsXml(List<SurveyQuestion> surveyQuestions)
        {
            var imagesXmlDoc = new XmlDocument();
            var rootElement = imagesXmlDoc.CreateElement("QUESTIONS");
            imagesXmlDoc.AppendChild(rootElement);

            foreach (var item in surveyQuestions)
            {
                var tmpElement = imagesXmlDoc.CreateElement("QUESTION");
                tmpElement.SetAttribute("questionnumber", item.SurveyQuestionNumber);
                tmpElement.SetAttribute("questiontitle", item.SurveyQuestionTitle);
                rootElement.AppendChild(tmpElement);
            }
            return imagesXmlDoc.OuterXml;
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
}