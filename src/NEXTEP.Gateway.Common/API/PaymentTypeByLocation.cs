using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API
{
    public class PaymentTypeByLocation
    {
        public NEXTEP.Common.Enumerations.PaymentType PaymentTypeId { get; set; }
        public string CustomerDescription { get; set; }
        public string LocationDescription { get; set; }

        public static List<PaymentTypeByLocation> GetAllPaymentTypes(string customerId, string locationId)
        {
            SqlConnection con = Utilities.Database.GetTransDBSqlConnection(customerId);
            List<PaymentTypeByLocation> ret = new List<PaymentTypeByLocation>();

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                DataSet ds = Utilities.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "PaymentType_GetTendersByLocation", prm);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    PaymentTypeByLocation ptbl = new PaymentTypeByLocation();
                    ptbl.CustomerDescription = dr["CustomerDescription"].ToString();
                    ptbl.LocationDescription = dr["LocationDescription"].ToString();
                    ptbl.PaymentTypeId = (NEXTEP.Common.Enumerations.PaymentType)Convert.ToInt32(dr["PaymentTypeId"]);
                    ret.Add(ptbl);
                }
            }
            finally
            {
                con.Close();
            }

            return ret;
        }
    }
}
