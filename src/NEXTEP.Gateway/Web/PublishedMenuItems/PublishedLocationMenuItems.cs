using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Web.MenuManagement;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Xml;
using System.Linq;

namespace NEXTEP.Gateway.Web.PublishedMenuItems
{
    public class PublishedLocationMenuItems
    {
        public List<MenuNode> MenuNodes { get; set; }
        public List<LocationPublishedItem> ItemsToPublish { get; set; }
        public virtual XmlDocument MenuXml { get; set; }
        public virtual XmlDocument ItemsXml { get; set; }
        public IMenuGenieFacade Genie { get; set; }
        public void PublishMenuItemsForItemLookup(Guid locationId, string companyId)
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnection(companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationId;

                prm[1] = new SqlParameter("@MenuItemObject", SqlDbType.Structured);
                prm[1].Value = CreateLocationPublishedItemsTable();
                prm[1].TypeName = "MenuItems_tbltype";

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenuPublishedItems_Populate", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }
        public DataTable CreateLocationPublishedItemsTable()
        {
            DataTable itemsTable = new DataTable();
            itemsTable.Columns.Add("TempID");
            itemsTable.Columns.Add("LocationMenuId");
            itemsTable.Columns.Add("POSId");
            itemsTable.Columns.Add("DayPart");
            itemsTable.Columns.Add("Devices");

            int i = 0;
            foreach (LocationPublishedItem item in ItemsToPublish)
            {
                AddRowToPublishedItemsTable(itemsTable, item, i);
                i++;
            }

            return itemsTable;
        }
        private void AddRowToPublishedItemsTable(DataTable itemsTable, LocationPublishedItem item, int tempId)
        {
            string deviceList = CreatePipelimitedStringFromList(item.Devices);
            string daypartList = CreatePipelimitedStringFromList(item.DayParts);

            if (daypartList == null && deviceList == null)
            {
                itemsTable.Rows.Add(tempId, item.LocationMenuId, item.POSId, "Always", DBNull.Value);
            }
            else if (daypartList == null)
            {
                itemsTable.Rows.Add(tempId, item.LocationMenuId, item.POSId, "Always", deviceList);
            }
            else if (deviceList == null)
            {
                itemsTable.Rows.Add(tempId, item.LocationMenuId, item.POSId, daypartList, DBNull.Value);
            }
            else
            {
                itemsTable.Rows.Add(tempId, item.LocationMenuId, item.POSId, daypartList, deviceList);
            }
        }
        public string CreatePipelimitedStringFromList(List<string> words)
        {
            string wordList = null;
            if (words != null && words.Count > 0)
                wordList = string.Join("|", words);
            return wordList;
        }
        protected DataTable GetPublishMenuItemsByLocation(Guid locationId, string companyId)
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "`LocationMenuPublishedItems_Get", prm);
            }
            finally
            {
                sqlConn.Close();
            }

            return ds.Tables[0];
        }
        public virtual void SaveActiveMenuItemsByLocation()
        {
            MenuNodes = new List<MenuNode>();
            XmlNodeList menuList = MenuXml.SelectNodes("/MENUS/MENU");
            foreach (XmlElement menu in menuList)
            {
                MenuNode node = new MenuNode();
                node.MenuId = (string)GetXMLPropertyValue("id", menu);
                node.ContinueMenuId = (string)GetXMLPropertyValue("continuemenu", menu);
                XmlNodeList menuItemList = menu.GetElementsByTagName("MENUITEM");
                foreach (XmlElement menuItemXml in menuItemList)
                {
                    MenuItem menuItem = new MenuItem(menuItemXml, ItemsXml.DocumentElement, Genie);
                    if (menuItem.IsEnabled && menuItem.IsValidButtonType())
                        node.MenuItems.Add(menuItem);
                }
                MenuNodes.Add(node);
            }

            Dictionary<string, string> hitMenus = new Dictionary<string, string>();
            SearchForMenuOnPath("1", "1", new List<string>(), new List<string>(), hitMenus);
            CreateListOfLocationPublishedItems();

        }
        public void SearchForMenuOnPath(string menuId, string parentPathMenuId, List<string> deviceFilterOverride, List<string> daypartsOverride, Dictionary<string, string> hitMenus)
        {
            
            if (!hitMenus.ContainsKey(menuId))
            {
                hitMenus.Add(menuId, menuId);
            }
            else
            {
                return;
            }

            foreach (MenuNode node in MenuNodes)
            {
                if (MenuNodeIsNotValidAndIsOnPath(menuId, parentPathMenuId, node))
                {
                    node.IsOnValidPath = true;
                    node.ParentPaths.Add(parentPathMenuId);
                    foreach (MenuItem menuItem in node.MenuItems)
                    {
                        menuItem.DayParts = ModifyMenuItemDayParts(daypartsOverride, menuItem);
                        menuItem.Devices = ModifyMenuItemDeviceFilter(deviceFilterOverride, menuItem);

                        if (ShouldFindNextMenuOnPath(menuItem))
                        {
                            SearchForMenuOnPath(menuItem.NextMenuId, node.MenuId, GetNextBranchDeviceFilter(menuItem), GetNextBranchDayParts(menuItem), hitMenus);
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(node.ContinueMenuId))
                        SearchForMenuOnPath(node.ContinueMenuId, node.MenuId, deviceFilterOverride, daypartsOverride, hitMenus);
                }
                else if (MenuNodeHasAlreadyBeenFoundOnPath(menuId, node))
                {
                    deviceFilterOverride = new List<string>();
                    break;
                }
            }

            //pop current menu off
            hitMenus.Remove(menuId);
        }

        public List<string> GetNextBranchDayParts(MenuItem item)
        {
            if (item.DayParts != null && item.DayParts.Count > 0 && (item.ButtonType == "MENUBUTTON" || item.ButtonType == "SELECTONE"))
                return item.DayParts;
            else
                return new List<string>();
        }
        private List<string> GetNextBranchDeviceFilter(MenuItem item)
        {
            if (item.Devices != null && item.Devices.Count > 0)
                return item.Devices;
            else
                return new List<string>();
        }
        private List<string> ModifyMenuItemDayParts(List<string> daypartsOverride, MenuItem item)
        {
            // the curetn item already had a list of dayparts that we can add to
            if (item.DayParts != null && item.DayParts.Count > 0)
            {
                item.DayParts.AddRange(daypartsOverride);
            }
            // the current item didn't have a daypart but we can now create it
            else if (daypartsOverride.Count > 0)
            {
                item.DayParts = new List<string>(daypartsOverride);
            }
            return item.DayParts;
        }

        private bool MenuItemHasDeviceFilters(MenuItem item)
        {
            return item.Devices != null;
        }

        private List<string> ModifyMenuItemDeviceFilter(List<string> deviceFilter, MenuItem item)
        {
            // the current item already had a list of devices that we can add to
            if (item.Devices != null && item.Devices.Count > 0)
            {
                item.Devices.AddRange(deviceFilter);
            }
            // the current list of items didn't have a list but we can now create it
            else if (deviceFilter.Count > 0)
            {
                item.Devices = new List<string>(deviceFilter);
            }
            return item.Devices;
        }

        private bool MenuNodeHasAlreadyBeenFoundOnPath(string menuId, MenuNode node)
        {
            return node.IsOnValidPath && node.MenuId == menuId;
        }
        private bool MenuNodeIsNotValidAndIsOnPath(string menuId, string parentPathMenuId, MenuNode node)
        {
            return node.IsOnNewMenuPath(parentPathMenuId) && node.MenuId == menuId;
        }
        private bool ShouldFindNextMenuOnPath(MenuItem item)
        {
            return item.IsEnabled && item.NextMenuId != null;
        }
        public void CreateListOfLocationPublishedItems()
        {
            ItemsToPublish = new List<LocationPublishedItem>();
            foreach (MenuNode node in MenuNodes)
            {
                if (node.IsOnValidPath && node.ParentPaths.Count > 0)
                {
                    foreach (MenuItem item in node.MenuItems)
                    {
                        if (MenuItemHasMultiplePosIds(item))
                        {
                            foreach (string posid in item.PosIds)
                            {
                                AddItemToPublishList(node, item, posid);
                            }
                        }
                        else if (!string.IsNullOrWhiteSpace(item.PosId))
                        {
                            AddItemToPublishList(node, item, item.PosId);
                        }
                    }
                }
            }
        }
        private static bool MenuItemHasMultiplePosIds(MenuItem item)
        {
            return item.PosIds != null && item.PosIds.Count > 0;
        }
        private void AddItemToPublishList(MenuNode node, MenuItem item, string posid)
        {
            LocationPublishedItem itemToPublish = new LocationPublishedItem();
            int id = 0;
            if (int.TryParse(node.MenuId, out id))
                itemToPublish.LocationMenuId = id;
            itemToPublish.POSId = posid;
            itemToPublish.DayParts = item.DayParts?.Distinct().ToList();
            itemToPublish.Devices = item.Devices?.Distinct().ToList();
            ItemsToPublish.Add(itemToPublish);
        }
        private object GetXMLPropertyValue(string property, XmlElement xml)
        {
            if (xml != null && !string.IsNullOrWhiteSpace(xml.GetAttribute(property)))
                return xml.GetAttribute(property);
            else
                return null;
        }
    }
}
