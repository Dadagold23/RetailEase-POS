using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Xml;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Threading;

namespace NEXTEP.Gateway.Common.API
{
    public class EmployeeSchedule
    {
        public enum SaveResults
        {
            Success = 0,
            OverlappingAppointments = -100,
            InvalidPosition = -101,
        }

        private Guid _employeeScheduleId = Guid.Empty;

        private Guid _employeeId = Guid.Empty;
        private Guid _positionId = Guid.Empty;
        private string _companyId;
        private string _locationIdentifier;
        private Guid _userId = Guid.Empty;
        private DateTime _startTime;
        private DateTime _endTime;
        private string _notes = string.Empty;
        private string _CrunchTimeShiftType = string.Empty;
        private bool _ScheduleFromCrunchTime = false;

        public EmployeeSchedule(string companyId, string locationIdentifier, Guid userId)
        {
            _companyId = companyId;
            _locationIdentifier = locationIdentifier;
            _userId = userId;
        }

        public EmployeeSchedule(Guid employeeScheduleId, string companyId)
        {
            _employeeScheduleId = employeeScheduleId;
            _companyId = companyId;

            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@EmployeeScheduleId", SqlDbType.UniqueIdentifier);
                prm[0].Value = _employeeScheduleId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "EmployeeSchedule_GetSchedule", prm);
                DataRow dr = ds.Tables[0].Rows[0];

                _locationIdentifier = dr["LocationNumber"].ToString();

                StartTime = Convert.ToDateTime(dr["StartTime"]);
                EndTime = Convert.ToDateTime(dr["EndTime"]);

                EmployeeId = (Guid)dr["EmployeeId"];
                PositionId = (Guid)dr["PositionId"];

                Notes = dr["Notes"].ToString();
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public DateTime StartTime
        {
            get { return _startTime; }
            set { _startTime = value; }
        }

        public DateTime EndTime
        {
            get { return _endTime; }
            set { _endTime = value; }
        }

        public Guid EmployeeId
        {
            get { return _employeeId; }
            set { _employeeId = value; }
        }

        public Guid PositionId
        {
            get { return _positionId; }
            set { _positionId = value; }
        }

        public Guid EmployeeScheduleId
        {
            get { return _employeeScheduleId; }
            set { _employeeScheduleId = value; }
        }

        public string Notes
        {
            get { return _notes; }
            set { _notes = value; }
        }

        public string CrunchTimeShiftType
        {
            get { return _CrunchTimeShiftType; }
            set { _CrunchTimeShiftType = value; }
        }

        public bool ScheduleFromCrunchTime
        {
            get { return _ScheduleFromCrunchTime; }
            set { _ScheduleFromCrunchTime = value; }
        }

        /// <summary>
        /// deletes a specific schedule record
        /// </summary>
        public static bool DeleteSchedule(Guid employeeScheduleId, string companyId, string locationIdentifier)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@EmployeeScheduleId", SqlDbType.UniqueIdentifier);
                prm[0].Value = employeeScheduleId;

                int ret = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeeSchedule_DeleteSchedule", prm);
                if (ret == -1)
                {
                    return false;
                }
                LaborChangeTracking.TrackLaborChange(companyId, locationIdentifier, LaborChangeTracking.LaborCategory.EmployeeSchedule, true, false);
                Publish(companyId, locationIdentifier);

                return true;
            }
            finally
            {
                sqlConn.Close();
            }
        }
        //Removes all schedules associated with an employee's position in preparation to remove employee position. Used for CrunchTime
        public static bool DeleteScheduleforPosition(string employeePositionId, string companyId, string locationIdentifier)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@PositionId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(employeePositionId);

                int ret = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeeSchedule_DeleteSchedulesForPosition", prm);
                if (ret == -1)
                {
                    return false;
                }
                LaborChangeTracking.TrackLaborChange(companyId, locationIdentifier, LaborChangeTracking.LaborCategory.EmployeeSchedule, true, false);
                Publish(companyId, locationIdentifier);

                return true;
            }
            finally
            {
                sqlConn.Close();
            }
        }


        /// <summary>
        /// clears an employee's schedule for a given day...
        /// </summary>
        public static bool ClearSchedule(string companyId, string locationIdentifier, Guid employeeId, DateTime scheduleDate)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
                prm[0].Value = employeeId;
                prm[1] = new SqlParameter("@ScheduleDay", SqlDbType.DateTime);
                prm[1].Value = scheduleDate;

                int ret = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeeSchedule_ClearSchedule", prm);
                if (ret == -1)
                {
                    return false;
                }

                LaborChangeTracking.TrackLaborChange(companyId, locationIdentifier, LaborChangeTracking.LaborCategory.EmployeeSchedule, true, false);
                Publish(companyId, locationIdentifier);

                return true;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public SaveResults Save()
        {
            SaveResults result;
            if (_employeeScheduleId == Guid.Empty)
            {
                result = AddSchedule();
            }
            else
            {
                result = UpdateSchedule();
            }


            if (result == SaveResults.Success)
            {
                LaborChangeTracking.TrackLaborChange(_companyId, _locationIdentifier, LaborChangeTracking.LaborCategory.EmployeeSchedule, true, false);
                Publish(this._companyId, this._locationIdentifier);
            }

            return result;
        }


        /// <summary>
        /// deletes a specific schedule record
        /// </summary>
        private SaveResults UpdateSchedule()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[9];
                prm[0] = new SqlParameter("@EmployeeScheduleId", SqlDbType.UniqueIdentifier);
                prm[0].Value = _employeeScheduleId;
                prm[1] = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
                prm[1].Value = _employeeId;
                prm[2] = new SqlParameter("@PositionId", SqlDbType.UniqueIdentifier);
                prm[2].Value = _positionId;
                prm[3] = new SqlParameter("@StartTime", SqlDbType.DateTime);
                prm[3].Value = _startTime;
                prm[4] = new SqlParameter("@EndTime", SqlDbType.DateTime);
                prm[4].Value = _endTime;
                prm[5] = new SqlParameter("@Notes", SqlDbType.VarChar, 512);
                prm[5].Value = _notes;
                prm[6] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[6].Value = Users.GetCurrentLoggedInUserId();
                prm[7] = new SqlParameter("CrunchTimeShiftType", SqlDbType.VarChar, 512);
                prm[7].Value = CrunchTimeShiftType;
                prm[8] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[8].Direction = ParameterDirection.ReturnValue;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeeSchedule_UpdateSchedule", prm);

                int ret = int.Parse(prm[8].Value.ToString());
                switch (ret)
                {
                    case -100:
                        return SaveResults.OverlappingAppointments;
                    case -101:
                        return SaveResults.InvalidPosition;
                    case 0:
                    case 1:
                        return SaveResults.Success;
                }

                return SaveResults.OverlappingAppointments;
            }
            finally
            {
                sqlConn.Close();
            }
        }


        /// <summary>
        /// deletes a specific schedule record
        /// </summary>
        private SaveResults AddSchedule()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);
            try
            {
                _employeeScheduleId = Guid.NewGuid();
                SqlParameter[] prm = new SqlParameter[10];
                prm[0] = new SqlParameter("@EmployeeScheduleId", SqlDbType.UniqueIdentifier);
                prm[0].Value = _employeeScheduleId;
                prm[1] = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
                prm[1].Value = _employeeId;
                prm[2] = new SqlParameter("@PositionId", SqlDbType.UniqueIdentifier);
                prm[2].Value = _positionId;
                prm[3] = new SqlParameter("@StartTime", SqlDbType.DateTime);
                prm[3].Value = _startTime;
                prm[4] = new SqlParameter("@EndTime", SqlDbType.DateTime);
                if (_endTime == DateTime.MinValue)
                {
                    _endTime = DateTime.Parse("1/1/1753 12:00:00 AM");
                }
                prm[4].Value = _endTime;
                prm[5] = new SqlParameter("@Notes", SqlDbType.VarChar, 512);
                prm[5].Value = _notes;
                prm[6] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                if (_userId != Guid.Empty)
                {
                    prm[6].Value = _userId;
                }
                else
                {
                    prm[6].Value = Users.GetCurrentLoggedInUserId();
                }
                prm[7] = new SqlParameter("@CrunchTimeShiftType", SqlDbType.VarChar, 512);
                prm[7].Value = _CrunchTimeShiftType;
                prm[8] = new SqlParameter("@ScheduleFromCrunchTime", SqlDbType.Bit);
                prm[8].Value = _ScheduleFromCrunchTime;
                prm[9] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[9].Direction = ParameterDirection.ReturnValue;


                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeeSchedule_AddSchedule", prm);

                int ret = int.Parse(prm[9].Value.ToString());
                switch (ret)
                {
                    case -100:
                        return SaveResults.OverlappingAppointments;
                    case -101:
                        return SaveResults.InvalidPosition;
                    case 0:
                    case 1:
                        return SaveResults.Success;
                }

                return SaveResults.OverlappingAppointments;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// returns the location's entire schedule for a date range
        /// </summary>
        public static DataTable GetLocationSchedule(string companyId, string locationIdentifier,
                                            DateTime startDate, DateTime endDate)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@StartTime", SqlDbType.DateTime);
                prm[1].Value = startDate;
                prm[2] = new SqlParameter("@EndTime", SqlDbType.DateTime);
                prm[2].Value = endDate;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "EmployeeSchedule_GetForLocation", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }


        /// <summary>
        /// returns all employees and the number of hours scheduled for the week that the scheduledData falls in
        /// week start day is determined by a setting and defuaults to monday
        /// </summary>
        public static DataTable GetWeeklyHoursForEmployees(Locations loc, DateTime scheduleDate)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(loc.CompanyId);
            DataSet ds = new DataSet();
            try
            {

                //figure out the start and end dates to search usign the 
                DayOfWeek startDay;
                if (!Enum.TryParse<DayOfWeek>(Setting.GetSetting(loc, Setting.SettingType.FirstDayOfWorkWeek, "Monday"), out startDay))
                {
                    startDay = DayOfWeek.Monday;
                }

                int diff = (int)startDay - (int)scheduleDate.DayOfWeek;
                if (diff > 0)
                {
                    diff = -7 + diff;
                }

                DateTime weekStartDay = scheduleDate.Date.AddDays(diff);
                DateTime weekEndDay = weekStartDay.AddDays(7);

                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[0].Value = loc.LocationIdentifier;
                prm[1] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[1].Value = weekStartDay;
                prm[2] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[2].Value = weekEndDay;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "EmployeeSchedule_GetWeeklyHours", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }


        /// <summary>
        /// returns the estimated hours based on expected sales. This data is pulled from the EstimatedHours lookup table
        /// </summary>
        public static decimal GetEstimatedHours(string companyId, string locationIdentifier, decimal expectedSales)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@EstimatedSales", SqlDbType.Decimal);
                prm[1].Value = expectedSales;
                prm[1].Precision = 18;
                prm[1].Scale = 2;
                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "EmployeeSchedule_GetEstimatedHours", prm);
                if (ds.Tables[0].Rows.Count == 0 || ds.Tables[0].Rows[0]["Hours"] == DBNull.Value)
                {
                    return 0m;
                }
                else
                {
                    return (decimal)ds.Tables[0].Rows[0]["Hours"];
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Will delete the current schedule on the copyToDate day and replace with a copy of the schedule from the copyFromDate day
        /// </summary>
        public static bool CopySchedule(string companyId, string locationIdentifier, DateTime copyFromDate, DateTime copyToDate)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            copyFromDate = copyFromDate.Date;
            copyToDate = copyToDate.Date;

            if (copyToDate < DateTime.Today)
            {
                return false;
            }

            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@CopyFromDate", SqlDbType.DateTime);
                prm[1].Value = copyFromDate;
                prm[2] = new SqlParameter("@CopyToDate", SqlDbType.DateTime);
                prm[2].Value = copyToDate;
                prm[3] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[3].Value = Users.GetCurrentLoggedInUserId();
                prm[4] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[4].Direction = ParameterDirection.ReturnValue;
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeeSchedule_CopySchedule", prm);

                int ret = int.Parse(prm[4].Value.ToString());
                if (ret >= 0)
                {
                    LaborChangeTracking.TrackLaborChange(companyId, locationIdentifier, LaborChangeTracking.LaborCategory.EmployeeSchedule, true, false);
                    Publish(companyId, locationIdentifier);
                    return true;
                }

                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        [Serializable]
        public class SchedulePreference
        {
            public DateTime ScheduleDay;
            public DateTime? StartTime;
            public DateTime? EndTime;
            public decimal? EstimatedSales;
            public int EmployeeStartHour;
            public int EmployeeEndHour;
            public int? TimeslotDuration;
        }

        /// <summary>
        /// Get the preferences for a given date...
        /// </summary>
        public static SchedulePreference GetSchedulePreference(string companyId, string locationIdentifier, DateTime scheduleDay)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@ScheduleDay", SqlDbType.DateTime);
                prm[1].Value = scheduleDay.Date;
                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "EmployeeSchedulePreference_GetPreference", prm);

                SchedulePreference sp = new SchedulePreference();
                sp.ScheduleDay = scheduleDay.Date;

                DataTable dt = ds.Tables[0];
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                    if (dr["EstimatedSales"] != DBNull.Value)
                    {
                        sp.EstimatedSales = Convert.ToDecimal(dr["EstimatedSales"]);
                    }
                    sp.EmployeeStartHour = Convert.ToInt32(dr["EmployeeStartHour"]);
                    sp.EmployeeEndHour = Convert.ToInt32(dr["EmployeeEndHour"]);

                    if (dr["StartTime"] != DBNull.Value)
                    {
                        sp.StartTime = Convert.ToDateTime(dr["StartTime"]);
                    }
                    if (dr["EndTime"] != DBNull.Value)
                    {
                        sp.EndTime = Convert.ToDateTime(dr["EndTime"]);
                    }
                    if (dr["TimeslotDuration"] != DBNull.Value)
                    {
                        sp.TimeslotDuration = Convert.ToInt32(dr["TimeslotDuration"]);
                    }
                }
                else
                {
                    sp.EmployeeStartHour = 7;
                    sp.EmployeeEndHour = 22;
                    sp.TimeslotDuration = 30;//default to 30 minutes...
                }

                return sp;
            }
            finally
            {
                sqlConn.Close();
            }
        }


        /// <summary>
        /// set the preferences for a given date...
        /// </summary>
        public static void SetSchedulePreference(string companyId, string locationIdentifier, SchedulePreference preference)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[7];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@ScheduleDay", SqlDbType.DateTime);
                prm[1].Value = preference.ScheduleDay;
                prm[2] = new SqlParameter("@StartTime", SqlDbType.DateTime);
                if (preference.StartTime.HasValue)
                {
                    prm[2].Value = preference.StartTime.Value;
                }
                prm[3] = new SqlParameter("@EndTime", SqlDbType.DateTime);
                if (preference.EndTime.HasValue)
                {
                    prm[3].Value = preference.EndTime.Value;
                }
                prm[4] = new SqlParameter("@EstimatedSales", SqlDbType.Money);
                if (preference.EstimatedSales.HasValue)
                {
                    prm[4].Value = preference.EstimatedSales.Value;
                }
                prm[5] = new SqlParameter("@TimeslotDuration", SqlDbType.Int);
                if (preference.TimeslotDuration.HasValue)
                {
                    prm[5].Value = preference.TimeslotDuration.Value;
                }
                prm[6] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[6].Value = Users.GetCurrentLoggedInUserId();
                int ret = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeeSchedulePreference_SetPreference", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }


        /// <summary>
        /// Writes out the employeeschedule.xml file given the companyid and locationidentifier passed in.
        /// 
        /// sample xml that will be written out: 
        ///<EMPLOYEESSCHEDULE>
        /// <EMPLOYEE guid=""  >
        ///     <SCHEDULE starttime="2011-07-29 07:30:00" endtime="2011-07-29 14:30:00" position="Cashier" hourlyrate="12.50" />
        ///     <SCHEDULE starttime="2011-07-29 14:30:00" endtime="2011-07-29 16:30:00" position="CleanUp" hourlyrate="10.00" />
        /// </EMPLOYEE>
        ///</EMPLOYEESSCHEDULE>
        ///
        /// </summary>
        public static void WriteXml(XmlWriter writer, string companyId, string locationIdentifier)
        {
            try
            {
                //return the schedule for the next year..
                DataTable dt = GetLocationSchedule(companyId, locationIdentifier, DateTime.Today, DateTime.Today.AddDays(365));
                writer.WriteStartElement("EMPLOYEESSCHEDULE");
                string lastEmployee = string.Empty;
                bool isFirst = true;
                foreach (DataRow dr in dt.Rows)
                {
                    string employeeId = dr["EmployeeId"].ToString();

                    if (lastEmployee != employeeId)
                    {
                        lastEmployee = employeeId;
                        if (!isFirst)
                        {
                            writer.WriteEndElement();
                        }
                        isFirst = false;
                        writer.WriteStartElement("EMPLOYEE");
                        writer.WriteAttributeString("guid", dr["EmployeeId"].ToString());
                    }
                    writer.WriteStartElement("SCHEDULE");

                    writer.WriteAttributeString("starttime", Convert.ToDateTime(dr["StartTime"]).ToString("yyyy-MM-dd hh:mm:ss tt"));
                    writer.WriteAttributeString("endtime", Convert.ToDateTime(dr["EndTime"]).ToString("yyyy-MM-dd hh:mm:ss tt"));
                    writer.WriteAttributeString("positioncode", dr["PositionCode"].ToString());
                    writer.WriteAttributeString("position", dr["PositionName"].ToString());

                    writer.WriteAttributeString("hourlyrate", (dr["HourlyRate"] == DBNull.Value) ? string.Empty : Convert.ToDecimal(dr["HourlyRate"]).ToString("0.00"));

                    writer.WriteEndElement();
                }

                //close off the last employee element
                if (dt.Rows.Count > 0)
                {
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }


        private class PublishSchedule
        {
            public string CompanyId;
            public string LocationIdentifier;
            public DateTime publishTime;
            public Timer PublishTimer;
        }

        private static Dictionary<string, PublishSchedule> _waitingOnPublish = new Dictionary<string, PublishSchedule>();

        //throttled publish of the employee schedule to prevent mynextep from sending them over and over while a user is make schedule changes 
        //the result of this though is that the publish is delayed by 1 minute from thetime the user stops makign changes
        public static void Publish(string companyId, string locationIdentifier)
        {
            lock (_waitingOnPublish)
            {
                if (_waitingOnPublish.ContainsKey(companyId + locationIdentifier))
                {
                    //publishing again, just update the time to wait another minute
                    PublishSchedule ps = _waitingOnPublish[companyId + locationIdentifier];
                    ps.publishTime = DateTime.Now.AddMinutes(1);
                    ps.PublishTimer.Change(60000, System.Threading.Timeout.Infinite);
                }
                else
                {
                    //no other pending publish, wait just a minute before firing...
                    PublishSchedule ps = new PublishSchedule();
                    ps.CompanyId = companyId;
                    ps.LocationIdentifier = locationIdentifier;
                    ps.publishTime = DateTime.Now.AddMinutes(1);
                    _waitingOnPublish.Add(companyId + locationIdentifier, ps);
                    ps.PublishTimer = new Timer(new TimerCallback(OnPublish), ps, 60000, System.Threading.Timeout.Infinite);
                }
            }
        }


        private static void OnPublish(object state)
        {
            bool publish = false;
            PublishSchedule ps = (PublishSchedule)state;

            lock (_waitingOnPublish)
            {
                if (ps.publishTime <= DateTime.Now)
                {
                    if (_waitingOnPublish.ContainsKey(ps.CompanyId + ps.LocationIdentifier))
                    {
                        publish = true;
                        _waitingOnPublish.Remove(ps.CompanyId + ps.LocationIdentifier);
                    }
                }
            }

            if (publish)
            {
                PublishToServer(ps.CompanyId, ps.LocationIdentifier);
            }
        }



        public static void PublishToServer(string companyId, string locationIdentifier)
        {
            // Publish changes out to the local server.
            try
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                XmlWriter writer = XmlTextWriter.Create(sb, settings);
                writer.WriteStartElement("SAVEEMPLOYEESCHEDULE");
                writer.WriteAttributeString("locationid", locationIdentifier);
                Common.API.EmployeeSchedule.WriteXml(writer, companyId, locationIdentifier);
                writer.WriteEndElement();
                writer.Close();


                Utilities.LicensingUtility.SendCommand(Locations.GetLocation(companyId, locationIdentifier), "SAVEEMPLOYEESCHEDULE", sb.ToString());

                // Track that the publish happened.
                LaborChangeTracking.TrackLaborChange(companyId, locationIdentifier, LaborChangeTracking.LaborCategory.EmployeeSchedule, false, true);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }
    }
}
