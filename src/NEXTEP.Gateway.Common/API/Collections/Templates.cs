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
    public class TemplatesXml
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

        public TemplatesXml()
        {
            //empty constructor
        }

        public static DataTable GetTemplates(string xml)
        {
            DataTable dt = new DataTable("Templates");
            dt.Columns.Add("Name", Type.GetType("System.String"));

            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(xml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNodeList oList = oRoot.SelectNodes("/TEMPLATES/TEMPLATE");

            dt.Rows.Add(String.Empty);
            foreach (XmlNode oNode in oList)
            {
                string templateName = oNode.Attributes["name"].Value;
                dt.Rows.Add(templateName);
            }
            return dt;
        }

        public static DataTable GetButtonTypes(string xml, string templateName)
        {
            DataTable dt = new DataTable("ButtonTypes");
            dt.Columns.Add("buttontype", Type.GetType("System.String"));

            try
            {
                XmlDocument oDoc = new XmlDocument();
                oDoc.LoadXml(xml);
                XmlElement oRoot = oDoc.DocumentElement;
                XmlNode oNode = oRoot.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + templateName + "']");
                XmlNodeList oList = oNode.SelectNodes("./SUPPORTEDBUTTONTYPE");
                if (oNode.Attributes["scrollable"] != null)
                {
                    if (oNode.Attributes["scrollable"].Value == "true")
                    {
                        dt.Rows.Add("[DELETE MENU ITEM]");
                    }
                    else
                    {
                        dt.Rows.Add("[CLEAR MENU ITEM]");
                    }
                }
                else
                {
                    dt.Rows.Add("[CLEAR MENU ITEM]");
                }
                foreach (XmlNode oButtonNode in oList)
                {
                    if (oButtonNode.Attributes["buttontype"].Value == "BUNDLE")
                        continue;
                    string buttontype = oButtonNode.Attributes["buttontype"].Value;
                    dt.Rows.Add(buttontype);
                }
            }
            catch
            {
                //do nothing
            }
            return dt;
        }
    }
}
