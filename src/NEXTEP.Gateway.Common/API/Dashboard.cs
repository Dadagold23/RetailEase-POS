using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using NEXTEP.Gateway.Common.Licensing.SoftwareLicensing;
using NEXTEP.Gateway.Common.OnlineOrderingManagement;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace NEXTEP.Gateway.Common.API
{
    public class Dashboard
    {
        SqlConnection sqlConn;

        #region Properties
        private bool _DataExists = false;
        public bool DataExists
        {
            get { return _DataExists; }
            set { _DataExists = value; }
        }

        private DataTable _DeviceStatus;
        public DataTable DeviceStatus
        {
            get { return _DeviceStatus; }
            set { _DeviceStatus = value; }
        }

        private DataTable _PerformanceMetrics;
        public DataTable PerformanceMetrics
        {
            get { return _PerformanceMetrics; }
            set { _PerformanceMetrics = value; }
        }

        private DataTable _SystemLoad;
        public DataTable SystemLoad
        {
            get { return _SystemLoad; }
            set { _SystemLoad = value; }
        }

        private DataTable _LastActivityDate;
        public DataTable LastActivityDate
        {
            get { return _LastActivityDate; }
            set { _LastActivityDate = value; }
        }

        private decimal _upsellPerformance = -1;

        public decimal UpsellPerformance
        {
            get
            {
                if (_upsellPerformance == -1)
                {
                    CalculateUpsell();
                }

                return _upsellPerformance;
            }
        }

        private decimal _upsellAmount;

        public decimal UpsellAmount
        {
            get
            {
                CalculateUpsell();
                return _upsellAmount;
            }
        }

        private bool _areAllLocationsOO;

        public bool AreAllLocationsOO
        {
            get { return _areAllLocationsOO; }
        }

        #endregion

        private void CalculateUpsell()
        {
            _upsellPerformance = 0;
            _upsellAmount = 0;


            try
            {
                if ((_PerformanceMetrics != null) && (_PerformanceMetrics.Rows.Count > 0))
                {
                    decimal dailyVolume = 0;
                    decimal upsell = 0;

                    if (!(_PerformanceMetrics.Rows[0]["upsell"] is DBNull))
                    {
                        decimal.TryParse(_PerformanceMetrics.Rows[0]["upsell"].ToString(), out upsell);
                    }

                    if (!(_PerformanceMetrics.Rows[0]["dailyvolume"] is DBNull))
                    {
                        decimal.TryParse(_PerformanceMetrics.Rows[0]["dailyvolume"].ToString(), out dailyVolume);
                    }

                    if (dailyVolume > 0)
                    {
                        _upsellPerformance = (upsell / dailyVolume * 100);
                    }

                    _upsellAmount = upsell;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        #region Constructors

        public Dashboard()
        {
            _areAllLocationsOO = false;
        }
        public Dashboard(string locationId, DataSet ds)
        {
            //load from what is passed in
            _DeviceStatus = ds.Tables[0];

            if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
            {
                this._PerformanceMetrics = ds.Tables[1];
            }
            if (ds.Tables.Count > 2 && ds.Tables[2].Rows.Count > 0)
            {
                this._SystemLoad = ds.Tables[2];
            }
            if (ds.Tables.Count > 3 && ds.Tables[3].Rows.Count > 0)
            {
                this._LastActivityDate = ds.Tables[3];
            }

            _areAllLocationsOO = false;
        }

        public Dashboard(string locationId)
        {
            GetLocationData(locationId);

            _areAllLocationsOO = false;
        }

        public Dashboard(string companyId, string LocationGroupId)
        {
            if (LocationGroupId.Length == 0)
            {
                this._DataExists = false;
                return;
            }

            sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            Common.API.Modules.DataBaseType dbType = Modules.GetDataBaseType(companyId);

            DataSet ds;

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationGroupId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(LocationGroupId);
                prm[1] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                //pass the user id if not in customer maint to limit the location returned to only those authorized to ssee
                if (Users.GetCurrentLoggedInUser().GetRights(Enumerations.Permissions.CustomerMaintenance_Access) == Enumerations.PermissionRights.None)
                {
                    prm[1].Value = Users.GetCurrentLoggedInUserId();
                }
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationGroupLocations", prm);

                string firstLocationId = ds.Tables[0].Rows[0]["LocationId"].ToString();

                bool dataExists = false;

                // This will populate the first records data
                _DeviceStatus = GetLocationDataSet(firstLocationId).Tables[0];

                _DeviceStatus.Clear();
                _DeviceStatus.Columns.Add(new DataColumn("LocationId"));

                int count = ds.Tables[0].Rows.Count;
                decimal dailyvolume = 0;
                decimal upsell = 0;
                int transactions = 0;
                int ontimepercentage = 0;
                decimal systemload = 0;
                int kioskorders = 0;
                int counterorders = 0;
                int onlineorders = 0;

                int checkInCount = 0;
                int checkOutCount = 0;
                int checkInErrorCount = 0;
                int checkOutErrorCount = 0;
                int totalTransactionTime = 0;

                _areAllLocationsOO = true;

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    DataSet dsCurrentLocation = GetLocationDataSet(dr["LocationId"].ToString());
                    Locations loc = Locations.GetLocation(dr["LocationId"].ToString());

                    _areAllLocationsOO = false;

                    // Create and populate the location header row.
                    DataRow drLocationRow = _DeviceStatus.NewRow();

                    drLocationRow["device"] = dr["Name"].ToString();
                    drLocationRow["statustype"] = "location";
                    drLocationRow["LocationId"] = dr["LocationId"].ToString();

                    _DeviceStatus.Rows.Add(drLocationRow);

                    // Process the device status table.
                    if (dsCurrentLocation.Tables[0].Rows.Count > 0)
                    {
                        dataExists = true;
                        try
                        {
                            //Control for lack of device status on locations
                            if (dsCurrentLocation.Tables[3].Rows[0]["Column1"].ToString() == String.Empty)
                            {
                                foreach (DataRow drTemp in dsCurrentLocation.Tables[0].Rows)
                                {
                                    drTemp["status"] = "*Unknown*";
                                }
                            }
                            else
                            {
                                // Get the time span for the last activity date (AKA Column1).
                                TimeSpan lastTime = DateTime.Now.Subtract(
                                    (DateTime)dsCurrentLocation.Tables[3].Rows[0]["Column1"]);

                                // If the minutes are greater than X then
                                // Change all the data to reflect the info
                                // is stale.
                                if (lastTime.TotalMinutes > 10)
                                {
                                    // Change the values in the device status table to
                                    // reflect the stale data
                                    foreach (DataRow drTemp in dsCurrentLocation.Tables[0].Rows)
                                    {
                                        drTemp["status"] = "*Unknown*";
                                    }
                                }
                            }

                        }
                        catch (Exception ex)
                        {
                            Logger.Publish(ex);
                        }

                        foreach (DataRow drCurrentLocation in dsCurrentLocation.Tables[0].Rows)
                        {
                            DataRow drNewRow = _DeviceStatus.NewRow();

                            foreach (DataColumn dc in dsCurrentLocation.Tables[0].Columns)
                            {
                                drNewRow[dc.ColumnName] = drCurrentLocation[dc.ColumnName];
                            }

                            drNewRow["LocationId"] = dr["LocationId"].ToString();

                            _DeviceStatus.Rows.Add(drNewRow);
                        }
                    }
                    else
                    {
                        Logger.Publish(NEXTEP.Log.LogLevel.Debug, "No devices found.");
                    }

                    // Process the metrics table.
                    if (dsCurrentLocation.Tables[1].Rows.Count > 0)
                    {
                        decimal dailyvolumeTemp = 0;
                        int transactionsTemp = 0;
                        int kioskordersTemp = 0;
                        int counterordersTemp = 0;
                        int onlineordersTemp = 0;
                        int averagetransactiontimeTemp = 0;
                        decimal upsellTemp = 0;

                        int checkInCountTemp = 0;
                        int checkOutCountTemp = 0;
                        int checkInErrorCountTemp = 0;
                        int checkOutErrorCountTemp = 0;

                        foreach (DataRow drCurrentLocation in dsCurrentLocation.Tables[1].Rows)
                        {
                            if (dbType == Modules.DataBaseType.Deli || dbType == Modules.DataBaseType.Kiosk)
                            {
                                if (!(drCurrentLocation["upsell"] is DBNull))
                                {
                                    if (decimal.TryParse(drCurrentLocation["upsell"].ToString(), out upsellTemp))
                                    {
                                        upsell += upsellTemp;
                                    }
                                }

                                if (!(drCurrentLocation["dailyvolume"] is DBNull))
                                {
                                    if (decimal.TryParse(drCurrentLocation["dailyvolume"].ToString(), out dailyvolumeTemp))
                                    {
                                        dailyvolume += dailyvolumeTemp;
                                    }
                                }

                                if (!(drCurrentLocation["transactions"] is DBNull))
                                {
                                    if (int.TryParse(drCurrentLocation["transactions"].ToString(), out transactionsTemp))
                                    {
                                        transactions += transactionsTemp;
                                    }
                                }

                                if (!(drCurrentLocation["averagetransactiontime"] is DBNull) && transactionsTemp > 0)
                                {
                                    if (int.TryParse(drCurrentLocation["averagetransactiontime"].ToString(), out averagetransactiontimeTemp))
                                    {
                                        totalTransactionTime = totalTransactionTime + (averagetransactiontimeTemp * transactionsTemp);
                                    }
                                }
                            }
                            if (dbType == Modules.DataBaseType.Deli)
                            {
                                if (!(drCurrentLocation["kioskorders"] is DBNull))
                                {
                                    if (int.TryParse(drCurrentLocation["kioskorders"].ToString(), out kioskordersTemp))
                                    {
                                        kioskorders += kioskordersTemp;
                                    }
                                }

                                if (!(drCurrentLocation["counterorders"] is DBNull))
                                {
                                    if (int.TryParse(drCurrentLocation["counterorders"].ToString(), out counterordersTemp))
                                    {
                                        counterorders += counterordersTemp;
                                    }
                                }

                                if (!(drCurrentLocation["onlineorders"] is DBNull))
                                {
                                    if (int.TryParse(drCurrentLocation["onlineorders"].ToString(), out onlineordersTemp))
                                    {
                                        onlineorders += onlineordersTemp;
                                    }
                                }
                            }

                            if (dbType == Modules.DataBaseType.Hotel)
                            {
                                if (!(drCurrentLocation["checkincount"] is DBNull))
                                {
                                    if (int.TryParse(drCurrentLocation["checkincount"].ToString(), out checkInCountTemp))
                                    {
                                        checkInCount += checkInCountTemp;
                                    }
                                }
                                if (!(drCurrentLocation["checkoutcount"] is DBNull))
                                {
                                    if (int.TryParse(drCurrentLocation["checkoutcount"].ToString(), out checkOutCountTemp))
                                    {
                                        checkOutCount += checkOutCountTemp;
                                    }
                                }
                                if (!(drCurrentLocation["checkinerrorcount"] is DBNull))
                                {
                                    if (int.TryParse(drCurrentLocation["checkinerrorcount"].ToString(), out checkInErrorCountTemp))
                                    {
                                        checkInErrorCount += checkInErrorCountTemp;
                                    }
                                }
                                if (!(drCurrentLocation["checkouterrorcount"] is DBNull))
                                {
                                    if (int.TryParse(drCurrentLocation["checkouterrorcount"].ToString(), out checkOutErrorCountTemp))
                                    {
                                        checkOutErrorCount += checkOutErrorCountTemp;
                                    }
                                }
                            }
                        }
                    }

                    // System load table.
                    if (dsCurrentLocation.Tables[2].Rows.Count > 0)
                    {
                        decimal systemloadTemp = 0;

                        foreach (DataRow drCurrentLocation in dsCurrentLocation.Tables[2].Rows)
                        {
                            if (!(drCurrentLocation["systemload"] is DBNull))
                            {
                                if (decimal.TryParse(drCurrentLocation["systemload"].ToString(), out systemloadTemp))
                                {
                                    systemload += systemloadTemp;
                                }
                            }
                        }
                    }
                }

                // Now that it is all added up we must set the data.
                if (count > 0)
                {
                    decimal averagetransactionsize = 0;
                    int averagetransactiontime = 0;
                    if (transactions > 0)
                    {
                        averagetransactionsize = Math.Round(dailyvolume / (decimal)transactions, 2);
                        averagetransactiontime = totalTransactionTime / transactions;
                    }

                    ontimepercentage = (ontimepercentage / count);
                    systemload = (systemload / (decimal)count);

                    if (dailyvolume > 0)
                    {
                        _upsellPerformance = upsell / dailyvolume * 100;
                    }
                    else
                    {
                        _upsellPerformance = 0;
                    }
                    _upsellAmount = upsell;

                    DataRow tempRow = null;
                    if (_PerformanceMetrics != null && _PerformanceMetrics.Rows.Count > 0)
                    {
                        tempRow = _PerformanceMetrics.Rows[0];
                    }

                    if (tempRow != null)
                    {
                        if (dbType == Modules.DataBaseType.Deli || dbType == Modules.DataBaseType.Kiosk)
                        {
                            if (!(tempRow["dailyvolume"] is DBNull))
                            {
                                tempRow["dailyvolume"] = dailyvolume.ToString();
                            }

                            if (!(tempRow["upsell"] is DBNull))
                            {
                                tempRow["upsell"] = upsell.ToString();
                            }

                            if (!(tempRow["transactions"] is DBNull))
                            {
                                tempRow["transactions"] = transactions.ToString();
                            }

                            if (!(tempRow["averagechecksize"] is DBNull))
                            {
                                tempRow["averagechecksize"] = averagetransactionsize.ToString();
                            }

                            if (!(tempRow["averagetransactiontime"] is DBNull))
                            {
                                tempRow["averagetransactiontime"] = averagetransactiontime.ToString();
                            }

                            if (!(tempRow["ontimepercentage"] is DBNull))
                            {
                                tempRow["ontimepercentage"] = ontimepercentage.ToString();
                            }
                        }

                        if (dbType == Modules.DataBaseType.Deli)
                        {
                            if (!(tempRow["kioskorders"] is DBNull))
                            {
                                tempRow["kioskorders"] = kioskorders.ToString();
                            }

                            if (!(tempRow["counterorders"] is DBNull))
                            {
                                tempRow["counterorders"] = counterorders.ToString();
                            }

                            if (!(tempRow["onlineorders"] is DBNull))
                            {
                                tempRow["onlineorders"] = onlineorders.ToString();
                            }
                        }

                        if (dbType == Modules.DataBaseType.Hotel)
                        {
                            if (!(tempRow["checkincount"] is DBNull))
                            {
                                tempRow["checkincount"] = checkInCount.ToString();
                            }

                            if (!(tempRow["checkoutcount"] is DBNull))
                            {
                                tempRow["checkoutcount"] = checkOutCount.ToString();
                            }

                            if (!(tempRow["checkinerrorcount"] is DBNull))
                            {
                                tempRow["checkinerrorcount"] = checkInErrorCount.ToString();
                            }

                            if (!(tempRow["checkouterrorcount"] is DBNull))
                            {
                                tempRow["checkouterrorcount"] = checkOutErrorCount.ToString();
                            }
                        }
                    }

                    if (_SystemLoad != null && _SystemLoad.Rows.Count > 0)
                    {
                        tempRow = _SystemLoad.Rows[0];

                        if (!(tempRow["systemload"] is DBNull))
                        {
                            tempRow["systemload"] = ((int)systemload).ToString();
                        }
                    }
                }

                this._DataExists = dataExists;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        #endregion

        private DataSet GetLocationData(string locationId)
        {
            Locations loc = Locations.GetLocation(locationId);

            try
            {
                DataSet ds = GetLocationDataSet(locationId);

                if (ds == null)
                {
                    this._DataExists = false;
                    return null;
                }

                // This will populate the first records data
                _DeviceStatus = ds.Tables[0];

                _DeviceStatus.Clear();
                _DeviceStatus.Columns.Add(new DataColumn("LocationId"));

                DataSet dsCurrentLocation = GetLocationDataSet(locationId);

                DataRow drLocationRow = _DeviceStatus.NewRow();

                drLocationRow["device"] = loc.Name;
                drLocationRow["statustype"] = "location";
                drLocationRow["LocationId"] = locationId.ToString();

                _DeviceStatus.Rows.Add(drLocationRow);

                DataRow drNewRow;
                // Process the device status table
                if (dsCurrentLocation.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow drCurrentLocation in dsCurrentLocation.Tables[0].Rows)
                    {
                        drNewRow = _DeviceStatus.NewRow();

                        foreach (DataColumn dc in dsCurrentLocation.Tables[0].Columns)
                        {
                            drNewRow[dc.ColumnName] = drCurrentLocation[dc.ColumnName];
                        }

                        drNewRow["LocationId"] = locationId;

                        _DeviceStatus.Rows.Add(drNewRow);
                    }
                }

                this._DataExists = Convert.ToBoolean(ds.Tables[0].Rows.Count > 0 && ds.Tables[1].Rows.Count > 0 && ds.Tables[2].Rows.Count > 0 && ds.Tables[3].Rows.Count > 0);

                //string x = ds.GetXml();

                return ds;
            }
            catch (Exception ex)
            {
                this._DataExists = false;
                Logger.Publish(ex);
                return null;
            }
        }

        public DataSet GetLocationDataSet(string locationId)
        {
            Locations loc = Locations.GetLocation(locationId);

            ApplicationType appType  = ApplicationType.KioskAndOnlineOrdering;
            
            string transactionDBConnectionString =Common.API.Modules.GetSettingByCompanyId(loc.CompanyId, "TransactionDatabase");
            sqlConn = new SqlConnection(transactionDBConnectionString);
            DataSet ds;

            try
            {
                //TODO: UNDO THIS FORCING OF A LOCATION
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 10);
                prm[0].Value = loc.LocationIdentifier;
                prm[1] = new SqlParameter("@ApplicationType", SqlDbType.Int);
                prm[1].Value = (int)appType;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "WebDashboard", prm);

                if (ds.Tables[1].Rows.Count > 0)
                {
                    this._PerformanceMetrics = ds.Tables[1];
                }
                if (ds.Tables[2].Rows.Count > 0)
                {
                    this._SystemLoad = ds.Tables[2];
                }
                if (ds.Tables[3].Rows.Count > 0)
                {
                    this._LastActivityDate = ds.Tables[3];
                }

                // Add a "online ordering" device if it exists and set it to the status on the location.
                if (appType == ApplicationType.KioskAndOnlineOrdering ||
                    appType == ApplicationType.OnlineOrdering)
                {
                    DataRow drNewRow = ds.Tables[0].NewRow();

                    // Create a fake row for online ordering...
                    drNewRow["device"] = "Online Ordering";
                    drNewRow["statustype"] = "onlineordering";
                    drNewRow["status"] = loc.IsOrderDeliveryEnabled.ToString().ToLower();
                    drNewRow["preferredstatus"] = loc.IsOrderDeliveryEnabled.ToString().ToLower();

                    ds.Tables[0].Rows.Add(drNewRow);

                    try
                    {
                        if (Modules.GetDataBaseType(loc.CompanyId) != Modules.DataBaseType.Deli)
                        {
                            /*
                            string serviceUrl = Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;

                            Management mgt = new Management();
                            mgt.Url = serviceUrl;
                            string ml = mgt.GetMobileLocations(loc.CompanyIdentifier, loc.LocationIdentifier);
                            JArray mobileLocations = (JArray)JsonConvert.DeserializeObject(ml);

                            if (mobileLocations.Count > 0)
                            {
                                DataRow drMobileRow = ds.Tables[0].NewRow();

                                // Create a fake row for mobile app...
                                drMobileRow["device"] = "Mobile App";
                                drMobileRow["statustype"] = "mobileapp";
                                drMobileRow["status"] = mobileLocations[0]["Active"].ToString().ToLower();
                                drMobileRow["preferredstatus"] = mobileLocations[0]["Active"].ToString().ToLower();

                                ds.Tables[0].Rows.Add(drMobileRow);
                            }
                            */
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    } 
                }

                return ds;
            }
            catch (Exception ex)
            {
                this._DataExists = false;
                Logger.Publish(ex);
                return null;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Returns true if the device is a child.
        /// </summary>
        /// <param name="locationid">The location id (8 characters string).</param>
        /// <param name="kioskName">The device Id.</param>
        /// <returns>True if the device is a child.</returns>
        public Boolean IsChildDevice(string locationid, string kioskName)
        {
            Boolean isChild = false;

            foreach (DataRow dr in this.DeviceStatus.Select("LocationId ='" + locationid + "'"))
            {
                // If the printer matches the location and this deivce has the same name then the
                // printer belongs to that device.
                if ((dr["device"].ToString().ToLower() == kioskName.ToLower()) && (dr["statustype"].ToString().ToLower() != "printer"))
                {
                    isChild = true;
                    break;
                }
            }

            return isChild;
        }

        /// <summary>
        /// returns the status of the printer for this device
        /// </summary>
        public string GetPrinterStatus(string locationid, string kioskName)
        {
            string printerStatus = string.Empty;

            foreach (DataRow dr in this.DeviceStatus.Select("LocationId ='" + locationid + "'"))
            {
                if ((dr["device"].ToString().ToLower() == kioskName) && (dr["statustype"].ToString().ToLower() == "printer"))
                {
                    printerStatus = dr["status"].ToString();
                }
            }

            return printerStatus.ToLower() ;
        }

        public static bool IsDeviceEnablable(string statusType)
        {
            statusType = statusType.Trim().ToLower();
            if ((statusType == "onlineordering") ||
                (statusType == "mobileapp") ||
                (statusType == "kiosk") ||
                (statusType == "location") ||
                (statusType == "menuboard") ||
                (statusType == "ddmd") ||
                (statusType == "dmd") ||
                (statusType == "status") ||
                (statusType == "ods") ||
                (statusType == "oms") ||
                (statusType == "eos") ||
                (statusType == "hos") ||
                (statusType == "etd") ||
                (statusType == "retherm") ||
                (statusType == "printer") ||
                (statusType == "__server"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        public DeviceStatusDisplay GetDeviceStatus(string locationId, string deviceName, string statusType, string deviceStatus, string preferredStatus, string azureMyNextepStatus, string azureLicensingStatus, string azurePublic1Status, string azurePublic2Status)
        {
            deviceName = deviceName.ToLower();
            statusType = statusType.ToLower();
            deviceStatus = deviceStatus.ToLower();
            if (preferredStatus != null)
            {
                preferredStatus = preferredStatus.ToLower();
            }

            DeviceStatusDisplay statusDisplay = new DeviceStatusDisplay();
            statusDisplay.AzureMyNextepStatus = azureMyNextepStatus;
            statusDisplay.AzureLicensingStatus = azureLicensingStatus;
            statusDisplay.AzurePublic1Status = azurePublic1Status;
            statusDisplay.AzurePublic2Status = azurePublic2Status;
            statusDisplay.StatusText = string.Empty;
            statusDisplay.StatusColor = "gray";
            statusDisplay.IsEnabled = true;

            string printerStatus = this.GetPrinterStatus(locationId, deviceName);
            Locations loc = Locations.GetLocation(locationId);

            bool mobileLocationEnabled = false;
            try
            {
                if (Modules.GetDataBaseType(loc.CompanyId) != Modules.DataBaseType.Deli)
                {
                    /*
                    string serviceUrl = Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;

                    Management mgt = new Management();
                    mgt.Url = serviceUrl;
                    string ml = mgt.GetMobileLocations(loc.CompanyIdentifier, loc.LocationIdentifier);
                    JArray mobileLocations = (JArray)JsonConvert.DeserializeObject(ml);

                    if (mobileLocations.Count > 0)
                    {
                        mobileLocationEnabled = (bool)mobileLocations[0]["Active"];
                    }*/
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }


            switch (statusType)
            {
                case "onlineordering":
                    if (loc.IsOrderDeliveryEnabled)
                    {
                        statusDisplay.StatusText = "Online";
                        statusDisplay.StatusColor = "green";
                        statusDisplay.IsEnabled = true;
                    }
                    else
                    {
                        statusDisplay.StatusText = "Offline";
                        statusDisplay.StatusColor = "yellow";
                        statusDisplay.IsEnabled = false;
                    }
                    statusDisplay.IsChild = false;
                    return statusDisplay;
                case "mobileapp":
                    if (mobileLocationEnabled)
                    {
                        statusDisplay.StatusText = "Online";
                        statusDisplay.StatusColor = "green";
                        statusDisplay.IsEnabled = true;
                    }
                    else
                    {
                        statusDisplay.StatusText = "Offline";
                        statusDisplay.StatusColor = "yellow";
                        statusDisplay.IsEnabled = false;
                    }
                    statusDisplay.IsChild = false;
                    return statusDisplay;
                case "hos":
                case "eos":
                case "etd":
                case "kiosk":
                case "localtax":
                case "tms":
                case "local":
                case "dmd":
                case "ipad":
                    switch (deviceStatus)
                    {
                        case "inservice":
                            statusDisplay.StatusText = "Online - Idle";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "active":
                            statusDisplay.StatusText = "Online - Idle";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "idle":
                            statusDisplay.StatusText = "Online - Idle";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "ordering":
                            statusDisplay.StatusText = "Online - Ordering";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "payment":
                            statusDisplay.StatusText = "Online - Payment";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "orders":
                            statusDisplay.StatusText = "Online - Orders Management";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "survey":
                            statusDisplay.StatusText = "Online - Survey";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "complete":
                            statusDisplay.StatusText = "Online - Complete";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "completing":
                            statusDisplay.StatusText = "Online - Completing";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "previousorders":
                            statusDisplay.StatusText = "Online - Previous Orders";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "repeatorders":
                            statusDisplay.StatusText = "Online - Repeat Orders";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "processing":
                            statusDisplay.StatusText = "Online - Processing";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "printererror":
                            statusDisplay.StatusText = "Offline - Printer Error";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "offline":
                            statusDisplay.StatusText = "Offline";
                            statusDisplay.StatusColor = "yellow";
                            statusDisplay.IsEnabled = false;
                            break;
                        case "paper low":
                            statusDisplay.StatusText = "Online - Paper Low";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "paperlow":
                            statusDisplay.StatusText = "Online - Paper Low";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "cash low":
                            statusDisplay.StatusText = "Online - Cash Low";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "cashlow":
                            statusDisplay.StatusText = "Online - Cash Low";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "paper out":
                            statusDisplay.StatusText = "Offline - Paper Out";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "paperout":
                            statusDisplay.StatusText = "Offline - Paper Out";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "cash out":
                            statusDisplay.StatusText = "Offline - Cash Out";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "cashout":
                            statusDisplay.StatusText = "Offline - Cash Out";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "cashjam":
                            statusDisplay.StatusText = "Offline - Cash Jam";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "cashboxopen":
                            statusDisplay.StatusText = "Offline - Cash Box Open";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "casherror":
                            statusDisplay.StatusText = "Offline - Cash Error";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "out of service (printer)":
                            statusDisplay.StatusText = "Offline - Printer Offline";
                            statusDisplay.StatusColor = "red";
                            statusDisplay.IsEnabled = false;
                            break;
                        case "outofservice(printer)":
                            statusDisplay.StatusText = "Offline - Printer Offline";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "out of service (cash)":
                            statusDisplay.StatusText = "Offline - Cash Offline";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "outofservice":
                            statusDisplay.StatusText = "Offline";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "pos offline":
                            statusDisplay.StatusText = "Offline - POS Offline";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "posoffline":
                            statusDisplay.StatusText = "Offline - POS Offline";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "offlinepaperlow":
                            statusDisplay.StatusText = "Offline - Paper Low";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "offlinecashlow":
                            statusDisplay.StatusText = "Offline - Cash Low";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "offline paper low":
                            statusDisplay.StatusText = "Offline - Paper Low";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "offline cash low":
                            statusDisplay.StatusText = "Offline - Cash Low";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "unknown":
                        case "disconnected":
                            if (statusType == "ipad")
                            {
                                statusDisplay.StatusText = "Offline";
                                statusDisplay.StatusColor = "red";
                            }
                            else
                            {
                                statusDisplay.StatusText = "Unknown";
                                statusDisplay.StatusColor = "red";
                            }
                            break;
                        case "request server":
                            statusDisplay.StatusText = "Request Server";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "waiting":
                            statusDisplay.StatusText = "Waiting";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "payment request":
                            statusDisplay.StatusText = "Payment Request";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "notinuse":
                            statusDisplay.StatusText = "Not In Use";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "*unknown*":
                            if (statusType == "ipad")
                            {
                                statusDisplay.StatusText = "Offline";
                                statusDisplay.StatusColor = "gray";
                            }
                            else
                            {
                                statusDisplay.StatusText = "Unknown";
                                statusDisplay.StatusColor = "gray";
                            }
                            break;
                    }
        //            Unknown_GRO = 200,//GRO==Green Receipt Override, system was truncating my field data -Trey
        //OutOfPaper_GRO = 203,
        //OutOfService_GRO = 204,
        //LidOpen_GRO = 206,
                    switch (printerStatus)
                    {
                        case "outofservice_gro":
                            statusDisplay.StatusText = "Online - Service Printer";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "unknown_gro":
                            statusDisplay.StatusText = "Online - Service Printer";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "outofpaper_gro":
                            statusDisplay.StatusText = "Online - Out of Paper";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "lidopen_gro":
                            statusDisplay.StatusText = "Online - Printer Open";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "inservice":
                            //statusDisplay.StatusText += " - Idle";
                            //statusDisplay.StatusColor = "green";
                            break;
                        case "idle":
                            //statusDisplay.StatusText += " - Idle";
                            //statusDisplay.StatusColor = "green";
                            break;
                        case "printing":
                            statusDisplay.StatusText = "Online - Printing";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "paper low":
                            statusDisplay.StatusText = "Online - Paper Low";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "paperlow":
                            statusDisplay.StatusText = "Online - Paper Low";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "paper out":
                            statusDisplay.StatusText = "Online - Paper Out";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "paperout":
                            statusDisplay.StatusText = "Online - Paper Out";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "out of service":
                            statusDisplay.StatusText = "Offline - Printer Offline";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "outofservice":
                            statusDisplay.StatusText = "Offline - Out of Service";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "unknown":
                            statusDisplay.StatusText = "Unknown";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "*unknown*":
                            statusDisplay.StatusText = "Unknown";
                            statusDisplay.StatusColor = "gray";
                            break;
                        default:
                            Console.WriteLine(printerStatus);
                            break;
                    }

                    break;
                case "ddmd":
                case "ods":
                case "oms":
                case "menuboard":
                case "status":
                case "retherm":
                    switch (deviceStatus)
                    {
                        case "idle":
                            statusDisplay.StatusText = "Online";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "offline":
                            statusDisplay.StatusText = "Offline";
                            statusDisplay.StatusColor = "yellow";
                            statusDisplay.IsEnabled = false;
                            break;
                        case "posoffline":
                            statusDisplay.StatusText = "POS Offline";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "unknown":
                            statusDisplay.StatusText = "Unknown";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "*unknown*":
                            statusDisplay.StatusText = "Unknown";
                            statusDisplay.StatusColor = "gray";
                            break;
                        default:
                            break;
                    }
                    break;
                case "printer":
                    switch (deviceStatus)
                    {
                        case "inservice":
                            statusDisplay.StatusText = "Online";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "printing":
                            statusDisplay.StatusText = "Online - Printing";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "idle":
                            statusDisplay.StatusText = "Online";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "paper low":
                            statusDisplay.StatusText = "Online - Paper Low";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "paperlow":
                            statusDisplay.StatusText = "Online - Paper Low";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "paper out":
                            statusDisplay.StatusText = "Offline - Paper Out";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "paperout":
                            statusDisplay.StatusText = "Offline - Paper Out";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "out of service":
                            statusDisplay.StatusText = "Out of Service";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "outofservice":
                            statusDisplay.StatusText = "Out of Service";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "unknown":
                            statusDisplay.StatusText = "Unknown";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "*unknown*":
                            statusDisplay.StatusText = "Unknown";
                            statusDisplay.StatusColor = "gray";
                            break;
                    }
                    break;
                case "__server":
                    switch (deviceStatus)
                    {
                        case "unknown":
                            statusDisplay.StatusText = "Unknown";
                            statusDisplay.StatusColor = "gray";
                            break;
                        case "*unknown*-ptm-active":
                        case "*unknown*-ptm-inactive":
                        case "*unknown*-stm-active":
                        case "*unknown*-stm-inactive":
                            statusDisplay.StatusText = "Not communicating";
                            statusDisplay.StatusColor = "black";
                            break;
                        case "green-ptm-active":
                        case "notenabled-ptm-active":
                            statusDisplay.StatusText = "Active";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "green-stm-inactive":
                            statusDisplay.StatusText = "Available";
                            statusDisplay.StatusColor = "green";
                            break;
                        case "gray-ptm-active":
                            statusDisplay.StatusText = "Active";
                            statusDisplay.StatusColor = "gray";
                            break;
                        case "notenabled-ptm-inactive":
                            statusDisplay.StatusText = "Available";
                            statusDisplay.StatusColor = "gray";
                            break;
                        case "gray-stm-inactive":
                            statusDisplay.StatusText = "Unavailable";
                            statusDisplay.StatusColor = "gray";
                            break;
                        case "yellow-ptm-inactive":
                            statusDisplay.StatusText = "Available";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "yellow-stm-active":
                            statusDisplay.StatusText = "Active";
                            statusDisplay.StatusColor = "yellow";
                            break;
                        case "orange-ptm-inactive":
                            statusDisplay.StatusText = "Unavailable";
                            statusDisplay.StatusColor = "orange";
                            break;
                        case "orange-stm-active":
                            statusDisplay.StatusText = "Active";
                            statusDisplay.StatusColor = "orange";
                            break;
                        case "blue-ptm-active":
                        case "blue-ptm-inactive":
                        case "blue-stm-active":
                        case "blue-stm-inactive":
                            statusDisplay.StatusText = "Failover in progress";
                            statusDisplay.StatusColor = "blue";
                            break;
                        case "red-ptm-active":
                        case "red-stm-active":
                            statusDisplay.StatusText = "Unavailable";
                            statusDisplay.StatusColor = "red";
                            break;
                        case "red-ptm-inactive":
                        case "red-stm-inactive":
                            statusDisplay.StatusText = "Available";
                            statusDisplay.StatusColor = "red";
                            break;
                    }
                    break;
                default:
                    break;
            }

            // If this is a printer then check to see if it is a child device
            if (statusType == "printer")
            {
                statusDisplay.IsChild = this.IsChildDevice(locationId, deviceName);
            }
            else
            {
                statusDisplay.IsChild = false;
            }

            if (statusType != "onlineordering" && statusType != "mobileapp")
            {
                // If prefered status is there then use that to set the status, otherwise use the normal status
                if (preferredStatus != null && preferredStatus.Length > 0)
                {
                    if (preferredStatus.ToLower() != "offline")
                    {
                        statusDisplay.IsEnabled = true;
                    }
                    else
                    {
                        statusDisplay.IsEnabled = false;
                    }
                }
                else
                {
                    if (deviceStatus.ToLower() != "offline")
                    {
                        statusDisplay.IsEnabled = true;
                    }
                    else
                    {
                        statusDisplay.IsEnabled = false;
                    }
                }
            }
            return statusDisplay;
        }


        public struct DeviceStatusDisplay
        {
            public string StatusText;
            public string AzureMyNextepStatus;
            public string AzureLicensingStatus;
            public string AzurePublic1Status;
            public string AzurePublic2Status;
            public string StatusColor;
            public bool IsChild;
            public bool IsEnabled;
        }

        public static void UpdateLocationStatusXML(string companyIdentifier, string locationIdentifier, string device, string statusType, string status)
        {
            string xmlData = GetLocationStatusXML(companyIdentifier, locationIdentifier);

            if (xmlData != string.Empty)
            {
                XmlDocument xDoc = new XmlDocument();

                xDoc.LoadXml(xmlData);

                XmlNodeList DeviceNodes = xDoc.DocumentElement.FirstChild.SelectNodes("/location/devices/device[@id='" + device + "']");
                XmlNode StatusNode;

                if (DeviceNodes != null)
                {
                    bool statusNodeFound = false;
                    foreach (XmlNode deviceNode in DeviceNodes)
                    {
                        StatusNode = deviceNode.SelectSingleNode("./status[@type='" + statusType + "']");

                        if (StatusNode != null)
                        {
                            statusNodeFound = true;
                            XmlAttribute attr = xDoc.CreateAttribute("preferred-status");
                            StatusNode.Attributes.Append(attr);
                            StatusNode.Attributes["preferred-status"].Value = status;
                            break;
                        }
                    }

                    if (!statusNodeFound)
                    {
                        Logger.Publish(NEXTEP.Log.LogLevel.Debug, "Could not find status node for the device.");
                    }
                }
                else
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Could not find the device node. Company: " + companyIdentifier + ", Location: " + locationIdentifier + ", pcid: " + device);
                }

                LocationStatus.Write(companyIdentifier, locationIdentifier, xDoc.OuterXml, false);
            }
        }

        public static string GetLocationStatusXML(string companyIdentifier, string locationIdentifier)
        {
            SqlConnection sqlConn = null;
            string transactionDBConnectionString =Common.API.Modules.GetSettingByCompanyIdentifier(companyIdentifier, "TransactionDatabase");

            try
            {
                sqlConn = new SqlConnection(transactionDBConnectionString);
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationStatusXML", prm);

                return ds.Tables[0].Rows[0]["LocationStatusXML"].ToString();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return string.Empty;
            }
            finally
            {
                if (sqlConn != null)
                {
                    sqlConn.Close();
                }
            }
        }
    }
}
