using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Synchronization.Business;
using NEXTEP.Gateway.Synchronization.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Sync.Business
{
    /// <summary>
    /// Vendsys Sync
    /// </summary>
    public class VendsysSync : BaseSync
    {
        /// <summary>
        /// Request the menu items using the site and menu apis from compass
        /// </summary>
        /// <returns></returns>
        protected override List<SynchronizationItem> GetItemsToProcess()
        {
            List<SynchronizationItem> synchronizationItems = new List<SynchronizationItem>();
            
            try
            {
                string marketId = GetMarketId();
                if (string.IsNullOrEmpty(marketId))
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, $"Vendsys Market Id attribute for Location Identifier {Location.LocationIdentifier} could not be found. No items will be synchronized.");
                }
                else
                {
                    string syncMessage = GetSyncMessageContents();
                    if (!string.IsNullOrEmpty(syncMessage))
                    {
                        XDocument productItems = XDocument.Parse(syncMessage);
                        VendsysProductBuilder vendsysProductBuilder = new VendsysProductBuilder();
                        synchronizationItems = vendsysProductBuilder.Build(productItems, marketId);
                        UpdateSyncMessageProcessed();
                    }
                    else
                    {
                        Log.Logger.Publish(Log.LogLevel.Informational, $"Sync message for id {OptionalData} could not be found.");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
            
            return synchronizationItems;
        }

        private void UpdateSyncMessageProcessed()
        {
            if (int.TryParse(OptionalData, out int syncMessageId))
            {
                using (SqlConnection conn = new SqlConnection(Database.GetTransDBConnectionString(Company.CompanyId)))
                using (SqlCommand cmd = new SqlCommand("Sync_UpdateSyncMessageDateProcessed", conn) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.AddWithValue("@SyncMessageId", syncMessageId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }


        private string GetSyncMessageContents()
        {
            string syncMessageContents = string.Empty;

            try
            {
                if (int.TryParse(OptionalData, out int syncMessageId))
                {
                    //read from table using the id stored in the optional data
                    using (SqlConnection conn = new SqlConnection(Database.GetTransDBConnectionString(Company.CompanyId)))
                    using (SqlCommand cmd = new SqlCommand("Sync_GetSyncMessage", conn) { CommandType = CommandType.StoredProcedure })
                    {
                        cmd.Parameters.AddWithValue("@SyncMessageId", syncMessageId);
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                if (reader["Message"].ToString().Length > 0)
                                {
                                    syncMessageContents = reader["Message"].ToString();
                                    break;
                                }
                            }
                            reader.Close();
                        }
                    }
                }
                else
                {
                    Log.Logger.Publish(Log.LogLevel.Informational,
                        $"Vendsys sync tried to retrieve sync message id, but the OptionalData value {OptionalData} could not be parsed. No items will be synchronized.");
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }

            return syncMessageContents;
        }

        private string GetMarketId()
        {
            string marketId = string.Empty;
            DataSet dataSet = Location.GetAllAttributes();
            foreach (DataRow dataRow in dataSet.Tables[0].Rows)
            {
                if (string.Equals(dataRow["Name"].ToString().ToLower(), "vendsys market id"))
                {
                    marketId = dataRow["Value"].ToString();
                    break;
                }   
            }
            return marketId;
        }
    }
}