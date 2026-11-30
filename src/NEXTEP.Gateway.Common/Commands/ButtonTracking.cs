using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.Commands
{
    public class ButtonTracking : BaseCommand
    {
        public override void Parse()
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnectionByIdentifier(CompanyIdentifier);

            try
            {
                //find transaction database connection string
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 256);
                prm[0].Value = LocationIdentifier;
                prm[1] = new SqlParameter("@ButtonTrackingXml", SqlDbType.Xml);
                prm[1].Value = CommandXmlString;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "AddButtonTracking", prm);
            }
            catch (Exception ex)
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
