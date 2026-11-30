using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using Dapper;
using NEXTEP.Common.Cryptography;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class Database
    {
        private static string _Password = "";
        private static string _Username = "";

        static Database()
        {
            try
            {
                if (string.IsNullOrEmpty(_Password))
                {
                    _Password = Security.Decrypt(Properties.Settings.Default.mynexteppassword, EncryptionType.Enhanced);
                }

                if (string.IsNullOrEmpty(_Username))
                {
                    _Username = Properties.Settings.Default.mynextepusername;
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        public static SqlConnection GetConnectionForMyMenus(string companyId)
        {
            string menusMigrated = API.Modules.GetSettingByCompanyId(companyId, "IsMyMenusMigrated", "true");
            if (menusMigrated.ToLower() == "true")
            {
                return GetTransDBSqlConnection(companyId);
            }
            else
            {
                return GetMyNextepSqlConnection();
            }
        }

        public static string GetConnectionStringForMyMenus(string companyId)
        {
            string menusMigrated = API.Modules.GetSettingByCompanyId(companyId, "IsMyMenusMigrated", "true");
            if (menusMigrated.ToLower() == "true")
            {
                return GetTransDBConnectionString(companyId);
            }
            else
            {
                return GetMyNextepConnectionSring();
            }
        }

        /// <summary>
        /// retuns a connection to the mynextep database
        /// </summary>
        /// <returns></returns>
        public static SqlConnection GetMyNextepSqlConnection()
        {
            return new SqlConnection(GetMyNextepConnectionSring());
        }

        /// <summary>
        /// Gets the SQL connection instance to access the trancaction db of the given company.
        /// </summary>
        /// <param name="companyIdentifier">The 3 char string of the requested company.</param>
        public static SqlConnection GetTransDBSqlConnectionByIdentifier(string companyIdentifier)
        {
            API.Company comp = API.Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
            return new SqlConnection(GetTransDBConnectionString(comp.CompanyId));
        }

        /// <summary>
        /// Gets the SQL connection instance to access the trancaction db of the given company.
        /// </summary>
        /// <param name="companyId">The GUID string of the requested company.</param>
        public static SqlConnection GetTransDBSqlConnection(string companyId)
        {
            return new SqlConnection(GetTransDBConnectionString(companyId));
        }

        /// <summary>
        /// returns the mynextep database connection string
        /// </summary>
        /// <returns></returns>
        public static string GetMyNextepConnectionSring()
        {
            string sConnectionString = ConfigurationManager.ConnectionStrings["nexgateway"].ConnectionString;

            if (sConnectionString.Contains("{Username}"))
            {
                sConnectionString = sConnectionString.Replace("{Username}", _Username);
            }

            if (sConnectionString.Contains("{Password}"))
            {
                sConnectionString = sConnectionString.Replace("{Password}", _Password);
            }

            return sConnectionString;
        }

        /// <summary>
        /// Returns the connection string to access the transaction db of the given company.
        /// </summary>
        /// <param name="companyId">The GUID string of the requested company.</param>
        public static string GetTransDBConnectionString(string companyId)
        {
            return Common.API.Modules.GetSettingByCompanyId(companyId, "TransactionDatabase"); ;
        }

        /// <summary>
        /// Returns the connection string to access the transaction db of the given company.
        /// </summary>
        /// <param name="companyId">The 3 char identifier of the requested company.</param>
        public static string GetTransDBConnectionStringByIdentifier(string companyIdentifier)
        {
            API.Company comp = API.Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
            return GetTransDBConnectionString(comp.CompanyId);
        }

        public static System.Data.DataTable GetGenericTypeTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("UniqueId", typeof(Guid));
            dt.Columns.Add("Date", typeof(DateTime));
            dt.Columns.Add("BitState", typeof(bool));
            dt.Columns.Add("MoneyState", typeof(decimal));
            dt.Columns.Add("StringState", typeof(string));
            dt.Columns.Add("XmlState", typeof(string));
            return dt;
        }

        public static DataRow AddRowToGenericTypeTable(DataTable dt, int? id, Guid? uniqueId, DateTime? date, bool? bitState, decimal? moneyState, string stringState, string xmlState)
        {
            DataRow dr = dt.Rows.Add(new object[] { DBNull.Value, DBNull.Value, DBNull.Value, DBNull.Value, DBNull.Value, DBNull.Value, DBNull.Value });
            if (id != null) dr["Id"] = id.Value;
            if (uniqueId != null) dr["UniqueId"] = uniqueId.Value;
            if (date != null) dr["Date"] = date.Value;
            if (bitState != null) dr["BitState"] = bitState.Value;
            if (moneyState != null) dr["MoneyState"] = moneyState;
            if (stringState != null) dr["StringState"] = stringState;
            if (xmlState != null) dr["XmlState"] = xmlState;

            return dr;
        }


        /// <summary>
        /// wrapper to call a SQL stored proc and wire the results into an object (using Dapper)
        /// against a customer transaction db
        /// </summary>
        public static IEnumerable<T> QueryTransDb<T>(string companyId, string storedProcName, DynamicParameters param = null)
        {
            using (IDbConnection con = GetTransDBSqlConnection(companyId))
            {
                return Query<T>(con, storedProcName, param);
            }
        }

        /// <summary>
        /// wrapper to call a SQL stored proc and wire the results into an object (using Dapper)
        /// against the mynextep db
        /// </summary>
        public static IEnumerable<T> QueryMynextep<T>(string storedProcName, DynamicParameters param = null)
        {
            using (IDbConnection con = GetMyNextepSqlConnection())
            {
                return Query<T>(con, storedProcName, param);
            }
        }

        public static T QuerySingleMynextep<T>(string storedProcName, DynamicParameters param = null)
        {
            using (IDbConnection con = GetMyNextepSqlConnection())
            {
                return QuerySingle<T>(con, storedProcName, param);
            }
        }

        /// <summary>
        /// wrapper to call a SQL stored proc and wire the results into an object (using Dapper)
        /// </summary>
        public static T QuerySingle<T>(IDbConnection dbConnection, string storedProcName, DynamicParameters param = null)
        {
            return dbConnection.QuerySingle<T>(storedProcName, param, commandType: CommandType.StoredProcedure);

        }
        /// <summary>
        /// wrapper to call a SQL stored proc and wire the results into an object (using Dapper)
        /// </summary>
        public static IEnumerable<T> Query<T>(IDbConnection dbConnection, string storedProcName, DynamicParameters param = null)
        {
            return dbConnection.Query<T>(storedProcName, param, commandType: CommandType.StoredProcedure);
        }

        /// <summary>
        /// wrapper to cal a simple execute stored proc using Dapper
        /// </summary>
        public static int Execute(IDbConnection dbConnection, string storedProcName, DynamicParameters param = null)
        {
            return dbConnection.Execute(storedProcName, param, commandType: CommandType.StoredProcedure);
        }

        /// <summary>
        /// wrapper to cal a simple execute stored proc using Dapper 
        /// and executes it against the mynextep db
        /// </summary>
        public static int ExecuteMynextep(string storedProcName, DynamicParameters param = null)
        {
            using (IDbConnection con = GetMyNextepSqlConnection())
            {
                return Execute(con, storedProcName, param);
            }
        }
    }
}
