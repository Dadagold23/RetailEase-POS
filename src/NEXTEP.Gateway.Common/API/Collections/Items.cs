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
    public class ItemsXml
    {
        private string _Enabled = String.Empty;
        public string Enabled
        {
            get { return _Enabled; }
            set { _Enabled = value; }
        }

        private string _POSId = String.Empty;
        public string POSId
        {
            get { return _POSId; }
            set { _POSId = value; }
        }

        private string _ButtonText = String.Empty;
        public string ButtonText
        {
            get { return _ButtonText; }
            set { _ButtonText = value; }
        }

        private string _Price = String.Empty;
        public string Price
        {
            get { return _Price; }
            set { _Price = value; }
        }

        public ItemsXml()
        {
            //empty constructor
        }


        public static DataView GetItems(string xml)
        {
            DataTable dt = new DataTable("Items");
            dt.Columns.Add("POSId", Type.GetType("System.String"));
            dt.Columns.Add("ButtonText", Type.GetType("System.String"));

            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(xml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNodeList oList = oRoot.SelectNodes("/ITEMS/ITEM");
            XmlElement buttonTextElement;
            string buttonText;
            dt.Rows.Add(String.Empty, String.Empty);
            foreach (XmlNode oNode in oList)
            {
                string posId = oNode.Attributes["posid"].Value;
                buttonTextElement = (XmlElement)oNode.SelectSingleNode("./TEXT/BUTTONTEXT[@languageid='English']");
                if (buttonTextElement != null)
                {
                    buttonText = buttonTextElement.GetAttribute("buttontext") + " - " + oNode.Attributes["posid"].Value;
                }
                else
                {
                    buttonText = " - " + oNode.Attributes["posid"].Value;
                }
                dt.Rows.Add(posId, buttonText);
            }
            dt.DefaultView.Sort = "ButtonText ASC";
            return dt.DefaultView;
        }

     
    }
}
