using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Configuration;
using System.Xml;
using System.Xml.Linq;
using System.Web;
using System.Linq;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Utilities;
using System.IO;
using NEXTEP.Gateway.OrderProcess;
using NEXTEP.Log;

namespace NEXTEP.Gateway.Common.API
{
    public class PromotionManagement
    {
        public PromotionManagement()
        {

        }

        /// <summary>
        /// returns all the coupon definitions generated for this revenue center
        /// </summary>
        public static DataSet GetCouponDefinitionsForRevenueCenter(NEXTEP.Gateway.Common.API.Locations location)
        {
            {
                SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(location.CompanyId);
                DataSet ds = null;

                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@locationId", SqlDbType.VarChar);
                prm[0].Value = location.LocationId;
                try
                {
                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Coupons_GetDefinitions", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    sqlConn.Close();
                }

                return ds;
            }
        }

        /// <summary>
        /// returns all the coupon types available for this company
        /// </summary>
        public static DataSet GetCouponTypes(NEXTEP.Gateway.Common.API.Locations location)
        {
            {
                SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(location.CompanyId);
                DataSet ds = null;

                try
                {
                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Coupons_GetTypes", null);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    sqlConn.Close();
                }

                return ds;
            }
        }

        /// <summary>
        /// return coupon definition by CouponDefId
        /// </summary>
        public static DataSet GetCouponDefinitionById(NEXTEP.Gateway.Common.API.Locations location, int couponDefId)
        {
            {
                SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(location.CompanyId);
                DataSet ds = null;

                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@couponDefId", SqlDbType.Int);
                prm[0].Value = couponDefId;

                try
                {
                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Coupons_GetCouponDefById", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    sqlConn.Close();
                }

                return ds;
            }
        }

        /// <summary>
        /// Save the new coupon definition to the database
        /// </summary>
        public static void SaveCouponDefinition(string name, int type, int count, decimal amount, DateTime expiration, NEXTEP.Gateway.Common.API.Locations location, string userId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(location.CompanyId);
            Logger.Publish(NEXTEP.Log.LogLevel.Informational, "PromotionManagement.SaveCouponDefinition has been called for revenue center " + location.LocationId);
            try
            {
                SqlParameter[] prm = new SqlParameter[7];
                prm[0] = new SqlParameter("@name", SqlDbType.VarChar);
                prm[0].Value = name;
                prm[1] = new SqlParameter("@type", SqlDbType.Int);
                prm[1].Value = type;
                prm[2] = new SqlParameter("@count", SqlDbType.Int);
                prm[2].Value = count;
                prm[3] = new SqlParameter("@amount", SqlDbType.Decimal);
                prm[3].Value = amount;
                prm[4] = new SqlParameter("@expiration", SqlDbType.DateTime);
                prm[4].Value = expiration;
                prm[5] = new SqlParameter("@locationid", SqlDbType.UniqueIdentifier);
                prm[5].Value = new Guid(location.LocationId);
                prm[6] = new SqlParameter("@userid", SqlDbType.UniqueIdentifier);
                prm[6].Value = new Guid(userId);

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Coupons_SaveCouponDefinition", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// returns all the coupon types available for this revenue center
        /// </summary>
        public static DataSet GetCouponsForRevenueCenter(NEXTEP.Gateway.Common.API.Locations location, int couponDefId)
        {
            {
                SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(location.CompanyId);
                DataSet ds = null;

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@locationId", SqlDbType.VarChar);
                prm[0].Value = location.LocationId;
                prm[1] = new SqlParameter("@couponDefId", SqlDbType.Int);
                prm[1].Value = couponDefId;
                try
                {
                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Coupons_GetCoupons", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    sqlConn.Close();
                }

                return ds;
            }
        }

        /// <summary>
        /// Voids the coupons associated withe the couponDefId for this revenue center
        /// </summary>
        public static void VoidCoupons(NEXTEP.Gateway.Common.API.Locations location, int couponDefId)
        {
            {
                SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(location.CompanyId);
                Logger.Publish(NEXTEP.Log.LogLevel.Informational, "PromotionManagement.VoidCoupons has been called for company " + location.CompanyId + " | CouponDefId: " + couponDefId);

                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@couponDefId", SqlDbType.Int);
                prm[0].Value = couponDefId;
                try
                {
                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Coupons_VoidCoupons", prm);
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
        }

        /// <summary>
        /// returns the coupon history by revenue center and definition id
        /// </summary>
        public static DataSet GetCouponHistory(NEXTEP.Gateway.Common.API.Locations location, int couponDefId)
        {
            {
                SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(location.CompanyId);
                DataSet ds = null;

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@locationId", SqlDbType.VarChar);
                prm[0].Value = location.LocationId;
                prm[1] = new SqlParameter("@couponDefId", SqlDbType.Int);
                prm[1].Value = couponDefId;
                try
                {
                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Coupons_GetCouponHistory", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    sqlConn.Close();
                }

                return ds;
            }
        }
    }
}
