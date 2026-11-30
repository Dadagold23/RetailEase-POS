using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections.Generic;
using System.Xml;
using System.IO;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Utilities;
using Newtonsoft.Json;
// MP-TODO: Get rid of unused usings

namespace NEXTEP.Gateway.Common.API.Universe
{
    public class UniverseData
    {
        public int CompanyCount  { get; protected set; }
        public int LocationCount { get; protected set; }
        public int DeviceCount   { get; protected set; }

        // These classes are used by the web service which returns JSON; works good but was not used in final implementation
        /*
        public class CompanyData
        {
            public string CompanyId;
            public string CompanyIdentifier;
            public string CompanyName;
            public string AddressLine1;
            public string AddressLine2;
            public string City;
            public string State;
            public string PostalCode;
            public string Country;
            public string Phone;
            public string IsApproved;
            public string IsSupportHold;
            public string IsNextep;
            public string WebsiteTheme;
            public string DatabaseType;
            public string FirstOrderDate;
            public string LastOrderDate;
            public string NumberOfOrders;
            public string LocationCount;
            public string EosCount;
            public string KioskCount;
            public string LatestTmContact;
        }  // CompanyData class

        public class LocationData
        {
            public string CompanyId;
            public string LocationId;
            public string CompanyIdentifier;
            public string LocationNumber;
            public string LocationName;
            public string AddressLine1;
            public string AddressLine2;
            public string City;
            public string State;
            public string PostalCode;
            public string Country;
            public string Phone;
            public string GMTOffset;
            public string Latitude;
            public string Longitude;
            public string IsFranchise;
            public string LocationEmail;
            public string SupportStatusText;
            public string SupportLevelText;
            public string SoftwareLicenseText;
            public string LastChangedDate;
            public string LastChangedUser;
            public string LastChangedUserEmail;
            public string ThemeName;
            public string InstallationDate;
            public string EosCount;
            public string KioskCount;
            public string OmsCount;
            public string FirstOrderDate;
            public string LastOrderDate;
            public string NumberOfOrders;
            public string LastTMcontact;
            public string LocationStatus;
            public string DeliveryDate;
            public string SoftwareExpirationDate;
            public string HardwareExpirationDate;
            public string LocationNotes;
            public string HasPreviousOrders;
            public string HasNextepMobile;
            public string HasGenericTenders;
            public string HasGreenReceiptKiosk;
            public string HasGreenReceiptPOS;
            public string HasTemperatureMonitor;
            public string DeliveryStoreFee;
            public string DeliveryDriverFee;
            public string SoftwareVersion;
            public string POSinterface;
            public string PaymentInterface;
            public string PaymentProcessor;
            public string LoyaltyInterface;
            public string RealTimeMode;
            public string TMredundancy;
        }  // LocationData class
        */


        public static DataTable ColumnValueParameterTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("TableAlias", typeof(string));
            dt.Columns.Add("ColumnName", typeof(string));
            dt.Columns.Add("ColumnValue", typeof(string));
            dt.Columns.Add("ColumnType", typeof(string));
            dt.Columns.Add("ColumnOperator", typeof(string));
            return dt;
        }


        // Get the complete set of Select dropdown values, for all tables & columns
        public static DataTable GetSelectValues()
        {
            DataTable table = null;

			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Universe_GetColumnValuesAll");
				if (ds != null && ds.Tables.Count > 0)
				{
                    table = ds.Tables[0];
				}
			}
			finally
			{
				sqlConn.Close();
			}

            return table;
        }  // GetSelectValues


        public DataSet GetFilterSelectValues()
        {
            DataSet selectData = new DataSet("SelectData");

            DataTable selectValues = UniverseData.GetSelectValues();

            string priorColumn = "";
            string currentColumn = "";
            //DataRow[] tabOptions = selectValues.Select("TableName='UniverseCompany'");
            //DataRow[] dataRows = selectValues.Select();
            //foreach (DataRow dataRow in dataRows.OrderBy(row => row.Field<string>("ColumnName")))
            foreach (DataRow dataRow in selectValues.Rows)
            {
                currentColumn = dataRow.Field<string>("ColumnName");
                if (currentColumn != priorColumn)
                {
                    DataRow[] selectRows = selectValues.Select("ColumnName='" + currentColumn + "'", "ColumnValue ASC");
                    DataTable selectTable = new DataTable(currentColumn);
                    DataRow defaultRow = selectTable.NewRow();
                    foreach (DataRow row in selectRows)
                    {
                        selectTable.ImportRow(row);
                    }
                    selectData.Tables.Add(selectTable);

                    priorColumn = currentColumn;
                }
            }

            return selectData;
        }  // GetFilterSelectValues


        // Retrieve Universe Company data; when null is passed then all companies are returned
        public DataTable GetCompanyData(string companyId = null, DataTable parameterTable = null)
        {
            DataTable table = null;

			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SqlParameter[] prm = new SqlParameter[(parameterTable == null ? 1 : 2)];
				prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 50);
				prm[0].Value = (companyId == "" ? null : companyId);

                if (parameterTable != null)
                {
                    prm[1] = new SqlParameter("@ColumnValues", SqlDbType.Structured);
                    prm[1].Value = parameterTable;
                }

				DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Universe_GetCompany", prm);
				if (ds != null && ds.Tables.Count > 0)
				{
                    table = ds.Tables[0];
				}
			}
			finally
			{
				sqlConn.Close();
			}

            CompanyCount = table.Rows.Count;
            return table;
        }  // GetCompanyData


        // Retrieve Universe Location data; when null locationId is passed then all locations are returned for the companyId
        public DataTable GetLocationData(string companyId = null, string locationId = null, DataTable parameterTable = null)
        {
            DataTable table = null;
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SqlParameter[] prm = new SqlParameter[(parameterTable == null ? 2 : 3)];
				prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 50);
				prm[0].Value = (companyId == "" ? null : companyId);
				prm[1] = new SqlParameter("@LocationId", SqlDbType.VarChar, 50);
				prm[1].Value = (locationId == "" ? null : locationId);

                if (parameterTable != null)
                {
                    prm[2] = new SqlParameter("@ColumnValues", SqlDbType.Structured);
                    prm[2].Value = parameterTable;
                }

				DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Universe_GetLocation", prm);
				if (ds != null && ds.Tables.Count > 0)
				{
                    table = ds.Tables[0];
				}
			}
			finally
			{
				sqlConn.Close();
			}

            LocationCount = table.Rows.Count;
            return table;
        }  // GetLocationData


        // Retrieve Universe Device data; when null is passed for deviceId then all devices are returned for the locationId
        public DataTable GetDeviceData(string locationId, string deviceId = null, DataTable parameterTable = null)
        {
            DataTable table = null;
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
                byte parameterCount = 1;
                if (parameterTable != null)
                    parameterCount ++;

				if (deviceId != null)
                    parameterCount ++;

				SqlParameter[] prm = new SqlParameter[parameterCount];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 50);
				prm[0].Value = (locationId == "" ? null : locationId);
                parameterCount = 1;  // now it becomes an index

                if (deviceId != null)
                {
				    prm[parameterCount] = new SqlParameter("@DeviceId", SqlDbType.VarChar, 50);
				    prm[parameterCount].Value = deviceId;
                    parameterCount ++;
                }

                if (parameterTable != null)
                {
                    prm[parameterCount] = new SqlParameter("@ColumnValues", SqlDbType.Structured);
                    prm[parameterCount].Value = parameterTable;
                }

				DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Universe_GetClient", prm);
				if (ds != null && ds.Tables.Count > 0)
				{
                    table = ds.Tables[0];
				}
			}
			finally
			{
				sqlConn.Close();
			}

            DeviceCount = table.Rows.Count;
            return table;
        }  // GetDeviceData


        // Retrieve all data for export, based on the passed filter selections
        public DataTable GetExportData(DataTable parameterTable = null, bool company = true, bool location = true, bool device = true)
        {
            DataTable table = null;

			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SqlParameter[] prm = new SqlParameter[(parameterTable != null && parameterTable.Rows.Count > 0 ? 4 : 3)];
                prm[0] = new SqlParameter("@Company", SqlDbType.Bit);
                prm[1] = new SqlParameter("@Location", SqlDbType.Bit);
                prm[2] = new SqlParameter("@Device", SqlDbType.Bit);
                prm[0].Value = (company ? 1 : 0);
                prm[1].Value = (location ? 1 : 0);
                prm[2].Value = (device ? 1 : 0);
                if (parameterTable != null && parameterTable.Rows.Count > 0)
                {
                    prm[3] = new SqlParameter("@ColumnValues", SqlDbType.Structured);
                    prm[3].Value = parameterTable;
                }
				DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Universe_GetExportData", prm);
				if (ds != null && ds.Tables.Count > 0)
				{
                    table = ds.Tables[0];
				}
			}
			finally
			{
				sqlConn.Close();
			}

            return table;
        }  // GetCompanyData


        // JSON web service methods - these all work great but were not used in final implementation
        /*
        // Retrieve Universe Company data JSON-formatted
        public string GetCompanyDataJson(string companyId = null, DataTable parameterTable = null)
        {
            DataTable dataTable = GetCompanyData(companyId, parameterTable);

            string jsonData = JsonConvert.SerializeObject(dataTable);

            return jsonData;
        }  // GetCompanyDataJson



        // Retrieve Universe Company data JSON-formatted
        public List<object> GetCompanyDataObjects(string companyId = null, DataTable parameterTable = null)
        {
            DataTable dataTable = GetCompanyData(companyId, parameterTable);

            List<object> allData = new List<object>();
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    CompanyData companyData = new CompanyData();
                    companyData.CompanyId         = row["CompanyId"].ToString();
                    companyData.CompanyIdentifier = row["CompanyIdentifier"].ToString();
                    companyData.CompanyName       = row["CompanyName"].ToString();
                    companyData.AddressLine1      = row["AddressLine1"].ToString();
                    companyData.AddressLine2      = row["AddressLine2"].ToString();
                    companyData.City              = row["City"].ToString();
                    companyData.State             = row["State"].ToString();
                    companyData.PostalCode        = row["PostalCode"].ToString();
                    companyData.Country           = row["Country"].ToString();
                    companyData.Phone             = row["Phone"].ToString();
                    companyData.IsApproved        = row["IsApproved"].ToString();
                    companyData.IsSupportHold     = row["IsSupportHold"].ToString();
                    companyData.IsNextep          = row["IsNextep"].ToString();
                    companyData.WebsiteTheme      = row["WebsiteTheme"].ToString();
                    companyData.DatabaseType      = row["DatabaseType"].ToString();
                    companyData.FirstOrderDate    = (row["FirstOrderDate"] == DBNull.Value ? "" : Convert.ToDateTime(row["FirstOrderDate"]).ToString("d/M/yyyy HH:mm:ss"));
                    companyData.LastOrderDate     = (row["LastOrderDate"] == DBNull.Value ? "" : Convert.ToDateTime(row["LastOrderDate"]).ToString("d/M/yyyy HH:mm:ss"));
                    companyData.NumberOfOrders    = row["NumberOfOrders"].ToString();
                    companyData.LocationCount     = row["LocationCount"].ToString();
                    companyData.EosCount          = row["EosCount"].ToString();
                    companyData.KioskCount        = row["KioskCount"].ToString();
                    companyData.LatestTmContact   = (row["LatestTmContact"] == DBNull.Value ? "" : Convert.ToDateTime(row["LatestTmContact"]).ToString("d/M/yyyy HH:mm:ss"));

                    allData.Add(companyData);
                }
            }

            return allData;

        }  // GetCompanyDataObjects


        // Retrieve Universe Location data JSON-formatted - works good but not used in final implementation
        public string GetLocationDataJson(string companyId = null, string locationId = null, DataTable parameterTable = null)
        {
            DataTable dataTable = GetLocationData(companyId, locationId, parameterTable);

            string jsonData = JsonConvert.SerializeObject(dataTable);

            return jsonData;
        }  // GetLocationDataJson


        // Retrieve Universe Company data JSON-formatted
        public List<object> GetLocationDataObjects(string companyId = null, string locationId = null, DataTable parameterTable = null)
        {
            DataTable dataTable = GetLocationData(companyId, locationId, parameterTable);

            List<object> allData = new List<object>();
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    LocationData locationData = new LocationData();

                    locationData.CompanyId            = row["CompanyId"].ToString();
                    locationData.LocationId           = row["LocationId"].ToString();
                    locationData.CompanyIdentifier    = row["CompanyIdentifier"].ToString();
                    locationData.LocationNumber       = row["LocationNumber"].ToString();
                    locationData.LocationName         = row["LocationName"].ToString();
                    locationData.AddressLine1         = row["AddressLine1"].ToString();
                    locationData.AddressLine2         = row["AddressLine2"].ToString();
                    locationData.City                 = row["City"].ToString();
                    locationData.State                = row["State"].ToString();
                    locationData.PostalCode           = row["PostalCode"].ToString();
                    locationData.Country              = row["Country"].ToString();
                    locationData.Phone                = row["Phone"].ToString();
                    locationData.GMTOffset            = row["GMTOffset"].ToString();
                    locationData.Latitude             = row["Latitude"].ToString();
                    locationData.Longitude            = row["Longitude"].ToString();
                    locationData.IsFranchise          = row["IsFranchise"].ToString();
                    locationData.LocationEmail        = row["LocationEmail"].ToString();
                    locationData.SupportStatusText    = row["SupportStatusText"].ToString();
                    locationData.SupportLevelText     = row["SupportLevelText"].ToString();
                    locationData.SoftwareLicenseText  = row["SoftwareLicenseText"].ToString();
                    locationData.LastChangedDate      = (row["LastChangedDate"] == DBNull.Value ? "" : Convert.ToDateTime(row["LatestTmContact"]).ToString("d/M/yyyy HH:mm:ss"));
                    locationData.LastChangedUser      = row["LastChangedUser"].ToString();
                    locationData.LastChangedUserEmail = row["LastChangedUserEmail"].ToString();
                    locationData.ThemeName            = row["ThemeName"].ToString();
                    locationData.InstallationDate     = (row["InstallationDate"] == DBNull.Value ? "" : Convert.ToDateTime(row["LatestTmContact"]).ToString("d/M/yyyy HH:mm:ss"));
                    locationData.EosCount             = row["EosCount"].ToString();
                    locationData.KioskCount           = row["KioskCount"].ToString();
                    locationData.OmsCount             = row["OmsCount"].ToString();
                    locationData.FirstOrderDate       = (row["FirstOrderDate"] == DBNull.Value ? "" : Convert.ToDateTime(row["LatestTmContact"]).ToString("d/M/yyyy HH:mm:ss"));
                    locationData.LastOrderDate        = (row["LastOrderDate"] == DBNull.Value ? "" : Convert.ToDateTime(row["LatestTmContact"]).ToString("d/M/yyyy HH:mm:ss"));
                    locationData.NumberOfOrders       = row["NumberOfOrders"].ToString();
                    locationData.LastTMcontact        = (row["LatestTmContact"] == DBNull.Value ? "" : Convert.ToDateTime(row["LatestTmContact"]).ToString("d/M/yyyy HH:mm:ss"));
                    locationData.LocationStatus       = row["LocationStatus"].ToString();
                    locationData.DeliveryDate         = (row["DeliveryDate"] == DBNull.Value ? "" : Convert.ToDateTime(row["LatestTmContact"]).ToString("d/M/yyyy HH:mm:ss"));
                    locationData.SoftwareExpirationDate = (row["SoftwareExpirationDate"] == DBNull.Value ? "" : Convert.ToDateTime(row["LatestTmContact"]).ToString("d/M/yyyy HH:mm:ss"));
                    locationData.HardwareExpirationDate = (row["HardwareExpirationDate"] == DBNull.Value ? "" : Convert.ToDateTime(row["LatestTmContact"]).ToString("d/M/yyyy HH:mm:ss"));
                    locationData.LocationNotes          = row["LocationNotes"].ToString();
                    locationData.HasPreviousOrders      = row["HasPreviousOrders"].ToString();
                    locationData.HasNextepMobile        = row["HasNextepMobile"].ToString();
                    locationData.HasGenericTenders      = row["HasGenericTenders"].ToString();
                    locationData.HasGreenReceiptKiosk   = row["HasGreenReceiptKiosk"].ToString();
                    locationData.HasGreenReceiptPOS     = row["HasGreenReceiptPOS"].ToString();
                    locationData.HasTemperatureMonitor  = row["HasTemperatureMonitor"].ToString();
                    locationData.DeliveryStoreFee       = row["DeliveryStoreFee"].ToString();
                    locationData.DeliveryDriverFee      = row["DeliveryDriverFee"].ToString();
                    locationData.SoftwareVersion        = row["SoftwareVersion"].ToString();
                    locationData.POSinterface           = row["POSinterface"].ToString();
                    locationData.PaymentInterface       = row["PaymentInterface"].ToString();
                    locationData.PaymentProcessor       = row["PaymentProcessor"].ToString();
                    locationData.LoyaltyInterface       = row["LoyaltyInterface"].ToString();
                    locationData.RealTimeMode           = row["RealTimeMode"].ToString();
                    locationData.TMredundancy           = row["TMredundancy"].ToString();

                    allData.Add(locationData);
                }
            }

            return allData;

        }  // GetLocationDataObjects


        // Retrieve Universe Device data JSON-formatted
        public string GetDeviceDataJson(string locationId, string deviceId = null, DataTable parameterTable = null)
        {
            DataTable dataTable = GetDeviceData(locationId, deviceId, parameterTable);

            string jsonData = JsonConvert.SerializeObject(dataTable);

            return jsonData;
        }  // GetDeviceDataJson
        // End of unused JSON web service methods  */


        public static bool UpdateCompanyData(string companyId, bool updateLocations, bool updateDevices)
        {
            bool success = true;
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SqlParameter[] prm = new SqlParameter[4];
				prm[0] = new SqlParameter("@UpdateCompanies", SqlDbType.Bit);
				prm[0].Value = 1;
				prm[1] = new SqlParameter("@UpdateLocations", SqlDbType.Bit);
				prm[1].Value = (updateLocations ? 1 : 0);
				prm[2] = new SqlParameter("@UpdateClients", SqlDbType.Bit);
				prm[2].Value = (updateDevices ? 1 : 0);

				prm[3] = new SqlParameter("@OnlyUpdateCompanyId", SqlDbType.VarChar, 50);
				prm[3].Value = (companyId == "" ? null : companyId);

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Universe_Refresh", prm);
			}
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "UniverseData.UpdateCompanyData: Error calling Universe_Refresh");
                Logger.Publish(ex);
                success = false;
            }
			finally
			{
				sqlConn.Close();
			}
            return success;
        }  // UpdateCompanyData


        public static bool UpdateLocationData(string locationId, bool updateSystemSettings, bool updateDevices)
        {
            bool success = true;
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
                // Locations table updates
				SqlParameter[] prm = new SqlParameter[4];
				prm[0] = new SqlParameter("@UpdateCompanies", SqlDbType.Bit);
				prm[0].Value = 0;
				prm[1] = new SqlParameter("@UpdateLocations", SqlDbType.Bit);
				prm[1].Value = 1;
				prm[2] = new SqlParameter("@UpdateClients", SqlDbType.Bit);
				prm[2].Value = (updateDevices ? 1 : 0);

				prm[3] = new SqlParameter("@OnlyUpdateLocationId", SqlDbType.VarChar, 50);
				prm[3].Value = (locationId == "" ? null : locationId);

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Universe_Refresh", prm);

                // System Settings updates
                if (updateSystemSettings)
                {
				    prm = new SqlParameter[3];
				    prm[0] = new SqlParameter("@UpdateLocations", SqlDbType.Bit);
				    prm[0].Value = 1;
				    prm[1] = new SqlParameter("@UpdateClients", SqlDbType.Bit);
				    prm[1].Value = (updateDevices ? 1 : 0);
				    prm[2] = new SqlParameter("@OnlyUpdateLocationId", SqlDbType.VarChar, 50);
				    prm[2].Value = (locationId == "" ? null : locationId);

				    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Universe_RefreshSystemSettings", prm);
                }
			}
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "UniverseData.UpdateLocationData: Error calling Universe_Refresh or Universe_RefreshSystemSettings");
                Logger.Publish(ex);
                success = false;
            }
			finally
			{
				sqlConn.Close();
			}
            return success;
        }  // UpdateLocationData

	}  // Universe class
}  // NEXTEP.Gateway.Common.API.Universe namespace
