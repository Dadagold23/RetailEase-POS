using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    class LocationXMLs
    {
        public static DataSet GetItemsDayparts(Company company, string locationId, List<string> itemsList)
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnection(company.CompanyId);
            DataSet ds = new DataSet();

            try
            {
                // table parameter representing dbo.PosidList
                DataTable itemsDT = new DataTable("PosidList");
                itemsDT.Columns.Add("posid", typeof(string));

                foreach (string item in itemsList)
                {
                    itemsDT.Rows.Add(item);
                }

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);

                prm[1] = new SqlParameter("@posids", SqlDbType.Structured);
                prm[1].Value = itemsDT;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "CalculateTotals_GetXMLs", prm);

                return ds;
            }
            catch
            {
                Logger.Publish(Log.LogLevel.Informational, $"LocationXMLs.GetItemsDayParts - Could not retrieve location XMLs");
            }
            finally
            {
                sqlConn.Close();
            }

            return ds;
        }
    }
}
