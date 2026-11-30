using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.IO;
using System.Xml;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.Reporting
{
    public partial class ReportParameters : BasePage
    {
        public override bool ShowLocationChange
        {
            get
            {
                return false;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                HandlePanels();
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "startup",
                @"<script language='javascript'>DisableDataLabels();</script>");
            ClientScript.RegisterClientScriptBlock(this.GetType(), "DisableDataLabels",
                @"<script language='javascript'>
                    function DisableDataLabels()
                    {
                        var ddl = document.getElementById('ctl00_cph_LoginView_ddlFormats');
                        var chk = document.getElementById('ctl00_cph_LoginView_chkDataLabels');
                        if (chk != null)
                        {
                            if (ddl.value == 'Graph')
                                { chk.disabled = false; }
                            else
                                { chk.disabled = true; }
                        }
                    }
                  </script>");
        }

        private void HandlePanels()
        {
            tbScheduled.Visible = false;
            tbScheduling.Visible = false;
            trRunReportButtonRow.Visible = true;

            txtEmails.Text = base.CurrentUser.UserName;

            // Set title.
            lblReportParameters.Text = Session["reportName"].ToString();
            lblScheduledTitle.Text = Session["reportName"].ToString() + " - Scheduled";

            // Hide or show report menu if transaction database is available.
            pnlReportParameters.Visible = true;
            pnlError.Visible = false;

            // Bind report menu.
            bool parametersHandled = HandleParameters();
            if (!parametersHandled)
                lblError.Text = Errors.GetErrorCodeText(Server.MapPath("~/Errors.xml"), "102");

            // Hide or show report menu if transaction database is available.
            pnlReportParameters.Visible = parametersHandled;
            pnlError.Visible = !parametersHandled;

            BindScheduledReports();
        }

        private void BindScheduledReports()
        {
            DataSet ds = Common.API.Reports.GetScheduledReports(new Guid(UserId), Session["reportName"].ToString(), new Guid(CompanyId));

            dgScheduled.DataSource = ds;
            dgScheduled.DataBind();

            if (dgScheduled.Rows.Count <= 0)
            {
                pnlTabs.Visible = false;
            }
            else
            {
                pnlTabs.Visible = true;
            }
        }

        private bool HandleParameters()
        {
            try
            {
                Common.API.Reports reportData = new NEXTEP.Gateway.Common.API.Reports(base.CompanyId, Session["reportName"].ToString());

                CurrentSettings.Report = reportData;
                rowStartDate.Visible = reportData.UseDate;

                //if auto setting the end date, hide the end date cotrols. 
                if (reportData.DaysAfterStart != null && reportData.DaysAfterStart.Value > 0)
                {
                    rowEndDate.Visible = false;
                }
                else
                {
                    rowEndDate.Visible = reportData.UseDate;
                }

                ViewState["startvisible"] = rowStartDate.Visible;
                ViewState["endvisible"] = rowEndDate.Visible;

                string timeSetting = NEXTEP.Gateway.Common.API.Modules.GetSettingByCompanyId(base.CompanyId, "ReportTime");
                if (timeSetting == "true" || CurrentSettings.ReportName == "Button Tracking")
                {
                    rowStartTime.Visible = rowStartDate.Visible;
                    rowEndTime.Visible = rowEndDate.Visible;
                }
                else
                {
                    rowStartTime.Visible = false;
                    rowEndTime.Visible = false;
                }
                ddlStartTime.Items.Clear();
                ddlEndTime.Items.Clear();
                int hh = 12;
                int mm = 0;
                string halfOfTheDay = " AM";
                const string separator = ":";
                for (int th = 0; th < 24; th++)
                {
                    string shownHour = hh.ToString();
                    string valueHour = th.ToString();
                    if (shownHour.Length == 1) shownHour = " " + shownHour;
                    if (valueHour.Length == 1) valueHour = "0" + valueHour;
                    for (int u = 0; u < 4; u++)
                    {
                        string shownMins = u == 0 ? "0" + mm.ToString() : mm.ToString();
                        string shownTime = shownHour + separator + shownMins + halfOfTheDay;
                        string valueTime = valueHour + separator + shownMins + separator + "00";
                        ddlStartTime.Items.Add(new ListItem(shownTime, valueTime));
                        ddlEndTime.Items.Add(new ListItem(shownTime, valueTime));
                        mm += 15;
                    }
                    if (th == 11) halfOfTheDay = " PM";
                    hh = hh == 12 ? 1 : ++hh;
                    mm = 0;
                }
                hh--;
                ddlStartTime.Items.Add(new ListItem(hh.ToString() + separator + CurrentSettings.GetEndTimeDefault().Substring(3, 2) + halfOfTheDay, CurrentSettings.GetEndTimeDefault()));
                ddlEndTime.Items.Add(new ListItem(hh.ToString() + separator + CurrentSettings.GetEndTimeDefault().Substring(3, 2) + halfOfTheDay, CurrentSettings.GetEndTimeDefault()));
                ddlStartTime.SelectedValue = timeSetting == "true" ? CurrentSettings.StartTime : CurrentSettings.GetStartTimeDefault();
                ddlEndTime.SelectedValue = timeSetting == "true" ? CurrentSettings.EndTime : CurrentSettings.GetEndTimeDefault();

                rowLocation.Visible = reportData.UseLocation;
                rowLocations.Visible = reportData.UseLocations;
                rowFormat.Visible = true;
                rowDetails.Visible = reportData.UseDetails;
                rowDataLabels.Visible = reportData.UseDataLabels;
                rowItemClass.Visible = reportData.UseItemClass;
                rowInventoryClass.Visible = reportData.UseInventoryClass;

                icpItemClass.ReadOnly = true;


                if (reportData.UseUnits && Modules.GetDataBaseType(base.CompanyId) == Modules.DataBaseType.Deli)
                {
                    rowUnits.Visible = true;
                }
                else
                {
                    rowUnits.Visible = false;
                }

                try
                {
                    rowPLUStart.Visible = reportData.UsePLUInfo;
                    rowPLUEnd.Visible = reportData.UsePLUInfo;
                }
                catch
                {
                    rowPLUStart.Visible = false;
                    rowPLUEnd.Visible = false;
                }

                // Set default start date.
                if (rowStartDate.Visible)
                {
                    // Set text.
                    if (txtStartDate.Text == String.Empty && CurrentSettings.StartDate == null)
                        txtStartDate.Text = DateTime.Now.ToShortDateString();
                    else
                        txtStartDate.Text = CurrentSettings.StartDate;
                }

                // Set default end date.
                if (rowEndDate.Visible)
                {
                    if (txtEndDate.Text == String.Empty && CurrentSettings.EndDate == null)
                        txtEndDate.Text = DateTime.Now.ToShortDateString();
                    else
                        txtEndDate.Text = CurrentSettings.EndDate;
                }

                if (rowPLUStart.Visible == true)
                {
                    if (CurrentSettings.PLUStart != null)
                    {
                        txtStartPLU.Text = CurrentSettings.PLUStart;
                    }
                }

                if (rowPLUEnd.Visible == true)
                {
                    if (CurrentSettings.PLUEnd != null)
                    {
                        txtEndPLU.Text = CurrentSettings.PLUEnd;
                    }
                }

                //// Bind Employees
                //if (true)//(CurrentSettings.ReportName == "Button Tracking")
                //{
                //    rowEmployee.Visible = true;
                //    ((Parameter)EmployeeDataSource.SelectParameters["locationIdentifier"]).DefaultValue = CurrentLocation.LocationIdentifier;
                //    EmployeeDataSource.DataBind();
                //    ddlEmployee.Items.Clear();
                //    ddlEmployee.DataSourceID = "EmployeeDataSource";
                //    ddlEmployee.DataTextField = "EmployeeNumber";
                //    ddlEmployee.DataBind();
                //}

                // Bind location.
                if (rowLocation.Visible)
                {
                    DataSet ds = UserLocations.GetLocationsForCurrentUserAndCompany();

                    ddlLocation.Items.Clear();
                    ddlLocation.DataSource = ds.Tables[0];
                    ddlLocation.DataValueField = "LocationIdentifier";
                    ddlLocation.DataTextField = "Name";
                    ddlLocation.DataBind();
                    ds.Dispose();
                    if (ddlLocation.Items.Count <= 1)
                    {
                        ddlLocation.Enabled = false;
                    }
                    bool locationSet = false;

                    // Find location and select it, if possible.
                    if (Session["LocationId"] != null)
                    {
                        if (Session["LocationId"].ToString().Length <= 0)
                        {
                            if (ddlLocation.Items.Count <= 1)
                            {
                                ddlLocation.Enabled = false;
                            }

                            if (ddlLocation.Items.Count > 0)
                            {
                                ddlLocation.Items[0].Selected = true;
                            }

                        }
                        else
                        {
                            Locations loc = Locations.GetLocation(Session["LocationId"].ToString());
                            ListItem item = ddlLocation.Items.FindByValue(loc.LocationIdentifier);
                            if (item != null)
                            {
                                ddlLocation.SelectedValue = item.Value;
                                locationSet = true;
                            }
                        }
                    }

                    //force select the first location...
                    if (!locationSet)
                    {
                        if (ddlLocation.Items.Count > 0)
                        {
                            ddlLocation.SelectedIndex = 0;
                            base.LocationId = Locations.GetLocation(base.CompanyId, ddlLocation.SelectedValue).LocationId;
                        }
                    }
                }

                // Bind location list.
                if (rowLocations.Visible)
                {
                    DataSet ds = UserLocations.GetLocationsForCurrentUserAndCompany();

                    lbAvailableLocations.Items.Clear();
                    lbAvailableLocations.DataSource = ds.Tables[0];
                    lbAvailableLocations.DataValueField = "LocationIdentifier";
                    lbAvailableLocations.DataTextField = "Name";
                    lbAvailableLocations.DataBind();
                    ds.Dispose();
                    if (CurrentSettings.Locations != null)
                    {
                        SelectLocationsFromXml(lbAvailableLocations);
                    }
                }

                if (reportData.UseItemClass)
                {
                    icpItemClass.ItemClassId = CurrentSettings.ItemClassId;
                    ddlLocation.AutoPostBack = true;
                    icpItemClass.Visible = true;
                }
                else
                {
                    icpItemClass.Visible = false;
                    //icpItemClass.ItemClassId = Guid.Empty;
                    ddlLocation.AutoPostBack = false;
                }

                ddlFormats.Visible = true;
                lblFormats.Visible = true;

                switch (reportData.Formats)
                {
                    case (NEXTEP.Gateway.Common.API.Reports.ReportFormats.TextAndGraph):
                        {
                            ddlFormats.Items.Add("Text");
                            ddlFormats.Items.Add("Graph");
                            break;
                        }
                    case (NEXTEP.Gateway.Common.API.Reports.ReportFormats.Text):
                        {
                            ddlFormats.Items.Add("Text");
                            ddlFormats.Visible = false;
                            lblFormats.Visible = false;
                            break;
                        }
                    case (NEXTEP.Gateway.Common.API.Reports.ReportFormats.Graph):
                        {
                            ddlFormats.Items.Add("Graph");
                            ddlFormats.Visible = false;
                            lblFormats.Visible = false;
                            break;
                        }
                    default:
                        {
                            ddlFormats.Visible = false;
                            lblFormats.Visible = false;
                            break;
                        }
                }

                if (ddlFormats.Items.Count <= 1)
                {
                    ddlFormats.Enabled = false;
                }

                if (CurrentSettings.Format != null)
                {
                    ListItem item = ddlFormats.Items.FindByValue(CurrentSettings.Format);
                    if (item != null)
                        ddlFormats.SelectedValue = item.Value;
                }

                if (CurrentSettings.Units != null)
                {
                    ListItem item = ddlUnits.Items.FindByValue(CurrentSettings.Units);
                    if (item != null)
                        ddlUnits.SelectedValue = item.Value;
                }

                if (rowDetails.Visible)
                {
                    if (CurrentSettings.Details != null && CurrentSettings.Details.Length > 0)
                        chkDetails.Checked = Convert.ToBoolean(CurrentSettings.Details);
                }

                if (rowDataLabels.Visible)
                {
                    if (CurrentSettings.ReportParamDataLabels != null)
                        chkDataLabels.Checked = Convert.ToBoolean(CurrentSettings.ReportParamDataLabels);
                }

                if (rowStartDate.Visible && rowEndDate.Visible && reportData.UseDateDefaults)
                {
                    rowDateDefaults.Visible = true;
                    ddlDateRanges.SelectedIndex = 0;
                }
                else
                {
                    rowDateDefaults.Visible = false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return false;
            }
        }

        private void SelectLocationsFromXml(ListBox lstLocations)
        {
            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(CurrentSettings.Locations);
            XmlElement oElement = oDoc.DocumentElement;
            XmlNodeList oNodeList = oElement.SelectNodes("//location");

            foreach (XmlNode oNode in oNodeList)
            {
                XmlAttribute oAttribute = oNode.Attributes["locationIdentifier"];

                for (int i = lstLocations.Items.Count - 1; i >= 0; i--)
                {
                    ListItem Item = lstLocations.Items[i];

                    if (oAttribute.Value == Item.Value)
                    {
                        lbSelectedLocations.Items.Add(Item);
                        lstLocations.Items.Remove(Item);
                    }
                }
            }
        }

        protected void btnRunReport_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                FillSettings();
                //reporting services report, show the viewer
                Response.Redirect("~/Web/Reporting/ViewReport.aspx");
            }
        }

        private ReportSettings CurrentSettings
        {
            get
            {
                ReportSettings settings = (ReportSettings)Session["ReportSettings"];
                if (settings == null)
                {
                    settings = new ReportSettings();
                    Session["ReportSettings"] = settings;
                }

                return settings;
            }
        }

        private string CreateLocationsXML(ListBox lstLocations)
        {
            StringWriter stringWriter = new StringWriter();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            XmlWriter writer = XmlWriter.Create(stringWriter, settings);
            writer.WriteStartElement("locations");
            if (lstLocations.Items.Count > 0)
            {
                foreach (ListItem location in lstLocations.Items)
                {
                    writer.WriteStartElement("location");
                    writer.WriteAttributeString("locationIdentifier", location.Value);
                    writer.WriteAttributeString("locationName", location.Text);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.Flush();
            writer.Close();
            stringWriter.Flush();
            return stringWriter.ToString();
        }

        private string CreateLocationsList(ListBox lstLocations)
        {
            string locationList = String.Empty;
            int count = 0;
            foreach (ListItem location in lstLocations.Items)
            {
                locationList += location.Text + ", ";
                count++;
            }
            if (count > 0)
            {
                return locationList.Substring(0, locationList.Length - 2);
            }
            else
            {
                return String.Empty;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/Reporting/Default.aspx");
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            for (int i = lbAvailableLocations.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbAvailableLocations.Items[i];

                lbSelectedLocations.Items.Insert(0, Item);
                lbAvailableLocations.Items.Remove(Item);
            }

            SortListBoxes(lbSelectedLocations);
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            for (int i = lbAvailableLocations.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbAvailableLocations.Items[i];

                if (Item.Selected == true)
                {
                    lbSelectedLocations.Items.Insert(0, Item);
                    lbAvailableLocations.Items.Remove(Item);
                }
            }

            SortListBoxes(lbSelectedLocations);
        }

        protected void btnRemove_Click(object sender, EventArgs e)
        {
            for (int i = lbSelectedLocations.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedLocations.Items[i];

                if (Item.Selected == true)
                {
                    lbSelectedLocations.Items.Remove(Item);
                    lbAvailableLocations.Items.Insert(0, Item);
                }
            }

            SortListBoxes(lbAvailableLocations);
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            for (int i = lbSelectedLocations.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedLocations.Items[i];

                lbSelectedLocations.Items.Remove(Item);
                lbAvailableLocations.Items.Insert(0, Item);
            }

            SortListBoxes(lbAvailableLocations);
        }

        private void SortListBoxes(ListBox lb)
        {
            SortedList sl = new SortedList();

            foreach (ListItem Item in lb.Items)
            {
                sl.Add(Item.Text + "-" + Item.Value, Item);
            }

            lb.Items.Clear();

            for (int i = 0; i <= sl.Count - 1; i++)
            {
                lb.Items.Add((ListItem)sl.GetByIndex(i));
            }

        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Reporting_Access; }
        }

        private void FillSettings()
        {
            Common.API.ReportSettings settings = CurrentSettings;

            // Get parameters from form.
            if (rowStartDate.Visible)
            {
                settings.StartDate = txtStartDate.Text;
            }
            if (rowEndDate.Visible)
            {
                settings.EndDate = txtEndDate.Text;
            }
            settings.StartTime = ddlStartTime.SelectedValue;
            settings.EndTime = ddlEndTime.SelectedValue;

            if (rowPLUStart.Visible && rowPLUEnd.Visible)
            {
                if (txtStartPLU.Text.Length > 0)
                {
                    settings.PLUStart = txtStartPLU.Text;
                }
                else
                {
                    settings.PLUStart = " ";
                }

                if (txtEndPLU.Text.Length > 0)
                {
                    settings.PLUEnd = txtEndPLU.Text;
                }
                else
                {
                    settings.PLUEnd = " ";
                }
            }
            if (rowLocation.Visible)
            {
                Locations loc = Locations.GetLocation(base.CurrentCompany.CompanyId, ddlLocation.SelectedValue);
                Session["LocationId"] = loc.LocationId;
                CurrentUser.SetLastLocationId(loc.LocationId);

                settings.Location = ddlLocation.SelectedValue;
                settings.ReportParamLocation = ddlLocation.SelectedItem.Text;
            }
            if (rowLocations.Visible)
            {
                settings.Locations = CreateLocationsXML(lbSelectedLocations);
                settings.ReportParamLocation = CreateLocationsList(lbSelectedLocations);
            }

            settings.Format = ddlFormats.Text;
            settings.Units = ddlUnits.SelectedValue;

            if (rowDetails.Visible)
            {
                settings.Details = chkDetails.Checked.ToString();
            }
            if (rowDataLabels.Visible)
            {
                settings.ReportParamDataLabels = chkDataLabels.Checked.ToString().ToLower();
            }

            settings.ItemClassId = icpItemClass.ItemClassId;

            settings.CompanyIdentifier = base.CurrentCompany.CompanyIdentifier;
            settings.ReportName = Session["reportName"].ToString();

            System.Guid employeeId;
            if (System.Guid.TryParse(ddlEmployee.SelectedValue, out employeeId))
            {
                settings.EmployeeId = employeeId;
            }

        }

        protected void btnScheduleReport_Click(object sender, EventArgs e)
        {
            // Make sure page is valid first.
            if (!Page.IsValid)
                return;

            // Save away the settings to the db...
            try
            {
                FillSettings();

                string emails = txtEmails.Text.Replace("\n", "").Replace("\r", "");
                if (ViewState["schedulename"] != null)
                {
                    Common.API.Reports.UpdateScheduledReport(new Guid(base.UserId), ViewState["schedulename"].ToString(), CurrentSettings.ReportName, new Guid(base.CompanyId), Convert.ToInt32(ddlSchedule.SelectedValue), Common.API.Reports.ScheduledReportDeliveryMethod.Email, emails, string.Empty, string.Empty, string.Empty, false, 0, CurrentSettings.ToXml(), txtName.Text);
                }
                else
                {
                    Common.API.Reports.AddScheduledReport(new Guid(base.UserId), txtName.Text, CurrentSettings.ReportName, new Guid(base.CompanyId), Convert.ToInt32(ddlSchedule.SelectedValue), Common.API.Reports.ScheduledReportDeliveryMethod.Email, emails, string.Empty, string.Empty, string.Empty, false, 0, CurrentSettings.ToXml());
                }
                BindScheduledReports();
                CancelSchedule();
                ShowScheduled(true);
                txtName.Text = String.Empty;
                ddlSchedule.SelectedIndex = 0;
                SetFrequencyText();

                ViewState["schedulename"] = null;
            }
            catch (System.Data.SqlClient.SqlException)
            {
                //name was probably already in use. 
                string oldName = txtName.Text;
                txtName.Text = String.Empty;
                validname.Validate();
                txtName.Text = oldName;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void btnShowSchedule_Click(object sender, EventArgs e)
        {
            ShowScheduleControls(null);
        }


        protected void btnCancelSchedule_Click(object sender, EventArgs e)
        {

            CancelSchedule();
        }

        private void ShowScheduleControls(string name)
        {
            try
            {
                tbScheduling.Visible = true;
                trRunReportButtonRow.Visible = false;
                txtName.Focus();

                ViewState["schedulename"] = name;
                if (name == null)
                {
                    lblReportParameters.Text = "Create Schedule - " + Session["reportName"].ToString();
                }
                else
                {
                    lblReportParameters.Text = "Update Schedule - " + name + " (" + Session["reportName"].ToString() + ")";
                    //populate values..
                    DataSet ds = Common.API.Reports.GetScheduledReports(new Guid(base.CurrentUser.UserId), Session["reportName"].ToString(), new Guid(base.CompanyId), name);
                    DataRow dr = ds.Tables[0].Rows[0];

                    NEXTEP.Gateway.Common.API.ReportSettings settings = new NEXTEP.Gateway.Common.API.ReportSettings();
                    settings.FromXml(Convert.ToString(dr["Settings"]));
                    Session["ReportSettings"] = settings;
                    HandleParameters(); //load the settings...

                    if (rowLocation.Visible)
                    {
                        try
                        {
                            ddlLocation.SelectedValue = settings.Location;
                        }
                        catch { }
                    }
                    ddlSchedule.SelectedValue = dr["Frequency"].ToString();
                    txtEmails.Text = dr["Emails"].ToString();
                    txtName.Text = name;
                }

                rowStartDate.Visible = false;
                rowEndDate.Visible = false;
                SetFrequencyText();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                CancelSchedule();
                ShowScheduled(false);
            }
        }

        private void CancelSchedule()
        {
            ViewState["schedulename"] = null;
            tbScheduling.Visible = false;
            trRunReportButtonRow.Visible = true;
            lblReportParameters.Text = Session["reportName"].ToString();

            if (bool.Parse(ViewState["startvisible"].ToString()))
            {
                rowStartDate.Visible = true;
            }
            if (bool.Parse(ViewState["endvisible"].ToString()))
            {
                rowEndDate.Visible = true;
            }
        }


        protected void btnParameters_Click(object sender, EventArgs e)
        {
            ShowScheduled(false);
        }

        protected void btnScheduled_Click(object sender, EventArgs e)
        {
            ShowScheduled(true);
        }

        private void ShowScheduled(bool showScheduled)
        {
            tbParams.Visible = !showScheduled;
            tbScheduled.Visible = showScheduled;
        }

        protected void dgScheduled_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void dgScheduled_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                DeleteSchedule(e.CommandArgument.ToString());
            }
            else if (e.CommandName == "EditReport")
            {
                //pull the schedule up and set the values. 
                ShowScheduled(false);
                ShowScheduleControls(e.CommandArgument.ToString());
            }
        }

        private void DeleteSchedule(string name)
        {
            try
            {
                ViewState["schedulename"] = null;
                Common.API.Reports.DeleteScheduledReport(new Guid(base.UserId), name, Session["reportName"].ToString(), new Guid(base.CompanyId));

                BindScheduledReports();
                ShowScheduled((dgScheduled.Rows.Count > 0));
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void validEmail_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Page.IsValid && txtEmails.Text.Length > 0)
            {
                string[] emails = txtEmails.Text.Split(',');
                RegexStringValidator val = new RegexStringValidator(@"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*");

                for (int i = 0; i < emails.Length; i++)
                {
                    try
                    {
                        val.Validate(emails[i]);
                    }
                    catch (ArgumentException)
                    {
                        args.IsValid = false;
                        i = emails.Length;
                    }
                }
            }
        }

        protected void dgScheduled_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void dgScheduled_RowDeleted(object sender, GridViewDeletedEventArgs e)
        {

        }

        protected void ddlSchedule_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetFrequencyText();
        }


        private void SetFrequencyText()
        {
            string hourText;
            int hour = NEXTEP.Gateway.Common.Process.ReportSchedule.HourToRun();
            if (hour == 12)
            {
                hourText = "12:00 PM EST";
            }
            else if (hour == 0 || hour == 24)
            {
                hourText = "12:00 AM EST";
            }
            else if (hour > 12)
            {
                hourText = string.Format("{0}:00 PM EST", hour - 12);
            }
            else
            {
                hourText = string.Format("{0}:00 AM EST", hour);
            }

            switch ((Common.API.ReportSettings.ReportFrequency)ddlSchedule.SelectedIndex)
            {
                case Common.API.ReportSettings.ReportFrequency.Daily:
                    lblScheduleText.Text = "will run daily Monday-Sunday at " + hourText;
                    break;
                case Common.API.ReportSettings.ReportFrequency.Weekly:
                    DayOfWeek lastDay = (DayOfWeek)NEXTEP.Gateway.Common.Process.ReportSchedule.LastDayOfWeek();
                    if (lastDay == DayOfWeek.Saturday)
                    {
                        lastDay = DayOfWeek.Sunday;
                    }
                    else
                    {
                        lastDay++;
                    }

                    lblScheduleText.Text = "will run " + lastDay.ToString() + " mornings at " + hourText;
                    break;
                case Common.API.ReportSettings.ReportFrequency.Monthly:
                    lblScheduleText.Text = "will run the First of every month at " + hourText;
                    break;
            }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }

        protected void cvdEndTime_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (rowStartDate.Visible && rowEndDate.Visible && txtStartDate.Text == txtEndDate.Text)
            {
                // Within the same day, make sure end time is later than start time.
                string startValueTime = ddlStartTime.SelectedValue;
                string endValueTime = ddlEndTime.SelectedValue;
                int startNumberTime = int.Parse(startValueTime.Substring(0, 2)) * 3600 + int.Parse(startValueTime.Substring(3, 2)) * 60 + int.Parse(startValueTime.Substring(6, 2));
                int endNumberTime = int.Parse(endValueTime.Substring(0, 2)) * 3600 + int.Parse(endValueTime.Substring(3, 2)) * 60 + int.Parse(endValueTime.Substring(6, 2));
                args.IsValid = endNumberTime > startNumberTime;
            }
            else
                args.IsValid = true;
        }


        protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                base.LocationId = Locations.GetLocation(base.CompanyId, ddlLocation.SelectedValue).LocationId;
                icpItemClass.IsLoaded = false;
                icpItemClass.ItemClassId = Guid.Empty;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }


        protected void ddlDateRanges_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now.Date;


            switch (ddlDateRanges.SelectedValue)
            {
                case "-1":
                    break;
                case "0": //today
                    txtStartDate.Text = now.ToShortDateString();
                    txtEndDate.Text = now.ToShortDateString();
                    break;
                case "1":
                    txtStartDate.Text = now.AddDays(-1).ToShortDateString();
                    txtEndDate.Text = now.AddDays(-1).ToShortDateString();
                    break;
                case "2"://this week
                case "3": //last week
                    int dif = (int)now.DayOfWeek;//get dif of day since monday this week. (assuming weeks are mon-sun)
                    if (dif == 0)
                    {
                        dif = 6;
                    }
                    else
                    {
                        dif--;
                    }
                    now = now.AddDays(dif * -1);//get to this monday
                    if (ddlDateRanges.SelectedValue == "3")
                    {
                        now = now.AddDays(-7);//go to the prior monday
                    }
                    txtStartDate.Text = now.ToShortDateString();
                    txtEndDate.Text = now.AddDays(6).ToShortDateString();
                    break;
                case "4": //this month
                    DateTime firstDayOfMonth = now.AddDays((double)(-1.0 * now.Day) + 1.0);
                    txtStartDate.Text = firstDayOfMonth.ToShortDateString();
                    txtEndDate.Text = firstDayOfMonth.AddMonths(1).AddDays(-1).ToShortDateString();
                    break;
                case "5": //last month
                    double days = (double)(-1.0 * now.Day) + 1.0;
                    DateTime firstDayOfLastMonth = now.AddDays(days).AddMonths(-1);
                    txtStartDate.Text = firstDayOfLastMonth.ToShortDateString();
                    txtEndDate.Text = firstDayOfLastMonth.AddMonths(1).AddDays(-1).ToShortDateString();
                    break;
                case "6": //this quarter
                case "7"://last quarter
                    //quarters start on months 1,4,7,and 10
                    int monthDif = ((now.Month - 1) % 3);
                    now = now.AddMonths(monthDif * -1);

                    if (ddlDateRanges.SelectedValue == "7")
                    {
                        now = now.AddMonths(-3);
                    }

                    DateTime firstDayOfQuarter = now.AddDays((double)(-1.0 * now.Day) + 1.0);
                    txtStartDate.Text = firstDayOfQuarter.ToShortDateString();
                    txtEndDate.Text = firstDayOfQuarter.AddMonths(3).AddDays(-1).ToShortDateString();

                    break;
            }
        }

        protected void ddlEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
