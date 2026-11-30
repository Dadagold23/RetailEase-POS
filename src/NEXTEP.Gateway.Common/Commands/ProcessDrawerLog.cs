using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Common.Commands
{
    public class ProcessDrawerLog : BaseCommand
    {
        public override void Parse()
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnectionByIdentifier(CompanyIdentifier);

            try
            {
                // Log the XML that we are sending to the database
                Logger.Publish(Log.LogLevel.Informational, CommandXmlString.ToString());

                //find transaction database connection string
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 256);
                prm[0].Value = LocationIdentifier;
                prm[1] = new SqlParameter("@DrawerAssignmentLogXml", SqlDbType.Xml);
                prm[1].Value = CommandXmlString;
                prm[2] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prm[2].Direction = ParameterDirection.ReturnValue;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "ProcessDrawerLogs", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

    }
}
