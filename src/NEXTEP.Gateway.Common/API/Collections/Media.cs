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
    public class MediaXml
    {
        private string _MediaType = String.Empty;
        public string MediaType
        {
            get { return _MediaType; }
            set { _MediaType = value; }
        }

        private string _MediaName = String.Empty;
        public string MediaName
        {
            get { return _MediaName; }
            set { _MediaName = value; }
        }

        public MediaXml()
        {
            //empty constructor
        }

        public static DataTable GetImages(string xml)
        {
            DataTable dt = new DataTable("Images");
            dt.Columns.Add("MediaName", Type.GetType("System.String"));

            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(xml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNodeList oList = oRoot.SelectNodes("/MEDIA/MEDIAINFO[@mediatype='Images']");

            dt.Rows.Add(String.Empty);
            foreach (XmlNode oNode in oList)
            {
                string mediaName = oNode.Attributes["medianame"].Value;
                if (!mediaName.Contains("."))
                {
                    mediaName += "_l.swf";
                }
                dt.Rows.Add(mediaName);
            }
            return dt;
        }

        public static DataTable GetCoupons(string xml)
        {
            DataTable dt = new DataTable("Images");
            dt.Columns.Add("MediaName", Type.GetType("System.String"));

            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(xml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNodeList oList = oRoot.SelectNodes("/MEDIA/MEDIAINFO[@mediatype='Coupons']");

            dt.Rows.Add(String.Empty);
            foreach (XmlNode oNode in oList)
            {
                string mediaName = oNode.Attributes["medianame"].Value.Replace(".swf", "");
                if (mediaName.Contains("_"))
                {
                    mediaName = mediaName.Substring(0, mediaName.IndexOf("_"));
                }
                dt.Rows.Add(mediaName);
            }
            return dt;
        }

        public static DataTable GetBanners(string xml)
        {
            DataTable dt = new DataTable("Banners");
            dt.Columns.Add("MediaName", Type.GetType("System.String"));

            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(xml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNodeList oList = oRoot.SelectNodes("/MEDIA/MEDIAINFO[@mediatype='Banners']");

            dt.Rows.Add(String.Empty);
            foreach (XmlNode oNode in oList)
            {
                string mediaName = oNode.Attributes["medianame"].Value;
                dt.Rows.Add(mediaName);
            }
            return dt;
        }

        public static DataTable GetTemplates(string xml)
        {
            DataTable dt = new DataTable("Templates");
            dt.Columns.Add("MediaName", Type.GetType("System.String"));

            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(xml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNodeList oList = oRoot.SelectNodes("/MEDIA/MEDIAINFO[@mediatype='Templates']");

            dt.Rows.Add(String.Empty);
            foreach (XmlNode oNode in oList)
            {
                string mediaName = oNode.Attributes["medianame"].Value;
                dt.Rows.Add(mediaName);
            }
            return dt;
        }

        public static DataTable GetSounds(string xml)
        {
            DataTable dt = new DataTable("Sounds");
            dt.Columns.Add("MediaName", Type.GetType("System.String"));

            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(xml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNodeList oList = oRoot.SelectNodes("/MEDIA/MEDIAINFO[@mediatype='Sounds']");

            dt.Rows.Add(String.Empty);
            foreach (XmlNode oNode in oList)
            {
                string mediaName = oNode.Attributes["medianame"].Value;
                dt.Rows.Add(mediaName);
            }
            return dt;
        }

        public static DataTable GetOther(string xml)
        {
            DataTable dt = new DataTable("Other");
            dt.Columns.Add("MediaName", Type.GetType("System.String"));

            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(xml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNodeList oList = oRoot.SelectNodes("/MEDIA/MEDIAINFO[@mediatype='Other']");

            dt.Rows.Add(String.Empty);
            foreach (XmlNode oNode in oList)
            {
                string mediaName = oNode.Attributes["medianame"].Value;
                dt.Rows.Add(mediaName);
            }
            return dt;
        }
    }
}
