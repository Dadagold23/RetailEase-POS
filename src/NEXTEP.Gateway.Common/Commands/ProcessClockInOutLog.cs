using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using NEXTEP.Gateway.Common.Utilities;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.Commands
{
    public class ProcessClockInOutLog : BaseCommand
    {
        public override void Parse()
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnectionByIdentifier(CompanyIdentifier);

            try
            {
                //find transaction database connection string
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 256);
                prm[0].Value = LocationIdentifier;
                prm[1] = new SqlParameter("@ClockInOutLogXml", SqlDbType.Xml);
                prm[1].Value = CommandXmlString;
                prm[2] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prm[2].Direction = ParameterDirection.ReturnValue;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "ProcessClockInOutLogs", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
