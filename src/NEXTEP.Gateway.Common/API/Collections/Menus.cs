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
using System.Text.RegularExpressions;

namespace NEXTEP.Gateway.Common.API.Collections
{
    public class MenusXml
    {
        public MenusXml()
        {
            //empty constructor
        }

        public static DataTable GetMenus(string xml)
        {
            try
            {
               
                DataTable dt = new DataTable("Menus");
                dt.Columns.Add("Id", Type.GetType("System.Int32"));
                dt.Columns.Add("Title", Type.GetType("System.String"));
                dt.Columns.Add("IsPromoted", Type.GetType("System.Boolean"));
                dt.Columns.Add("Tag", Type.GetType("System.String"));
                dt.Columns.Add("Name", Type.GetType("System.String"));
                dt.Columns.Add("Template", Type.GetType("System.String"));
              
                if (xml == null)
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Debug, "MenusXml.GetMenus was passed in null for the xml string??");
                    return dt;
                }

                XmlDocument menuDoc = new XmlDocument();
                menuDoc.LoadXml(xml);
                XmlNodeList menuList = menuDoc.DocumentElement.SelectNodes("/MENUS/MENU");

                foreach (XmlElement menuXml in menuList)
                {
                    string title = menuXml.GetAttribute("title");
                    string id = menuXml.GetAttribute("id");
                    string tag = string.Empty;
                    string template = string.Empty;
                    bool isPromoted = false;

                    if (menuXml.GetAttribute("promoteditems").ToLower() == "true")
                    {
                        isPromoted = true;
                    }
                    if (menuXml.GetAttribute("tag").Length > 0)
                    {
                        tag = "#" + menuXml.GetAttribute("tag").ToLower();
                    }
                    string name = id + " - " + title;
                    if (tag.Length > 0)
                    {
                        name += " / " + tag;
                    }
                    if (menuXml.GetAttribute("template").Length > 0)
                    {
                        template = menuXml.GetAttribute("template");
                    }
                    dt.Rows.Add(id, title, isPromoted, tag, name, template);
                }
                
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("GetMenus ----- " + (xml ?? ""), ex);
            }
        }

        public static DataTable GetMenuItems(string menusXml, string itemsXml, string menuId)
        {
            DataTable dt = new DataTable("MenuItems");
            dt.Columns.Add("ButtonNumber", Type.GetType("System.Int32"));
            dt.Columns.Add("ButtonType", Type.GetType("System.String"));
            dt.Columns.Add("Enabled", Type.GetType("System.String"));
            dt.Columns.Add("ButtonText", Type.GetType("System.String"));
            dt.Columns.Add("ButtonPosId", Type.GetType("System.String"));

            XmlDocument oDoc = new XmlDocument();
            //TODO: Figure out why sometimes this is a null, even though it is bound to the session variable! -trey
            if (menusXml == null)
            {
                oDoc.LoadXml(HttpContext.Current.Session["LoadedMenusXml"].ToString());
            }
            else
            {
                oDoc.LoadXml(menusXml);
            }
            XmlElement oRoot = oDoc.DocumentElement;
            XmlNode oParentNode = oRoot.SelectSingleNode("/MENUS/MENU[@id='" + menuId + "']");
            XmlNodeList oList = oParentNode.SelectNodes("./MENUITEM");

            //determine the highest button number
            foreach (XmlNode menuItemXml in oList)
            {
                string buttonnumber = "0";
                string buttontype = "BLANK";
                string enabled = "";
                string buttontext = String.Empty;
                string buttonposid = String.Empty;
                string pricelevel = String.Empty;
                if (menuItemXml != null)
                {
                    buttonnumber = menuItemXml.Attributes["buttonnumber"].Value;
                    buttontype = menuItemXml.Attributes["buttontype"].Value;
                    enabled = menuItemXml.Attributes["enabled"].Value;
                    switch (buttontype)
                    {
                        case "BLANK":
                            buttontext = String.Empty;
                            break;
                        case "CHECKOUT":
                            buttontext = "CHECKOUT";
                            break;
                        case "SELECTOTHER":
                            XmlNode oSelectOtherNode = menuItemXml.SelectSingleNode("./SELECTOTHER/BUTTONTEXT[@languageid='English']");
                            if (oSelectOtherNode != null)
                                buttontext = oSelectOtherNode.Attributes["buttontext"].Value;
                            if (menuItemXml.SelectSingleNode("./SELECTOTHER/SELECTITEM") != null)
                            {
                                if (menuItemXml.SelectSingleNode("./SELECTOTHER/SELECTITEM").Attributes["posid"] != null)
                                {
                                    buttonposid = menuItemXml.SelectSingleNode("./SELECTOTHER/SELECTITEM").Attributes["posid"].Value;
                                }
                            }
                            break;
                        case "MENUBUTTON":
                            XmlNode oMenuButtonNode = menuItemXml.SelectSingleNode("./MENUBUTTON/BUTTONTEXT[@languageid='English']");
                            if (oMenuButtonNode != null)
                                buttontext = oMenuButtonNode.Attributes["buttontext"].Value;
                            break;
                        case "MULTIMENUBUTTON":
                            XmlNode oMultiMenuButtonNode = menuItemXml.SelectSingleNode("./MULTIMENUBUTTON/BUTTONTEXT[@languageid='English']");
                            if (oMultiMenuButtonNode != null)
                                buttontext = oMultiMenuButtonNode.Attributes["buttontext"].Value;
                            break;
                        case "MANYITEMS":
                            XmlNode oManyItemsButtonNode = menuItemXml.SelectSingleNode("./MANYITEMS/BUTTONTEXT[@languageid='English']");
                            if (oManyItemsButtonNode != null)
                                if (oManyItemsButtonNode.Attributes["buttonid"].Value == "")
                                {
                                    buttontext = oManyItemsButtonNode.Attributes["buttontext"].Value;
                                }
                                else
                                {
                                    buttontext = "#" + oManyItemsButtonNode.Attributes["buttonid"].Value + " " + oManyItemsButtonNode.Attributes["buttontext"].Value.ToUpper();
                                }
                            break;
                        case "SELECTMODIFIERPOPUP":
                            XmlNode oSelectModifierPopupNode = menuItemXml.SelectSingleNode("./SELECTMODIFIERPOPUP/BUTTONTEXT[@languageid='English']");
                            if (oSelectModifierPopupNode != null)
                                buttontext = oSelectModifierPopupNode.Attributes["buttontext"].Value;
                            break;
                        default:

                            XmlElement buttonXml = (XmlElement)menuItemXml.SelectSingleNode("./child::*");
                            if (buttonXml != null)
                            {
                                if (buttonXml.GetAttribute("filter").ToLower() == "true")
                                {
                                    string attString = String.Empty;

                                    string itemClassIdString = buttonXml.GetAttribute("itemclassid");
                                    if (itemClassIdString.Length > 0 && HttpContext.Current != null && HttpContext.Current.Session != null && HttpContext.Current.Session["LocationId"] != null)
                                    {
                                        Guid itemClassId = Guid.Empty;
                                        if (Guid.TryParse(itemClassIdString, out itemClassId))
                                        {
                                            Locations loc = Locations.GetLocation(HttpContext.Current.Session["LocationId"].ToString());
                                            if (loc != null)
                                            {
                                                try
                                                {
                                                    ItemClass ic = new ItemClass(itemClassId, HttpContext.Current.Session["CompanyId"].ToString(), loc.LocationIdentifier);
                                                    attString = "Category = " + ic.ToDisplayString();
                                                }
                                                catch(Exception ex)
                                                {
                                                    Logger.Publish(ex);
                                                }
                                            }
                                        }
                                    }

                                    if (buttonXml.GetAttribute("selectrecipe") == "true")
                                    {
                                        if (attString.Length > 0)
                                        {
                                            attString += " AND ";
                                        }
                                        attString += " Select Recipe";
                                    }

                                    if (buttonXml.GetAttribute("selectsuggested") == "true")
                                    {
                                        if (attString.Length > 0)
                                        {
                                            attString += " AND ";
                                        }
                                        attString += " Select Suggested";
                                    }

                                    XmlNodeList attributes = buttonXml.SelectNodes("./ATTRIBUTE");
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

                                    if (attString.Length > 100)
                                    {
                                        attString = attString.Substring(0, 97) + "...";
                                    }

                                    buttontext = "Menu Genie: " + attString;
                                }
                                else
                                {
                                    string posid = String.Empty;

                                    if (buttonXml.Attributes["posid"] != null)
                                    {
                                        posid = buttonXml.Attributes["posid"].Value;
                                        buttontext = GetButtonText(itemsXml, posid);
                                        buttonposid = posid;
                                    }
                                    else if (buttonXml.Attributes["posid2"] != null)
                                    {
                                        posid = buttonXml.Attributes["posid2"].Value;
                                        buttontext = GetButtonText(itemsXml, posid);
                                        buttonposid = posid;
                                    }
                                    else
                                    {
                                        buttontext = String.Empty;
                                    }

                                    if (buttonXml.Attributes["pricelevel"] != null)
                                    {
                                        pricelevel = buttonXml.Attributes["pricelevel"].Value;
                                    }
                                }
                            }

                            break;
                    }
                }
                if (buttonposid.Length > 0)
                {
                    buttontext = buttontext + " - " + buttonposid;
                }
                if (pricelevel.Length > 0)
                {
                    buttontext = buttontext + " (" + pricelevel + ")";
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

        public static DataTable GetSoftKeys(string menusXml)
        {
            try
            {
                DataTable dt = new DataTable("SoftKeys");
                dt.Columns.Add("buttonnumber", Type.GetType("System.Int32"));
                dt.Columns.Add("nextmenu", Type.GetType("System.String"));
                dt.Columns.Add("daypart", Type.GetType("System.String"));                
                dt.Columns.Add("enabled", Type.GetType("System.String"));
                dt.Columns.Add("buttontext", Type.GetType("System.String"));

                XmlDocument oDoc = new XmlDocument();
                oDoc.LoadXml(menusXml);
                XmlElement oRoot = oDoc.DocumentElement;
                XmlNodeList oList = oRoot.SelectNodes("/MENUS/SOFTKEYS/SOFTKEY");

                foreach (XmlNode oNode in oList)
                {
                    string buttonNumber = oNode.Attributes["buttonnumber"].Value;
                    string nextmenu = oNode.Attributes["nextmenu"].Value;
                    string daypart = oNode.Attributes["daypart"].Value;
                    string enabled = oNode.Attributes["enabled"].Value;
                    string buttonText = String.Empty;

                    try
                    {
                        XmlNode buttonNode = oNode.SelectSingleNode("./BUTTONTEXT[@languageid='English']");

                        buttonText = buttonNode.Attributes["buttontext"].Value.ToString(); 
                    }
                    catch (Exception ex)
                    {
                        string x = ex.Message;
                    }

                    dt.Rows.Add(buttonNumber, nextmenu, daypart, enabled, buttonText);
                }
                
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("GetSoftKeys ----- " + (menusXml ?? ""), ex);
            }
        }

        /// <summary>
        /// returns true if any item node in the itemxml has alcoholflag = true or if any menu node in the menusxml has alcohol = true
        /// </summary>
        /// <returns></returns>
        public static bool AreAnyAlcoholFlagsTrue(XmlDocument menuXmlDoc, XmlDocument itemsXmlDoc)
        {
            XmlNodeList menuList = menuXmlDoc.SelectNodes("/MENUS/MENU[@alcohol='true']");
            if (menuList.Count > 0)
            {
                return true;
            }

            XmlNodeList itemList = itemsXmlDoc.SelectNodes("/ITEMS/ITEM[@alcoholflag='true']");
            if (menuList.Count > 0)
            {
                return true;
            }


            return false;
        }

    }
}
