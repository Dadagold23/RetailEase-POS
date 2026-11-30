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
    public class MenuBoardsXml
    {
        public MenuBoardsXml()
        {
            //empty constructor
        }

        public static DataTable GetMenuBoards(string xml)
        {
            DataTable dt = new DataTable("MenuBoards");
            dt.Columns.Add("Id", Type.GetType("System.Int32"));
            dt.Columns.Add("Title", Type.GetType("System.String"));
            dt.Columns.Add("Name", Type.GetType("System.String"));

            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(xml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNodeList oList = oRoot.SelectNodes("/MENUBOARDS/MENUBOARD");

            foreach (XmlNode oNode in oList)
            {
                string title = oNode.Attributes["title"].Value;
                string id = oNode.Attributes["id"].Value;
                string name = title + " - " + id;
                dt.Rows.Add(id, title, name);
            }
            //dt.DefaultView.Sort = "id ASC";
            return dt;
        }

        public static DataTable GetMenuBoardItems(string menuboardsXml, string itemsXml, string menuId)
        {
            DataTable dt = new DataTable("MenuItems");
            dt.Columns.Add("ButtonNumber", Type.GetType("System.Int32"));
            dt.Columns.Add("ButtonType", Type.GetType("System.String"));
            dt.Columns.Add("Enabled", Type.GetType("System.String"));
            dt.Columns.Add("ButtonText", Type.GetType("System.String"));
            dt.Columns.Add("ButtonPosId", Type.GetType("System.String"));

            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(menuboardsXml);
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNode oParentNode = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + menuId + "']");
            XmlNodeList oList = oParentNode.SelectNodes("./MENUITEM");

            //determine the highest button number
            foreach (XmlNode oNode in oList)
            {
                string buttonnumber = "0";
                string buttontype = "BLANK";
                string enabled = "";
                string buttontext = String.Empty;
                string buttonposid = String.Empty;

                if (oNode != null)
                {
                    buttonnumber = oNode.Attributes["buttonnumber"].Value;
                    buttontype = oNode.Attributes["buttontype"].Value;
                    enabled = oNode.Attributes["enabled"].Value;
                    switch (buttontype)
                    {
                        case "BLANK":
                            buttontext = String.Empty;
                            break;
                        case "SECTION":
                            XmlNode oSelectModifierPopupNode = oNode.SelectSingleNode("./SECTION/SECTIONTEXT[@languageid='English']");
                            if (oSelectModifierPopupNode != null)
                                buttontext = oSelectModifierPopupNode.Attributes["sectiontext"].Value;
                            break;
                        default:
                            XmlElement oItemNode = (XmlElement)oNode.SelectSingleNode("./child::*");
                            if (oItemNode != null)
                            {
                                if (oItemNode.GetAttribute("filter").ToLower() == "true")
                                {
                                    string attString = String.Empty;

                                    string itemClassIdString = oItemNode.GetAttribute("itemclassid");
                                    if (itemClassIdString.Length > 0 && HttpContext.Current != null && HttpContext.Current.Session != null && HttpContext.Current.Session["LocationId"] != null)
                                    {
                                        Guid itemClassId = Guid.Empty;
                                        if (Guid.TryParse(itemClassIdString, out itemClassId))
                                        {
                                            Locations loc = Locations.GetLocation(HttpContext.Current.Session["LocationId"].ToString());
                                            if (loc != null)
                                            {
                                                ItemClass ic = new ItemClass(itemClassId, HttpContext.Current.Session["CompanyId"].ToString(), loc.LocationIdentifier);
                                                attString = "Category = " + ic.ToDisplayString();
                                            }
                                        }
                                    }

                                    XmlNodeList attributes = oItemNode.SelectNodes("./ATTRIBUTE");
                                    foreach (XmlElement att in attributes)
                                    {
                                        string name = att.GetAttribute("name");
                                        string value = att.GetAttribute("value");
                                        string op = att.GetAttribute("operator");


                                        if (attString.Length > 0)
                                        {
                                            attString += " AND ";
                                        }

                                        if (string.IsNullOrEmpty(op) || op == "Equals")
                                        {
                                            attString += name + " = " + value;
                                        }

                                        else
                                        {
                                            attString += name + " <> " + value;

                                        }
                                    }

                                    if (attString.Length > 30)
                                    {
                                        attString = attString.Substring(0, 27) + "...";
                                    }

                                    buttontext = "Menu Genie: " + attString;
                                }
                                else
                                {
                                    bool isCombo = false;
                                    string posid = String.Empty;
                                    string combosXml = string.Empty;
                                    if (HttpContext.Current.Session["LoadedCombosXml"] != null && (string.IsNullOrEmpty(HttpContext.Current.Session["LoadedCombosXml"].ToString()) == false))
                                    {
                                        combosXml = HttpContext.Current.Session["LoadedCombosXml"].ToString();
                                    }
                                    else
                                    {
                                        combosXml = "<COMBOS />";
                                    }

                                    if (oItemNode.Attributes["posid"] != null)
                                    {
                                        posid = oItemNode.Attributes["posid"].Value;
                                        if (oItemNode.Attributes["iscombo"] != null && oItemNode.Attributes["iscombo"].Value != string.Empty)
                                        {
                                            isCombo = Convert.ToBoolean(oItemNode.Attributes["iscombo"].Value);
                                        }

                                        if (isCombo == true)
                                        {
                                            buttontext = GetButtonText(combosXml, posid, isCombo);
                                        }
                                        else
                                        {
                                            buttontext = GetButtonText(itemsXml, posid);
                                        }

                                        buttonposid = posid;
                                    }
                                    else if (oItemNode.Attributes["posid2"] != null)
                                    {
                                        posid = oItemNode.Attributes["posid2"].Value;
                                        buttontext = GetButtonText(itemsXml, posid);
                                        buttonposid = posid;
                                    }
                                    else
                                    {
                                        buttontext = String.Empty;
                                    }
                                }
                            }
                            break;
                    }
                }
                dt.Rows.Add(buttonnumber, buttontype, enabled, buttontext, buttonposid);
            }
            return dt;
        }

        private static string GetButtonText(string itemsXml, string posId)
        {
            try
            {
                XmlDocument oDoc = new XmlDocument();
                oDoc.LoadXml(itemsXml);
                XmlElement oRoot = oDoc.DocumentElement;
                XmlNode oParentNode = oRoot.SelectSingleNode("/ITEMS/ITEM[@posid='" + posId + "']");
                XmlNode oNode = oParentNode.SelectSingleNode("./TEXT/BUTTONTEXT[@languageid='English']");
                return oNode.Attributes["buttontext"].Value;
            }
            catch
            {
                return String.Empty;
            }
        }

        private static string GetButtonText(string combosXml, string posId, bool isCombo)
        {
            try
            {
                XmlDocument oDoc = new XmlDocument();
                oDoc.LoadXml(combosXml);
                XmlElement oRoot = oDoc.DocumentElement;
                XmlNode oParentNode = oRoot.SelectSingleNode("/COMBOS/COMBO[@id='" + posId + "']");
                return oParentNode.Attributes["name"].Value;
            }
            catch
            {
                return String.Empty;
            }
        }
    }
}
