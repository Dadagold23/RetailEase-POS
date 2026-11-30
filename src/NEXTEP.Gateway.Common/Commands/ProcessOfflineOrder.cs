using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Common.Commands
{
    class ProcessOfflineOrder : BaseCommand
    {
        public override void Parse()
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnectionByIdentifier(CompanyIdentifier);

            try
            {
                // Log the XML that we are sending to the database
                Logger.Publish(Log.LogLevel.Informational, CommandXmlString.ToString());

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(Location.LocationId);
                prm[1] = new SqlParameter("@OfflineXml", SqlDbType.Xml);
                prm[1].Value = CommandXmlString;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "OfflineOrder_Create", prm);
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
