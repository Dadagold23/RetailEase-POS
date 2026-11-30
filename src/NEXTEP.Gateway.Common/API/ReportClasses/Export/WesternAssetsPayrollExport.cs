using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Xml;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.ReportClasses.Export
{
    class WesternAssetsPayrollExport : ExportReport
    { 
        private List<string> _attributeColumnMapping = new List<string>();
        
        protected override DataSet GetData(SqlConnection sqlConnection, string[] prms)
        {
            SqlParameter[] prm = new SqlParameter[5]
            {
                new SqlParameter
                {
                    ParameterName = "@FromDateTime",
                    SqlDbType = SqlDbType.DateTime,
                    Value = prms[0]
                },
                new SqlParameter
                {
                    ParameterName = "@ToDateTime",
                    SqlDbType = SqlDbType.DateTime,
                    Value = prms[1]
                },
                new SqlParameter
                {
                    ParameterName = "@GuestAccountLocalTypeId", //@AccountTypeName or @GuestAccountLocalTypeId
                    SqlDbType = SqlDbType.Int,
                    Value = prms[3]
                },
                new SqlParameter
                {
                    ParameterName = "@ShowDetails2", //@AccountTypeName or @GuestAccountLocalTypeId
                    SqlDbType = SqlDbType.Bit,
                    Value = prms[2]
                },
                new SqlParameter
                {
                    ParameterName = "@UserId", //@AccountTypeName or @GuestAccountLocalTypeId
                    SqlDbType = SqlDbType.UniqueIdentifier,
                    Value = Guid.Parse(prms[4])
                }
            };
            
            return SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_WesternAssetsPayrollExport", prm);
        }

        protected override void CreateExportFile(System.IO.StreamWriter writer, System.Data.DataSet ds)
        {
            DataTable dt = ds.Tables[0];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow dr = dt.Rows[i];
                // City of Hope file requirements, only Employee Id and Value are to be passed in.
                writer.WriteLine("{0},{1},{2},{3}",
                    "NAJ", //Custom Field Request
                    dr["AccountNumber"].ToString(), //Account Number
                    "BMEAL", //Custom Field Request
                    dr["ChargeableTotal"].ToString() // AMOUNT
                );
            }
        }

        protected override string GetFileName()
        {
            return "WesternAssetsPayrollExport.csv";
        }
    }
}
