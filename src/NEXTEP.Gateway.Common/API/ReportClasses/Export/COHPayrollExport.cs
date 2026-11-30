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
    class COHPayrollExport : ExportReport
    { 
        private List<string> _attributeColumnMapping = new List<string>();
        
        protected override DataSet GetData(SqlConnection sqlConnection, string[] prms)
        {
            SqlParameter[] prm = new SqlParameter[3]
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
                    Value = prms[2]
                }
            };
            
            return SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_COHPayrollExport", prm);
        }

        protected override void CreateExportFile(System.IO.StreamWriter writer, System.Data.DataSet ds)
        {
            DataTable dt = ds.Tables[0];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow dr = dt.Rows[i];
                // City of Hope file requirements, only Employee Id and Value are to be passed in.
                writer.WriteLine("{0},{1},{2},{3},{4},{5}",
                    dr["EmployeeNumber"].ToString(), // EMPLID
                    string.Empty, // FIRST_NAME
                    string.Empty, // LAST_NAME
                    string.Empty, // COH_CARDSMITH_STAT
                    string.Empty, // CNT_CNTRLVAL
                    dr["ChargeableTotal"].ToString() // AMOUNT
                    );
            }
        }

        protected override string GetFileName()
        {
            return "cardsmith_psoft_upload.csv";
        }
    }
}
