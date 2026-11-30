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
    public class UpdateOrderMaster : BaseCommand
    {
        public override void Parse()
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnectionByIdentifier(CompanyIdentifier);

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@OrderXML", SqlDbType.Xml);
                prm[0].Value = CommandXmlString;
                prm[1] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "UpdateOrderMaster", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
