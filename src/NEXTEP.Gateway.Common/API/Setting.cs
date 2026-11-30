using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API
{
    public class Setting
    {

        public enum SettingType
        {
            /// <summary>
            /// The first day of the work week, used by the employee schedule when figuring out totals for a work week. if not set then the work week starts on monday
            /// This setting returns a DayOfWeek enum string (e.g., Sunday, Monday, Tuesday, etc)
            /// </summary>
            FirstDayOfWorkWeek = 0
        }

        /// <summary>
        /// retuns a setting for a location. will return null if the setting doesn't exist
        /// </summary>
        public static string GetSetting(Locations loc, SettingType setting)
        {
            return Setting.GetSetting(loc, setting, null);
        }

        /// <summary>
        /// retuns a setting for a location. will return the defaultValue if the setting doesn't exist
        /// </summary>
        public static string GetSetting(Locations loc, SettingType setting, string defaultValue)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(loc.CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[0].Value = loc.LocationIdentifier;
                prm[1] = new SqlParameter("@Setting", SqlDbType.Int);
                prm[1].Value = (int)setting;

                DataSet ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Setting_GetSetting", prm);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    return ds.Tables[0].Rows[0]["Value"].ToString();
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return defaultValue;
        }

    }
}
