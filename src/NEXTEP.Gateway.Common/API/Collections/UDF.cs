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
    public class UDFXml
    {
        private string _UDF1 = String.Empty;
        public string UDF1
        {
            get { return _UDF1; }
            set { _UDF1 = value; }
        }

        private string _UDF2 = String.Empty;
        public string UDF2
        {
            get { return _UDF2; }
            set { _UDF2 = value; }
        }

        private string _UDF3 = String.Empty;
        public string UDF3
        {
            get { return _UDF3; }
            set { _UDF3 = value; }
        }

        private string _UDF4 = String.Empty;
        public string UDF4
        {
            get { return _UDF4; }
            set { _UDF4 = value; }
        }

        private string _UDF5 = String.Empty;
        public string UDF5
        {
            get { return _UDF5; }
            set { _UDF5 = value; }
        }

        private string _UDF6 = String.Empty;
        public string UDF6
        {
            get { return _UDF6; }
            set { _UDF6 = value; }
        }

        private string _UDF7 = String.Empty;
        public string UDF7
        {
            get { return _UDF7; }
            set { _UDF7 = value; }
        }

        private string _UDF8 = String.Empty;
        public string UDF8
        {
            get { return _UDF8; }
            set { _UDF8 = value; }
        }

        private string _UDF9 = String.Empty;
        public string UDF9
        {
            get { return _UDF9; }
            set { _UDF9 = value; }
        }

        private string _UDF10 = String.Empty;
        public string UDF10
        {
            get { return _UDF10; }
            set { _UDF10 = value; }
        }

        public UDFXml(string xml)
        {
            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(xml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNodeList oList = oRoot.SelectNodes("/UDFNAMES/UDF");

            try
            {
                if (oList.Count > 0)
                {
                    this.UDF1 = oList[0].Attributes["name"].Value;
                    this.UDF2 = oList[1].Attributes["name"].Value;
                    this.UDF3 = oList[2].Attributes["name"].Value;
                    this.UDF4 = oList[3].Attributes["name"].Value;
                    this.UDF5 = oList[4].Attributes["name"].Value;
                    this.UDF6 = oList[5].Attributes["name"].Value;
                    this.UDF7 = oList[6].Attributes["name"].Value;
                    this.UDF8 = oList[7].Attributes["name"].Value;
                    this.UDF9 = oList[8].Attributes["name"].Value;
                    this.UDF10 = oList[9].Attributes["name"].Value;
                }
            }
            catch
            {
                //do nothing
            }
        }

        public static DataTable GetUDFList(string xml, string sort)
        {
            DataTable dt = new DataTable("Items");
            dt.Columns.Add("Name", Type.GetType("System.String"));

            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(xml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNodeList oList = oRoot.SelectNodes("/ITEMS/ITEM");

            foreach (XmlNode oNode in oList)
            {
                string name = oNode.Attributes["name"].Value;
                dt.Rows.Add(name);
            }
            dt.DefaultView.Sort = sort;
            return dt;
        }
    }
}
