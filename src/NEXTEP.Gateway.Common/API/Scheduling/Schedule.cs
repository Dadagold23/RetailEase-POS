using System;
using System.Data;
using Dapper;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.Scheduling
{
    /// <summary>
    /// represents a Schedule record from the DB
    /// </summary>
    public class Schedule
    {
        public Schedule()
        {
        }

        public Schedule(System.Data.DataRow dr)
        {
            ScheduleId = Convert.ToInt32(dr["ScheduleId"]);
            Frequency = (FrequencyType)Convert.ToInt32(dr["Frequency"]);
            SubFrequency = Convert.ToInt32(dr["SubFrequency"]);
            StartDate = Convert.ToDateTime(dr["StartDate"]);
            if (dr["EndDate"] != DBNull.Value)
            {
                EndDate = Convert.ToDateTime(dr["EndDate"]);
            }
            DayOfMonth = Convert.ToInt32(dr["DayOfMonth"]);

            FrequencyWeekDay = (FrequencyDayType)Convert.ToInt32(dr["FrequencyWeekDay"]);

            HourToRun = Convert.ToInt32(dr["HourToRun"]);
            TimeZoneId = Convert.ToInt32(dr["TimeZoneId"]);
        }

        public static Schedule Get(int scheduleJobId)
        {
            Schedule schedule = new Schedule();
            using (IDbConnection myNextepDB = Database.GetMyNextepSqlConnection())
            {
                try
                {
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@ScheduleJobId", scheduleJobId);

                    schedule = myNextepDB.QueryFirstOrDefault<Schedule>("Schedule_Get", parameters, commandType: CommandType.StoredProcedure);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return schedule;
        }

        public int ScheduleId { get; set; }
        public string Name { get; set; }

        public FrequencyType Frequency { get; set; }
        public int SubFrequency { get; set; } //every X Days/Weeks/Months

        public DateTime StartDate { get; set; }

        /// <summary>
        /// when the schedule ends... if null then it has no end date
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// used only for monthly frequency... what day of the month to run
        /// </summary>
        public int DayOfMonth { get; set; }

        /// <summary>
        /// used for weekly frequency
        /// </summary>
        public FrequencyDayType FrequencyWeekDay { get; set; }

        /// <summary>
        /// 0-23... what hour of the day to run the schedule
        /// </summary>
        public int HourToRun { get; set; }

        public int TimeZoneId { get; set; }

        public TimeZone GetTimeZone()
        {
            return TimeZone.GetTimeZoneById(TimeZoneId);
        }

        public DateTime NextRunDateTime(DateTime runDateTime)
        {
            switch (Frequency)
            {
                case FrequencyType.Monthly:
                    int daysInMonth = DateTime.DaysInMonth(runDateTime.Year, runDateTime.Month);
                    int dayOfMonth = DayOfMonth;
                    if (DayOfMonth > daysInMonth) { dayOfMonth = daysInMonth; }

                    if (dayOfMonth >= runDateTime.Day && HourToRun >= runDateTime.TimeOfDay.Hours)
                    {
                        //not past current schedule run time
                        //every x months, but count this one...therefore SubFrequency - 1.
                        int daysInNextMonth = DateTime.DaysInMonth(runDateTime.AddMonths(SubFrequency).Year, runDateTime.AddMonths(SubFrequency).Month);
                        if (DayOfMonth > daysInNextMonth) { dayOfMonth = daysInNextMonth; }
                        runDateTime = new DateTime(runDateTime.AddMonths(SubFrequency - 1).Year, runDateTime.AddMonths(SubFrequency - 1).Month, dayOfMonth, HourToRun, 0, 0);
                    }
                    else
                    {
                        //past the current schedule.  find the next month and start
                        int daysInNextMonth = DateTime.DaysInMonth(runDateTime.AddMonths(SubFrequency).Year, runDateTime.AddMonths(SubFrequency).Month);
                        dayOfMonth = DayOfMonth;
                        if (DayOfMonth > daysInNextMonth) { dayOfMonth = daysInNextMonth; }
                        runDateTime = new DateTime(runDateTime.AddMonths(SubFrequency).Year, runDateTime.AddMonths(SubFrequency).Month, dayOfMonth, HourToRun, 0, 0);
                    }

                    return runDateTime;

                case FrequencyType.Weekly:
                    if (DayOfWeek() == runDateTime.DayOfWeek && HourToRun > runDateTime.Hour && runDateTime.AddDays(7*SubFrequency) > DateTime.Now)
                    {
                        //supposed to run on this weekday, and i haven't missed it.  
                        //every x weeks, but count this one...therefore (SubFrequency * 7) - 7
                        runDateTime = new DateTime(runDateTime.AddDays((SubFrequency * 7)-7).Year, runDateTime.AddDays((SubFrequency * 7)-7).Month, runDateTime.AddDays((SubFrequency * 7)-7).Day, HourToRun, 0, 0);
                    }
                    else if (DayOfWeek() == runDateTime.DayOfWeek) //supposed to run on this weekday, but time is past.
                    {
                        //find the next run time
                        DateTime nextWeekDay = GetNextWeekday(runDateTime.AddDays(1), DayOfWeek().Value);
                        runDateTime = new DateTime(nextWeekDay.AddDays((SubFrequency * 7)-7).Year, nextWeekDay.AddDays((SubFrequency * 7)-7).Month, nextWeekDay.AddDays((SubFrequency * 7)-7).Day, HourToRun, 0, 0);
                    }
                    else if(DayOfWeek() != null)
                    {
                        DateTime nextWeekDay = GetNextWeekday(runDateTime, DayOfWeek().Value);
                        runDateTime = new DateTime(nextWeekDay.AddDays((SubFrequency * 7)).Year, nextWeekDay.AddDays((SubFrequency * 7)).Month, nextWeekDay.AddDays((SubFrequency * 7)).Day, HourToRun, 0, 0);
                    }
                    else //DayOfWeek returns null if it runs every day
                    {
                        if (runDateTime < DateTime.Now)
                        {
                            runDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day + 1, HourToRun, 0, 0);
                        }
                        else
                        {
                            runDateTime = new DateTime(runDateTime.Year, runDateTime.Month, runDateTime.Day + 1, HourToRun, 0, 0);
                        }
                    }

                    return runDateTime;

                case FrequencyType.Daily:
                    if (HourToRun > runDateTime.Hour)
                    {
                        //every x days, but count this one...therefore SubFrequency - 1.
                        runDateTime = new DateTime(runDateTime.AddDays(SubFrequency - 1).Year, runDateTime.AddDays(SubFrequency - 1).Month, runDateTime.AddDays(SubFrequency - 1).Day, HourToRun, 0, 0);
                    }
                    else
                    {
                        runDateTime = new DateTime(runDateTime.AddDays(SubFrequency).Year, runDateTime.AddDays(SubFrequency).Month, runDateTime.AddDays(SubFrequency).Day, HourToRun, 0, 0);
                    }

                    return runDateTime;
            }

            return runDateTime.AddDays(1);
        }

        private DayOfWeek? DayOfWeek()
        {
            DayOfWeek dayOfWeek;

            if (Enum.TryParse<DayOfWeek>(FrequencyWeekDay.ToString(), out dayOfWeek))
            {
                return dayOfWeek;
            }

            return null;
        }

        private static DateTime GetNextWeekday(DateTime start, DayOfWeek day)
        {
            // The (... + 7) % 7 ensures we end up with a value in the range [0, 6]
            int daysToAdd = ((int)day - (int)start.DayOfWeek + 7) % 7;
            return start.AddDays(daysToAdd);
        }

        public DateTime PreviousCycleDateTime(DateTime runDateTime)
        {
            TimeZone tz = GetTimeZone();
            DateTime localTime = runDateTime;

            if (tz.TimeZoneId != TimeZone.GetDefaultTimeZone().TimeZoneId)
            {
                // convert to schedule's timezone and then compare so the hours match up
                TimeZoneInfo tzi = tz.GetInfo();
                localTime = TimeZoneInfo.ConvertTime(runDateTime, tzi);
            }

            DateTime previousCycleTime = StartDate;
            DateTime workingTime = StartDate;
            DateTime nextWorkingTime;
            DateTime oldNextWorkingTime = DateTime.MinValue;

            int loopMax = 10000;

            //figure out the maximum number of loops this should have
            if (StartDate != null)
            {
                TimeSpan timeSpan = DateTime.Now - StartDate;
                int days = timeSpan.Days;
                if(days < 0)
                {
                    days = days * -1;
                }
                loopMax = days + 45; // add 45 days to make sure there is pleanty of time to find the right date. 
            }

            //initiate the loop counter. 
            int loopCounter = 0;
            while (workingTime <= localTime)
            {
                nextWorkingTime = NextRunDateTime(workingTime);

                //Infite loop prevention Area
                //Shouldnt go longer than the maximum number of daily iterations. 
                if (loopCounter > loopMax) 
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, $"Infinite Loop Hit! Over {loopMax} attemps made in a single while. Please invesitgate schedule: ScheduleId: {ScheduleId} ");
                    break;
                }
                
                //infinite loop prevention as the date should change. 
                if (nextWorkingTime == oldNextWorkingTime) 
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, $"Infinite Loop Hit! nextWorkingTime has not changed. Please invesitgate schedule: ScheduleId: {ScheduleId} ");
                    break;
                }                
                oldNextWorkingTime = nextWorkingTime;

                //infinite loop preventio as the date should not go backwards. 
                if (nextWorkingTime < workingTime) 
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, $"Infinite Loop Hit! nextWorkingTime returned to the previous working time. No increase seen. Please invesitgate schedule: ScheduleId: {ScheduleId} ");
                    previousCycleTime = new DateTime(previousCycleTime.Year, previousCycleTime.Month, previousCycleTime.Day, HourToRun, 0, 0);
                    break;
                }
                //End Infinite Loop Prevention

                //New Logic
                if (nextWorkingTime == workingTime)
                {
                    previousCycleTime = new DateTime(previousCycleTime.Year, previousCycleTime.Month, previousCycleTime.Day, HourToRun, 0, 0);
                    break;
                }

                //Old Logic
                workingTime = nextWorkingTime;
                if (workingTime >= localTime)
                {
                    previousCycleTime = new DateTime(previousCycleTime.Year, previousCycleTime.Month, previousCycleTime.Day, HourToRun, 0, 0);
                    break;
                } //next run is past current time.

                previousCycleTime = workingTime;
                loopCounter++;
            }

            return previousCycleTime;
        }

        /// <summary>
        /// returns true if this schedule is setup to run for the given datetime's day/hour
        /// </summary>
        public bool RunsThisHour(DateTime runDateTime)
        {
            //runDateTime is ALWAYS in mynextep time (EST). 
            //all data saved with the schedule are timezone time
            //convert the execute hour to the timezone time and then do the compare
            //if timezones are the same then don't worry about it
            TimeZone tz = GetTimeZone();
            DateTime compareTime = runDateTime;

            if (tz.TimeZoneId != TimeZone.GetDefaultTimeZone().TimeZoneId)
            {
                // convert to schedule's timezone and then compare so the hours match up
                TimeZoneInfo tzi = tz.GetInfo();
                compareTime = TimeZoneInfo.ConvertTime(runDateTime, tzi);
            }

            if (compareTime.Hour != HourToRun && Frequency != FrequencyType.Hourly)
            {
                //only run in the hour specified...
                return false;
            }

            switch(Frequency)
            {
                case FrequencyType.Monthly:

                    int dayOfMonth = compareTime.Date.Day;
                    //executeHour.Date.Day;
                    int daysInMonth = DateTime.DaysInMonth(compareTime.Year, compareTime.Month);
                    int runDay = DayOfMonth;
                    if (runDay > daysInMonth)
                    {
                        runDay = daysInMonth;
                    }

                    if (compareTime.Day == runDay)
                    {
                        //the execution day matches the day to run. so run as long as execute month is in the current cycle of X months
                        return IsMonthInCycle(compareTime);
                    }

                    break;
                case FrequencyType.Weekly:
                    //convert .net day enum to scheduling day of week enum
                    int dayOfWeek = Convert.ToInt32(Math.Pow(2, ((int)compareTime.DayOfWeek)));
                    if (dayOfWeek == 0)
                    {
                        dayOfWeek = 1;
                    }

                    //bitwise to make sure the execute day of the week is in the list of days to run
                    if (((int)FrequencyWeekDay & dayOfWeek) == dayOfWeek)
                    {
                        return IsWeekInCycle(compareTime);
                    }
                    
                    break;

                case FrequencyType.Daily:
                    return IsDayInCycle(compareTime);

                case FrequencyType.Hourly:

                    int startHour = this.StartDate.Hour;//what hour to start up
                    int compareHour = compareTime.Hour;

                    //if compare hour is less then the starting hour then skip
                    if (compareHour < startHour)
                    {
                        return false; 
                    }

                    //if start hour is the compare hour then good to go
                    //if running every hour then good to go
                    if (startHour == compareHour || SubFrequency == 1)
                    {
                        return true;
                    }
                    
                    //if compare hour is greater, but modding the difference is 0 then good to go
                    bool run = (((compareHour - startHour) % SubFrequency) == 0);
                    return run;
            }


            return false;

        }

        private bool IsDayInCycle(DateTime executeDate)
        {
            if (SubFrequency == 1)
            {
                //running everyday so of course it is in the day cycle
                return true;
            }
            else
            {
                //get number of days since start date, find difference from today
                //if a mod of that by the subfrequency is zero then today is a day the schedule should fire! 
                int dayDiff = (int)executeDate.Date.Subtract(StartDate.Date).TotalDays;

                int mod = dayDiff % SubFrequency;
                //day is in sequence if today is the day to run or if the mod is 0
                return (dayDiff == 0) || (mod == 0);
            }

        }

        private bool IsMonthInCycle(DateTime executeDate)
        {
            if (SubFrequency == 1)
            {
                //running every month so of course it is in the month cycle
                return true;
            }
            else
            {
                //get if this month is in the cycle
                int startMonth = StartDate.Month;
                int currentMonth = executeDate.Month;
                if (currentMonth < startMonth)
                {
                    currentMonth += 12;
                }

                int dayDiff = currentMonth - startMonth;
                int mod = dayDiff % SubFrequency;
                return (dayDiff == 0) || (mod == 0);
            }
        }

        private bool IsWeekInCycle(DateTime executeDate)
        {
            if (SubFrequency == 1)
            {
                //running every week so of course it is in the week cycle
                return true;
            }
            else
            {
                //get number of days since start date, find difference from today
                //if a mod of that by the subfrequency is zero then today is a day the schedule should fire! 
                int dayDiff = (int)executeDate.Date.Subtract(StartDate.Date).TotalDays;
                int weekDiff = dayDiff / 7; // some integer math to get number of whole weeks
                int mod = weekDiff % SubFrequency;
                return (dayDiff == 0) || (mod == 0);
            }
        }


        public static Schedule CreateDaily(int everyXDay, DateTime start, DateTime? end)
        {
            Schedule schedule = new Schedule
            {
                Frequency = FrequencyType.Daily,
                SubFrequency = everyXDay,
                StartDate = start,
                EndDate = end
            };

            return schedule;
        }

        public static Schedule CreateWeekly(int everyXWeeks, FrequencyDayType daysOfWeek, DateTime start, DateTime? end)
        {
            Schedule schedule = new Schedule
            {
                Frequency = FrequencyType.Weekly,
                SubFrequency = everyXWeeks,
                StartDate = start,
                EndDate = end,
                FrequencyWeekDay = daysOfWeek
            };

            return schedule;
        }

        public static Schedule CreateMonthly(int everyXMonths, int dayOfMonth, DateTime start, DateTime? end)
        {
            Schedule schedule = new Schedule
            {
                Frequency = FrequencyType.Monthly,
                SubFrequency = everyXMonths,
                StartDate = start,
                EndDate = end,
                DayOfMonth = dayOfMonth
            };

            return schedule;
        }


        
    }
}

