using System;
using System.Data;
using NEXTEP.Gateway.Common.Utilities;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API
{
    public class LocationSalesTax
    {
        /// <summary>
        /// Returns sales tax info by location
        /// </summary>
        /// <returns></returns>
        public static DataSet GetLocationSalesTax(string companyId, string locationId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetTransDBConnectionString(companyId));
            DataSet ds;
            try
            {

                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationSalesTax_GetLocationSalesTax", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void SaveLocationSalesTax(string companyId, string locationId, string salesTaxEnum, string salesTaxName)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetTransDBConnectionString(companyId));
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                prm[1] = new SqlParameter("@SalesTaxEnum", SqlDbType.Int);
                prm[1].Value = Convert.ToInt16(salesTaxEnum);
                prm[2] = new SqlParameter("@SalesTaxName", SqlDbType.VarChar);
                prm[2].Value = salesTaxName;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationSalesTax_SaveLocationSalesTax", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
