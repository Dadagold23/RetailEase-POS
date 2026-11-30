using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Gateway.Synchronization.Model;
using NEXTEP.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Data;

namespace NEXTEP.Gateway.Sync.Business
{
    /// <summary>
    /// Flat File synchronization
    /// </summary>
    public class FlatFileSync : BaseSync
    {
        /// <summary>
        /// Retrieve items to synchronize
        /// </summary>
        /// <returns>List of items to synchronize</returns>
        protected override List<SynchronizationItem> GetItemsToProcess()
        {
            List<SynchronizationItem> syncItems = new List<SynchronizationItem>();
            
            try
            {
                syncItems = GetItems(Location);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
            }

            return syncItems;
        }

        private List<SynchronizationItem> GetItems(Locations location)
        {
            Logger.Publish(Log.LogLevel.Informational, $"FlatFileSync.GetItems: Start for Location {location.LocationIdentifier}");

            List<SynchronizationItem> syncItems = new List<SynchronizationItem>();
            StreamReader sr = null;
            string posId = string.Empty;
            string itemText = string.Empty;
            decimal unitPrice = 0.0m;            

            try
            {
                // get the location system settings
                Configuration config = new Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.SystemXml, location);
                if (config != null)
                {
                    // get the file path
                    XmlDocument locationSystemXml = config.Get();
                    string flatFileFolderPath = locationSystemXml.DocumentElement.GetAttribute("flatfilefolderpath");

                    if (File.Exists(flatFileFolderPath))
                    {
                        // import the flat file items
                        DataTable dt = new DataTable();
                        sr = new StreamReader(flatFileFolderPath);
                        char[] delimiter = new char[] { '\t' };
                        string[] columnheaders = sr.ReadLine().Split(delimiter);
                        foreach (string columnheader in columnheaders)
                        {
                            dt.Columns.Add(columnheader); // set the column headers (supported headers are POSID, Text, Price, Enabled, ItemType, UPC)
                        }

                        // read in each line while content exists
                        while (sr.Peek() > 0)
                        {
                            DataRow row = dt.NewRow();
                            row.ItemArray = sr.ReadLine().Split(delimiter);
                            dt.Rows.Add(row);
                        }

                        // import the items
                        foreach (DataRow dr in dt.Rows)
                        {
                            unitPrice = 0.0m;

                            // only if the important details exist
                            if (dr.Table.Columns.Contains("POSID") && dr.Table.Columns.Contains("Text"))
                            {
                                posId = dr["POSID"].ToString();
                                itemText = dr["Text"].ToString();

                                // only add the item if the vital details are provided
                                if (posId != string.Empty && itemText != string.Empty)
                                {
                                    // get the standard unit price
                                    string price = dr["Price"].ToString();
                                    if (!decimal.TryParse(price, out unitPrice))
                                    {
                                        Logger.Publish(Log.LogLevel.Informational, $"FlatFileSync.GetItems: failed to parse the unit price of '{price}' for item posid {posId} for Location {location.LocationIdentifier}");
                                    }

                                    // check for availabilty flag
                                    bool isEnabled = true;
                                    string enabled = dr["Enabled"].ToString().ToLower();
                                    isEnabled = (enabled == "true");

                                    // set the item type
                                    Item.ItemType itemType = Item.ItemType.Item;
                                    if (dr.Table.Columns.Contains("ItemType") && dr["ItemType"].ToString().ToLower() == "modifier")
                                    {
                                        itemType = Item.ItemType.Modifier;
                                    }

                                    // add the nutritional info
                                    Dictionary<NutritionalInfoType, string> nutritionalInfo = AddNutrition(dr);

                                    //save to item list for sync 
                                    syncItems.Add(
                                        new SynchronizationItem
                                        {
                                            POSID = posId,
                                            Text = itemText,
                                            IsEnabled = isEnabled,
                                            Price = unitPrice,
                                            Type = itemType,
                                            Nutrition = nutritionalInfo,
                                            UPC = GetUPC(dr)
                                        }
                                    );
                                }
                            }
                        }

                        Logger.Publish(Log.LogLevel.Informational, $"FlatFileSync.GetItems: successfully processed {syncItems.Count} of {dt.Rows.Count} items for Location {location.LocationIdentifier}");
                    }
                    else
                    {
                        Logger.Publish(Log.LogLevel.Informational, $"FlatFileSync.GetItems: failed to retrieve the tab delimited flat file from '{flatFileFolderPath}' for Location {location.LocationIdentifier}");
                    }
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, $"FlatFileSync.GetItems: failed to retrieve the system settings for Location {location.LocationIdentifier}");
                }
            }
            catch (Exception ex)
            {
                if (sr != null)
                {
                    sr.Dispose();
                }
                Logger.Publish(ex);
                Logger.Publish(Log.LogLevel.Informational, $"FlatFileSync.GetItems: failed on item posid {posId} for Location {location.LocationIdentifier}");
            }
            finally
            {
                if (sr != null)
                {
                    sr.Dispose();
                }
            }
           
            return syncItems;
        }

        private string GetUPC(DataRow dr)
        {
            string upc = string.Empty;
            string upcAlias = "UPC";

            if (dr.Table.Columns.Contains(upcAlias) && dr[upcAlias].ToString() != string.Empty)
            {
                upc = dr[upcAlias].ToString();
            }
            return upc;
        }

        private Dictionary<NutritionalInfoType, string> AddNutrition(DataRow dr)
        {
            Dictionary<NutritionalInfoType, string> nutrition = new Dictionary<NutritionalInfoType, string>();

            if (dr.Table.Columns.Contains("CaloriesPerServing") && dr["CaloriesPerServing"].ToString() != string.Empty)
            {
                nutrition.Add(NutritionalInfoType.CaloriesPerServing, dr["CaloriesPerServing"].ToString());
            }
            if (dr.Table.Columns.Contains("Cholesterol") && dr["Cholesterol"].ToString() != string.Empty)
            {
                nutrition.Add(NutritionalInfoType.Cholesterol, dr["Cholesterol"].ToString());
            }
            if (dr.Table.Columns.Contains("Fiber") && dr["Fiber"].ToString() != string.Empty)
            {
                nutrition.Add(NutritionalInfoType.Fiber, dr["Fiber"].ToString());
            }
            if (dr.Table.Columns.Contains("Protein") && dr["Protein"].ToString() != string.Empty)
            {
                nutrition.Add(NutritionalInfoType.Protein, dr["Protein"].ToString());
            }
            if (dr.Table.Columns.Contains("SaturatedFat") && dr["SaturatedFat"].ToString() != string.Empty)
            {
                nutrition.Add(NutritionalInfoType.SaturatedFat, dr["SaturatedFat"].ToString());
            }
            if (dr.Table.Columns.Contains("ServingSize") && dr["ServingSize"].ToString() != string.Empty)
            {
                nutrition.Add(NutritionalInfoType.ServingSize, dr["ServingSize"].ToString());
            }
            if (dr.Table.Columns.Contains("Sodium") && dr["Sodium"].ToString() != string.Empty)
            {
                nutrition.Add(NutritionalInfoType.Sodium, dr["Sodium"].ToString());
            }
            if (dr.Table.Columns.Contains("Sugar") && dr["Sugar"].ToString() != string.Empty)
            {
                nutrition.Add(NutritionalInfoType.Sugar, dr["Sugar"].ToString());
            }
            if (dr.Table.Columns.Contains("TotalCarbohydrates") && dr["TotalCarbohydrates"].ToString() != string.Empty)
            {
                nutrition.Add(NutritionalInfoType.TotalCarbohydrates, dr["TotalCarbohydrates"].ToString());
            }
            if (dr.Table.Columns.Contains("TotalFat") && dr["TotalFat"].ToString() != string.Empty)
            {
                nutrition.Add(NutritionalInfoType.TotalFat, dr["TotalFat"].ToString());
            }
            if (dr.Table.Columns.Contains("TransFat") && dr["TransFat"].ToString() != string.Empty)
            {
                nutrition.Add(NutritionalInfoType.TransFat, dr["TransFat"].ToString());
            }
            if (dr.Table.Columns.Contains("Wellness") && dr["Wellness"].ToString() != string.Empty)
            {
                nutrition.Add(NutritionalInfoType.Wellness, dr["Wellness"].ToString());
            }

            return nutrition;
        }
    }
}
