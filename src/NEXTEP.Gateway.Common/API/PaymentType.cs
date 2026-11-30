using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace NEXTEP.Gateway.Common.API
{
    public class PaymentType
    {
        public NEXTEP.Common.Enumerations.PaymentType PaymentTypeId { get; set; }
        public string Description { get; set; }
        public string LocationDescription { get; set; }
        public string CustomerDescription { get; set; }

        public bool IsGeneric { get; set; }

        public static List<PaymentType> GetAllGenericPaymentTypes(string customerId, string locationId)
        {
            SqlConnection con = Utilities.Database.GetTransDBSqlConnection(customerId);
            List<PaymentType> ret = new List<PaymentType>();
                
            try 
	        {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                DataSet ds = Utilities.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "PaymentType_GetGenericTendersByLocation", prm);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    PaymentType pt = new PaymentType();
                    pt.Description = dr["Description"].ToString();
                    pt.PaymentTypeId = (NEXTEP.Common.Enumerations.PaymentType)Convert.ToInt32(dr["PaymentTypeId"]);
                    ret.Add(pt);
                }
	        }
	        finally
	        {
                con.Close();
            }

            return ret;
        }

        public static List<PaymentType> EditTendersByLocation(string customerId, string locationId)
        {
            SqlConnection con = Utilities.Database.GetTransDBSqlConnection(customerId);
            List<PaymentType> ret = new List<PaymentType>();

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                DataSet ds = Utilities.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "PaymentType_EditTendersByLocation", prm);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    PaymentType pt = new PaymentType();
                    pt.CustomerDescription = dr["CustomerDescription"].ToString();
                    pt.LocationDescription = dr["LocationDescription"].ToString();
                    pt.PaymentTypeId = (NEXTEP.Common.Enumerations.PaymentType)Convert.ToInt32(dr["PaymentTypeId"]);
                    ret.Add(pt);
                }
            }
            finally
            {
                con.Close();
            }

            return ret;
        }

        public static bool UpdateTenderbyLocation(string customerId, string locationId, NEXTEP.Common.Enumerations.PaymentType paymentTypeId, string description)
        {
            bool updateSucceded = true;
            SqlConnection con = Utilities.Database.GetTransDBSqlConnection(customerId);

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                prm[1] = new SqlParameter("@PaymentTypeId", SqlDbType.SmallInt);
                prm[1].Value = (int)paymentTypeId;
                prm[2] = new SqlParameter("@Description", SqlDbType.VarChar, 32);
                prm[2].Value = description;

                int ret = Utilities.SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "PaymentType_UpdateTendersByLocation", prm);
                if (ret == 0)
                {
                    updateSucceded = false;
                }
            }
            catch(Exception ex)
            {
                Common.API.Logger.Publish(ex);
                updateSucceded = false;
            }

            finally
            {
                con.Close();
            }

            return updateSucceded;
        }

        public static bool DeleteAllGenericTendersbyLocation(string customerId, string locationId)
        {
            bool deleteSucceded = true;
            SqlConnection con = Utilities.Database.GetTransDBSqlConnection(customerId);

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);

                int ret = Utilities.SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "PaymentType_DeleteAllGenericTendersbyLocation", prm);
                if (ret == 0)
                {
                    deleteSucceded = false;
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                deleteSucceded = false;
            }

            finally
            {
                con.Close();
            }

            return deleteSucceded;
        }
    }
}
