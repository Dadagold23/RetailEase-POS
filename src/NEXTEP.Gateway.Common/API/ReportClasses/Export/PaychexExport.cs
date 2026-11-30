using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml;
using System.IO;

namespace NEXTEP.Gateway.Common.API.ReportClasses.Export
{
    class PaychexExport : ExportReport
    {
        protected override void CreateExportFile(System.IO.StreamWriter writer, System.Data.DataSet ds)
        {
            // Add a row for each employee and their hours worked.
            Boolean overTime = ds.Tables[0].Columns.Contains("OvertimeRate");
            if (overTime)
            {
                writer.WriteLine("Emp#, Regular Hours, Overtime Hours, Wages");
            }
            else
            {
                writer.WriteLine("Emp#,Reg Hours,Rate");
            }

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                if (overTime)
                {
                    writer.Write("{0}, {1}, {2}, {3}", dr["EmployeeNumber"].ToString(), ((decimal)dr["RegularMinutes"]).ToString("#.00"), ((decimal)dr["OvertimeMinutes"]).ToString("#.00"), ((decimal)dr["Wages"]).ToString("#.00")  + "\r\n");
                }
                else
                {
                    if (dr["HourlyRate"] != DBNull.Value)
                    {
                        writer.WriteLine("{0},{1},{2}", dr["EmployeeNumber"].ToString(), ((decimal)dr["TotalHours"]).ToString("#.00"), ((decimal)dr["HourlyRate"]).ToString("#.00") + "\r\n");
                    }
                    else
                    {
                        writer.WriteLine("{0},{1}", dr["EmployeeNumber"].ToString(), ((decimal)dr["TotalHours"]).ToString("#.00") + "\r\n");
                    }
                }

            }
        }

        protected override string GetFileName()
        {
            return "PaychexExport.txt";
        }
    }
}
