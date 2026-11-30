using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using System.IO;

namespace NEXTEP.Gateway.Common.API
{
    class DeviceActivityLog
    {

        private bool Insert(string companyID, Guid userID, Guid locationID, string device, int priorStatusID, int activityID)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyID);

            try
            {
                
                SqlParameter[] prm = new SqlParameter[7];
                prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[0].Value = userID;
                prm[1] = new SqlParameter("@Timestamp", SqlDbType.DateTime);
                prm[1].Value = System.DateTime.Now;
                prm[2] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[2].Value = locationID;
                prm[3] = new SqlParameter("@Device", SqlDbType.VarChar, 50);
                prm[3].Value = device;
                prm[4] = new SqlParameter("@PriorStatusId", SqlDbType.Int);
                prm[4].Value = priorStatusID;
                prm[5] = new SqlParameter("@ActivityId", SqlDbType.Int);
                prm[5].Value = activityID;
                prm[6] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[6].Direction = ParameterDirection.ReturnValue;


                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "DeviceActivityLog_Insert", prm);
                int ret = Convert.ToInt32(prm[6].Value);

                if (ret == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
