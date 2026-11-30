using System;
using System.Data;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.Collections
{
    public class DDMDXml
    {
        public DDMDXml()
        {
            //empty constructor
        }

        public static DataTable GetDDMD(string xml, string pcId, bool isSplash=false)
        {
            string pcOrSplashId = isSplash ? "splashid" : "pcid";
            DataTable dt = new DataTable("MenuBoards");
            dt.Columns.Add("Id", Type.GetType("System.String"));
            dt.Columns.Add("Title", Type.GetType("System.String"));
            dt.Columns.Add("Name", Type.GetType("System.String"));
            dt.Columns.Add("Index", Type.GetType("System.String"));
            dt.Columns.Add("Daypart", Type.GetType("System.String"));
            dt.Columns.Add("Enabled", Type.GetType("System.String"));
            
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml);
            XmlElement root = doc.DocumentElement;
            XmlNodeList oList = root.SelectNodes("/DISPLAYS/DISPLAY");

            if (pcId == string.Empty)
            {
                pcId = "Unassigned";
            }

            int indexCount = 1;//xml indexes start at 1 so go with it...
            foreach (XmlNode node in oList)
            {
                if (node.Attributes.GetNamedItem(pcOrSplashId) != null && node.Attributes[pcOrSplashId].Value != null && node.Attributes[pcOrSplashId].Value != string.Empty)
                {
                    //This node has a pcid set. Check if it matches the value passed in.
                    if (pcId == node.Attributes[pcOrSplashId].Value)
                    {
                        string title = node.Attributes["layout"].Value;
                        string daypart = (node as XmlElement).GetAttribute("daypart");
                        string id = node.Attributes["name"].Value;
                        string name = title;

                        string enabled = node.Attributes["enabled"] != null ? node.Attributes["enabled"].Value : "true";

                        dt.Rows.Add(id, title, name, indexCount.ToString(), daypart, enabled);
                    }
                }
                else
                {
                    //This node does not have a pcid selected. If they passed in an empty pcid, that means we want to 
                    //return the ddmds that are not assigned to a pcid.
                    if (pcId == "Unassigned")
                    {
                        string title = node.Attributes["layout"].Value;
                        string daypart = (node as XmlElement).GetAttribute("daypart");
                        string id = node.Attributes["name"].Value;
                        string name = title;

                        string enabled = node.Attributes["enabled"] != null ? node.Attributes["enabled"].Value : "true";

                        dt.Rows.Add(id, title, name, indexCount.ToString(), daypart, enabled);
                    }
                    
                }

                indexCount++;
            }
            //dt.DefaultView.Sort = "id ASC";
            return dt;
        }

        public static DataTable GetPCIds(string xml, bool isSplash)
        {
            string pcOrSplashId = isSplash ? "splashid" : "pcid";
            DataTable dt = new DataTable("PCIds");
            dt.Columns.Add(pcOrSplashId, Type.GetType("System.String"));
            
            System.Collections.ArrayList pcIds = new System.Collections.ArrayList();

            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml);
            XmlElement root = doc.DocumentElement;
            XmlNodeList oList;
            oList = root.SelectNodes("/DISPLAYS/DISPLAY");
            if (oList.Count < 1 && root.SelectNodes("/SYSTEM").Count > 0)
            {
                oList = root.SelectNodes("/SYSTEM/USERINTERFACE/SPLASH");
            }
            bool includeUnassignedPCIdGroup = false;

            foreach (XmlNode node in oList)
            {
                if (node.Attributes.GetNamedItem(pcOrSplashId) != null 
                    && node.Attributes[pcOrSplashId].Value != null 
                    && node.Attributes[pcOrSplashId].Value != string.Empty)
                {
                    if (!pcIds.Contains(node.Attributes[pcOrSplashId].Value))
                    {
                        pcIds.Add(node.Attributes[pcOrSplashId].Value);
                        dt.Rows.Add(node.Attributes[pcOrSplashId].Value);
                    }
                }
                else if (node.Attributes.GetNamedItem("id")!=null
                    &&node.Attributes["id"].Value!=null
                    &&node.Attributes["id"].Value!=string.Empty
                    &&!node.Attributes["id"].Value.ToLower().StartsWith("eos")) 
                {
                    pcIds.Add(node.Attributes["id"].Value);
                    dt.Rows.Add(node.Attributes["id"].Value);
                }
                else
                {
                    includeUnassignedPCIdGroup = true;
                }
            }
            if (includeUnassignedPCIdGroup)
            {
                //For DDMDs that are not assigned to a pcid.
                dt.Rows.Add("Unassigned");
            }
                
            return dt;
        }

        public static DataTable GetSections(string xml, string ddmdIndex)
        {
            DataTable dt = new DataTable("Sections");
            dt.Columns.Add("id", Type.GetType("System.String"));
            dt.Columns.Add("type", Type.GetType("System.String"));
            
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml);
            XmlElement root = doc.DocumentElement;
            XmlNode parentNode = root.SelectSingleNode("/DISPLAYS/DISPLAY[" + ddmdIndex + "]");
            XmlNodeList oList = parentNode.SelectNodes("./SECTION");
            
            //determine the highest button number
            foreach (XmlNode node in oList)
            {
                string id = node.Attributes["id"].Value;
                string type = node.Attributes["type"].Value;
                dt.Rows.Add(id, type);
                
            }
            return dt;
        }

        private static string GetButtonText(string itemsXml, string posId)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(itemsXml);
                XmlElement root = doc.DocumentElement;
                XmlNode parentNode = root.SelectSingleNode("/ITEMS/ITEM[@posid='" + posId + "']");
                XmlNode node = parentNode.SelectSingleNode("./TEXT/BUTTONTEXT[@languageid='English']");
                return node.Attributes["buttontext"].Value;
            }
            catch
            {
                return String.Empty;
            }
        }
    }
}
