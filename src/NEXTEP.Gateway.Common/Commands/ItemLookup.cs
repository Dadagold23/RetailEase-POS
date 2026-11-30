using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Log;

namespace NEXTEP.Gateway.Common.Commands
{
    class ItemLookup : BaseCommand
    {
        public override void Parse()
        {
			// call db sproc with return result table
			try
			{
				using (SqlConnection conn = Database.GetTransDBSqlConnection(base.Company.CompanyId))
				using (SqlCommand command = new SqlCommand("GetScannedItemLookup_ByUPC", conn))
				{
					command.CommandType = CommandType.StoredProcedure;
					string scannedUPC = base.CommandXml.DocumentElement.GetAttribute("lookupvalue");

					SqlParameter[] prm = new SqlParameter[3];
					prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.NVarChar, 50);
					prm[1] = new SqlParameter("@UPCCode", SqlDbType.NVarChar, 250);
					prm[2] = new SqlParameter("@MobileOSName", SqlDbType.NVarChar, 50);

					prm[0].Value = LocationIdentifier;
					prm[1].Value = scannedUPC;
					prm[2].Value = "mynextep";

					DataSet ds = new DataSet();
					ds = SqlHelper.ExecuteDataset(conn, command.CommandType, command.CommandText, prm);

					if (ds.Tables[0].Rows.Count > 0)
					{
						base.ResultsWriter.WriteStartElement("ITEMLOOKUPRESPONSE");
						foreach (DataRow row in ds.Tables[0].Rows)
						{
							base.ResultsWriter.WriteRaw(row["ItemsXml"].ToString());
						}
						base.ResultsWriter.WriteEndElement();
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}
    }
}
