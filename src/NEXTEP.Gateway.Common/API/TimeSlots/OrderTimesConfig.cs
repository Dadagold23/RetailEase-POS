using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.TimeSlots
{
    public class OrderTimesConfig
    {
        /* 
          For example, all the order time elements below in this XML:

          <HOURS enabled="true" day="0" open="0" close="2359">
            <ORDERTIME name="Breakfast Orders" start="0800" end="0900" pickupstart="0900" pickupend="1000" pickupday="0" />
            <ORDERTIME name="Lunch Orders" start="1100" end="1200" pickupstart="1200" pickupend="1300" pickupday="0" />
          </HOURS>
          <HOURS enabled="true" day="1" open="0" close="2359" />
            <ORDERTIME name="Breakfast Orders" start="0800" end="0900" pickupstart="0900" pickupend="1000" pickupday="1" />
            <ORDERTIME name="Lunch Orders" start="1100" end="1200" pickupstart="1200" pickupend="1300" pickupday="1" />
          </HOURS>
          <HOURS enabled="true" day="2" open="0" close="2359" />
          <HOURS enabled="true" day="3" open="0" close="2359" />
          <HOURS enabled="true" day="4" open="0" close="2359" />
          <HOURS enabled="true" day="5" open="0" close="2359" />
          <HOURS enabled="true" day="6" open="0" close="2359" />
        */

        private List<OrderTimeConfig> _orderTimes;
        private const int MAX_ELEMENTS = 1000;

        /// <summary>
        /// Empty constructor.
        /// </summary>
        public OrderTimesConfig()
        {
            _orderTimes = new List<OrderTimeConfig>();
        }

        /// <summary>
        /// Returns true if specific order times are given.
        /// </summary>
        /// <returns></returns>
        public bool Exists()
        {
            return _orderTimes.Count > 0;
        }


        /// <summary>
        /// Deserialize from XML.
        /// </summary>
        /// <param name="nodes"></param>
        public void ReadXml(XmlNodeList nodes)
        {
            foreach (XmlNode node in nodes)
            {
                XmlElement element = (XmlElement)node;
                OrderTimeConfig config = new OrderTimeConfig();
                config.ReadXml(element);
                _orderTimes.Add(config);
            }
        }

        /// <summary>
        /// Returns true if the location has defined specialized ordering and pickup times for that particular day.
        /// </summary>
        /// <param name="timeSlot"></param>
        /// <returns></returns>
        public bool ConfigForThatDay(int dayOfWeek)
        {
            bool result = false;
            foreach (OrderTimeConfig config in _orderTimes)
            {
                // must be on the same day
                if (config.PickupDay == dayOfWeek)
                {
                    result = true;
                    break;
                }
            }
            return result;
        }

        /// <summary>
        /// Check if the timeslot is valid for pickup time.
        /// </summary>
        /// <param name="timeSlot"></param>
        /// <returns></returns>
        public bool IsValidPickup(TimeSlot timeSlot)
        {
            bool result = false;

            DateTime day = timeSlot.TimeSlotDay;
            DateTime daytime = timeSlot.ToDate();
            int dayOfWeek = (int)day.DayOfWeek;
            int hoursMinutes = timeSlot.TimeInHourMinutes;
            string hoursMinutesString = hoursMinutes.ToString();
            if (hoursMinutesString.Contains("60"))
            {
                hoursMinutes -= 60;
                hoursMinutes += 100;
            }

            // If there is no configuration for that particular day, then the timeslot is automatically valid.
            if (!ConfigForThatDay(dayOfWeek))
            {
                result = true;
            }
            else
            {
                // If there is configuration for that particular day, then we must check if the hours and minutes
                // fall within a valid pickup time range.
                foreach (OrderTimeConfig config in _orderTimes)
                {
                    if (config.PickupDay == dayOfWeek)
                    {
                        if (config.PickupStart <= hoursMinutes && config.PickupEnd >= hoursMinutes)
                        {
                            int minutePart = config.PickupEnd % 100;
                            int hourPart = (int)((double)config.PickupEnd / 100.0);
                            if (timeSlot.ToDate() <= Convert.ToDateTime(timeSlot.ToDate().Date.ToShortDateString() + " " + hourPart + ":" + minutePart))
                            {
                                result = true;
                                break;
                            }
                        }
                    }
                }
            }

            return result;
        }

        public bool IsOrderTimeValid(int dayOfTheWeek, int currentTime)
        {
            bool result = false;

            // If there is no configuration for that particular day, then the timeslot is automatically valid.
            if (!ConfigForThatDay(dayOfTheWeek))
            {
                result = true;
            }
            else
            {
                // If there is configuration for that particular day, then we must check if the hours and minutes
                // fall within a valid pickup time range.
                foreach (OrderTimeConfig config in _orderTimes)
                {
                    if (config.PickupDay == dayOfTheWeek)
                    {
                        if (config.Start <= currentTime && config.End >= currentTime)
                        {
                            result = true;
                            break;
                        }
                    }
                }
            }

            return result;
        }
    }

}
