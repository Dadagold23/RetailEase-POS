using NEXTEP.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.TimeSlots
{
    public class TimeSlot
    {
        public DateTime TimeSlotDay { get; set; }
        public int TimeInHourMinutes { get; set; }
        public bool IsASAP { get; set; }
        public bool IsFull { get; set; }

        public TimeSlot(DateTime timeSlotDate)
        {
            this.TimeSlotDay = timeSlotDate.Date;
            this.TimeInHourMinutes = ConvertTimeToHourMinuteInt(timeSlotDate);
            this.IsFull = false;
        }

        public TimeSlot(DateTime timeSlotDay, int timeInHourMinutes)
        {
            this.TimeSlotDay = timeSlotDay;
            this.TimeInHourMinutes = timeInHourMinutes;
            this.IsFull = false;
        }

        public override string ToString()
        {
            return ConvertDayAndTimeToString(this.TimeSlotDay, this.TimeInHourMinutes);
        }

        public DateTime ToDate()
        {
            string dateString = ConvertDayAndTimeToString(this.TimeSlotDay, this.TimeInHourMinutes);
            return DateTime.Parse(dateString);
        }

        public static void FilterTimeSlotsOnMaxOrders(string connectionString, string locationNumber, int timeSlotLength, int orderPerTimeSlot, List<TimeSlot> timeSlots, 
            NEXTEPOrderType? orderType = null, bool noMaxOrdersFiltering=false)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("ValidateTimeSlots", conn);

                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8)).Value = locationNumber;

                    cmd.Parameters.Add(new SqlParameter("@TimeSlotLength", SqlDbType.Int)).Value = timeSlotLength;
                    cmd.Parameters.Add(new SqlParameter("@OrdersPerTimeSlot", SqlDbType.Int)).Value = orderPerTimeSlot;
                    cmd.Parameters.Add(new SqlParameter("@TimeSlots", SqlDbType.Structured));
                    cmd.Parameters["@TimeSlots"].TypeName = "DateListType";
                    cmd.Parameters.Add(new SqlParameter("@OrderType", SqlDbType.TinyInt)).Value = orderType == null ? (object)DBNull.Value : (int)orderType.Value;

                    DataTable dt = new DataTable();
                    dt.Columns.Add("Date", typeof(DateTime));
                    foreach (TimeSlot ts in timeSlots)
                    {
                        dt.Rows.Add(ts.ToDate());
                    }

                    cmd.Parameters["@TimeSlots"].Value = dt;

                    DataTable dtResults = new DataTable();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dtResults);

                    for (int i = timeSlots.Count - 1; i >= 0; i--)
                    {
                        DateTime date = timeSlots[i].ToDate();

                        bool found = false;
                        //loop through the results
                        foreach (DataRow dr in dtResults.Rows)
                        {
                            DateTime returnedDate = Convert.ToDateTime(dr["ValidTimeSlot"]);                           

                            if (date.Equals(returnedDate))
                            {
                                found = true;
                                break;
                            }
                        }

                        //if not found then remove that timeslot, or mark it as full
                        if (!found)
                        {
                            if (noMaxOrdersFiltering)
                            {                                                               
                                timeSlots[i].IsFull = true;
                            }
                            else
                            {
                                timeSlots.RemoveAt(i);
                            }                          
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }
        }

        /// <summary>
        /// Filters out time slots that aren't in the list of pickup slots.
        /// </summary>
        /// <param name="timeSlots"></param>
        /// <param name="config"></param>
        public static void FilterTimeSlotsOnPickupTimes(List<TimeSlot> timeSlots, OrderTimesConfig config)
        {
            try
            {
                //check that filtering needs to be done. Exit early if it doesn't.
                if (!config.Exists())
                {
                    return;
                }
                for (int i = timeSlots.Count - 1; i >= 0; i--)
                {
                    TimeSlot timeSlot = timeSlots[i];

                    // NOTE: This ignores asap. ASAP comes over as a time of the current time,
                    // which will get filtered out if that isn't a valid time.
                    bool found = config.IsValidPickup(timeSlot);
                    if (!found)
                    {
                        timeSlots.RemoveAt(i);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }
        public static void ValidOrderTime(List<TimeSlot> timeSlots, OrderTimesConfig config, int dayOfTheWeek, int currentTime)
        {
            try
            {
                //check that filtering needs to be done. Exit early if it doesn't.
                if (!config.Exists())
                {
                    return;
                }

                //If not a valid order time remove all time slots.
                bool found = config.IsOrderTimeValid(dayOfTheWeek, currentTime);
                if (!found)
                {
                    timeSlots.Clear();
                }

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        public static int AddMinutesToTimeInt(int currentMinute, int minutesToAdd)
        {
            if (currentMinute < 0)
            {
                int minutePart = currentMinute % 100;
                int hourPart = (int)((double)currentMinute / 100.0);

                minutePart += minutesToAdd;

                if (minutePart >= 60)
                {
                    hourPart++;
                    minutePart = minutePart - 60;
                }

                currentMinute = (hourPart * 100) + minutePart;
            }
            else
            {
                //Convert Current Minute to string to break hours and minutes. We need to padd it first so that its always 4 digits. 
                string currentMinuteStr = currentMinute.ToString();
                currentMinuteStr = currentMinuteStr.PadLeft(4, '0');

                //Grab the hour to build a real time
                string hourStr = currentMinuteStr.Substring(0, 2);

                //Grab the minutes to build a real time. 
                string minuteStr = currentMinuteStr.Substring(currentMinuteStr.Length - 2);

                //build a real time using today as the date part. 
                DateTime time = DateTime.Now.Date + new TimeSpan(int.Parse(hourStr), int.Parse(minuteStr), 0);

                //Now add the minutes to a real time. 
                time = time.AddMinutes(minutesToAdd);

                //convert it to a Military time string. 
                string timestring = time.ToString("HHmm");

                //conver it to an int for return. 
                currentMinute = int.Parse(timestring);

                //if the day changes in this time only method. Return something for to be larger then possible stor close time to break while loop. 
                int days = DateTime.Now.Date.Day - time.Date.Day;
                if (days != 0)
                {
                    currentMinute = currentMinute + 2500;
                }
            }

            return currentMinute;
        }



        public static int ConvertTimeToHourMinuteInt(DateTime time)
        {
            return int.Parse(time.Hour.ToString("00") + time.Minute.ToString("00"));
        }

        public static string ConvertDayAndTimeToString(DateTime day, int timeMinutes)
        {
            int minutePart = timeMinutes % 100;
            int hourPart = (int)((double)timeMinutes / 100.0);
            if (minutePart >= 60)
            {
                // match the function above for this case
                minutePart = minutePart - 60;
                hourPart++;
            }
            string ret = day.ToString("yyyy-MM-dd ") + hourPart.ToString("00") + ":" + minutePart.ToString("00") + ":00";
            return ret;
        }
        /// <summary>
        /// This will remove all same day timeslots only leaving future orders. 
        /// </summary>
        /// <param name="currentDay"></param>
        /// <param name="timeSlots"></param>
        public static void RemoveSameDayTimeSlots(DateTime currentDay, List<TimeSlot> timeSlots)
        {
            for (int i = timeSlots.Count - 1; i >= 0; i--)
            {
                TimeSlot timeSlot = timeSlots[i];
                bool sameDay = timeSlot.TimeSlotDay.Date == currentDay.Date;
                if (sameDay)
                {
                    timeSlots.RemoveAt(i);
                }
            }
        }

        public static void ValidateNoTimeSlotIsToEarlyFromOffset(DateTime currentStoreTime, List<TimeSlot> timeSlots, int orderPrepTime)
        {
            for (int i = timeSlots.Count - 1; i >= 0; i--)
            {
                TimeSlot timeSlot = timeSlots[i];
                currentStoreTime = currentStoreTime.AddSeconds(-1 * currentStoreTime.Second); // make the time an even number
                currentStoreTime = currentStoreTime.AddTicks(-1 * (currentStoreTime.Ticks % TimeSpan.TicksPerSecond));
                bool tooEarly = Convert.ToDateTime(timeSlot.ToString()) < (currentStoreTime.AddMinutes(orderPrepTime));
                if (tooEarly)
                {
                    timeSlots.RemoveAt(i);
                }
            }
        }

    }
}
