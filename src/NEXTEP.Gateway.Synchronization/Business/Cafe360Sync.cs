using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Synchronization.Model;
using NEXTEP.Gateway.Synchronization.Model.Cafe360;
using NEXTEP.Common.Enumerations;
using System;
using System.Data;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Xml;
using System.Configuration;

namespace NEXTEP.Gateway.Sync.Business
{
    /// <summary>
    /// Cafe 360 Sync
    /// </summary>
    public class Cafe360Sync : BaseSync
    {
        private const string GET_SITE = "location/group/";
        private const string GET_MENU = "menu/";
        private const string NOCACHE = "?nocache=true";

        private const string METHOD_GET = "GET";
        private const string METHOD_POST = "POST";
        private const string METHOD_PUT = "PUT";

        /// <summary>
        /// Request the menu items using the site and menu apis from compass
        /// </summary>
        /// <returns></returns>
        protected override List<SynchronizationItem> GetItemsToProcess()
        {
            List<SynchronizationItem> items = new List<SynchronizationItem>();    
            List<string> menus = new List<string>();

            try
            {
                // Get site data from compass
                string apiEndpoint = GetAPIEndpoint();
                string siteId = GetSiteId();
                string siteUrl = $"{apiEndpoint}{GET_SITE}{siteId}{NOCACHE}";
                string jsonSite = CallAPI(string.Empty, Location.LocationId, false, siteUrl, METHOD_GET);

                // Parse the result to match up to compass data
                if (jsonSite.Length > 0)
                {
                    SiteData data = SiteData.FromJson(jsonSite);

                    foreach (Location location in data.Locations)
                    {        
                        // Get the unit from the json and the unit number from attributes
                        string unit = location.Meta.Unit;
                        string unitNumber = string.Empty;

                        DataSet dataSet = Location.GetAllAttributes();
                        foreach (DataRow dataRow in dataSet.Tables[0].Rows)
                        {
                            if (string.Equals(dataRow["Name"].ToString().ToLower(), "unit number"))
                            {
                                unitNumber = dataRow["Value"].ToString();
                            }
                        }

                        // Allow only matching unit and unit numbers for a location   
                        if (string.Equals(unit, unitNumber))
                        {
                            foreach (Brand brand in location.Brands)
                            {
                                foreach (Menu menu in brand.Menus)
                                {
                                    // Add unique menu ids
                                    string id = menu.Id;
                               
                                    if (!menus.Contains(id))
                                    {
                                        menus.Add(id);
                                    }
                                }
                            }
                        }
                    }
                }

                // Get menu data from compass
                foreach (string menuId in menus)
                {
                    string url = $"{apiEndpoint}{GET_MENU}{menuId}{NOCACHE}";
                    string jsonData = CallAPI(string.Empty, Location.LocationId, false, url, METHOD_GET);

                    // Parse the result to match up to compass data
                    if (jsonData.Length > 0)
                    {
                        MenuData data = MenuData.FromJson(jsonData);

                        foreach (Group group in data.Groups)
                        {
                            foreach (Item item in group.Items)
                            {
                                // Add the item
                                if (!string.IsNullOrEmpty(item.Meta.Plu))
                                {                                    
                                    items.Add(new SynchronizationItem
                                    {                                        
                                        POSID = item.Meta.Plu,
                                        IsEnabled = !item.Is.Disabled,                                       
                                        Text = item.Label.En,
                                        Description = item.Description != null ? item.Description.En : null,
                                        Price = item.Price != null ? item.Price.Amount : 0,
                                        Nutrition = AddNutrition(item.Nutrition),
                                        Type = OrderProcess.Item.Item.ItemType.Item
                                    });
                                }
                                
                                // Add any modifiers
                                foreach (Option option in item.Options)
                                {
                                    foreach (Item modItem in option.Items)
                                    {
                                        // Do not add duplicate modifiers
                                        if (!string.IsNullOrEmpty(modItem.Meta.Plu) && !items.Exists(x => x.POSID == modItem.Meta.Plu))
                                        {
                                            items.Add(new SynchronizationItem
                                            {                                                
                                                POSID = modItem.Meta.Plu,
                                                IsEnabled = !modItem.Is.Disabled,
                                                Text = modItem.Label.En,
                                                Description = modItem.Description != null ? modItem.Description.En : null,
                                                Price = modItem.Price != null ? modItem.Price.Amount : 0,
                                                Nutrition = AddNutrition(modItem.Nutrition),
                                                Type = OrderProcess.Item.Item.ItemType.Modifier
                                            });
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
            }

            return items;
        }

        /// <summary>
        /// Gets the compass api endpoint from web.config
        /// </summary>
        /// <returns></returns>
        public static string GetAPIEndpoint()
        {
            return ConfigurationManager.AppSettings.Get("CompassCafe360APIEndpoint");
        }

        /// <summary>
        /// Gets the site id attribute from the system xml
        /// </summary>
        /// <returns></returns>
        private string GetSiteId()
        {
            string siteId = string.Empty;

            try
            {
                // Get the siteid attribute for get site data
                string systemXml = MenuManagement.GetSystemXml(Location.LocationId);
                XmlDocument systemDoc = new XmlDocument();
                systemDoc.LoadXml(systemXml);
                if (systemDoc.DocumentElement.GetAttribute("siteid") != null)
                {
                    siteId = systemDoc.DocumentElement.GetAttribute("siteid");
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, $"Cafe360.GetSiteId: Exception={ex.Message}");
            }

            return siteId;
        }

        private string CallAPI(string pcId, string locationId, bool validatingDiscount, string url, string method, string data = null, bool gettingToken = false, int retryAttempts = 0)
        {
            Logger.Publish(Log.LogLevel.Informational, $"Cafe360.CallAPI: locationid={locationId}, method={method}, URL={url}");

            string content = string.Empty;

            try
            {
                // Set the security protocol
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);

                request.Headers.Add("Accept-Language", "en-us");

                request.ContentType = "application/json";

                request.Method = method.ToUpper();

                using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
                {
                    using (Stream stream = response.GetResponseStream())
                    {
                        using (StreamReader sr = new StreamReader(stream))
                        {
                            content = sr.ReadToEnd();
                        }
                    }
                }

                return content;
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, $"Cafe360.CallAPI: Exception={ex.Message}");
            }

            return string.Empty;
        }

        private Dictionary<NutritionalInfoType, string> AddNutrition(Nutrition nutrition)
        {
            try
            {
                Dictionary<NutritionalInfoType, string> nutritionalInfo = new Dictionary<NutritionalInfoType, string>();
                if (nutrition != null && !string.IsNullOrEmpty(nutrition.Calories.Amount))
                {
                    nutritionalInfo.Add(NutritionalInfoType.CaloriesPerServing, nutrition.Calories.Amount);
                }

                if (nutritionalInfo.Count > 0)
                {
                    return nutritionalInfo;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, $"Cafe360.AddNutrition: Exception={ex.Message}");
            }

            return null;
        }
    }
}