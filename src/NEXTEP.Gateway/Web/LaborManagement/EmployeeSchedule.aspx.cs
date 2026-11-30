using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using Telerik.Web.UI;
using System.Data;
using System.Xml;
using System.Threading;
using Telerik.Web.UI.Calendar;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Web.LaborManagement
{
    public partial class EmployeeSchedule : BasePage
    {

        private DataTable _scheduleData = null;
        private DataTable _priorWeekScheduleData = null;
        private DataTable _positionData = null;
        private DataTable _lastWeekOrdersData = null;
        private double _totalHours = 0;
        private double _lastWeekTotalHours = 0;
        private decimal _lastWeekTotalSales = 0;
        private const string LAST_WEEK = "Last {0} Hours";
        private const string TOTAL_HOURS = "Total Daily Hours";
        private const string LAST_WEEK_SALES = "Last {0} Sales";

        private Guid LAST_WEEK_ID = new Guid("BEE1A69C-5D51-43C3-A4E0-ECACCB31AEE0");
        private Guid TOTAL_HOURS_ID = new Guid("BEE1A69C-5D51-43C3-A4E0-ECACCB31AEE1");
        private Guid LAST_WEEK_SALES_ID = new Guid("BEE1A69C-5D51-43C3-A4E0-ECACCB31AEE2");

        protected void Page_Load(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            if (!IsPostBack)
            {
                //load initial data and start with today.
                calendar.SelectedDate = DateTime.Today;
                PopulatePreferences(DateTime.Today);
                PopulateSchedule(DateTime.Today);
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (calendar.SelectedDate != DateTime.MinValue)
            {
                lblDate.Text = calendar.SelectedDate.ToString("MMMM dd, yyyy");
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.LaborManagement_Scheduling; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            //need to set as view only
            btnLastWeek.Visible = (rights == Common.Enumerations.PermissionRights.Full);
            btnYesterday.Visible = (rights == Common.Enumerations.PermissionRights.Full);
        }


        private void UpdatePrefs()
        {
            try
            {
                //set hte prefs, then get the estimated hours...
                if (ViewState["prefs"] == null)
                {
                    ViewState["prefs"] = Common.API.EmployeeSchedule.GetSchedulePreference(base.CompanyId, base.CurrentLocation.LocationIdentifier, scheduler.SelectedDate.Date);
                }
                Common.API.EmployeeSchedule.SchedulePreference currentPrefs = (Common.API.EmployeeSchedule.SchedulePreference)ViewState["prefs"];


                if (txtExpectedSales.Value.HasValue)
                {
                    currentPrefs.EstimatedSales = (decimal)txtExpectedSales.Value.Value;
                }
                else
                {
                    currentPrefs.EstimatedSales = null;
                }

                currentPrefs.ScheduleDay = scheduler.SelectedDate.Date;

                int startHour;
                int endHour;
                if (ddlStartHour.SelectedIndex != currentPrefs.EmployeeStartHour)
                {
                    currentPrefs.StartTime = currentPrefs.ScheduleDay.AddHours(int.Parse(ddlStartHour.SelectedValue));
                    startHour = currentPrefs.StartTime.Value.Hour;
                }
                else
                {
                    startHour = currentPrefs.EmployeeStartHour;
                    currentPrefs.StartTime = null;
                }

                if (ddlEndHour.SelectedIndex != currentPrefs.EmployeeEndHour)
                {
                    currentPrefs.EndTime = currentPrefs.ScheduleDay.AddHours(int.Parse(ddlEndHour.SelectedValue));
                    endHour = currentPrefs.EndTime.Value.Hour;
                }
                else
                {
                    endHour = currentPrefs.EmployeeEndHour;
                    currentPrefs.EndTime = null;
                }

                int duration = int.Parse(ddlDuration.SelectedValue);
                if (duration != (currentPrefs.TimeslotDuration ?? 0))
                {
                    currentPrefs.TimeslotDuration = duration;
                }
                else
                {
                    currentPrefs.TimeslotDuration = null;
                }

                if (startHour >= endHour)
                {
                    lblError.Text = "Start Hour must be before the End Hour";
                    return;
                }



                Common.API.EmployeeSchedule.SetSchedulePreference(base.CompanyId, base.CurrentLocation.LocationIdentifier, currentPrefs);
                PopuplateEstimatedHours(scheduler.SelectedDate);

                SetNumberOfSlots(endHour, startHour, duration);

                PopulateTotals(scheduler.SelectedDate);
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void SetNumberOfSlots(int endHour, int startHour, int timeslotDuration)
        {

            scheduler.TimelineView.StartTime = new TimeSpan(startHour, 0, 0);
            scheduler.TimelineView.SlotDuration = new TimeSpan(0, timeslotDuration, 0);

            int span = 1;
            if (scheduler.TimelineView.SlotDuration.TotalHours == 1.0)
            {
                span = 1;
            }
            else if (scheduler.TimelineView.SlotDuration.TotalHours == 0.5)
            {
                span = 2;
            }
            else if (scheduler.TimelineView.SlotDuration.TotalHours == 0.25)
            {
                span = 4;
            }

            scheduler.TimelineView.TimeLabelSpan = span;
            scheduler.TimelineView.NumberOfSlots = ((endHour - startHour) + 1) * span;
        }

        private DataTable GetPositions()
        {
            if (_positionData == null)
            {
                _positionData = Common.API.Positions.GetPositionsForLocation(base.CompanyId, base.CurrentLocation.LocationIdentifier, string.Empty).Tables[0];
            }

            return _positionData;
        }

        private DataTable GetLastWeekOrders(DateTime scheduleDay)
        {
            if (_lastWeekOrdersData == null)
            {
                _lastWeekOrdersData = Common.API.OrderManagement.GetAllOrders(base.CompanyId, base.CurrentLocation.LocationIdentifier, scheduleDay.AddDays(-7), scheduleDay.AddDays(-6));
            }

            return _lastWeekOrdersData;
        }


        private decimal GetTotalOrdersForDay(DateTime orderDay)
        {
            DateTime startDate = orderDay.Date;
            DateTime endDate = startDate.AddDays(1);
            return Common.API.OrderManagement.GetTotalSales(base.CompanyId, base.CurrentLocation.LocationIdentifier, startDate, endDate);
        }


        private decimal GetAvgSalesForLastThreeDaysOfWeek(DateTime orderDay)
        {

            return Common.API.OrderManagement.GetAvgSalesForLastThreeDaysOfWeek(base.CompanyId, base.CurrentLocation.LocationIdentifier, orderDay);
        }

        private DataTable GetScheduleData(DateTime scheduleDay)
        {
            if (_scheduleData == null)
            {
                _scheduleData = Common.API.EmployeeSchedule.GetLocationSchedule(base.CompanyId, base.CurrentLocation.LocationIdentifier, scheduleDay, scheduleDay.AddDays(1));
            }

            return _scheduleData;
        }

        private DataTable GetPriorWeekScheduleData(DateTime scheduleDay)
        {
            if (_priorWeekScheduleData == null)
            {
                _priorWeekScheduleData = Common.API.EmployeeSchedule.GetLocationSchedule(base.CompanyId, base.CurrentLocation.LocationIdentifier, scheduleDay.AddDays(-7), scheduleDay.AddDays(-6));
            }

            return _priorWeekScheduleData;
        }

        private DataTable _scheduledWeeklyHours = null;
        private DateTime _lastWeeklyHourDate = DateTime.Now;
        private DataTable GetWeeklyHours(DateTime scheduleDay)
        {
            if (_scheduledWeeklyHours == null || _lastWeeklyHourDate != scheduleDay)
            {
                _lastWeeklyHourDate = scheduleDay;
                _scheduledWeeklyHours = Common.API.EmployeeSchedule.GetWeeklyHoursForEmployees(base.CurrentLocation, scheduleDay);
            }
            return _scheduledWeeklyHours;
        }


        /// <summary>
        /// copy the schedule from the passed in date to today.
        /// </summary>
        private void CopyFrom(DateTime copyFromDate, DateTime copyToDate)
        {
            Common.API.EmployeeSchedule.CopySchedule(base.CompanyId, base.CurrentLocation.LocationIdentifier, copyFromDate, copyToDate);
            PopulateSchedule(scheduler.SelectedDate);
        }

        /// <summary>
        /// pulls the setting for hte currently selected day (estimated hours, start/end of day, etc)
        /// </summary>
        private void PopulatePreferences(DateTime scheduleDate)
        {
            try
            {
                Common.API.EmployeeSchedule.SchedulePreference sp = Common.API.EmployeeSchedule.GetSchedulePreference(base.CompanyId, base.CurrentLocation.LocationIdentifier, scheduleDate);
                ViewState["prefs"] = sp;

                if (sp.EstimatedSales.HasValue)
                {
                    txtExpectedSales.Value = (double)sp.EstimatedSales.Value;
                }
                else
                {
                    txtExpectedSales.Value = 0;
                }
                int startHour = sp.EmployeeStartHour;
                int endHour = sp.EmployeeEndHour;

                if (sp.StartTime.HasValue)
                {
                    ddlStartHour.SelectedValue = sp.StartTime.Value.Hour.ToString();
                    startHour = sp.StartTime.Value.Hour;
                }
                else
                {
                    ddlStartHour.SelectedIndex = sp.EmployeeStartHour;
                }

                if (sp.EndTime.HasValue)
                {
                    ddlEndHour.SelectedValue = sp.EndTime.Value.Hour.ToString();
                    endHour = sp.EndTime.Value.Hour;
                }
                else
                {
                    ddlEndHour.SelectedIndex = sp.EmployeeEndHour;
                }


                if (sp.TimeslotDuration.HasValue)
                {
                    try
                    {
                        ddlDuration.SelectedValue = sp.TimeslotDuration.Value.ToString();
                    }
                    catch (Exception ex)
                    {
                        Common.API.Logger.Publish(ex);
                        ddlDuration.SelectedIndex = 0;
                    }
                }
                else
                {
                    ddlDuration.SelectedIndex = 0;
                }

                SetNumberOfSlots(endHour, startHour, int.Parse(ddlDuration.SelectedValue));

                PopuplateEstimatedHours(scheduleDate);
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void PopuplateEstimatedHours(DateTime scheduleDate)
        {
            try
            {
                if (txtExpectedSales.Value.HasValue)
                {
                    lblEstimatedHours.Text = Common.API.EmployeeSchedule.GetEstimatedHours(base.CompanyId, base.CurrentLocation.LocationIdentifier, (decimal)txtExpectedSales.Value.Value).ToString("###,###,##0.0#");
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }


        private void PopulateSchedule(DateTime scheduleDate)
        {
            try
            {
                _lastWeekOrdersData = null;
                _priorWeekScheduleData = null;
                _scheduleData = null;
                _scheduledWeeklyHours = null;

                //load the employee and positions resources
                DataSet dsEmployees = Common.API.Employee.GetEmployeesForLocation(base.CompanyId, base.CurrentLocation.LocationIdentifier, false, string.Empty);

                string dayOfWeek = scheduleDate.DayOfWeek.ToString();

                //create a fake row for the totals
                DataRow drEmployee = dsEmployees.Tables[0].NewRow();
                drEmployee["EmployeeId"] = TOTAL_HOURS_ID;
                drEmployee["EmployeeName"] = TOTAL_HOURS;
                dsEmployees.Tables[0].Rows.Add(drEmployee);

                //create a fake row for the last week hours totals
                DataRow drLastWeek = dsEmployees.Tables[0].NewRow();
                drLastWeek["EmployeeId"] = LAST_WEEK_ID;
                drLastWeek["EmployeeName"] = string.Format(LAST_WEEK, dayOfWeek);
                dsEmployees.Tables[0].Rows.Add(drLastWeek);

                //create a fake row for last week's sales
                DataRow drLastWeekSales = dsEmployees.Tables[0].NewRow();
                drLastWeekSales["EmployeeId"] = LAST_WEEK_SALES_ID;
                drLastWeekSales["EmployeeName"] = string.Format(LAST_WEEK_SALES, dayOfWeek);
                dsEmployees.Tables[0].Rows.Add(drLastWeekSales);

                scheduler.ResourceTypes[0].DataSource = dsEmployees.Tables[0];
                scheduler.ResourceTypes[1].DataSource = GetPositions();

                DataTable scheduleData = GetScheduleData(scheduleDate);
                DataTable priorWeekScheduleData = GetPriorWeekScheduleData(scheduleDate);

                scheduler.SelectedDate = scheduleDate;
                scheduler.DataSource = _scheduleData;
                scheduler.DataBind();
                if (scheduleDate < DateTime.Now.Date)
                {
                    //don't allow editing the schedule for prior days
                    scheduler.AllowDelete = false;
                    scheduler.AllowEdit = false;
                    scheduler.AllowInsert = false;

                    btnLastWeek.Enabled = false;
                    btnYesterday.Enabled = false;
                }
                else
                {
                    scheduler.AllowDelete = true;
                    scheduler.AllowEdit = true;
                    scheduler.AllowInsert = true;

                    btnLastWeek.Enabled = true;
                    btnYesterday.Enabled = true;
                }

                PopulateTotals(scheduleDate);
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void PopulateTotals(DateTime scheduleDate)
        {
            try
            {
                DataTable scheduleData = GetScheduleData(scheduleDate);

                _totalHours = 0;
                DataView dvPositions = GetPositions().DefaultView;

                foreach (DataRow dr in scheduleData.Rows)
                {
                    bool skip = false;
                    dvPositions.RowFilter = "PositionId = '" + dr["PositionId"].ToString() + "'";
                    if (dvPositions.Count > 0)
                    {
                        skip = Convert.ToBoolean(dvPositions[0]["IsTimeOff"]);
                    }

                    if (!skip)
                    {
                        DateTime endTime = Convert.ToDateTime(dr["EndTime"]);
                        DateTime startTime = Convert.ToDateTime(dr["StartTime"]);
                        TimeSpan diff = endTime.Subtract(startTime);
                        _totalHours += diff.TotalHours;
                    }
                }

                _lastWeekTotalHours = 0;
                DataTable priorWeekScheduleData = GetPriorWeekScheduleData(scheduleDate);

                foreach (DataRow dr in priorWeekScheduleData.Rows)
                {
                    bool skip = false;
                    dvPositions.RowFilter = "PositionId = '" + dr["PositionId"].ToString() + "'";
                    if (dvPositions.Count > 0)
                    {
                        skip = Convert.ToBoolean(dvPositions[0]["IsTimeOff"]);
                    }

                    if (!skip)
                    {

                        DateTime endTime = Convert.ToDateTime(dr["EndTime"]);
                        DateTime startTime = Convert.ToDateTime(dr["StartTime"]);

                        TimeSpan diff = endTime.Subtract(startTime);

                        _lastWeekTotalHours += diff.TotalHours;
                    }
                }

                _lastWeekTotalSales = GetTotalOrdersForDay(scheduleDate.AddDays(-7));
                decimal last3TotalSales = GetAvgSalesForLastThreeDaysOfWeek(scheduleDate);

                lblScheduledHours.Text = _totalHours.ToString("#0.0#");

                lblLastWeekSales.Text = "$" + _lastWeekTotalSales.ToString("###,###,##0.00");
                lblLastWeekSalesTitle.Text = string.Format("Last {0} Sales", scheduleDate.DayOfWeek.ToString());

                lblAverageSales.Text = "$" + last3TotalSales.ToString("###,###,##0.00");
                lblAverageSalesTitle.Text = string.Format("Average of Last 3 {0}s", scheduleDate.DayOfWeek.ToString());

            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }

            GetPositions().DefaultView.RowFilter = string.Empty;
        }

        /// <summary>
        /// fired when a button is clicked on an appointment form 
        /// </summary>
        protected void scheduler_AppointmentCommand(object sender, AppointmentCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Insert" || e.CommandName == "Update")
                {
                    Label lblEmployee = (Label)e.Container.FindControl("lblEmployee");
                    DropDownList ddlPositions = (DropDownList)e.Container.FindControl("ddlPositions");
                    RadTimePicker startTime = (RadTimePicker)e.Container.FindControl("startTime");
                    RadTimePicker endTime = (RadTimePicker)e.Container.FindControl("endTime");
                    TextBox txtNotes = (TextBox)e.Container.FindControl("txtNotes");

                    e.Container.Appointment.Subject = txtNotes.Text;
                    DateTime startDateTime = scheduler.SelectedDate.AddSeconds(startTime.SelectedDate.Value.TimeOfDay.TotalSeconds);
                    e.Container.Appointment.Start = startDateTime;

                    DateTime endDateTime = scheduler.SelectedDate.AddSeconds(endTime.SelectedDate.Value.TimeOfDay.TotalSeconds);
                    e.Container.Appointment.End = endDateTime;

                    if (e.Container.Appointment.Resources.Count > 1)
                    {
                        e.Container.Appointment.Resources.RemoveAt(1);
                    }

                    e.Container.Appointment.Resources.Add(new Resource("PositionId", ddlPositions.SelectedValue, ddlPositions.SelectedItem.Text));
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void scheduler_FormCreated(object sender, SchedulerFormCreatedEventArgs e)
        {
            RadScheduler scheduler = (RadScheduler)sender;

            if (e.Container.Mode == SchedulerFormMode.AdvancedInsert || e.Container.Mode == SchedulerFormMode.AdvancedEdit)
            {
                Label lblEmployee = (Label)e.Container.FindControl("lblEmployee");
                DropDownList ddlPositions = (DropDownList)e.Container.FindControl("ddlPositions");
                RadTimePicker startTime = (RadTimePicker)e.Container.FindControl("startTime");
                RadTimePicker endTime = (RadTimePicker)e.Container.FindControl("endTime");
                TextBox txtNotes = (TextBox)e.Container.FindControl("txtNotes");
                Button btnSave = (Button)e.Container.FindControl("btnSave");

                // TODO: change Schedule Stuff for new employee changes
                DataSet dsPositions = Common.API.EmployeePosition.GetEmployeePositions(base.CompanyId, base.LocationId, new Guid(e.Appointment.Resources[0].Key.ToString()), false);

                ddlPositions.Items.Clear();
                string primaryId = string.Empty;
                foreach (DataRow dr in dsPositions.Tables[0].Rows)
                {
                    ddlPositions.Items.Add(new ListItem(dr["Position"].ToString(), dr["PositionId"].ToString()));
                    if ((bool)dr["IsPrimary"])
                    {
                        primaryId = dr["PositionId"].ToString();
                    }
                }

                if (ddlPositions.Items.Count == 0)
                {
                    btnSave.Visible = false;
                    ddlPositions.Items.Add("No Positions Available");
                }
                else if (primaryId.Length > 0)
                {
                    ddlPositions.SelectedIndex = 0;
                    ddlPositions.SelectedValue = primaryId;
                }

                startTime.SelectedDate = e.Appointment.Start;
                endTime.SelectedDate = e.Appointment.End;

                lblEmployee.Text = e.Appointment.Resources[0].Text;

                if (e.Container.Mode == SchedulerFormMode.AdvancedEdit)
                {
                    try
                    {
                        ddlPositions.SelectedValue = e.Appointment.Resources[1].Key.ToString();
                    }
                    catch
                    {
                    }
                }

                txtNotes.Text = e.Appointment.Description;
            }
            else if (e.Container.Mode == SchedulerFormMode.Insert || e.Container.Mode == SchedulerFormMode.Edit)
            {
                //no standard form insert or edit for now...
            }
        }

        protected void scheduler_NavigationCommand(object sender, Telerik.Web.UI.SchedulerNavigationCommandEventArgs e)
        {
            DateTime selectedDate = scheduler.SelectedDate;

            if (e.Command == SchedulerNavigationCommand.NavigateToNextPeriod)
            {
                selectedDate = selectedDate.AddDays(1);
            }
            else if (e.Command == SchedulerNavigationCommand.NavigateToPreviousPeriod)
            {
                selectedDate = selectedDate.AddDays(-1);
            }
            else if (e.Command == SchedulerNavigationCommand.NavigateToSelectedDate || e.Command == SchedulerNavigationCommand.SwitchToSelectedDay)
            {
                selectedDate = e.SelectedDate;
            }

            e.Cancel = true;

            //set the date
            PopulatePreferences(selectedDate);
            PopulateSchedule(selectedDate);

        }

        protected void scheduler_NavigationComplete(object sender, Telerik.Web.UI.SchedulerNavigationCompleteEventArgs e)
        {
        }

        protected void scheduler_AppointmentDataBound(object sender, Telerik.Web.UI.SchedulerEventArgs e)
        {
            //diable appointments in the totals rows...
            if (new Guid(e.Appointment.Resources[0].Key.ToString()) == LAST_WEEK_ID
                || new Guid(e.Appointment.Resources[0].Key.ToString()) == TOTAL_HOURS_ID
                || new Guid(e.Appointment.Resources[0].Key.ToString()) == LAST_WEEK_SALES_ID)
            {
                e.Appointment.AllowDelete = false;
                e.Appointment.AllowEdit = false;
            }
        }

        protected void scheduler_AppointmentDelete(object sender, Telerik.Web.UI.AppointmentDeleteEventArgs e)
        {
            try
            {
                if (!Common.API.EmployeeSchedule.DeleteSchedule(new Guid(e.Appointment.ID.ToString()), base.CompanyId, base.CurrentLocation.LocationIdentifier))
                {
                    lblError.Text = "Unable to delete schedule.";
                    e.Cancel = true;
                }

                //reload the screen
                PopulateSchedule(scheduler.SelectedDate);
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void scheduler_AppointmentInsert(object sender, Telerik.Web.UI.AppointmentInsertEventArgs e)
        {
            try
            {
                Common.API.EmployeeSchedule es = new Common.API.EmployeeSchedule(base.CompanyId, base.CurrentLocation.LocationIdentifier, Guid.Empty); 

                if (e.Appointment.ID != null && e.Appointment.ID.ToString().Length > 0)
                {
                    es.EmployeeScheduleId = new Guid(e.Appointment.ID.ToString());
                }
                es.EmployeeId = new Guid(e.Appointment.Resources[0].Key.ToString());
                //don't allow update onto a total row
                if (es.EmployeeId == LAST_WEEK_ID
                    || es.EmployeeId == TOTAL_HOURS_ID
                    || es.EmployeeId == LAST_WEEK_SALES_ID)
                {
                    e.Cancel = true;
                    return;
                }

                es.PositionId = new Guid(e.Appointment.Resources[1].Key.ToString());

                if (e.Appointment.End <= e.Appointment.Start)
                {
                    lblError.Text = "Unable to save schedule. Start Time must be before the End Time.";
                    e.Cancel = true;
                }
                else
                {
                    es.StartTime = e.Appointment.Start;
                    es.EndTime = e.Appointment.End;
                    es.Notes = e.Appointment.Subject;
                    switch (es.Save())
                    {
                        case Common.API.EmployeeSchedule.SaveResults.InvalidPosition:
                            lblError.Text = "Unable to save schedule. Ensure that the position is valid for the selected employee.";
                            e.Cancel = true;
                            break;
                        case Common.API.EmployeeSchedule.SaveResults.OverlappingAppointments:
                            lblError.Text = "Unable to save schedule. Ensure that the selected times do not conflict with an existing schedule.";
                            e.Cancel = true;
                            break;
                    }
                }

                scheduler.HideEditForm();

                //reload the screen
                PopulateSchedule(scheduler.SelectedDate);
            }
            catch (Exception ex)
            {
                lblError.Text = "Unable to save schedule. Position, Start Time and End Time are required.";
                Common.API.Logger.Publish(ex);
                e.Cancel = true;
                scheduler.HideEditForm();
            }
        }

        protected void scheduler_AppointmentCreated(object sender, Telerik.Web.UI.AppointmentCreatedEventArgs e)
        {
            try
            {
                e.Appointment.ToolTip = e.Appointment.Resources[0].Text + " (" + e.Appointment.Start.ToShortTimeString() + " to " + e.Appointment.End.ToShortTimeString() + ")";

                DataView dv = GetPositions().DefaultView;
                dv.RowFilter = "PositionId = '" + e.Appointment.Resources[1].Key + "'";
                if (dv.Count > 0)
                {
                    e.Appointment.Subject = dv[0]["Position"].ToString();
                    int color = Convert.ToInt32(dv[0]["Color"]);
                    e.Appointment.BackColor = System.Drawing.Color.FromArgb(color);
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            GetPositions().DefaultView.RowFilter = string.Empty;
        }

        protected void scheduler_AppointmentsPopulating(object sender, Telerik.Web.UI.AppointmentsPopulatingEventArgs e)
        {

        }

        protected void scheduler_AppointmentUpdate(object sender, Telerik.Web.UI.AppointmentUpdateEventArgs e)
        {
            try
            {
                Guid scheduleId = new Guid(e.Appointment.ID.ToString());
                Common.API.EmployeeSchedule es = new Common.API.EmployeeSchedule(scheduleId, base.CompanyId);
                //update the appointment data...

                //employee can change if dragging to a different row.
                es.EmployeeId = new Guid(e.ModifiedAppointment.Resources[0].Key.ToString());
                //don't allow update onto a total row
                if (es.EmployeeId == LAST_WEEK_ID || es.EmployeeId == TOTAL_HOURS_ID || es.EmployeeId == LAST_WEEK_SALES_ID)
                {
                    e.Cancel = true;
                    return;
                }
                es.PositionId = new Guid(e.Appointment.Resources[1].Key.ToString());
                es.StartTime = e.ModifiedAppointment.Start;
                es.EndTime = e.ModifiedAppointment.End;

                if (e.ModifiedAppointment.End <= e.ModifiedAppointment.Start)
                {
                    lblError.Text = "Unable to save schedule. Start Time must be before the End Time.";
                    e.Cancel = true;
                }
                else
                {
                    es.Notes = e.ModifiedAppointment.Description; //optoinal description for the scheduled timeslot 
                    switch (es.Save())
                    {
                        case Common.API.EmployeeSchedule.SaveResults.InvalidPosition:
                            lblError.Text = "Unable to save schedule. Ensure that the position is valid for the selected employee.";
                            e.Cancel = true;
                            break;
                        case Common.API.EmployeeSchedule.SaveResults.OverlappingAppointments:
                            lblError.Text = "Unable to save schedule. Ensure that the selected times do not conflict with an existing schedule.";
                            e.Cancel = true;
                            break;
                    }
                }

                scheduler.HideEditForm();

                //reload the screen
                PopulateSchedule(scheduler.SelectedDate);
            }
            catch (Exception ex)
            {
                lblError.Text = "Unable to save schedule. Position, Start Time and End Time are required.";
                Common.API.Logger.Publish(ex);
                e.Cancel = true;
                scheduler.HideEditForm();
            }

        }

        /// <summary>
        /// fired when each box that shows the employee name is created
        /// </summary>
        protected void scheduler_ResourceHeaderCreated(object sender, ResourceHeaderCreatedEventArgs e)
        {
            try
            {
                Label lblEmployee = (Label)e.Container.FindControl("lblEmployee");
                Label lblTotal = (Label)e.Container.FindControl("lblTotal");
                Label lblWeekly = (Label)e.Container.FindControl("lblWeekly");

                lblEmployee.Text = e.Container.Resource.Text;

                if (_scheduleData == null)
                {
                    _scheduleData = Common.API.EmployeeSchedule.GetLocationSchedule(base.CompanyId, base.CurrentLocation.LocationIdentifier, scheduler.SelectedDate, scheduler.SelectedDate.AddDays(1));
                }

                Guid id = new Guid(e.Container.Resource.Key.ToString());
                lblWeekly.Visible = false;

                if (id == LAST_WEEK_ID)
                {
                    lblTotal.Visible = true;
                    lblTotal.Text = _lastWeekTotalHours.ToString("#,##0.0#");
                }
                else if (id == TOTAL_HOURS_ID)
                {
                    lblTotal.Visible = true;
                    lblTotal.Text = _totalHours.ToString("#,##0.0#");
                }
                else if (id == LAST_WEEK_SALES_ID)
                {
                    lblTotal.Visible = true;
                    lblTotal.Text = "$" + _lastWeekTotalSales.ToString("###,###,##0.00");
                }
                else
                {

                    double totalHours = 0;
                    double weeklyHours = 0;

                    DataView weeklyHoursView = GetWeeklyHours(scheduler.SelectedDate).DefaultView;
                    DataView dv = _scheduleData.DefaultView;
                    dv.RowFilter = "EmployeeId = '" + e.Container.Resource.Key.ToString() + "'";

                    DataView dvPositions = GetPositions().DefaultView;
                    foreach (DataRowView dr in dv)
                    {
                        bool skip = false;
                        dvPositions.RowFilter = "PositionId = '" + dr["PositionId"].ToString() + "'";
                        if (dvPositions.Count > 0)
                        {
                            skip = Convert.ToBoolean(dvPositions[0]["IsTimeOff"]);
                        }


                        if (!skip)
                        {
                            DateTime endTime = Convert.ToDateTime(dr["EndTime"]);
                            DateTime startTime = Convert.ToDateTime(dr["StartTime"]);
                            TimeSpan diff = endTime.Subtract(startTime);
                            totalHours += diff.TotalHours;
                        }
                    }

                    weeklyHours = totalHours;
                    weeklyHoursView.RowFilter = "EmployeeId = '" + e.Container.Resource.Key.ToString() + "'";
                    if (weeklyHoursView.Count > 0)
                    {
                        weeklyHours = Convert.ToDouble(weeklyHoursView[0]["HoursWorked"]);
                    }


                    dvPositions.RowFilter = string.Empty;
                    weeklyHoursView.RowFilter = string.Empty;

                    lblWeekly.Visible = (weeklyHours > 0.0001);
                    lblWeekly.Text = weeklyHours.ToString("#,##0.0#");

                    lblTotal.Visible = (totalHours > 0.0001);
                    lblTotal.Text = totalHours.ToString("#,##0.0#");
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            GetPositions().DefaultView.RowFilter = string.Empty;
        }

        protected void scheduler_TimeSlotCreated(object sender, TimeSlotCreatedEventArgs e)
        {

            DataView dv = GetPositions().DefaultView;

            try
            {
                Guid resourceGuid = new Guid(e.TimeSlot.Resource.Key.ToString());





                if (resourceGuid == TOTAL_HOURS_ID)
                {
                    double count = 0;
                    foreach (Appointment a in scheduler.Appointments.GetAppointmentsInRange(e.TimeSlot.Start, e.TimeSlot.End))
                    {

                        bool skip = false;
                        dv.RowFilter = "PositionId = '" + a.Resources[1].Key + "'";
                        if (dv.Count > 0)
                        {
                            skip = Convert.ToBoolean(dv[0]["IsTimeOff"]);
                        }

                        if (!skip)
                        {
                            double diff = 0;
                            if (a.Start < e.TimeSlot.Start)
                            {
                                diff = e.TimeSlot.Start.Subtract(a.Start).TotalHours;
                            }
                            if (e.TimeSlot.End < a.End)
                            {
                                diff += a.End.Subtract(e.TimeSlot.End).TotalHours;
                            }

                            count += (a.Duration.TotalHours - diff);
                        }
                    }

                    Label totalHours = new Label();
                    totalHours.CssClass = "scheduleTotal";
                    totalHours.Style.Add(HtmlTextWriterStyle.TextAlign, "right");
                    totalHours.Text = count.ToString("#,##0.0#");
                    e.TimeSlot.Control.Controls.Clear();
                    e.TimeSlot.Control.Controls.Add(totalHours);
                    e.TimeSlot.CssClass = "scheduleTotal";
                }
                else if (resourceGuid == LAST_WEEK_ID)
                {
                    if (_priorWeekScheduleData == null)
                    {
                        //get the prior weeks data...
                        _priorWeekScheduleData = Common.API.EmployeeSchedule.GetLocationSchedule(base.CompanyId, base.CurrentLocation.LocationIdentifier, scheduler.SelectedDate.AddDays(-7), scheduler.SelectedDate.AddDays(-6));
                    }


                    //get all the rows that had data in the given timeslot
                    DataView dvTimeSlot = _priorWeekScheduleData.DefaultView;
                    DateTime timeSlotStartTime = e.TimeSlot.Start.AddDays(-7);
                    DateTime timeSlotEndTime = e.TimeSlot.End.AddDays(-7);

                    dvTimeSlot.RowFilter = "( '" + timeSlotStartTime.ToString("yyyy-MM-dd HH:mm:ss") + "' >= StartTime And '" + timeSlotStartTime.ToString("yyyy-MM-dd HH:mm:ss") + "' <= EndTime )"
                                            + " Or " +
                                           "( '" + timeSlotEndTime.ToString("yyyy-MM-dd HH:mm:ss") + "' >= StartTime And '" + timeSlotEndTime.ToString("yyyy-MM-dd HH:mm:ss") + "' <= EndTime )";

                    double count = 0;
                    foreach (DataRowView dr in dvTimeSlot)
                    {
                        DateTime startTime = Convert.ToDateTime(dr["StartTime"]);
                        DateTime endTime = Convert.ToDateTime(dr["EndTime"]);

                        bool skip = false;
                        dv.RowFilter = "PositionId = '" + dr["PositionId"].ToString() + "'";
                        if (dv.Count > 0)
                        {
                            skip = Convert.ToBoolean(dv[0]["IsTimeOff"]);
                        }

                        if (!skip)
                        {
                            double diff = 0;
                            if (startTime < timeSlotStartTime)
                            {
                                diff = timeSlotStartTime.Subtract(startTime).TotalHours;
                            }
                            if (timeSlotEndTime < endTime)
                            {
                                diff += endTime.Subtract(timeSlotEndTime).TotalHours;
                            }
                            TimeSpan duration = endTime.Subtract(startTime);
                            count += (duration.TotalHours - diff);
                        }
                    }
                    dvTimeSlot.RowFilter = string.Empty;

                    Label totalHours = new Label();
                    totalHours.CssClass = "scheduleTotal";
                    totalHours.Style.Add(HtmlTextWriterStyle.TextAlign, "right");
                    totalHours.Text = count.ToString("#,##0.0#");
                    e.TimeSlot.Control.Controls.Clear();
                    e.TimeSlot.Control.Controls.Add(totalHours);
                    e.TimeSlot.CssClass = "scheduleTotal";
                }
                else if (resourceGuid == LAST_WEEK_SALES_ID)
                {
                    //figure out the total sales per timeslot for last week.
                    DataTable lastWeekSales = GetLastWeekOrders(scheduler.SelectedDate);

                    DataView lastWeekSalesView = lastWeekSales.DefaultView;
                    DateTime timeSlotStartTime = e.TimeSlot.Start.AddDays(-7);
                    DateTime timeSlotEndTime = e.TimeSlot.End.AddDays(-7);

                    lastWeekSalesView.RowFilter = "FulfillmentDate >= '" + timeSlotStartTime.ToString("yyyy-MM-dd HH:mm:ss") + "' And  FulfillmentDate <= '" + timeSlotEndTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";

                    double totalHours = 0;
                    foreach (DataRowView dr in lastWeekSalesView)
                    {
                        totalHours += Convert.ToDouble(dr["Total"]);
                    }

                    lastWeekSalesView.RowFilter = string.Empty;

                    Label totalSales = new Label();
                    totalSales.CssClass = "scheduleTotal";
                    totalSales.Style.Add(HtmlTextWriterStyle.TextAlign, "right");
                    totalSales.Text = totalHours.ToString("$###,###,##0");
                    e.TimeSlot.Control.Controls.Clear();
                    e.TimeSlot.Control.Controls.Add(totalSales);
                    e.TimeSlot.CssClass = "scheduleTotal";
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            GetPositions().DefaultView.RowFilter = string.Empty;
        }

        protected void txtExpectedSales_TextChanged(object sender, EventArgs e)
        {
            UpdatePrefs();
        }

        protected void ddlStartHour_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePrefs();
        }

        protected void ddlEndHour_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePrefs();
        }

        protected void btnLastWeek_Click(object sender, EventArgs e)
        {
            DateTime currentDate = scheduler.SelectedDate;
            CopyFrom(currentDate.Date.AddDays(-7), currentDate);
        }
        protected void btnYesterday_Click(object sender, EventArgs e)
        {
            DateTime currentDate = scheduler.SelectedDate;
            CopyFrom(currentDate.Date.AddDays(-1), currentDate);
        }

        protected void btnEmailSchedule_Click(object sender, EventArgs e)
        {
            if (sendMessage.Value == "ok")
            {
                //prompt for message and then email
                messagePopup.ShowPopup();
            }
            else
            {
                EmailEmployeeSchedules(string.Empty);
            }
        }

        protected void calendar_DefaultViewChanged(object sender, DefaultViewChangedEventArgs e)
        {

        }

        protected void calendar_SelectionChanged(object sender, SelectedDatesEventArgs e)
        {
            if (calendar.SelectedDates.Count > 0)
            {
                PopulateSchedule(calendar.SelectedDate);
                PopulatePreferences(calendar.SelectedDate);

            }
        }

        private static void DoEmailEmployeeSchedule(object state)
        {
            try
            {
                EmployeeScheduleParams esp = (EmployeeScheduleParams)state;

                //send an email to each employee with their scheduled report....
                DataSet employees = Employee.GetEmployeesForLocation(esp.Location.CompanyId, esp.Location.LocationIdentifier, false, string.Empty);
                Reports reports = new Reports(esp.Location.CompanyId, "Employee Schedule");

                Microsoft.Reporting.WebForms.LocalReport lr = new Microsoft.Reporting.WebForms.LocalReport();
                lr.ReportPath = esp.ReportPath;

                foreach (DataRow dr in employees.Tables[0].Rows)
                {
                    if (dr["Email"] == DBNull.Value)
                    {
                        //skip employees without an email...
                        continue;
                    }

                    ReportSettings settings = new ReportSettings();
                    settings.CompanyIdentifier = esp.Location.CompanyIdentifier;
                    settings.Details = "false";
                    settings.EndDate = esp.ScheduleDate.AddDays(7).ToShortDateString();
                    settings.Format = "Text";
                    settings.Location = esp.Location.LocationIdentifier;
                    settings.ReportName = "Employee Schedule";
                    settings.StartDate = esp.ScheduleDate.ToShortDateString();// scheduler.SelectedDate.ToShortDateString();
                    settings.Units = "false";
                    settings.Report = reports;

                    Guid employeeId = new Guid(dr["EmployeeId"].ToString());
                    string email = dr["Email"].ToString();
                    string name = dr["EmployeeName"].ToString();
                    string subject = string.Format("Work schedule for {0} to {1}", settings.StartDate, settings.EndDate);

                    System.Data.SqlClient.SqlParameter param = new System.Data.SqlClient.SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
                    param.Value = employeeId;
                    settings.AppendDBParam(param);

                    byte[] reportBytes = Common.API.ReportUtility.ProcessAndRenderReport(lr, settings, ReportSettings.ReportRenderFormat.PDF);
                    System.IO.MemoryStream stream = new System.IO.MemoryStream(reportBytes);
                    stream.Seek(0, System.IO.SeekOrigin.Begin);
                    System.Net.Mail.Attachment a = new System.Net.Mail.Attachment(stream, name + " - Schedule.pdf");

                    Email.SendEmail(Email.DefaultFromEmail, email, subject, string.Format(_messageBody, esp.Body, subject), null, a);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private class EmployeeScheduleParams
        {
            public Locations Location;
            public DateTime ScheduleDate;
            public string ReportPath;
            public string Body;
        }

        private void EmailEmployeeSchedules(string body)
        {
            try
            {
                EmployeeScheduleParams p = new EmployeeScheduleParams();
                p.Location = base.CurrentLocation;
                p.ScheduleDate = scheduler.SelectedDate;
                p.ReportPath = Server.MapPath("~/Web/Reporting/Reports/Food/EmployeeSchedule_Text.rdlc");

                p.Body = "  " + body + System.Environment.NewLine + System.Environment.NewLine;
                System.Threading.ThreadPool.QueueUserWorkItem(DoEmailEmployeeSchedule, p);


            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void messagePopup_OnMessageComplete(string body)
        {
            EmailEmployeeSchedules(body);
        }


        private const string _messageBody = @"
<table style='font-family:Trebuchet MS'>
	<tr>
		<td>{0}</td>
	</tr>    
	<tr>
		<td>{1} is attached</td>
	</tr>    
</table>
";
    }
}