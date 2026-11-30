using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API
{
    public class LockingUnlockRequest
    {
        public Guid LockingId { get; set; }
        public string UnlockRequestUser { get; set; }

        public static bool AddUnlockRequest(Guid lockingId, string unlockUser, out string unlockedUser)
        {
            var result = false;
            string connectionString = Database.GetMyNextepConnectionSring();
            SqlConnection sqlConn = new SqlConnection(connectionString);

            try
            {
                var prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LockingId", SqlDbType.UniqueIdentifier);
                prm[0].Value = lockingId;

                prm[1] = new SqlParameter("@UnlockRequestUser", SqlDbType.NVarChar);
                prm[1].Value = unlockUser;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LockingUnlockRequest_Create", prm);

                unlockedUser = null;
                result = true;
            }
            catch (Exception ex)
            {
                result = false;

                var prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LockingId", SqlDbType.UniqueIdentifier);
                prm[0].Value = lockingId;

                unlockedUser = (string)SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "LockingUnlockRequest_Get", prm);
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static void DeleteUnlockRequest(Guid lockingId)
        {
            var connectionString = Database.GetMyNextepConnectionSring();
            var sqlConn = new SqlConnection(connectionString);
            try
            {
                var prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LockingId", SqlDbType.UniqueIdentifier);
                prm[0].Value = lockingId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LockingUnlockRequest_Delete", prm);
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
}
