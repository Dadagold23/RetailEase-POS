using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway.WebControls
{
    public partial class SchedulePicker : BaseUserControl
    {

        public bool HideAdvanced
        {
            get
            {
                if (ViewState["HideAdvanced"] != null)
                {
                    return (bool)ViewState["HideAdvanced"];
                }

                return false;
            }
            set
            {
                ViewState["HideAdvanced"] = value;
            }
        }

        public bool AlwaysDisplayAdvanced
        {
            get
            {
                if (ViewState["AlwaysDisplayAdvanced"] != null)
                    return (bool)ViewState["AlwaysDisplayAdvanced"];

                return false;
            }
            set
            {
                ViewState["AlwaysDisplayAdvanced"] = value;
            }
        }


        public bool AllowHoursEdit
        {
            get
            {
                if (ViewState["AllowHoursEdit"] != null)
                {
                    return (bool)ViewState["AllowHoursEdit"];
                }

                return false;
            }
            set
            {
                ViewState["AllowHoursEdit"] = value;
            }
        }

        public int DefaultHourToRun
        {
            get
            {
                if (ViewState["DefaultHourToRun"] != null)
                {
                    return (int)ViewState["DefaultHourToRun"];
                }

                return 4; //TODO: pull from settings.
            }
            set
            {
                ViewState["DefaultHourToRun"] = value;
            }
        }

        /// <summary>
        /// loads up an existing schedule object into the UI
        /// </summary>
        public void LoadSchedule(Common.API.Scheduling.Schedule schedule)
        {
            bool showAdvanced = schedule.HourToRun != DefaultHourToRun;

            showAdvanced = (showAdvanced || schedule.SubFrequency != 1);
            showAdvanced = (showAdvanced || schedule.TimeZoneId != Common.API.TimeZone.GetDefaultTimeZone().TimeZoneId);
            showAdvanced = (showAdvanced || schedule.HourToRun != DefaultHourToRun);

            txtSubFreq.Value = (double)schedule.SubFrequency;

            if (ddlTimeZone.Items.FindByValue(schedule.TimeZoneId.ToString()) != null)
            {
                ddlTimeZone.SelectedValue = schedule.TimeZoneId.ToString();
            }
            else
            {
                ddlTimeZone.SelectedIndex = 0;
            }


            ddlHour.SelectedIndex = schedule.HourToRun;
            txtStartDate.SelectedDate = schedule.StartDate;
            txtEndDate.SelectedDate = schedule.EndDate;
            ddlSchedule.SelectedValue = ((int)schedule.Frequency).ToString();
            switch (schedule.Frequency)
            {
                case Common.API.Scheduling.FrequencyType.Daily:
                    break;
                case Common.API.Scheduling.FrequencyType.Weekly:
                    chkSun.Checked = (Common.API.Scheduling.FrequencyDayType.Sunday == (Common.API.Scheduling.FrequencyDayType.Sunday & schedule.FrequencyWeekDay));
                    chkMon.Checked = (Common.API.Scheduling.FrequencyDayType.Monday == (Common.API.Scheduling.FrequencyDayType.Monday & schedule.FrequencyWeekDay));
                    chkTues.Checked = (Common.API.Scheduling.FrequencyDayType.Tuesday == (Common.API.Scheduling.FrequencyDayType.Tuesday & schedule.FrequencyWeekDay));
                    chkWed.Checked = (Common.API.Scheduling.FrequencyDayType.Wednesday == (Common.API.Scheduling.FrequencyDayType.Wednesday & schedule.FrequencyWeekDay));
                    chkThurs.Checked = (Common.API.Scheduling.FrequencyDayType.Thursday == (Common.API.Scheduling.FrequencyDayType.Thursday & schedule.FrequencyWeekDay));
                    chkFri.Checked = (Common.API.Scheduling.FrequencyDayType.Friday == (Common.API.Scheduling.FrequencyDayType.Friday & schedule.FrequencyWeekDay));
                    chkSat.Checked = (Common.API.Scheduling.FrequencyDayType.Saturday == (Common.API.Scheduling.FrequencyDayType.Saturday & schedule.FrequencyWeekDay));

                    showAdvanced = (showAdvanced || schedule.FrequencyWeekDay != Common.API.Scheduling.FrequencyDayType.Monday);

                    break;
                case Common.API.Scheduling.FrequencyType.Monthly:
                    showAdvanced = (showAdvanced || schedule.DayOfMonth != 1);
                    txtMonthFreq.Value = schedule.SubFrequency;
                    txtSubFreq.Value = (double)schedule.DayOfMonth;

                    break;
            }


            lnkAdvanced.Visible = !showAdvanced;
        }

        public void Reset()
        {
            lnkAdvanced.Visible = AlwaysDisplayAdvanced == true ? AlwaysDisplayAdvanced : HideAdvanced;
            lnkHideAdvanced.Visible = false;

            ddlSchedule.SelectedIndex = 0;
            txtSubFreq.Value = 1.0;

            ddlHour.SelectedIndex = DefaultHourToRun;
            ddlTimeZone.SelectedIndex = 0;
            chkSun.Checked = false;
            chkMon.Checked = true;
            chkTues.Checked = false;
            chkWed.Checked = false;
            chkThurs.Checked = false;
            chkFri.Checked = false;
            chkSat.Checked = false;

            txtStartDate.Clear();
            txtEndDate.Clear();
            txtMonthFreq.Value = 1.0;
        }

        public void Disable()
        {
            ddlSchedule.Enabled = false;
            txtSubFreq.Enabled = false;
            ddlHour.Enabled = false;
            ddlTimeZone.Enabled = false;
            chkSun.Enabled = false;
            chkMon.Enabled = false;
            chkTues.Enabled = false;
            chkWed.Enabled = false;
            chkThurs.Enabled = false;
            chkFri.Enabled = false;
            chkSat.Enabled = false;
            
            txtStartDate.Enabled = false;
            txtEndDate.Enabled = false;
            txtMonthFreq.Enabled = false;
        }

        public bool IsValid(bool notifyIfNotValid)
        {
            bool ret = true;

            if (lnkAdvanced.Visible)
            {
                DateTime start = DateTime.Now.Date;
                DateTime? end = txtEndDate.SelectedDate;

                if (txtStartDate.SelectedDate != null)
                {
                    start = txtStartDate.SelectedDate.Value;
                    if (end != null && end <= start)
                    {
                        ret = false;
                        BasePage.AddNotificationError("Schedule End must be after Schedule Start");
                    }
                }
                else
                {
                    ret = false;
                    BasePage.AddNotificationError("Schedule Start is required");
                }

                switch (ddlSchedule.SelectedIndex)
                {
                    case 0:

                        if (txtSubFreq.Value == null)
                        {
                            ret = false;
                            BasePage.AddNotificationError("Day to run is required");
                        }
                        break;
                    case 1:

                        if (txtSubFreq.Value == null)
                        {
                            ret = false;
                            BasePage.AddNotificationError("Week to run is required");

                        }
                        Common.API.Scheduling.FrequencyDayType weekFreq = 0;
                        if (chkSun.Checked) weekFreq = Common.API.Scheduling.FrequencyDayType.Sunday;
                        if (chkMon.Checked) weekFreq = (weekFreq | Common.API.Scheduling.FrequencyDayType.Monday);
                        if (chkTues.Checked) weekFreq = (weekFreq | Common.API.Scheduling.FrequencyDayType.Tuesday);
                        if (chkWed.Checked) weekFreq = (weekFreq | Common.API.Scheduling.FrequencyDayType.Wednesday);
                        if (chkThurs.Checked) weekFreq = (weekFreq | Common.API.Scheduling.FrequencyDayType.Thursday);
                        if (chkFri.Checked) weekFreq = (weekFreq | Common.API.Scheduling.FrequencyDayType.Friday);
                        if (chkSat.Checked) weekFreq = (weekFreq | Common.API.Scheduling.FrequencyDayType.Saturday);

                        if (weekFreq == 0)
                        {
                            ret = false;
                            BasePage.AddNotificationError("At least one week day must be selected");
                        }

                        break;
                    case 2:
                        if (txtSubFreq.Value == null)
                        {
                            ret = false;
                            BasePage.AddNotificationError("Day of month to run is required");

                        }
                        if (txtMonthFreq.Value == null)
                        {
                            ret = false;
                            BasePage.AddNotificationError("Month to run is required");

                        }
                        break;
                }
            }

            return ret;
        }

        public Common.API.Scheduling.Schedule GetSchedule()
        {
            Common.API.Scheduling.Schedule schedule = null;

            if (!lnkAdvanced.Visible)
            {
                DateTime start = DateTime.Now.Date;
                DateTime? end = txtEndDate.SelectedDate;
                if (txtStartDate.SelectedDate != null)
                {
                    start = txtStartDate.SelectedDate.Value;
                }

                int subFreq = 1;
                if (txtSubFreq.Value != null)
                {
                    subFreq = (int)txtSubFreq.Value.Value;
                }

                int monthFreq = 1;
                if (txtMonthFreq.Value != null)
                {
                    monthFreq = (int)txtMonthFreq.Value.Value;
                }

                switch (ddlSchedule.SelectedIndex)
                {
                    case 0:
                        schedule = Common.API.Scheduling.Schedule.CreateDaily(subFreq, start, end);
                        break;
                    case 1:

                        Common.API.Scheduling.FrequencyDayType weekFreq = 0;
                        if (chkSun.Checked) weekFreq = Common.API.Scheduling.FrequencyDayType.Sunday;
                        if (chkMon.Checked) weekFreq = (weekFreq | Common.API.Scheduling.FrequencyDayType.Monday);
                        if (chkTues.Checked) weekFreq = (weekFreq | Common.API.Scheduling.FrequencyDayType.Tuesday);
                        if (chkWed.Checked) weekFreq = (weekFreq | Common.API.Scheduling.FrequencyDayType.Wednesday);
                        if (chkThurs.Checked) weekFreq = (weekFreq | Common.API.Scheduling.FrequencyDayType.Thursday);
                        if (chkFri.Checked) weekFreq = (weekFreq | Common.API.Scheduling.FrequencyDayType.Friday);
                        if (chkSat.Checked) weekFreq = (weekFreq | Common.API.Scheduling.FrequencyDayType.Saturday);

                        if (weekFreq == 0)
                        {
                            weekFreq = Common.API.Scheduling.FrequencyDayType.EveryDay;
                        }

                        schedule = Common.API.Scheduling.Schedule.CreateWeekly(subFreq, weekFreq, start, end);
                        break;
                    case 2:
                        schedule = Common.API.Scheduling.Schedule.CreateMonthly(monthFreq, subFreq, start, end);
                        break;
                }

                schedule.TimeZoneId = int.Parse(ddlTimeZone.SelectedValue);
                schedule.HourToRun = int.Parse(ddlHour.SelectedValue);
            }
            else
            {
                switch (ddlSchedule.SelectedIndex)
                {
                    case 0:
                        schedule = Common.API.Scheduling.Schedule.CreateDaily(1, DateTime.Now.Date, null);
                        break;
                    case 1:
                        schedule = Common.API.Scheduling.Schedule.CreateWeekly(1, Common.API.Scheduling.FrequencyDayType.EveryDay, DateTime.Now.Date, null);
                        break;
                    case 2:
                        schedule = Common.API.Scheduling.Schedule.CreateMonthly(1, 1, DateTime.Now.Date, null);
                        break;
                }
                schedule.TimeZoneId = Common.API.TimeZone.GetDefaultTimeZone().TimeZoneId;
                schedule.HourToRun = DefaultHourToRun;
            }

            return schedule;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if(AlwaysDisplayAdvanced)
            {
                lnkHideAdvanced.Visible = false;
                lnkAdvanced.Visible = false;
                lblScheduleText.Visible = false;
            }

            //bind the timezones to all unique timeszone this user has access to
            ddlTimeZone.Items.Clear();
            System.Data.DataSet ds = Common.API.UserLocations.GetLocationsForCurrentUserAndCompany();
            SortedDictionary<int, string> tzs = new SortedDictionary<int, string>();

            foreach (System.Data.DataRow dr in ds.Tables[0].Rows)
            {
                Common.API.Locations loc = Common.API.Locations.GetLocation(dr["LocationId"].ToString());
                if (!tzs.ContainsKey(loc.CurrentTimeZone.TimeZoneId))
                {
                    tzs.Add(loc.TimeZoneId, loc.CurrentTimeZone.DisplayName);
                }
            }

            foreach (int tzName in tzs.Keys)
            {
                ddlTimeZone.Items.Add(new ListItem(tzs[tzName].ToString(), tzName.ToString()));
            }

            //hide the timezone if none to pick are available! 
            if (ddlTimeZone.Items.Count <= 1)
            {
                ddlTimeZone.Visible = false;
            }

            if (!Page.IsPostBack)
            {
                txtStartDate.SelectedDate = DateTime.Now.Date;


                Reset();
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            SetFrequencyText();
            ShowOptions();
        }


        protected void ddlSchedule_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetFrequencyText();
        }


        private void SetFrequencyText()
        {
            lblScheduleText.Visible = lnkAdvanced.Visible;
            if (lnkAdvanced.Visible)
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

        }

        protected void lnkAdvanced_Click(object sender, EventArgs e)
        {
            lnkHideAdvanced.Visible = true;
            lnkAdvanced.Visible = false;
            lblScheduleText.Visible = false;
        }

        protected void lnkHideAdvanced_Click(object sender, EventArgs e)
        {
            lnkHideAdvanced.Visible = false;
            lnkAdvanced.Visible = true;
            lblScheduleText.Visible = true;
            SetFrequencyText();
        }

        private void ShowOptions()
        {
            bool showAdvanced = (!lnkAdvanced.Visible);

            ShowHideOptions(false, false, false, false, false);

            if (showAdvanced)
            {
                tbSubFreqOptions.Visible = true;
                tbDateOptions.Visible = true;
                tbHourOptions.Visible = AllowHoursEdit;
                if(!AllowHoursEdit)
                {
                    ddlHour.SelectedIndex = DefaultHourToRun;
                }
                tbDateOptions.Visible = true;

                switch (ddlSchedule.SelectedIndex)
                {
                    case 0:
                        txtSubFreq.MaxValue = 6;
                        lblSubFreqText.Text = "Day(s)";
                        break;
                    case 1:
                        txtSubFreq.MaxValue = 26;
                        lblSubFreqText.Text = "Week(s) On";
                        tbWeekOptions.Visible = true;
                        break;
                    case 2:
                        txtSubFreq.MaxValue = 31;
                        lblSubFreqText.Text = "Day";
                        tbMonthOptions.Visible = true;
                        break;
                }
            }
        }


        private void ShowHideOptions(bool subFreq, bool week, bool month, bool dates, bool hour)
        {
            tbSubFreqOptions.Visible = subFreq;
            tbWeekOptions.Visible = week;
            tbMonthOptions.Visible = month;
            tbDateOptions.Visible = dates;
            tbHourOptions.Visible = hour;
        }

    }
}