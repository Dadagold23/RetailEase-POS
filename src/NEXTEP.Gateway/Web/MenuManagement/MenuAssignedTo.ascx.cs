using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Xml;
using NEXTEP.Gateway.Common.API;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class MenuAssignedTo : System.Web.UI.UserControl
    {
        private List<string> _menuIdsDisplayed;
        XmlElement _menuNode;

        protected void Page_Load(object sender, EventArgs e)
        {
            _menuIdsDisplayed = new List<string>();
            LoadAssignedTo();
        }

        private string _sessionKey;

        public string SessionKey
        {
            get { return _sessionKey; }
            set { _sessionKey = value; }
        }

        private void LoadAssignedTo()
        {

            if (Session[_sessionKey] == null)
            {
                //if (Page is Menus)
                //{
                //    menuNode = (XmlElement)((Menus)Page).CreateEmptyMenuNode();
                //}
                //else
                //{
                //    menuNode = (XmlElement)((EOSMenus)Page).CreateEmptyMenuNode();
                //}
                //Session[_sessionKey] = _menuNode;
            }
            else
            {
                _menuNode = (XmlElement)Session[_sessionKey];
            }
            if (_menuNode != null)
            {
                BindAssignedTo(_menuNode.GetAttribute("id"));
            }
        }

        private void ExistsInMenuItems(string id, DataTable table)
        {
            try
            {
                XmlDocument oDoc = new XmlDocument();
                if (this.Page is EOSMenus)
                {
                    oDoc.LoadXml(Session["LoadedEOSMenusXml"].ToString());
                }
                else
                {
                    oDoc.LoadXml(Session["LoadedMenusXml"].ToString());
                }
                XmlElement oRoot = oDoc.DocumentElement;
                XmlNodeList oNode = oRoot.SelectNodes("//MENUITEM/child::*[@nextmenu='" + id + "']");
                if (oNode == null)
                    return;
                else
                {
                    foreach (XmlNode node in oNode)
                    {
                        AddMenuRow(node.ParentNode.ParentNode, table, "Menu Item");
                    }
                }
            }
            catch
            {
                return;
            }
        }

        private void ExistsInMenu(string id, DataTable table)
        {
            try
            {
                XmlDocument oDoc = new XmlDocument();
                if (this.Page is EOSMenus)
                {
                    oDoc.LoadXml(Session["LoadedEOSMenusXml"].ToString());
                }
                else
                {
                    oDoc.LoadXml(Session["LoadedMenusXml"].ToString());
                }
                XmlElement oRoot = oDoc.DocumentElement;
                XmlNodeList oNode = oRoot.SelectNodes("//MENU[@continuemenu='" + id + "']");
                if (oNode == null)
                    return;
                else
                {
                    foreach (XmlNode node in oNode)
                    {
                        AddMenuRow(node, table, "Menu");
                    }
                }
            }
            catch
            {
                return;
            }
        }

        private void BindAssignedTo(string menuId)
        {
            DataTable assignedToMenusTable = new DataTable();
            assignedToMenusTable.Columns.Add("source");
            assignedToMenusTable.Columns.Add("id");
            assignedToMenusTable.Columns.Add("title");

            if (menuId.Length > 0)
            {
                ExistsInMenu(menuId, assignedToMenusTable);
                ExistsInMenuItems(menuId, assignedToMenusTable);
            }

            rgAssignedTo.DataSource = assignedToMenusTable;
            rgAssignedTo.DataBind();
        }

        private void AddMenuRow(XmlNode menu, DataTable menuItemsTable, string source)
        {
            if (!_menuIdsDisplayed.Contains(menu.Attributes["id"].Value))
            {
                _menuIdsDisplayed.Add(menu.Attributes["id"].Value);
                DataRow dr = menuItemsTable.NewRow();
                dr["source"] = source;
                dr["id"] = menu.Attributes["id"].Value;
                dr["title"] = menu.Attributes["title"].Value;
                menuItemsTable.Rows.Add(dr);
            }
        }
    }
}