using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.Collections
{
    public class DayPartsXml
    {
        private string _Name = String.Empty;
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        private string _MondayStart = String.Empty;
        public string MondayStart
        {
            get { return _MondayStart; }
            set { _MondayStart = value; }
        }

        private string _MondayStop = String.Empty;
        public string MondayStop
        {
            get { return _MondayStop; }
            set { _MondayStop = value; }
        }

        private string _TuesdayStart = String.Empty;
        public string TuesdayStart
        {
            get { return _TuesdayStart; }
            set { _TuesdayStart = value; }
        }

        private string _TuesdayStop = String.Empty;
        public string TuesdayStop
        {
            get { return _TuesdayStop; }
            set { _TuesdayStop = value; }
        }

        private string _WednesdayStart = String.Empty;
        public string WednesdayStart
        {
            get { return _WednesdayStart; }
            set { _WednesdayStart = value; }
        }

        private string _WednesdayStop = String.Empty;
        public string WednesdayStop
        {
            get { return _WednesdayStop; }
            set { _WednesdayStop = value; }
        }

        private string _ThursdayStart = String.Empty;
        public string ThursdayStart
        {
            get { return _ThursdayStart; }
            set { _ThursdayStart = value; }
        }

        private string _ThursdayStop = String.Empty;
        public string ThursdayStop
        {
            get { return _ThursdayStop; }
            set { _ThursdayStop = value; }
        }

        private string _FridayStart = String.Empty;
        public string FridayStart
        {
            get { return _FridayStart; }
            set { _FridayStart = value; }
        }

        private string _FridayStop = String.Empty;
        public string FridayStop
        {
            get { return _FridayStop; }
            set { _FridayStop = value; }
        }

        private string _SaturdayStart = String.Empty;
        public string SaturdayStart
        {
            get { return _SaturdayStart; }
            set { _SaturdayStart = value; }
        }

        private string _SaturdayStop = String.Empty;
        public string SaturdayStop
        {
            get { return _SaturdayStop; }
            set { _SaturdayStop = value; }
        }

        private string _SundayStart = String.Empty;
        public string SundayStart
        {
            get { return _SundayStart; }
            set { _SundayStart = value; }
        }

        private string _SundayStop = String.Empty;
        public string SundayStop
        {
            get { return _SundayStop; }
            set { _SundayStop = value; }
        }

        public DayPartsXml()
        {
            //empty constructor
        }

        public static DataTable GetDayPartsList(string xml)
        {
            DataTable dt = new DataTable("DayParts");
            dt.Columns.Add("Name", Type.GetType("System.String"));
            dt.Columns.Add("start", Type.GetType("System.String"));
            dt.Columns.Add("end", Type.GetType("System.String"));

            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(xml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNodeList oList = oRoot.SelectNodes("/DAYPARTS/DAYPART");

            foreach (XmlNode oNode in oList)
            {
                string name = oNode.Attributes["name"].Value;
                string start = string.Empty;
                string end = string.Empty;
                if (oNode.Attributes["start"] != null)
                {
                    DateTime starttime = DateTime.Parse(oNode.Attributes["start"].Value);
                    start = starttime.ToString("MM/dd/yyyy hh:mm tt");
                }
                if (oNode.Attributes["end"] != null)
                {
                    DateTime endtime = DateTime.Parse(oNode.Attributes["end"].Value);
                    end = endtime.ToString("MM/dd/yyyy hh:mm tt");
                }
                dt.Rows.Add(new Object[] { name, start, end });
            }
            return dt;
        }
    }
}
