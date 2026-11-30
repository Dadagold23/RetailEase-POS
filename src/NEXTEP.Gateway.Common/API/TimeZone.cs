using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API
{

    public class TimeZone
    {
        public int TimeZoneId { get; set; }
        public string DisplayName { get; set; }
        public string FullName { get; set; }
        public int Offset { get; set; }

        private TimeZoneInfo _tzInfo = null;

        public TimeZoneInfo GetInfo()
        {
            if (_tzInfo == null)
            {
                _tzInfo = TimeZoneInfo.FindSystemTimeZoneById(FullName);
            }
            return _tzInfo;
        }


        private static Dictionary<int, TimeZone> _timeZones;
        private static object _cacheLock = new object();
        private static TimeZone _defaultTimeZone = null;


        public static TimeZone GetDefaultTimeZone()
        {
            if (_defaultTimeZone == null)
            {
                RefreshCache(false);
            }

            return _defaultTimeZone;
        }

        public static void BindDropDown(System.Web.UI.WebControls.DropDownList ddl, Users user = null)
        {
            ddl.Items.Clear();
            Dictionary<int, TimeZone> timeZones = _timeZones;

            //TODO: filter timezone list down to the valid timezone the user is in based on location rights
            foreach(TimeZone tz in timeZones.Values)
            {
                ddl.Items.Add(new System.Web.UI.WebControls.ListItem(tz.DisplayName, tz.TimeZoneId.ToString()));
            }
        }


        /// <summary>
        /// pull a timezone name by id (will pull from the cache)
        /// </summary>
        /// <param name="timeZoneId"></param>
        /// <returns></returns>
        public static TimeZone GetTimeZoneById(int timeZoneId)
        {
            Dictionary<int, TimeZone> timeZones = _timeZones;
            if (timeZones == null)
            {
                timeZones = RefreshCache(false);
            }

            if (timeZones.ContainsKey(timeZoneId))
            {
                return timeZones[timeZoneId];
            }
            else
            {
                return _defaultTimeZone;
            }
        }

        public static Dictionary<int, TimeZone> RefreshCache(bool force)
        {
            Dictionary<int, TimeZone> timeZones = new Dictionary<int, TimeZone>();

            lock (_cacheLock)
            {
                if (_timeZones == null || force)
                {
                    using (System.Data.IDbConnection con = Utilities.Database.GetMyNextepSqlConnection())
                    {
                        NEXTEP.Log.Logger.Publish(Log.LogLevel.Informational, "TimeZone - loading timezone cache");
                        IEnumerable<TimeZone> list = Utilities.Database.Query<TimeZone>(con, "TimeZone_GetAll");
                        timeZones = new Dictionary<int, TimeZone>(list.Count());
                        foreach (TimeZone tz in list)
                        {
                            if (_defaultTimeZone == null)
                            {
                                _defaultTimeZone = tz; //first one will be EST
                            }
                            timeZones.Add(tz.TimeZoneId, tz);
                        }

                        _timeZones = timeZones;
                        NEXTEP.Log.Logger.Publish(Log.LogLevel.Informational, $"TimeZone - timezone cache loaded. {timeZones.Count.ToString() } timezones loaded.");
                    }
                }
                else
                {
                    timeZones = _timeZones;
                }
            }
            return timeZones;
        }
    }
}
