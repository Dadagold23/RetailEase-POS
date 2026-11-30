using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.Commands
{
    public class AddLogBookEntry : BaseCommand
    {
        public override void Parse() //wtf is this class doing that ProcessLogBook.cs isn't?  Is RB trying to call this one if support is not needed?
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnectionByIdentifier(CompanyIdentifier);

            try
            {
                //find transaction database connection string
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 256);
                prm[0].Value = LocationIdentifier;
                prm[1] = new SqlParameter("@MYXMLPARAM", SqlDbType.Xml);
                prm[1].Value = CommandXmlString;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InsertLogbookEntry", prm);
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
