using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
    public class ProcessOfflineDevice : BaseCommand
    {
        public override void Parse()
        {
            string emailFrom = string.Empty;
            SqlConnection sqlConn = Database.GetTransDBSqlConnectionByIdentifier(CompanyIdentifier);

            try
            {
                //find transaction database connection string
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(Location.LocationId);
                prm[1] = new SqlParameter("@OfflineXml", SqlDbType.Xml);
                prm[1].Value = CommandXmlString;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "ProcessOfflineDevice", prm);
            }
            catch (SqlException ex)
            {
                Log.Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
