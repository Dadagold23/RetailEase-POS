using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml;
using System.IO;

namespace NEXTEP.Gateway.Common.API.ReportClasses.Export
{

    /// <summary>
    /// this is the Quick Books export. not named well.
    /// </summary>
    class DailySalesByTender : ExportReport
    {
        protected override void CreateExportFile(System.IO.StreamWriter writer, System.Data.DataSet ds)
        {
            // Prepend the heading part of the content from the existing file.
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                string settingsRawXml = dr["Accounting"].ToString();
                XmlDocument settingsDoc = new XmlDocument();
                settingsDoc.LoadXml(settingsRawXml);
                XmlElement export = (XmlElement)settingsDoc.DocumentElement.SelectSingleNode("EXPORT");
                string headContentFileNameAndPath =
                    Path.Combine(_settings.ExportFolderPath, export.GetAttribute("name") + Path.GetExtension(export.GetAttribute("file-format")));
                StreamReader reader = new StreamReader(headContentFileNameAndPath, GetEncoding());


                for ( ; ; )
                {
                    string line = reader.ReadLine();
                    if (string.IsNullOrEmpty(line))
                        break;
                    writer.WriteLine(line);
                }
            }
            writer.WriteLine("!TRNS	TRNSID	TRNSTYPE	DATE	ACCNT	NAME	CLASS	AMOUNT	DOCNUM");
            writer.WriteLine("!SPL	SPLID	TRNSTYPE	DATE	ACCNT	NAME	CLASS	AMOUNT	DOCNUM");
            writer.WriteLine("!ENDTRNS");
            // Add the data from the orders.
            foreach (DataRow dr in ds.Tables[1].Rows)
            {
                string dateString = dr["fulfill"].ToString();
                DateTime date = DateTime.Parse(dateString);
                string outDatestring = String.Format("{0:MM/dd/yy}", date);
                writer.WriteLine("TRNS\t1\t{0}\t{1}\tAccounts Receivable\t\t\t{2}\t", dr["tender"].ToString(), outDatestring, ((decimal)dr["totalsales"]).ToString("#.00"));
                writer.WriteLine("SPL\t2\t{0}\t{1}\tFood Sales\t\t\t-{2}\t", dr["tender"].ToString(), outDatestring, ((decimal)dr["totalsales"]).ToString("#.00"));
                writer.WriteLine("ENDTRNS");
            }
        }

        protected override string GetFileName()
        {
            return "DailySalesByTender.iif";
        }
    }
}
