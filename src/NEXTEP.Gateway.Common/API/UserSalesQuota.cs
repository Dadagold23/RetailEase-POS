using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API
{
    public class UserSalesQuota
    {
        public int UserSalesQuotaId { get; set; }
        public Guid UserId { get; set; }
        public int Year{ get; set; }
        public decimal January { get; set; }
        public decimal February { get; set; }
        public decimal March { get; set; }
        public decimal April{ get; set; }
        public decimal May { get; set; }
        public decimal June{ get; set; }
        public decimal July{ get; set; }
        public decimal August{ get; set; }
        public decimal September { get; set; }
        public decimal October { get; set; }
        public decimal November { get; set; }
        public decimal December{ get; set; }

        public decimal TotalQuota()
        {
            return January + February + March + April + May + June + July + August + September + October + November + December;
        }

        public static UserSalesQuota GetById(int userSalesQuotaId)
        {
            Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
            paramList.Add("UserSalesQuotaId", userSalesQuotaId, DbType.Int32, ParameterDirection.Input);
            UserSalesQuota usq = Utilities.Database.QueryMynextep<UserSalesQuota>("UserSalesQuota_Get", paramList).FirstOrDefault();
            return usq;
        }

        
        public static void Delete(int userSalesQuotaId)
        {
            Dapper.DynamicParameters param = new Dapper.DynamicParameters();
            param.Add("UserSalesQuotaId", userSalesQuotaId, DbType.Int32, ParameterDirection.Input);
            Utilities.Database.ExecuteMynextep("UserSalesQuota_Delete", param);
        }

        public static DataTable GetQuotas(Guid userId, int? year)
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;
            DataTable dt = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[0].Value = userId;
                prm[1] = new SqlParameter("@Year", SqlDbType.Int);
                if (year != null)
                {
                    prm[1].Value = year;
                }

                ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "UserSalesQuota_Search", prm);
                if (ds != null)
                {
                    dt = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return dt;
        }

        public enum DateRangeType
        {
            Year = 0,
            Quarter = 1,
            Month = 2
        }

        public static DataTable GetQuotaDashboardData(DateRangeType dateType, int dateValue, int year)
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;
            DataTable dt = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@DateType", SqlDbType.Int);
                prm[0].Value = (int)dateType;
                prm[1] = new SqlParameter("@DateValue", SqlDbType.Int);
                prm[1].Value = dateValue;
                prm[2] = new SqlParameter("@Year", SqlDbType.Int);
                prm[2].Value = year;

                ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "UserSalesQuota_AdminDashboard", prm);
                if (ds != null)
                {
                    dt = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return dt;
        }

        public static DataTable GetQuotaDashboardDataDetails(DateRangeType dateType, int dateValue, int year, Guid? userId, string vertical)
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;
            DataTable dt = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@DateType", SqlDbType.Int);
                prm[0].Value = (int)dateType;
                prm[1] = new SqlParameter("@DateValue", SqlDbType.Int);
                prm[1].Value = dateValue;
                prm[2] = new SqlParameter("@Year", SqlDbType.Int);
                prm[2].Value = year;
                prm[3] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                if (userId != null)
                {
                    prm[3].Value = userId;
                }
                prm[4] = new SqlParameter("@Vertical", SqlDbType.VarChar, 50);
                if (!string.IsNullOrEmpty(vertical))
                {
                    prm[4].Value = vertical;
                }

                ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "UserSalesQuota_AdminDashboardDetails", prm);
                if (ds != null)
                {
                    dt = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return dt;
        }


        public static DataTable GetVerticalDashboardData(DateRangeType dateType, int dateValue, int year)
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;
            DataTable dt = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@DateType", SqlDbType.Int);
                prm[0].Value = (int)dateType;
                prm[1] = new SqlParameter("@DateValue", SqlDbType.Int);
                prm[1].Value = dateValue;
                prm[2] = new SqlParameter("@Year", SqlDbType.Int);
                prm[2].Value = year;

                ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "UserSalesQuota_AdminDashboardVerticals", prm);
                if (ds != null)
                {
                    dt = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return dt;
        }



        public void Save()
        {
            bool insert = UserSalesQuotaId <= 0;

            Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
            if (insert)
            {
                paramList.Add("UserSalesQuotaId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                paramList.Add("UserId", UserId, DbType.Guid, ParameterDirection.Input);
                paramList.Add("Year", Year, DbType.Int32, ParameterDirection.Input);
            }
            else
            {
                paramList.Add("UserSalesQuotaId", UserSalesQuotaId, DbType.Int32, ParameterDirection.Input);
            }

            paramList.Add("January", January, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("February", February, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("March", March, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("April", April, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("May", May, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("June", June, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("July", July, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("August", August, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("September", September, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("October", October, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("November", November, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("December", December, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("LastChangedUserId", Users.GetCurrentLoggedInUserId(), DbType.Guid, ParameterDirection.Input);

            int ret;
            if (insert)
            {
                ret = Utilities.Database.ExecuteMynextep("UserSalesQuota_Insert", paramList);
                UserSalesQuotaId = paramList.Get<Int32>("UserSalesQuotaId");
            }
            else
            {
                ret = Utilities.Database.ExecuteMynextep("UserSalesQuota_Update", paramList);
            }
        }
    }
}