using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace NEXTEP.Gateway.Common.API
{
    public class OrderType
    {
        public NEXTEP.Common.Enumerations.NEXTEPOrderType OrderTypeId { get; set; }
        public string Description { get; set; }
        public string LocationDescription { get; set; }
        public string CustomerDescription { get; set; }
        public bool IsGeneric { get; set; }

        public static List<OrderType> GetAllGenericOrderTypes(string customerId, string locationId)
        {
            SqlConnection con = Utilities.Database.GetTransDBSqlConnection(customerId);
            List<OrderType> ret = new List<OrderType>();
            try 
	        {
                if (Modules.GetDataBaseType(customerId) == Modules.DataBaseType.Kiosk)
                {
                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                    prm[0].Value = new Guid(locationId);
                    DataSet ds = Utilities.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "OrderType_GetGenericOrderTypesByLocation", prm);
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        if (dr["Description"].ToString() != string.Empty)
                        {
                            OrderType ot = new OrderType();
                            ot.Description = dr["Description"].ToString();
                            ot.OrderTypeId = (NEXTEP.Common.Enumerations.NEXTEPOrderType)Convert.ToInt32(dr["OrderTypeId"]);
                            ret.Add(ot);
                        }
                    }
                }
            }
	        finally
	        {
                con.Close();
            }
            return ret;
        }
        public static List<OrderType> EditOrderTypesByLocation(string customerId, string locationId)
        {
            SqlConnection con = Utilities.Database.GetTransDBSqlConnection(customerId);
            List<OrderType> ret = new List<OrderType>();

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                DataSet ds = Utilities.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "OrderType_EditOrderTypesByLocation", prm);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    OrderType ot = new OrderType();
                    ot.CustomerDescription = dr["CustomerDescription"].ToString();
                    ot.LocationDescription = dr["LocationDescription"].ToString();
                    ot.OrderTypeId = (NEXTEP.Common.Enumerations.NEXTEPOrderType)Convert.ToInt32(dr["OrderTypeId"]);
                    ret.Add(ot);
                }
            }
            finally
            {
                con.Close();
            }
            return ret;
        }
        public static bool UpdateOrderTypesbyLocation(string customerId, string locationId, NEXTEP.Common.Enumerations.NEXTEPOrderType ordertypeId, string description)
        {
            bool updateSucceded = true;
            SqlConnection con = Utilities.Database.GetTransDBSqlConnection(customerId);

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                prm[1] = new SqlParameter("@OrderTypeId", SqlDbType.SmallInt);
                prm[1].Value = (int)ordertypeId;
                prm[2] = new SqlParameter("@Description", SqlDbType.VarChar, 32);
                prm[2].Value = description;

                int ret = Utilities.SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "OrderType_UpdateOrderTypesByLocation", prm);
                if (ret == 0)
                {
                    updateSucceded = false;
                }
            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
                updateSucceded = false;
            }
            finally
            {
                con.Close();
            }
            return updateSucceded;
        }
        public static bool DeleteAllGenericOrderTypesbyLocation(string customerId, string locationId)
        {
            bool deleteSucceded = true;
            SqlConnection con = Utilities.Database.GetTransDBSqlConnection(customerId);

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);

                int ret = Utilities.SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "OrderTypeLocation_DeleteAllGenericOrderTypesbyLocation", prm);
                if (ret == 0)
                {
                    deleteSucceded = false;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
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
