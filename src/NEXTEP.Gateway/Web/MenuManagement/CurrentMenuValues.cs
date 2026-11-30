using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.MenuManagement
{
	public class CurrentMenuValues
	{
		public enum ItemEditModeEnum
		{
			LocalItemEdit,
			CorporateItemEdit
		}

		#region Properties

		public static string LocationId
		{
			get
			{
				if (HttpContext.Current.Session["MM_LocationId"] != null)
				{
					return HttpContext.Current.Session["MM_LocationId"].ToString();
				}
				return null;
			}
			set
			{
				HttpContext.Current.Session["MM_LocationId"] = value;
			}
		}

		/// <summary>
		/// This will only be set if editing corporate items.
		/// </summary>
		public static string OrderProcessId
		{
			get
			{
				return HttpContext.Current.Session["MM_OrderProcessId"].ToString();
			}
			set
			{
				HttpContext.Current.Session["MM_OrderProcessId"] = value;
			}
		}

		public static string ThemeName
		{
			get
			{
				return HttpContext.Current.Session["ThemeName"].ToString();
			}
			set
			{
				HttpContext.Current.Session["ThemeName"] = value;
			}
		}

		public static bool SavedCopy
		{
			get
			{
				if (HttpContext.Current.Session["MM_SavedCopy"] == null)
				{
					HttpContext.Current.Session["MM_SavedCopy"] = false;
				}

				return bool.Parse(HttpContext.Current.Session["MM_SavedCopy"].ToString());
			}
			set
			{
				HttpContext.Current.Session["MM_SavedCopy"] = value;
			}
		}

		public static bool IsPreviewAvailable
		{
			get
			{
				if (HttpContext.Current.Session["MM_IsPreviewAvailable"] == null)
				{
					HttpContext.Current.Session["MM_IsPreviewAvailable"] = false;
				}

				return bool.Parse(HttpContext.Current.Session["MM_IsPreviewAvailable"].ToString());
			}
			set
			{
				HttpContext.Current.Session["MM_IsPreviewAvailable"] = value;
			}
		}

		public static bool IsPreviewMode
		{
			get
			{
				if (HttpContext.Current.Session["MM_IsPreviewMode"] == null)
				{
					HttpContext.Current.Session["MM_IsPreviewMode"] = false;
				}

				return bool.Parse(HttpContext.Current.Session["MM_IsPreviewMode"].ToString());
			}
			set
			{
				HttpContext.Current.Session["MM_IsPreviewMode"] = value;
			}
		}

		/// <summary>
		/// Returns to mode of the item edit form.
		/// </summary>
		public static ItemEditModeEnum ItemEditMode
		{
			get
			{
				if (HttpContext.Current != null && HttpContext.Current.Session["MM_ItemEditMode"] != null)
				{
					return (ItemEditModeEnum)HttpContext.Current.Session["MM_ItemEditMode"];
				}
				else
				{
					return ItemEditModeEnum.LocalItemEdit;
				}
			}
			set
			{
				HttpContext.Current.Session["MM_ItemEditMode"] = value;
			}
		}

        #endregion

		/// <summary>
		/// Load the order process into memory if it isn't already.
		/// </summary>
		public static void LoadOrderProcess(Common.API.Company company, bool loadItems, string locationMenuId)
		{
            HttpContext.Current.Session["LocationMenuId"] = locationMenuId;

			if (CurrentOrderProcess == null)
			{
				if (ItemEditMode == ItemEditModeEnum.LocalItemEdit)
				{
                    if (SavedCopy)
					{
                        CurrentOrderProcess = new NEXTEP.Gateway.OrderProcess.OrderProcess(company, new Guid(LocationId), locationMenuId, true, false);
					}
					else
					{
                        OrderProcess.OrderProcess op = new NEXTEP.Gateway.OrderProcess.OrderProcess(company, new Guid(LocationId), locationMenuId, false, false);

						// Create a new saved copy in memory that will blow the existing one away on save.
                        CurrentOrderProcess = new NEXTEP.Gateway.OrderProcess.OrderProcess(company, locationMenuId);
						CurrentOrderProcess.IsSavedCopy = true;
						CurrentOrderProcess.IsAbstract = false;
						CurrentOrderProcess.LocationId = new Guid(LocationId);
						CurrentOrderProcess.OrderProcessId = Guid.NewGuid();
                        CurrentOrderProcess.IsNew = true;
						//set the parent object and id from the live version (since saved copy and live always point to the same parent)
						CurrentOrderProcess.ParentOrderProcess = op.ParentOrderProcess;
						CurrentOrderProcess.ParentOrderProcessId = op.ParentOrderProcessId;
                        CurrentOrderProcess.CombosXml = op.CombosXml;

                        op.Dispose();
						op = null;
					}
				}
                
				else
				{
					if (SavedCopy)
					{
						CurrentOrderProcess = new NEXTEP.Gateway.OrderProcess.OrderProcess(company, new Guid(OrderProcessId), false, true);
					}
					else
					{
						OrderProcess.OrderProcess op = new NEXTEP.Gateway.OrderProcess.OrderProcess(company, new Guid(OrderProcessId), false, true);

						// Create a new saved copy in memory that will blow the existing one away on save.
                        CurrentOrderProcess = new NEXTEP.Gateway.OrderProcess.OrderProcess(company, string.Empty);
						CurrentOrderProcess.IsSavedCopy = true;
						CurrentOrderProcess.IsAbstract = true;
						CurrentOrderProcess.LocationId = Guid.Empty;
						CurrentOrderProcess.OrderProcessId = Guid.NewGuid();
						CurrentOrderProcess.IsNew = true;
						CurrentOrderProcess.Name = op.Name;
						//CurrentOrderProcess.CompanyId = op.CompanyId;
						CurrentOrderProcess.ThemeId = op.ThemeId;
						CurrentOrderProcess.NonSavedCopyOrderProcess = op;
                        CurrentOrderProcess.CombosXml = op.CombosXml;

                        // Set the parent object and id from the live version (since saved copy and live always point to the same parent).
                        CurrentOrderProcess.ParentOrderProcess = op.ParentOrderProcess;
						CurrentOrderProcess.ParentOrderProcessId = op.ParentOrderProcessId;
					}
				}

                LoadPriceLevels();
                LoadCombos();
			}

			if (loadItems && !CurrentOrderProcess.Items.IsLoaded)
			{
				CurrentOrderProcess.Items.Load(true);
			}
		}

        public static void LoadPriceLevels()
		{
			if (HttpContext.Current.Session["LoadedPriceLevelsXml"] == null)
			{
				HttpContext.Current.Session["LoadedPriceLevelsXml"] = String.Empty;
			}

			// Load up the price levels!
			CurrentOrderProcess.PriceLevels.LoadPriceLevels(HttpContext.Current.Session["LoadedPriceLevelsXml"].ToString(), CurrentOrderProcess);
		}

        public static void LoadCombos()
        {
            if (HttpContext.Current.Session["LoadedCombosXml"] == null)
            {
                HttpContext.Current.Session["LoadedCombosXml"] = String.Empty;
            }

            // Load up the combos!
            HttpContext.Current.Session["LoadedCombosXml"] = CurrentOrderProcess.CombosXml;
        }

        /// <summary>
        /// Gets a datatable representing the items based on the current in memory objects for the order process.
        /// </summary>
        /// <returns></returns>
        public static DataTable GetItemsList(string attributeName, string attributeValue, bool setCache, bool cacheOK)
		{
            if(cacheOK && HttpContext.Current.Session["ItemDataSource"] != null && string.IsNullOrEmpty(attributeName))
            {
                return (DataTable)HttpContext.Current.Session["ItemDataSource"];
            }

			DataTable dt = CurrentOrderProcess.GetItemsDataTable(false, attributeName, attributeValue);
			dt.DefaultView.Sort = "ButtonText ASC";

            if (setCache || HttpContext.Current.Session["ItemDataSource"] == null)
            {
                HttpContext.Current.Session["ItemDataSource"] = dt;
            }

			return dt;
		}

        /// <summary>
        /// Returns the order process that menu management is acting on in the current session.
        /// </summary>
        public static OrderProcess.OrderProcess CurrentOrderProcess
		{
			get
			{
				if (HttpContext.Current != null)
				{
					return (OrderProcess.OrderProcess)HttpContext.Current.Session["MM_CurrentOrderProcess"];
				}
				else
				{
					return null;
				}
			}
			set
			{
				if (value == null)
				{

				}

				if (HttpContext.Current != null)
				{
					HttpContext.Current.Session["MM_CurrentOrderProcess"] = value;
				}
			}
		}

		public static void CopyAllLoadedXmlToSaved()
		{
            string menuXml = HttpContext.Current.Session["LoadedMenusXml"].ToString();
            if (!string.IsNullOrWhiteSpace(menuXml))
            {
                menuXml = StripOutEmptyMenuItems(menuXml);
            }

            HttpContext.Current.Session["SavedMenusXml"] = menuXml;
			HttpContext.Current.Session["SavedItemsXml"] = HttpContext.Current.Session["LoadedItemsXml"];
			HttpContext.Current.Session["SavedDayPartsXml"] = HttpContext.Current.Session["LoadedDayPartsXml"];
			HttpContext.Current.Session["SavedMenuBoardsXml"] = HttpContext.Current.Session["LoadedMenuBoardsXml"];

            menuXml = HttpContext.Current.Session["LoadedEOSMenusXml"].ToString();
            if (!string.IsNullOrWhiteSpace(menuXml))
            {
                menuXml = StripOutEmptyMenuItems(menuXml);
            }
            HttpContext.Current.Session["SavedEOSMenusXml"] = menuXml;

			HttpContext.Current.Session["SavedDDMDXml"] = HttpContext.Current.Session["LoadedDDMDXml"];
		   
        }

        /// <summary>
        /// removes all MENUITEM elements in the Menu XML that have no button Xml children. 
        /// Some of the UIs don't handle empty MENUITEM elements well. 
        /// </summary>
        private static string StripOutEmptyMenuItems(string menuXml)
        {
            string result = menuXml;

            try
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(menuXml);

                XmlNodeList menuItems = doc.DocumentElement.SelectNodes("./MENU/MENUITEM");
                for (int i = menuItems.Count - 1; i >= 0; i--)
                {
                    if (menuItems[i].ChildNodes.Count == 0 && menuItems[i].Attributes["buttontype"].Value != "BLANK")
                    {
                        menuItems[i].ParentNode.RemoveChild(menuItems[i]);
                    }
                }

                return doc.DocumentElement.OuterXml;
            }
            catch (Exception ex )
            {
                Common.API.Logger.Publish(ex);
            }

            return result;
        }

        public static void CommitSavedXmlToDB(string companyId, bool fromMenuManagement, bool saveAs)
        {
            try
            {
                CopyAllLoadedXmlToSaved();

                string eosmenusxml = null;
                string menuboardxml = null;
                string ddmdxml = null;
                string notes = string.Empty;

                if (HttpContext.Current.Session["SavedEOSMenusXml"] != null)
                {
                    eosmenusxml = HttpContext.Current.Session["SavedEOSMenusXml"].ToString();
                }
                if (HttpContext.Current.Session["SavedDDMDXml"] != null)
                {
                    ddmdxml = HttpContext.Current.Session["SavedDDMDXml"].ToString();
                }
                if (HttpContext.Current.Session["SavedMenuBoardsXml"] != null)
                {
                    menuboardxml = HttpContext.Current.Session["SavedMenuBoardsXml"].ToString();
                }

                notes = "Save Location menus: " + HttpContext.Current.Session["CurrentMenuName"].ToString() + " (" + HttpContext.Current.Session["LocationMenuId"].ToString() + ")";

                Common.API.Logger.Publish(Log.LogLevel.Informational, $"Committing menu to db. {notes }");

                Common.API.Company comp = Common.API.Company.GetCompany(companyId);
                Common.API.Audit audit = new Common.API.Audit(companyId, Common.API.Audit.AuditAction.Update, "LocationMenus", new Guid(CurrentMenuValues.LocationId), notes);
                Guid op = CurrentMenuValues.CurrentOrderProcess.OrderProcessId;

                if (!saveAs)
                {
                    Common.API.MenuManagement.SaveToSavedCopy(comp, HttpContext.Current.Session["LocationMenuId"].ToString(), CurrentMenuValues.LocationId,
                                                     HttpContext.Current.Session["SavedMenusXml"].ToString(),
                                                     HttpContext.Current.Session["SavedItemsXml"].ToString(),
                                                     HttpContext.Current.Session["SavedDayPartsXml"].ToString(),
                                                     HttpContext.Current.Session["LoadedUDFXml"].ToString(),
                                                     HttpContext.Current.Session["LoadedSystemXml"].ToString(),
                                                     HttpContext.Current.Session["LoadedPriceLevelsXml"].ToString(),
                                                     menuboardxml, eosmenusxml, ddmdxml, audit.AuditId);
                }

                else
                {
                    string locationMenuId = Common.API.MenuManagement.SaveAsToSavedCopy(comp, HttpContext.Current.Session["LocationMenuId"].ToString(),

                                                     HttpContext.Current.Session["CurrentMenuName"].ToString(),
                                                     CurrentMenuValues.LocationId,

                                                     HttpContext.Current.Session["SavedMenusXml"].ToString(),
                                                     HttpContext.Current.Session["SavedItemsXml"].ToString(),
                                                     HttpContext.Current.Session["SavedDayPartsXml"].ToString(),
                                                     HttpContext.Current.Session["LoadedUDFXml"].ToString(),
                                                     HttpContext.Current.Session["LoadedSystemXml"].ToString(),
                                                     HttpContext.Current.Session["LoadedPriceLevelsXml"].ToString(),
                                                     menuboardxml, eosmenusxml, ddmdxml, audit.AuditId);
                    HttpContext.Current.Session["LocationMenuId"] = locationMenuId;
                    CurrentMenuValues.LoadUpMenu(comp, CurrentMenuValues.LocationId, locationMenuId, false, true);

                }

                try
                {
                    //detail is required so add a bogus one
                    audit.AddDetail(Common.API.Audit.AuditAction.Informational, null, string.Empty);
                    audit.Save();
                }
                catch (Exception ex)
                {
                    Common.API.Logger.Publish(ex);
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            if (fromMenuManagement)
            {
                HttpContext.Current.Session["SourcePage"] = "MENUMANAGEMENT";
            }
            else
            {
                HttpContext.Current.Session["SourcePage"] = "PRICEMANAGEMENT";
            }
        }

        private static void StoreMenuInSession(Common.API.MenuManagement menu, string systemXml)
        {
            HttpContext.Current.Session["LoadedUDFXml"] = menu.UDFXml;
            HttpContext.Current.Session["LoadedSystemXml"] = systemXml; // we no longer want to use menu.SystemXml, so the systemXml is passed in
            HttpContext.Current.Session["LoadedTemplatesXml"] = menu.TemplatesXml;
            HttpContext.Current.Session["SavedDayPartsXml"] = menu.DayPartsXml;
            HttpContext.Current.Session["LoadedDayPartsXml"] = menu.DayPartsXml;
            HttpContext.Current.Session["SavedMenuBoardTemplatesXml"] = menu.MenuBoardTemplatesXml;
            HttpContext.Current.Session["LoadedMenuBoardTemplatesXml"] = menu.MenuBoardTemplatesXml;
            HttpContext.Current.Session["LoadedPriceLevelsXml"] = menu.PriceLevelsXml;
            HttpContext.Current.Session["LoadedEOSTemplatesXml"] = menu.EOSTemplatesXml;

            HttpContext.Current.Session["SavedDDMDXml"] = menu.DDMDXml;
            HttpContext.Current.Session["LoadedDDMDXml"] = menu.DDMDXml;
            HttpContext.Current.Session["LoadedDDMDTemplatesXml"] = menu.DDMDTemplates;
            HttpContext.Current.Session["LocationMenuId"] = menu.LocationMenuId;
        }

        public static void LoadUpMenu(Company comp, string id, string locationMenuId, bool corporateItems, bool loadSave, string eosTemplateFile = null)
		{
            
			if (CurrentMenuValues.CurrentOrderProcess != null)
			{
				CurrentMenuValues.CurrentOrderProcess.Dispose();
				CurrentMenuValues.CurrentOrderProcess = null;
			}

            if (!corporateItems)
            {
                if (HttpContext.Current.Session["SavedMenusXml"] != null 
                    && HttpContext.Current.Session["LoadedMenusXml"] != null
                    && HttpContext.Current.Session["SavedMenusXml"].ToString() !=
                    HttpContext.Current.Session["LoadedMenusXml"].ToString())
                {
                    Common.API.Logger.Publish(Log.LogLevel.Informational, $"Location menu {locationMenuId} for location { id } has a mismatch between saved and loaded menus.");
                }
            }

            Common.API.MenuManagement menu;

            HttpContext.Current.Session["ItemDataSource"] = null;
            HttpContext.Current.Session["CurrentMenuName"] = "Default";
            HttpContext.Current.Session["LoadUpLocationMenuId"] = null;
            HttpContext.Current.Session["LoadedMenuBoardsXml_Doc"] = null;
            HttpContext.Current.Session["LoadedEOSMenusXml_Doc"] = null;
            HttpContext.Current.Session["LoadedMenusXml_Doc"] = null;
            HttpContext.Current.Session["LoadedItemsXml_Doc"] = null;
            HttpContext.Current.Session["ItemDataSource"] = null;

            Common.API.Locations loc = null;

            if (corporateItems)
			{
				CurrentMenuValues.SavedCopy = loadSave;
				CurrentMenuValues.ItemEditMode = CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit;
				CurrentMenuValues.LocationId = string.Empty;
				CurrentMenuValues.OrderProcessId = id;
				CurrentMenuValues.IsPreviewAvailable = false;

				HttpContext.Current.Session["LoadedUDFXml"] = string.Empty;
				HttpContext.Current.Session["LoadedSystemXml"] = string.Empty;
				HttpContext.Current.Session["LoadedMediaXml"] = string.Empty;
				HttpContext.Current.Session["LoadedTemplatesXml"] = string.Empty;
				HttpContext.Current.Session["SavedDayPartsXml"] = string.Empty;
				HttpContext.Current.Session["LoadedDayPartsXml"] = string.Empty;
				HttpContext.Current.Session["SavedItemsXml"] = string.Empty;
				HttpContext.Current.Session["LoadedItemsXml"] = string.Empty;
				HttpContext.Current.Session["SavedMenusXml"] = string.Empty;
				HttpContext.Current.Session["LoadedMenusXml"] = string.Empty;
				HttpContext.Current.Session["SavedMenuBoardsXml"] = string.Empty;
				HttpContext.Current.Session["LoadedMenuBoardsXml"] = string.Empty;
				HttpContext.Current.Session["SavedMenuBoardTemplatesXml"] = string.Empty;
				HttpContext.Current.Session["LoadedMenuBoardTemplatesXml"] = string.Empty;
				HttpContext.Current.Session["SavedEOSMenusXml"] = string.Empty;
				HttpContext.Current.Session["LoadedEOSMenusXml"] = string.Empty;
				HttpContext.Current.Session["LoadedEOSTemplatesXml"] = string.Empty;

				HttpContext.Current.Session["SavedDDMDTemplatesXml"] = string.Empty;
				HttpContext.Current.Session["LoadedDDMDTemplatesXml"] = string.Empty;
				HttpContext.Current.Session["SavedDDMDXml"] = string.Empty;
				HttpContext.Current.Session["LoadedDDMDXml"] = string.Empty;
                HttpContext.Current.Session["LocationMenuId"] = string.Empty;
                CurrentMenuValues.LoadOrderProcess(comp, false, string.Empty);

				Common.API.Themes theme = new Common.API.Themes(CurrentMenuValues.CurrentOrderProcess.ThemeId.ToString());
				CurrentMenuValues.ThemeName = theme.ThemeName;

				//load udf, system.xml, and dayparts from first location that uses this corp item list
				DataTable dt = OrderProcess.OrderProcess.GetOrderProcessLocations(comp, CurrentMenuValues.CurrentOrderProcess.NonSavedCopyOrderProcess.OrderProcessId);

                string menuId = string.Empty;
                string systemXml = string.Empty;

                if (dt.Rows.Count > 0)
				{
                    //load up the first location just to find some data
					string locationId = Convert.ToString(dt.Rows[0]["LocationId"]);
					//HttpContext.Current.Session["LocationId"] = locationId;
                    menuId = Common.API.MenuManagement.FindActiveLocationMenuId(comp, locationId);
                    menu = new Common.API.MenuManagement(comp, locationId, menuId, Common.API.MenuManagement.MenuManagementSource.LastPublished);
                    systemXml = Common.API.MenuManagement.GetSystemXml(locationId);                  
                }
				else
				{
					Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Location not found for corp item list: " + CurrentMenuValues.CurrentOrderProcess.NonSavedCopyOrderProcess.OrderProcessId + ", using values from current location") ;

                    menuId = Common.API.MenuManagement.FindActiveLocationMenuId(comp, HttpContext.Current.Session["LocationId"].ToString());
                    menu = new Common.API.MenuManagement(comp, HttpContext.Current.Session["LocationId"].ToString(), menuId,  Common.API.MenuManagement.MenuManagementSource.LastPublished);
                    systemXml = Common.API.MenuManagement.GetSystemXml(HttpContext.Current.Session["LocationId"].ToString());
				}
                StoreMenuInSession(menu, systemXml);

                CurrentMenuValues.LoadPriceLevels();
                CurrentMenuValues.LoadOrderProcess(comp, true, menuId);

                HttpContext.Current.Session["LoadedCombosXml"] = CurrentOrderProcess.CombosXml;
            }
			else
			{
				loc = Common.API.Locations.GetLocation(id);


				CurrentMenuValues.SavedCopy = loadSave;

				CurrentMenuValues.OrderProcessId = "";

				Common.API.Themes theme = loc.Theme;

				CurrentMenuValues.ThemeName = theme.ThemeName;
				CurrentMenuValues.ItemEditMode = CurrentMenuValues.ItemEditModeEnum.LocalItemEdit;
				CurrentMenuValues.LocationId = id;

				Common.Licensing.SoftwareUpdates.SoftwareUpdatesWse updates = new Common.Licensing.SoftwareUpdates.SoftwareUpdatesWse();
				Common.Licensing.SoftwareUpdates.CustomerThemeInfo info = updates.GetCustomerThemeInfo(loc.CompanyIdentifier, theme.ThemeName);
				CurrentMenuValues.IsPreviewAvailable = info.IsPreviewAvailable;

				if (loadSave)
				{
                    if (String.IsNullOrEmpty(locationMenuId))   // locationmenuId is passed a s parameter from savedmenu screen
                    {
                        menu = new Common.API.MenuManagement(comp, id, Common.API.MenuManagement.MenuManagementSource.Saved);
                    }
                    else
                    {
                        menu = new Common.API.MenuManagement(comp, id, locationMenuId,Common.API.MenuManagement.MenuManagementSource.Saved);
                    }
                    
                    HttpContext.Current.Session["LoadedUDFXml"] = menu.UDFXml;
                    HttpContext.Current.Session["LoadedSystemXml"] = Common.API.MenuManagement.GetSystemXml(CurrentMenuValues.LocationId);
                    HttpContext.Current.Session["LoadedTemplatesXml"] = menu.TemplatesXml;
					HttpContext.Current.Session["SavedDayPartsXml"] = menu.DayPartsXml;
					HttpContext.Current.Session["LoadedDayPartsXml"] = menu.DayPartsXml;
					HttpContext.Current.Session["SavedItemsXml"] = menu.ItemsXml;
					HttpContext.Current.Session["LoadedItemsXml"] = menu.ItemsXml;
					HttpContext.Current.Session["SavedMenusXml"] = menu.MenusXml;
					HttpContext.Current.Session["LoadedMenusXml"] = menu.MenusXml;
					HttpContext.Current.Session["SavedMenuBoardsXml"] = menu.MenuBoardsXml;
					HttpContext.Current.Session["LoadedMenuBoardsXml"] = menu.MenuBoardsXml;
					HttpContext.Current.Session["SavedMenuBoardTemplatesXml"] = menu.MenuBoardTemplatesXml;
					HttpContext.Current.Session["LoadedMenuBoardTemplatesXml"] = menu.MenuBoardTemplatesXml;
					HttpContext.Current.Session["LoadedPriceLevelsXml"] = menu.PriceLevelsXml;
					HttpContext.Current.Session["SavedEOSMenusXml"] = menu.EOSMenusXml;
					HttpContext.Current.Session["LoadedEOSMenusXml"] = menu.EOSMenusXml;
					HttpContext.Current.Session["LoadedEOSTemplatesXml"] = menu.EOSTemplatesXml;
					HttpContext.Current.Session["SavedDDMDXml"] = menu.DDMDXml;
					HttpContext.Current.Session["LoadedDDMDXml"] = menu.DDMDXml;
					HttpContext.Current.Session["LoadedDDMDTemplatesXml"] = menu.DDMDTemplates;
                    HttpContext.Current.Session["LocationMenuId"] = menu.LocationMenuId;
                    HttpContext.Current.Session["CurrentMenuName"] = menu.MenuName;
                
                }
				else
				{
                    if (String.IsNullOrEmpty(locationMenuId))
                    {
                        menu = new Common.API.MenuManagement(comp, id, Common.API.MenuManagement.MenuManagementSource.LastPublished);
                    }
                    else
                    {
                        menu = new Common.API.MenuManagement(comp, id, locationMenuId, Common.API.MenuManagement.MenuManagementSource.LastPublished);
                    }
                    
					//menu = new Common.API.MenuManagement(id, Common.API.MenuManagement.MenuManagementSource.LastLoaded);
					HttpContext.Current.Session["LoadedUDFXml"] = menu.UDFXml;
					HttpContext.Current.Session["LoadedSystemXml"] = Common.API.MenuManagement.GetSystemXml(CurrentMenuValues.LocationId);
                    HttpContext.Current.Session["LoadedTemplatesXml"] = menu.TemplatesXml;
					HttpContext.Current.Session["SavedDayPartsXml"] = menu.DayPartsXml;
					HttpContext.Current.Session["LoadedDayPartsXml"] = menu.DayPartsXml;
					HttpContext.Current.Session["SavedItemsXml"] = menu.ItemsXml;
					HttpContext.Current.Session["LoadedItemsXml"] = menu.ItemsXml;
					HttpContext.Current.Session["SavedMenusXml"] = menu.MenusXml;
					HttpContext.Current.Session["LoadedMenusXml"] = menu.MenusXml;
					HttpContext.Current.Session["SavedMenuBoardsXml"] = menu.MenuBoardsXml;
					HttpContext.Current.Session["LoadedMenuBoardsXml"] = menu.MenuBoardsXml;
					HttpContext.Current.Session["SavedMenuBoardTemplatesXml"] = menu.MenuBoardTemplatesXml;
					HttpContext.Current.Session["LoadedMenuBoardTemplatesXml"] = menu.MenuBoardTemplatesXml;
					HttpContext.Current.Session["LoadedPriceLevelsXml"] = menu.PriceLevelsXml;
					HttpContext.Current.Session["SavedEOSMenusXml"] = menu.EOSMenusXml;
					HttpContext.Current.Session["LoadedEOSMenusXml"] = menu.EOSMenusXml;

                    //load a default eos template if not defined.
                    string eosTemplateFileXml = null;
                    if (string.IsNullOrWhiteSpace(menu.EOSTemplatesXml) && string.IsNullOrWhiteSpace(menu.MenuBoardTemplatesXml) && string.IsNullOrWhiteSpace(menu.TemplatesXml))
                    {
                        eosTemplateFileXml = eosTemplateFile != null ? XElement.Load(eosTemplateFile).ToString() : null;
                    }
                  
                    HttpContext.Current.Session["LoadedEOSTemplatesXml"] = menu.EOSTemplatesXml ?? eosTemplateFileXml;
					HttpContext.Current.Session["SavedDDMDXml"] = menu.DDMDXml;
					HttpContext.Current.Session["LoadedDDMDXml"] = menu.DDMDXml;
					HttpContext.Current.Session["LoadedDDMDTemplatesXml"] = menu.DDMDTemplates;
                    HttpContext.Current.Session["LocationMenuId"] = menu.LocationMenuId;
                    HttpContext.Current.Session["CurrentMenuName"] = menu.MenuName;
                
                }

                CurrentMenuValues.LoadOrderProcess(comp, true, HttpContext.Current.Session["LocationMenuId"].ToString());

				HttpContext.Current.Session["SavedItemsXml"] = CurrentMenuValues.CurrentOrderProcess.Items.Serialize();
				HttpContext.Current.Session["LoadedItemsXml"] = HttpContext.Current.Session["SavedItemsXml"];
			}
                HttpContext.Current.Session["ShowDMDFeatures"] = ShowDMDFeatures();

		}

		public static void ClearCurrentMenus()
		{
			HttpContext.Current.Session["LoadedUDFXml"] = null;
			HttpContext.Current.Session["LoadedSystemXml"] = null;
			HttpContext.Current.Session["LoadedTemplatesXml"] = null;
			HttpContext.Current.Session["SavedDayPartsXml"] = null;
			HttpContext.Current.Session["LoadedDayPartsXml"] = null;
			HttpContext.Current.Session["SavedItemsXml"] = null;
            HttpContext.Current.Session["DeltaItemsXml"] = null;
            HttpContext.Current.Session["LoadedItemsXml"] = null;
			HttpContext.Current.Session["SavedMenusXml"] = null;
			HttpContext.Current.Session["LoadedMenusXml"] = null;
			HttpContext.Current.Session["SavedEOSMenusXml"] = null;
			HttpContext.Current.Session["LoadedEOSMenusXml"] = null;
			HttpContext.Current.Session["SavedDDMDXml"] = null;
			HttpContext.Current.Session["LoadedDDMDXml"] = null;
            if (CurrentMenuValues.CurrentOrderProcess != null)
			{
				CurrentMenuValues.CurrentOrderProcess.Dispose();
				CurrentMenuValues.CurrentOrderProcess = null;
			}

            HttpContext.Current.Session["LoadUpLocationMenuId"] = null;
            HttpContext.Current.Session["CurrentMenuName"] = "Default";

            CurrentMenuValues.LocationId = null;
			CurrentMenuValues.ThemeName = null;

            HttpContext.Current.Session["LoadedMenuBoardsXml_Doc"] = null;
            HttpContext.Current.Session["LoadedItemsXml_Doc"] = null;
            HttpContext.Current.Session["LoadedMenusXml_Doc"] = null;
            HttpContext.Current.Session["LoadedEOSMenusXml_Doc"] = null;
            HttpContext.Current.Session["ItemDataSource"] = null;
            HttpContext.Current.Session["PriceManagement_OP"] = null;

            //If there is at least one DDMD device, we remove the DMD specific options
            HttpContext.Current.Session["ShowDMDFeatures"] = null;

            HttpContext.Current.Session["WorkingDDMDXml"] = null;
            HttpContext.Current.Session["WorkingSplashXml"] = null;
            HttpContext.Current.Session["AfterSynchronizationRedirectToMenu"] = null;
            HttpContext.Current.Session["SynchronizationPublish"] = null;
    }

        public static XmlDocument GetLoadedMenus(bool eosMenu)
        {
            string sessionXmlString = "LoadedEOSMenusXml";
            string sessionDocString = "LoadedEOSMenusXml_Doc";

            if (!eosMenu)
            {
                sessionXmlString = "LoadedMenusXml";
                sessionDocString = "LoadedMenusXml_Doc";
            }

            if (HttpContext.Current.Session[sessionXmlString] == null ||
                HttpContext.Current.Session[sessionXmlString].ToString().Length == 0)
            {
                XmlDocument empty = new XmlDocument();
                empty.LoadXml("<MENUS />");
                return empty;
            }

            if (HttpContext.Current.Session[sessionDocString] == null)
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(HttpContext.Current.Session[sessionXmlString].ToString());
                HttpContext.Current.Session[sessionDocString] = doc;
            }

            if (HttpContext.Current.Session[sessionDocString] != null)
            {
                return (XmlDocument)HttpContext.Current.Session[sessionDocString];
            }

            return null;
        }

        public static string GetLoadedMenusAsString(bool eosMenu)
        {
            string sessionXmlString = "LoadedEOSMenusXml";

            if (!eosMenu)
            {
                sessionXmlString = "LoadedMenusXml";
            }

            if (string.IsNullOrWhiteSpace(HttpContext.Current.Session[sessionXmlString].ToString()))
            {
                return "<MENUS />";
            }

            return HttpContext.Current.Session[sessionXmlString].ToString();
        }

        public static void SaveMenustoSession(XmlDocument doc, bool eosMenu)
        {
            string sessionXmlString = "LoadedEOSMenusXml";
            string sessionDocString = "LoadedEOSMenusXml_Doc";

            if (!eosMenu)
            {
                sessionXmlString = "LoadedMenusXml";
                sessionDocString = "LoadedMenusXml_Doc";
            }

            Common.API.Logger.Publish(Log.LogLevel.Informational, $"Saving menu to session. is eos: { eosMenu.ToString() }");

            HttpContext.Current.Session[sessionXmlString] = doc.OuterXml;
            HttpContext.Current.Session[sessionDocString] = null;
        }

        public static XmlDocument GetLoadedMenuBoards()
        {
            if (HttpContext.Current.Session["LoadedMenuBoardsXml"] == null ||
               HttpContext.Current.Session["LoadedMenuBoardsXml"].ToString().Length == 0)
            {
                XmlDocument empty = new XmlDocument();
                empty.LoadXml("<MENUBOARDS />");
                return empty;
            }

            if (HttpContext.Current.Session["LoadedMenuBoardsXml_Doc"] == null)
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(HttpContext.Current.Session["LoadedMenuBoardsXml"].ToString());
                HttpContext.Current.Session["LoadedMenuBoardsXml_Doc"] = doc;
            }
            if (HttpContext.Current.Session["LoadedMenuBoardsXml_Doc"] != null)
            {
                return (XmlDocument)HttpContext.Current.Session["LoadedMenuBoardsXml_Doc"];
            }
            return null;
        }

        public static void SaveMenusBoardsXml(XmlDocument doc)
        {
            HttpContext.Current.Session["LoadedMenuBoardsXml"] = doc.OuterXml;
            HttpContext.Current.Session["LoadedMenuBoardsXml_Doc"] = null;
        }

        public static XmlDocument GetLoadedItemsXml()
        {
            if (HttpContext.Current.Session["LoadedItemsXml_Doc"] == null)
            {
                XmlDocument itemsDoc = new XmlDocument();
                itemsDoc.LoadXml(HttpContext.Current.Session["LoadedItemsXml"].ToString());
                HttpContext.Current.Session["LoadedItemsXml_Doc"] = itemsDoc;
            }

            if (HttpContext.Current.Session["LoadedItemsXml_Doc"] != null)
            {
                return (XmlDocument)HttpContext.Current.Session["LoadedItemsXml_Doc"];
            }
            return null;
        }

        public static string GetLoadedItemsAsString()
        {
            return HttpContext.Current.Session["LoadedItemsXml"].ToString();
        }

        public static void SaveItemsXml(XmlDocument doc)
        {
            HttpContext.Current.Session["LoadedItemsXml"] = doc.OuterXml;
            HttpContext.Current.Session["LoadedItemsXml_Doc"] = null;
        }

        public static void SaveItemsXml(string itemsString)
        {
            HttpContext.Current.Session["LoadedItemsXml"] = itemsString;
            HttpContext.Current.Session["LoadedItemsXml_Doc"] = null;
        }

        /// <summary>
        /// populates a dropdown with the valid price levels for the current item. 
        /// </summary>
        /// <param name="itemValue"></param>
        /// <param name="ddlPriceLevel"></param>
        /// <returns></returns>
        public static void PopulatePriceLevelsForItem(string itemValue, System.Web.UI.WebControls.DropDownList ddlPriceLevel)
        {
            ddlPriceLevel.Items.Clear();

            if (itemValue != null && itemValue.Length > 0)
            {
                string posid = itemValue;

                XmlDocument itemsXml = GetLoadedItemsXml();
                XmlElement root = itemsXml.DocumentElement;
                XmlNode node = root.SelectSingleNode("//ITEMS/ITEM[@posid='" + posid + "']");

                if (node == null)
                {
                    ddlPriceLevel.Visible = false;
                    return;
                }

                XmlNodeList list = node.SelectNodes("PRICELEVEL");
                if (list.Count <= 1)
                {
                    ddlPriceLevel.Visible = false;
                    return;
                }
                else
                {
                    ddlPriceLevel.Items.Clear();

                    foreach (XmlElement plNode in list)
                    {
                        string price = plNode.GetAttribute("price");
                        string priceLevel = plNode.GetAttribute("name");

                        ddlPriceLevel.Items.Add(new System.Web.UI.WebControls.ListItem("$" + price + " - " + priceLevel, priceLevel));
                    }
                    ddlPriceLevel.Visible = true;
                }
            }
            else
            {
                ddlPriceLevel.Visible = false;
            }
        }

        public static XmlDocument GetLoadedTemplates(bool forPos)
        {
            XmlDocument doc = new XmlDocument();
            if (forPos)
            {
                doc.LoadXml(HttpContext.Current.Session["LoadedEOSTemplatesXml"].ToString());
            }
            else
            {
                doc.LoadXml(HttpContext.Current.Session["LoadedTemplatesXml"].ToString());
            }

            return doc;
        }

        public static int GetTemplateMaxButtons(bool forPos, string templateName)
        {
            int maxButtons = 12;
            XmlDocument doc = GetLoadedTemplates(forPos);

            XmlElement root = doc.DocumentElement;
            XmlNode node = root.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + templateName + "']");
            if (node != null)
            {
                if (node.Attributes["maxbuttons"] != null)
                {
                    maxButtons = Convert.ToInt32(node.Attributes["maxbuttons"].Value);
                }
            }
            return maxButtons;
        }

        public static bool GetTemplateScrollable(bool forPos, string templateName)
        {
            bool scrollable = false;
            XmlDocument doc = GetLoadedTemplates(forPos);
            XmlElement root = doc.DocumentElement;
            XmlNode node = root.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + templateName + "']");
            if (node != null)
            {
                if (node.Attributes["scrollable"] != null)
                {
                    scrollable = Convert.ToBoolean(node.Attributes["scrollable"].Value);
                }
            }
            return scrollable;

        }

        /// <summary>
        /// Returns true if the display should contain features specific for UX DMD. 
        /// Will return false if there is at least one DDMD.
        /// </summary>
        /// <returns></returns>
        public static string ShowDMDFeatures()
        {
            try
            {
                //Check to make sure that the session variable is present first before we try and perform the calculations
                if (HttpContext.Current.Session["ShowDMDFeatures"] == null)
                {
                    Common.API.Locations loc = Common.API.Locations.GetLocation(CurrentMenuValues.LocationId);
                    Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, loc);
                    XDocument tmProfile = config.GetXDocument();

                    List<XElement> ddmds = tmProfile.Root?.Elements("FILE").Where(f => f.Attribute("name").Value == "kiosk.xml").FirstOrDefault()
                                                ?.Element("kiosks").Elements("kiosk").Where(k => k.Attribute("pctype").Value == "DDMD").ToList();

                    List<XElement> dmds = tmProfile.Root?.Elements("FILE").Where(f => f.Attribute("name").Value == "kiosk.xml").FirstOrDefault()
                                                ?.Element("kiosks").Elements("kiosk").Where(k => k.Attribute("pctype").Value == "DMD").ToList();

                    if (ddmds.Count > 0 && dmds.Count > 0)
                    {
                        HttpContext.Current.Session["ShowDMDFeatures"] = "BOTH";
                    }
                    else if (dmds.Count > 0)
                    {
                        HttpContext.Current.Session["ShowDMDFeatures"] = "HTML";
                    }
                    else if (ddmds.Count > 0)
                    {
                        HttpContext.Current.Session["ShowDMDFeatures"] = "SWF";
                    }
                    else
                    {
                        HttpContext.Current.Session["ShowDMDFeatures"] = "HTML";
                    }
             
                }
                return HttpContext.Current.Session["ShowDMDFeatures"].ToString();
            }
            catch(Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return "HTML";
            }
        }

    }
}