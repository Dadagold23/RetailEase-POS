using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API.ReportClasses.Export
{
    class SparkExport : ExportReport
    {

        protected override DataSet GetData(SqlConnection sqlConnection, string[] prms)
        {
            SqlParameter[] prm = new SqlParameter[3];
            prm[0] = new SqlParameter("@FromDateTime", SqlDbType.VarChar, 256);
            prm[0].Value = prms[0];
            prm[1] = new SqlParameter("@ToDateTime", SqlDbType.VarChar, 256);
            prm[1].Value = prms[1];
            prm[2] = new SqlParameter("@Locations", SqlDbType.Xml);
            prm[2].Value = prms[2];

            DataSet dsSparkExport = null;

            dsSparkExport = SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_SparkOrderDataExport", prm);

            return dsSparkExport;
        }

        protected override void CreateExportFile(System.IO.StreamWriter writer, System.Data.DataSet ds)
        {
            using (writer)
            {
                for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
                {
                    writer.Write(ds.Tables[0].Columns[i].ColumnName + "\t");
                }

                writer.WriteLine();

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
                    {
                        if (!row.IsNull(i))
                        {
                            writer.Write(row[i].ToString() + "\t");
                        }
                        else
                        {
                            writer.Write("NULL\t");
                        }
                    }
                    writer.WriteLine();
                }
                writer.Close();
            }
        }

        protected override string GetFileName()
        {
            return string.Format("Nextep{0}.txt", DateTime.Now.ToString("yyyyMMdd"));
        }
    }
}
