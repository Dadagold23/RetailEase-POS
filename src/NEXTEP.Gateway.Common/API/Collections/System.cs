using System;
using System.Data;
using System.Xml;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

namespace NEXTEP.Gateway.Common.API.Collections
{
    public class SystemXml
    {
        private string _Name = String.Empty;
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        private string _Active = String.Empty;
        public string Active
        {
            get { return _Active; }
            set { _Active = value; }
        }

        public SystemXml()
        {
            //empty constructor
        }

        public static DataTable GetLanguages(string xml)
        {

            DataTable dt = new DataTable("Items");
            dt.Columns.Add("Name", Type.GetType("System.String"));
            dt.Columns.Add("Active", Type.GetType("System.String"));


            if (xml != null)
            {

                XmlDocument oDoc = new XmlDocument();
                oDoc.LoadXml(xml);
                XmlElement oRoot = oDoc.DocumentElement;
                XmlNodeList oList = oRoot.SelectNodes("/SYSTEM/LANGUAGE");

                foreach (XmlNode oNode in oList)
                {
                    string name = oNode.Attributes["name"].Value;
                    string active = oNode.Attributes["active"].Value;
                    if (active == "true")
                    {
                        dt.Rows.Add(name, active);
                    }
                }
            }

            if (dt.Rows.Count == 0)
            {
                dt.Rows.Add("English", "true");
            }

            return dt;
        }

        public static Boolean SoftsKeysEnabled(string xml)
        {
            if (xml == null) return false;

            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(xml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNode oNode = oRoot.SelectSingleNode("/SYSTEM/USERINTERFACE/SOFTKEYS");

            // If node is not found then this may be an old client
            // so we will default to false.
            if (oNode != null)
            {
                if (oNode.Attributes["enabled"].Value.ToUpper() == "TRUE")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }

        }

        public static Boolean AllowMoreSoftKeys(string xml)
        {
            if (xml == null) return false;

            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(xml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNode oNode = oRoot.SelectSingleNode("/SYSTEM/USERINTERFACE/SOFTKEYS");

            // If node is not found then this may be an old client
            // so we will default to false.
            if (oNode != null)
            {
                int maxSoftKeys = int.Parse(oNode.Attributes["Count"].Value);

                if (maxSoftKeys > oNode.ChildNodes.Count)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }

        }
    }
}
