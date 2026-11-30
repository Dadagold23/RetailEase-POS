using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NEXTEP.Common.Enumerations;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.Commands
{
    /// <summary>
    /// this class can be queried by the local POP server in order to get the most recent database values
    /// for example, a POP server may request the most recent orderid and ordernumber since it may not know them do to file corruption
    /// </summary>
    public class RequestTransactionTypeSummary : BaseCommand
    {
        public override void Parse()
        {

            base.ResultsWriter.WriteStartElement("TRANSSUMMARY");

            TransactionTypes type;
            if (Enum.TryParse<TransactionTypes>(CommandXml.DocumentElement.GetAttribute("type"), out type))
            {
                switch (type)
                {
                    case TransactionTypes.Orders:
                        GetOrderSummary();
                        break;
                    default:
                        Log.Logger.Publish(Log.LogLevel.Informational, "RequestTransactionTypeSummary - the requested type does not support pulling summary information. location {0}, type {1}", LocationIdentifier, type.ToString());
                        break;
                }
            }
            else
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "RequestTransactionTypeSummary - no type passed. location {0}", LocationIdentifier);
            }

            base.ResultsWriter.WriteEndElement();
            
        }


        private void GetOrderSummary()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(Company.CompanyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 8);
                prm[0].Value = LocationIdentifier;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Orders_GetLatestValues", prm);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];

                    if (dr["LocationOrderId"] != DBNull.Value)
                    {
                        ResultsWriter.WriteAttributeString("lastorderid", dr["LocationOrderId"].ToString());
                    }

                    if (dr["OrderNumber"] != DBNull.Value)
                    {
                        ResultsWriter.WriteAttributeString("lastordernumber", dr["OrderNumber"].ToString());
                    }
                }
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
