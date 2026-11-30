using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
    class RoamingOrderStatus : BaseCommand
	{
		public override void Parse()
		{
			// call db sproc with return result table
			try
			{
                
				string roamingOrderIds = base.CommandXml.DocumentElement.GetAttribute("orderids");
				
                using (SqlConnection conn = Database.GetTransDBSqlConnection(base.Company.CompanyId))
                using (SqlCommand command = new SqlCommand("Orders_Roaming_Check", conn))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    
                    SqlParameter[] prm = new SqlParameter[1];                 
                    prm[0] = new SqlParameter("@OrderIds", SqlDbType.NVarChar);               
                    prm[0].Value = roamingOrderIds;
                   
                    DataSet ds = new DataSet();
                    ds = SqlHelper.ExecuteDataset(conn, command.CommandType, command.CommandText, prm);

                    base.ResultsWriter.WriteStartElement("ROAMINGORDERSTATUSRESPONSE");
                    base.ResultsWriter.WriteAttributeString("count", ds.Tables[0].Rows.Count.ToString());
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow row in ds.Tables[0].Rows)
                        {
                            base.ResultsWriter.WriteStartElement("ROAMINGORDER");
                            base.ResultsWriter.WriteAttributeString("orderid",row["orderid"].ToString());
                            base.ResultsWriter.WriteEndElement();
                        }                     
                    }
                    base.ResultsWriter.WriteEndElement();
                }

            }
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}
	}
}
