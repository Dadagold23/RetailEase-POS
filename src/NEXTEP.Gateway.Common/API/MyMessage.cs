using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Data;
using NEXTEP.Gateway;

namespace NEXTEP.Gateway.Common.API
{
    public class MyMessage
    {

            public static DataSet GetMyMessages(string userId)
       {
           SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
           DataSet ds = null;

           SqlParameter[] prm = new SqlParameter[1];
           prm[0] = new SqlParameter("@UserId", SqlDbType.VarChar);
           prm[0].Value = userId;
         
           try
           {
               ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Messages_getMyMessage", prm);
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

        public static DataSet GetMyArchivedMessages(string userId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;

            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@UserId", SqlDbType.VarChar);
            prm[0].Value = userId;

            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Messages_getMyArchivedMessages", prm);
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
        
        
       public static DataSet MarkArchivedMessages(string userId, string messageId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;

            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@UserId", SqlDbType.VarChar);
            prm[0].Value = userId;
            prm[1] = new SqlParameter("@MessageId", SqlDbType.VarChar);
            prm[1].Value = messageId;

            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Messages_setArchivedMessages", prm);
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
        public static DataSet MarkReadMessages(string userId, string messageId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;

            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@UserId", SqlDbType.VarChar);
            prm[0].Value = userId;
            prm[1] = new SqlParameter("@MessageId", SqlDbType.VarChar);
            prm[1].Value = messageId;

            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Messages_setReadMessages", prm);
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

        public static string GetMessageCount(string userId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();

            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@UserId", SqlDbType.VarChar);
            prm[0].Value = userId;

            prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
            prm[1].Direction = ParameterDirection.ReturnValue;
            try
            {
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Messages_getNewMessages", prm);

                return prm[1].Value.ToString();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();

            }
            return prm[1].Value.ToString();
        }
    }
}
