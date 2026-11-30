using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Common.Cryptography;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// 
    /// </summary>
    public class Modules : IDisposable
    {
        private static string _Password = "";

        private bool disposed = false;

        private string _ModuleId;
        public string ModuleId
        {
            get { return _ModuleId; }
            set { _ModuleId = value; }
        }

        private string _CompanyId;
        public string CompanyId
        {
            get { return _CompanyId; }
            set { _CompanyId = value; }
        }

        private string _Name;
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        private string _Setting;
        public string Setting
        {
            get { return _Setting; }
            set { _Setting = value; }
        }

        private bool _CanBeDeleted;
        public bool CanBeDeleted
        {
            get { return _CanBeDeleted; }
            set { _CanBeDeleted = value; }
        }


        public Modules()
        {
        }

        public Modules(string moduleId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds = new DataSet();

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@ModuleId", SqlDbType.VarChar, 128);
                prm[0].Value = moduleId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Modules_GetModuleByModuleId", prm);
                DataRow dr = ds.Tables[0].Rows[0];

                this._ModuleId = dr["ModuleId"].ToString();
                this._CompanyId = dr["CompanyId"].ToString();
                this._Name = dr["Name"].ToString();
                this._Setting = dr["Setting"].ToString();
                this._CanBeDeleted = String.IsNullOrEmpty(dr["CanBeDeleted"].ToString()) ? true : dr["CanBeDeleted"].ToString().ToLower() == "false" ? false : true;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        static Modules()
        {
            try
            {
                if (string.IsNullOrEmpty(_Password))
                {
                    _Password = Security.Decrypt(Properties.Settings.Default.transdbpassword, EncryptionType.Enhanced);
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        public int Create()
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[7];
                prm[0] = new SqlParameter("@ModuleId", SqlDbType.VarChar, 256);
                prm[0].Direction = ParameterDirection.InputOutput;
                prm[0].Value = this._ModuleId;
                prm[1] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
                prm[1].Value = this._CompanyId;
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[2].Value = this._Name;
                prm[3] = new SqlParameter("@Setting", SqlDbType.VarChar, 2048);
                prm[3].Value = this._Setting;
                prm[4] = new SqlParameter("@CanBeDeleted", SqlDbType.Bit);
                prm[4].Value = this._CanBeDeleted;
                prm[5] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[5].Direction = ParameterDirection.ReturnValue;
                prm[6] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[6].Value = Users.GetCurrentLoggedInUserId();

                // Make empty parameters dbnull.
                SqlHelper.NullifyEmptyParameters(prm);

                // Execute stored procedure.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Modules_CreateModule", prm);

                return 0;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return 1;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public int Update()
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[7];
                prm[0] = new SqlParameter("@ModuleId", SqlDbType.VarChar, 256);
                prm[0].Value = this._ModuleId;
                prm[1] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
                prm[1].Value = this._CompanyId;
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[2].Value = this._Name;
                prm[3] = new SqlParameter("@Setting", SqlDbType.VarChar, 2048);
                prm[3].Value = this._Setting;
                prm[4] = new SqlParameter("@CanBeDeleted", SqlDbType.Bit);
                prm[4].Value = this._CanBeDeleted == false ? 0 : 1;
                prm[5] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[5].Direction = ParameterDirection.ReturnValue;
                prm[6] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[6].Value = Users.GetCurrentLoggedInUserId();

                // Make empty parameters dbnull.
                SqlHelper.NullifyEmptyParameters(prm);

                // Execute stored procedure.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Modules_UpdateModule", prm);

                // Whack setting from cache.
                Common.API.Modules.RefreshCache(_CompanyId, _Name);

                return 0;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return 1;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public bool Delete()
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@ModuleId", SqlDbType.VarChar, 256);
                prm[0].Value = this._ModuleId;

                // Make empty parameters dbnull.
                SqlHelper.NullifyEmptyParameters(prm);

                // Execute stored procedure.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Modules_DeleteModule", prm);

                // Whack setting from cache.
                Common.API.Modules.RefreshCache(_CompanyId, _Name);

                return true;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }


        #region Static Methods

        private static Dictionary<string, string> _moduleSettingByCompanyId = new Dictionary<string, string>();

        public static void RefreshCache(string companyId, string settingName)
        {
            lock (_moduleSettingByCompanyId)
            {
                if (_moduleSettingByCompanyId.ContainsKey(companyId + settingName))
                {
                    _moduleSettingByCompanyId.Remove(companyId + settingName);
                }
            }
        }


        public enum DataBaseType
        {
            Kiosk = 0,
            Deli = 1,
            Hotel = 2
        }

        /// <summary>
        /// Returns the database type for the passed in companyId (this string needs to be a guid).
        /// </summary>
        public static DataBaseType GetDataBaseType(string companyId)
        {
            string databaseType = Modules.GetSettingByCompanyId(companyId, "DatabaseType", "0");
            if (databaseType == "1")
            {
                return DataBaseType.Deli;
            }
            else if (databaseType == "2")
            {
                return DataBaseType.Hotel;
            }
            else
            {
                // Right now kiosk (self order) is always the default.
                return DataBaseType.Kiosk;
            }
        }

        /// <summary>
        /// Returns the database type for the passed in companyIdentifier (3 characters code).
        /// </summary>
        public static DataBaseType GetDataBaseTypeByCompanyIdentifier(string companyIdentifier)
        {
            string databaseType = Modules.GetSettingByCompanyIdentifier(companyIdentifier, "DatabaseType");
            if (databaseType == "1")
            {
                return DataBaseType.Deli;
            }
            else
            {
                return DataBaseType.Kiosk;
            }
        }

        /// <summary>
        /// Returns the item price precision for the passed in companyIdentifier (3 characters code).
        /// Default value is 2
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        public static int GetPricePrecision(string companyId)
        {
            string price = Modules.GetSettingByCompanyId(companyId, "PricePrecision", "2");
            int returnPrice;
            if (int.TryParse(price, out returnPrice))
            {
                return returnPrice;
            }
            else
            {
                return 2;
            }
        }

        /// <summary>
        /// Returns true if a company is able to add/delete item at a location level when corporate item are in use. default is true
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        public static bool AllowLocationItemAdds(string companyId)
        {
            string valueString = Modules.GetSettingByCompanyId(companyId, "AllowLocationItemAdds", "true");
            bool returnVal = true;
            if (bool.TryParse(valueString, out returnVal))
            {
                return returnVal;
            }
            else
            {
                return false;
            }

        }
        /// <summary>
        /// Returns the value of the requested settingName for the given company Identifier (i.e. NEX or OTG, etc).
        /// </summary>
        /// <param name="companyIdentifier">3 digit company identifier</param>
        /// <param name="settingName">the requested setting</param>
        /// <returns>String.Empty if the setting wasn't found, else the setting value</returns>
        public static string GetSettingByCompanyIdentifier(string companyIdentifier, string settingName, string defaultValue)
        {
            return GetSettingByCompanyId(Company.GetCompanyFromCompanyIdentifier(companyIdentifier).CompanyId, settingName, defaultValue);
        }

        /// <summary>
        /// Returns the value of the requested settingName for the given company Identifier (i.e. NEX or OTG, etc).
        /// </summary>
        /// <param name="companyIdentifier">3 characters company identifier</param>
        /// <param name="settingName">the requested setting</param>
        /// <returns>String.Empty if the setting wasn't found, else the setting value</returns>
        public static string GetSettingByCompanyIdentifier(string companyIdentifier, string settingName)
        {
            return GetSettingByCompanyIdentifier(companyIdentifier, settingName, string.Empty);
        }

        /// <summary>
        /// Returns the value of the requested settingName for the given companyId (the GUID).
        /// </summary>
        /// <param name="companyIdentifier">the company id GUID</param>
        /// <param name="settingName">the requested setting</param>
        /// <returns>defaultValue if the setting wasn't found, else the setting value</returns>
        public static string GetSettingByCompanyId(string companyId, string settingName, string defaultValue)
        {
            string setting;
            string sUserName = "";

            _moduleSettingByCompanyId.TryGetValue(companyId + settingName, out setting);

            if (setting == null)
            {
                SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
                DataSet ds;

                try
                {
                    SqlParameter[] prm = new SqlParameter[2];
                    prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 128);
                    prm[0].Value = companyId;
                    prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 128);
                    prm[1].Value = settingName;

                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Modules_GetModuleByName", prm);
                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        DataRow dr = ds.Tables[0].Rows[0];
                        setting = dr["Setting"].ToString();
                    }
                    else
                    {
                        Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, "No setting value found for Company: " + companyId + ", Setting: " + settingName);
                        setting = defaultValue;
                    }

                    if (settingName == "TransactionDatabase")
                    {
                        sUserName = Properties.Settings.Default.transdbusername;

                        if (setting.Contains("{Username}"))
                        {
                            setting = setting.Replace("{Username}", sUserName);
                        }

                        if (setting.Contains("{Password}"))
                        {
                            setting = setting.Replace("{Password}", _Password);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Common.API.Logger.Publish(ex);
                    setting = defaultValue;
                }
                finally
                {
                    sqlConn.Close();
                }

                lock (_moduleSettingByCompanyId)
                {
                    if (!_moduleSettingByCompanyId.ContainsKey(companyId + settingName))
                    {
                        _moduleSettingByCompanyId.Add(companyId + settingName, setting);
                    }
                }
            }

            return setting;
        }

        /// <summary>
        /// Returns the value of the requested settingName for the given companyId (the GUID).
        /// </summary>
        /// <param name="companyIdentifier">the company id GUID</param>
        /// <param name="settingName">the requested setting</param>
        /// <returns>String.Empty if the setting wasn't found, else the setting value</returns>
        public static string GetSettingByCompanyId(string companyId, string settingName)
        {
            return GetSettingByCompanyId(companyId, settingName, String.Empty);
        }

        public static void ClearCache()
        {
            lock (_moduleSettingByCompanyId)
            {
                Logger.Publish(Log.LogLevel.Informational, "Modules - clearing module cache");
                //remove all! and rebuild it
                _moduleSettingByCompanyId.Clear();
            }
        }

        #endregion

        #region \\\\\ Dispose \\\\\
        public void Dispose()
        {
            // dispose of the managed and unmanaged resources
            Dispose(true);

            // tell the GC that the Finalize process no longer needs
            // to be run for this object.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposeManagedResources)
        {
            // process only if mananged and unmanaged resources have
            // not been disposed of.
            if (!this.disposed)
            {
                if (disposeManagedResources)
                {
                    _CompanyId = null;
                    _ModuleId = null;
                    _Name = null;
                    _Setting = null;
                }
                // dispose unmanaged resources
                disposed = true;
            }
            else
            {
                // do nothing
            }
        }
        #endregion
    }
}
