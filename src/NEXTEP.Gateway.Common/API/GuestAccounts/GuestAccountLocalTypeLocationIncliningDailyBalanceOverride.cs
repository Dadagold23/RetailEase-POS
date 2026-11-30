using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalTypeLocationIncliningDailyBalanceOverride
    {       
        public static DataTable Search(string companyCode, int localTypeId, string locationIdentifier)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[0].Value = localTypeId;
                prm[1] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 8);
                prm[1].Value = locationIdentifier;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalTypeLocationIncliningDailyBalanceOverride_Search", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
