using NEXTEP.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.TimeSlots
{
    public enum ShowASAP : int
    {
        Show = 0, // true
        HideText = 1, // false
        HideTime = 2  // off
    }

    public class TimeSlots
    {

        public static int GetTimeSlotSetting(XmlElement locationSysSettings, XmlElement timeSlotSettingXml, string setting, int defaultValue, bool useAdvanced = true)
        {
            int settingValue = defaultValue;
            if (useAdvanced && timeSlotSettingXml != null)
            {
                if (!int.TryParse(timeSlotSettingXml.GetAttribute(setting), out settingValue))
                {
                    settingValue = defaultValue;
                }
            }
            else if (!int.TryParse(locationSysSettings.GetAttribute(setting), out settingValue))
            {
                settingValue = defaultValue;
            }

            return settingValue;
        }

        public static List<TimeSlot> GetAllAvailableTimeSlots(string connectionString, string locationNumber, DateTime locationTime,
                                DateTime storeTime, NEXTEPOrderType? orderType, 
                                    XmlElement systemXml, bool  noMaxOrdersFiltering=false)
        {
            //Logger.Publish(NEXTEP.Log.LogLevel.Debug, location, "GetAllAvailableTimeSlots - locationid: {0}, storeTime: {1}", location.Id, storeTime.ToString("yyyy-MM-dd HH:mm:ss"));
            // Check for custom time slot settings by order type - 30116
            
            //DateTime locationTime = GetStoreTime(location);

            XmlElement timeSlotSettings = (XmlElement)systemXml.SelectSingleNode("./ONLINEORDERING/TIMESLOTS");
            XmlElement timeSlotSetting = null;
            bool filterTimeslots = false;
            filterTimeslots = bool.TryParse(systemXml.GetAttribute("filtertimeslots"), out filterTimeslots) ? filterTimeslots : false;

            if (orderType != null
                && timeSlotSettings != null
                && timeSlotSettings.GetAttribute("usecustomsettings") == "true"
                && filterTimeslots)
            {
                timeSlotSetting = (XmlElement)timeSlotSettings.SelectSingleNode($"./TIMESLOT[@ordertype='{(int)orderType}']");
            }

            bool useadvancedcustomsettings = false;
            if (timeSlotSetting != null)
            {
                useadvancedcustomsettings = (timeSlotSettings?.GetAttribute("useadvancedcustomsettings") == "true");
            }

            int orderspertimeslot = GetTimeSlotSetting(systemXml, timeSlotSetting, "orderspertimeslot", -1);
            int futureDays = GetTimeSlotSetting(systemXml, timeSlotSetting, "futureorderdays", 0, useadvancedcustomsettings);
            int step = GetTimeSlotSetting(systemXml, timeSlotSetting, "ordertimeincrement", 15);
            int orderPrepTime = GetTimeSlotSetting(systemXml, timeSlotSetting, "orderpreptime", 15);
            //Time slot off set to allow 60 minute intervals on 30 minute times. EX: 1130 1230
            int timeSlotOffSet = GetTimeSlotSetting(systemXml, timeSlotSetting, "timeslotoffset", 0);
            //how many minutes after open to now allow a pickup
            int postOpen = GetTimeSlotSetting(systemXml, timeSlotSetting, "postopen", 0, useadvancedcustomsettings);
            //how many minutes before close to not allow a pickup
            int preClose = GetTimeSlotSetting(systemXml, timeSlotSetting, "preclose", 0, useadvancedcustomsettings);


            ShowASAP showAsap = ShowASAP.Show;
            bool filterSameDayTimeSlots = false;
            XmlElement onlineSettings = (XmlElement)systemXml.SelectSingleNode("./ONLINEORDERING");
            string hideSameDay = onlineSettings.GetAttribute("hidesamedayorders").ToLower();
            if (useadvancedcustomsettings && timeSlotSetting != null)
            {
                if (!bool.TryParse(timeSlotSetting.GetAttribute("hidesamedayorders"), out filterSameDayTimeSlots))
                {
                    filterSameDayTimeSlots = false;

                }
            }
            else if (!string.IsNullOrWhiteSpace(hideSameDay) && hideSameDay == "true")
            {
                filterSameDayTimeSlots = true;
            }

            if (onlineSettings != null)
            {
                switch (onlineSettings.GetAttribute("showasap").ToLower())
                {
                    case "false":
                        {
                            showAsap = ShowASAP.HideText;
                            break;
                        }
                    case "hide":
                        {
                            showAsap = ShowASAP.HideTime;
                            break;
                        }
                }
            }

            List<TimeSlot> timeSlots = new List<TimeSlot>();

            DateTime storeDayTime = storeTime;

            //write out each "step" min increment for each available order day. this is all based on the store's storeTime
            for (int i = 0; i <= futureDays; i++) //will also include today
            {
                int currentDayTime = TimeSlot.ConvertTimeToHourMinuteInt(storeDayTime);

                //get the hours for this day. Sunday = 0
                int day = (int)storeDayTime.DayOfWeek;
                XmlElement hoursXml = (XmlElement)systemXml.SelectSingleNode("./HOURS[@day = '" + day.ToString() + "']");

                bool enabled = (hoursXml.GetAttribute("enabled").ToLower() == "true");
                int storeOpenTime = (enabled) ? int.Parse(hoursXml.GetAttribute("open")) : 0;
                int storeCloseTime = (enabled) ? int.Parse(hoursXml.GetAttribute("close")) : 0;

                storeOpenTime = ApplyPostOpenTime(storeOpenTime, postOpen);
                if (useadvancedcustomsettings)
                {
                    storeCloseTime = ApplyPreCloseTime(storeCloseTime, preClose);
                }

                // set the time increments based on the current time if the store is already open, otherwise use the store open time
                if (currentDayTime < storeOpenTime)
                {
                    currentDayTime = storeOpenTime;
                }

                //first available time is current storeTime plus the time to fulfill an order (order prep)
                if (orderPrepTime > 0)
                {
                    currentDayTime = TimeSlot.AddMinutesToTimeInt(currentDayTime, orderPrepTime); // used for ASAP only
                }

                int asapTime = -1;
                // add the asap time if turned on
                if (i == 0 &&
                    currentDayTime < storeCloseTime &&
                    showAsap != ShowASAP.HideTime)
                {
                    TimeSlot first = new TimeSlot(storeDayTime, currentDayTime);
                    first.IsASAP = (showAsap == ShowASAP.Show); // determines if "ASAP" or the first available time is shown
                    timeSlots.Add(first);

                    // This is setup to remove a duplicate first time later. 
                    // If ShowASAP.Show is on, the text in the dropdown will say "ASAP" so there won't be a concern about dupliacte times
                    // If ShowASAP.HideText is on, then it's possible a duplicate time will show in the dropdown. Save the asapTime here so we can "skip" it later in the incrementing
                    asapTime = showAsap == ShowASAP.Show ? -1 : currentDayTime;
                }

                storeOpenTime = ApplyTimeSlotOffset(storeOpenTime, timeSlotOffSet);

                int incrementTime = storeOpenTime;

                bool exact = false;
                //loop through until the currentminute hits the closeminute
                while (incrementTime <= storeCloseTime)
                {
                    // if the time was already added because it's asap, then skip it so we don't add a duplicate
                    if (incrementTime != asapTime && incrementTime > 0 && incrementTime >= currentDayTime)
                    {
                        timeSlots.Add(new TimeSlot(storeDayTime, incrementTime));
                    }

                    if (incrementTime == storeCloseTime)
                    {
                        exact = true;
                    }

                    incrementTime = TimeSlot.AddMinutesToTimeInt(incrementTime, step);
                }

                //add the final time of the day
                if (!exact)
                {
                    incrementTime = storeCloseTime;
                    if (incrementTime < storeCloseTime)
                    {
                        timeSlots.Add(new TimeSlot(storeDayTime, incrementTime));
                    }
                }

                //do the next day
                storeDayTime = DateTime.Now.Date.AddDays(i + 1);
            }
            //if the customer has specified specific ordering/pickup windows, filter based on the pickup windows
            string xpath = "HOURS/ORDERTIME";
            XmlNodeList orderTimeNodes = systemXml.SelectNodes(xpath);

            if (orderTimeNodes != null && orderTimeNodes.Count > 0)
            {
                //Get Current Ordering Time and Date
                int currentTime = TimeSlot.ConvertTimeToHourMinuteInt(storeTime);
                int dayOfTheWeek = (int)storeTime.DayOfWeek;

                //if the order time is not found filter out all time slots and close the location. 
                OrderTimesConfig orderTimes = new OrderTimesConfig();
                orderTimes.ReadXml(orderTimeNodes);
                TimeSlot.ValidOrderTime(timeSlots, orderTimes, dayOfTheWeek, currentTime);
            }

            if (orderTimeNodes != null && orderTimeNodes.Count > 0)
            {
                //Logger.Publish(NEXTEP.Log.LogLevel.Debug, location, "GetAllAvailableTimeSlots - orderspertimeslot filtering based on pickup windows: " + orderspertimeslot + ", current slot count: " + timeSlots.Count.ToString());
                OrderTimesConfig orderTimes = new OrderTimesConfig();
                orderTimes.ReadXml(orderTimeNodes);
                TimeSlot.FilterTimeSlotsOnPickupTimes(timeSlots, orderTimes);
            }


            if (orderspertimeslot > 0)
            {
                //Logger.Publish(NEXTEP.Log.LogLevel.Debug, location, "GetAllAvailableTimeSlots - orderspertimeslot: " + orderspertimeslot + ", current slot count: " + timeSlots.Count.ToString());

                // At this point all of the time slots have been calculated. 
                // If needed, limit certain slots by filtering out times where the max number of orders has already been placed.
                // Only pass orderType if filterTimeslots is on. Secondary check. It's possible for orderType to not be null but filterTimeslots to be false (mobile app scenario)
                TimeSlot.FilterTimeSlotsOnMaxOrders(connectionString, locationNumber, orderPrepTime, orderspertimeslot, timeSlots, filterTimeslots ? orderType : null, noMaxOrdersFiltering);

                //Logger.Publish(NEXTEP.Log.LogLevel.Debug, location, "GetAllAvailableTimeSlots - orderspertimeslot > 0. new slot count: " + timeSlots.Count.ToString());

            }

            //filter same day time slots
            if (filterSameDayTimeSlots)
            {
                //Request for microsoft to only allow future orders. 
                TimeSlot.RemoveSameDayTimeSlots(locationTime, timeSlots);
            }

            TimeSlot.ValidateNoTimeSlotIsToEarlyFromOffset(locationTime, timeSlots, orderPrepTime);

            return timeSlots;
        }

        public static int ApplyPostOpenTime(int openTime, int postOpenTime)
        {
            // apply the postopen and preclose minutes
            openTime += postOpenTime % 60;//add minutes
            openTime += (postOpenTime / 60) * 100;//add hours
            return openTime;
        }

        public static int ApplyPreCloseTime(int closeTime, int preCloseTime)
        {
            // example: store closes at 11:30am (storeCloseTime = 1130), preClose = 105 (1hr 45min, they're not very quick at getting orders ready)
            int preCloseHour = (preCloseTime / 60) * 100; // preCloseHour = 100
            closeTime -= preCloseHour; // storeCloseTime = 1030

            int closeHour = (int)Math.Floor(closeTime / 100M); // closeHour = 10
            int closeMinutes = closeTime % 100; // closeMinutes = 30
            int preCloseMinutes = preCloseTime % 60; // preCloseMinutes = 45

            closeMinutes -= preCloseMinutes; // closeMinutes = -15
            if (closeMinutes < 0)
            {
                closeHour -= 1; // closeHour = 9
                closeTime = (closeHour * 100) + 60 + closeMinutes; // (9 * 100) + 60 + -15 = 945 or 1hr45min before the close at 11:30am
            }
            else
            {
                closeTime = (closeHour * 100) + closeMinutes;
            }
            return closeTime;
        }


        public static int ApplyTimeSlotOffset(int openTime, int offset)
        {
            openTime -= offset;
            return openTime;
        }
    }
}
