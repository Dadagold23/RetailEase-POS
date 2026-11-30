using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Log;

namespace NEXTEP.Gateway.Common.Commands
{
    class RunEndOfDay : BaseCommand
    {
        public override void Parse()
        {
            SqlConnection con = Database.GetTransDBSqlConnection(Company.CompanyId);

            try
            {
                SqlParameter[] prm;

                DateTime calculatedDay = DateTime.Parse(CommandXml.DocumentElement.GetAttribute("daytorun").ToString());

                prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(Location.LocationId);

                prm[1] = new SqlParameter("@processedday", SqlDbType.DateTime);
                prm[1].Value = calculatedDay;

                SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "ZCounter_AddCalculatedDay", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
