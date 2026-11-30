using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.OrderProcess
{
    /// <summary>
    /// some very simple helper methods for dealing with sql calls
    /// </summary>
    internal class SQLUtility
    {

        internal static int ExecuteNonQuery(SqlCommand cmd)
        {
            cmd.CommandTimeout = 0;
            return cmd.ExecuteNonQuery();
        }

        internal static System.Data.DataTable ExecuteDataTable(SqlConnection connection, SqlCommand cmd)
        {   
            try
            {
                System.Data.DataTable dt = new DataTable();
                connection.Open();
                cmd.Connection = connection;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
                return dt;
            }
            finally
            {
                if (connection != null)
                {
                    connection.Close();
                }
            }
        }

        internal static bool? ReadBool(DataRow dr, string column)
        {
            if (dr[column] == DBNull.Value)
            {
                return null;
            }
            else
            {
                return bool.Parse(dr[column].ToString());
            }
        }

        internal static int? ReadInt(DataRow dr, string column)
        {
            if (dr[column] == DBNull.Value)
            {
                return null;
            }
            else
            {
                return int.Parse(dr[column].ToString());
            }
        }


        internal static decimal? ReadDecimal(DataRow dr, string column)
        {
            if (dr[column] == DBNull.Value)
            {
                return null;
            }
            else
            {
                return decimal.Parse(dr[column].ToString());
            }
        }

        internal static string ReadString(DataRow dr, string column)
        {
            if (dr[column] == DBNull.Value)
            {
                return null;
            }
            else
            {
                return dr[column].ToString();
            }
        }

        internal static Guid ReadGuid(DataRow dr, string column)
        {
            if (dr[column] == DBNull.Value)
            {
                return Guid.Empty;
            }
            else
            {
                return new Guid(dr[column].ToString());
            }
        }


    }
}
