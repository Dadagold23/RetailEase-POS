using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.TimeSlots
{
    public class OrderTimeConfig
    {
        /*
          For example, a single <ORDERTIME /> element in this XML.

          <HOURS enabled="true" day="0" open="0" close="2359">
            <ORDERTIME name="Breakfast Orders" start="0800" end="0900" pickupstart="0900" pickupend="1000" pickupday="0" />
            <ORDERTIME name="Lunch Orders" start="1100" end="1200" pickupstart="1200" pickupend="1300" pickupday="0" />
          </HOURS>
          <HOURS enabled="true" day="1" open="0" close="2359" />
          <HOURS enabled="true" day="2" open="0" close="2359" />
          <HOURS enabled="true" day="3" open="0" close="2359" />
          <HOURS enabled="true" day="4" open="0" close="2359" />
          <HOURS enabled="true" day="5" open="0" close="2359" />
          <HOURS enabled="true" day="6" open="0" close="2359" />
        */

        #region Constants

        private const int MIN_TIME = 0;
        private const int MAX_TIME = 2359;
        private const int MIN_DAY = 0;
        private const int MAX_DAY = 6;

        #endregion

        #region Private backing fields
        private string _name;
        private int _start;
        private int _end;
        private int _pickupStart;
        private int _pickupEnd;
        private int _pickupDay;

        #endregion

        #region Public properties

        public int Start
        {
            get
            {
                return _start;
            }
            set
            {
                CheckTimeRange(value);
                _start = value;
            }
        }

        public int End
        {
            get
            {
                return _end;
            }
            set
            {
                CheckTimeRange(value);
                _end = value;
            }
        }

        public int PickupStart
        {
            get
            {
                return _pickupStart;
            }
            set
            {
                CheckTimeRange(value);
                _pickupStart = value;
            }

        }

        public int PickupEnd
        {
            get
            {
                return _pickupEnd;
            }
            set
            {
                CheckTimeRange(value);
                _pickupEnd = value;
            }
        }

        public int PickupDay
        {
            get
            {
                return _pickupDay;
            }
            set
            {
                CheckDayRange(_pickupDay);
                _pickupDay = value;
            }
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Empty constructor.
        /// </summary>
        public OrderTimeConfig()
        {

        }

        /// <summary>
        /// Constructor.
        /// <param name="name">A label for the time range, e.g. Breakfast Orders.</param>
        /// <param name="start">When customers can start placing orders.</param>
        /// <param name="end">The last minute a user can place an order.</param>
        /// <param name="pickupStart">When a user can pickup the food.</param>
        /// <param name="pickupEnd">The last minute the customer can pickup their food.</param>
        /// <param name="pickupDay">What day the user can pickup the food.</param>
        /// </summary>
        public OrderTimeConfig(string name, int start, int end, int pickupStart, int pickupEnd, int pickupDay)
        {
            // Check all the parameters are in range.
            CheckPreconditions(name, start, end, pickupStart, pickupEnd, pickupDay);

            _name = name;
            _start = start;
            _end = end;
            _pickupStart = pickupStart;
            _pickupEnd = pickupEnd;
            _pickupDay = pickupDay;
        }

        #endregion

        #region Public methods

        /// <summary>
        /// Deserialize from XML.
        /// </summary>
        /// <param name="reader"></param>
        public void ReadXml(XmlElement element)
        {
            // Check arguments.
            if (element == null)
            {
                throw new ArgumentNullException(nameof(element));
            }

            _name = element.GetAttribute("name");
            Int32.TryParse(element.GetAttribute("start"), out _start);
            Int32.TryParse(element.GetAttribute("end"), out _end);
            Int32.TryParse(element.GetAttribute("pickupstart"), out _pickupStart);
            Int32.TryParse(element.GetAttribute("pickupend"), out _pickupEnd);
            Int32.TryParse(element.GetAttribute("pickupday"), out _pickupDay);

            CheckPreconditions(_name, _start, _end, _pickupStart, _pickupEnd, _pickupDay);
        }

        /// <summary>
        /// Serialize to XML. Useful for testing... Read some times out and read them back in.
        /// </summary>
        /// <param name="writer"></param>
        public void WriteXml(XmlWriter writer)
        {
            // Guard against bad parameters.
            if (writer == null)
            {
                throw new ArgumentNullException(nameof(writer));
            }

            // Write the attribute and elements. Not the wrapper element.
            writer.WriteAttributeString("name", _name);
            writer.WriteAttributeString("start", _start.ToString());
            writer.WriteAttributeString("end", _end.ToString());
            writer.WriteAttributeString("pickupstart", _pickupStart.ToString());
            writer.WriteAttributeString("pickupend", _pickupEnd.ToString());
            writer.WriteAttributeString("pickupday", _pickupDay.ToString());
        }

        #endregion

        #region Helper methods

        /// <summary>
        /// Check to be sure a time is in range.
        /// </summary>
        /// <param name="value"></param>
        private void CheckTimeRange(int value)
        {
            if (value > MAX_TIME || value < MIN_TIME)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
        }

        /// <summary>
        /// Check to be sure a day is in range.
        /// </summary>
        /// <param name="value"></param>
        private void CheckDayRange(int value)
        {
            if (value > MAX_DAY || value < MIN_DAY)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
        }

        /// <summary>
        /// Helper method to check all the parameters to the constructor.
        /// </summary>
        /// <returns>Void. Throws an exception if any of the parameters are invalid.</returns>
        private void CheckPreconditions(string name, int start, int end, int pickupStart, int pickupEnd, int pickupDay)
        {
            // Check name.
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException(nameof(name));
            }

            CheckTimeRange(start);
            CheckTimeRange(end);
            CheckTimeRange(pickupStart);
            CheckTimeRange(pickupEnd);
            CheckDayRange(pickupDay);
        }

        #endregion
    }
}
