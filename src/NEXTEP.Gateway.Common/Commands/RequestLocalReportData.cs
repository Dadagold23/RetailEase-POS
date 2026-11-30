using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Xml;
using System.Data.SqlClient;
using System.IO;
using NEXTEP.Common.Enumerations;
using System.Xml.Xsl;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Common.Commands
{
    /// <summary>
    /// called by the local admin tool to pull data for certain reports. 
    /// </summary>
    public class RequestLocalReportData : BaseCommand 
    {
        private const string FORMAT_MONEY = "money";
        private const string FORMAT_DECIMAL = "decimal";
        private const string FORMAT_INT = "int";
        private const string FORMAT_PERCENT = "percent";
        private const string FORMAT_DATETIME = "datetime";
        private const string FORMAT_STRING = "string";
        
        private DateTime _startDate;
        private DateTime _endDate;
        private string _pcId;
        private string _locationId;

        public override void Parse()
        {
            try
            {
                ReportType reportType;

                Enum.TryParse<ReportType>(CommandXml.DocumentElement.GetAttribute("reporttype"), out reportType);

                DateTime.TryParse(CommandXml.DocumentElement.GetAttribute("startdate"), out _startDate);
                DateTime.TryParse(CommandXml.DocumentElement.GetAttribute("enddate"), out _endDate);

                _pcId = CommandXml.DocumentElement.GetAttribute("pcid");
                _locationId = CommandXml.DocumentElement.GetAttribute("locationid");

                Log.Logger.Publish(Log.LogLevel.Informational, "RequestLocalReportData - {0}, {1}, {2}, {3}", reportType.ToString(), _startDate.ToString(), _endDate.ToString(), _pcId);

                switch (reportType)
                {
                    case ReportType.DailyReportByCashier:
                        Guid drawerAssignmentLogId = Guid.Parse(CommandXml.DocumentElement.GetAttribute("drawerassignmentlogid"));
                        bool omitBalance = (CommandXml.DocumentElement.GetAttribute("draweromitbalance").ToLower() == "true");
                        RunDailyReportByCashier(drawerAssignmentLogId, omitBalance);
                        break;
                    case ReportType.AuditReport:
                        RunAuditReport();
                        break;
                    case ReportType.DailyReportByKiosk:
                        RunDailyReportByKiosk();
                        break;
                    case ReportType.DailyReportForAll:
                        RunSystemSummary();
                        break;
                    case ReportType.EndOfDay:
                        RunEndOfDayReport();
                        break;
                    case ReportType.POSSummaryRaw:
                        RunPosSummaryRaw();
                        break;
                    default:
                        RunGeneratedReport(reportType);
                        break;
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }

        private void RunEndOfDayReport()
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnectionByIdentifier(CompanyIdentifier);

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@FromDateTime", SqlDbType.DateTime);
                prm[0].Value = _startDate;
                prm[1] = new SqlParameter("@ToDateTime", SqlDbType.DateTime);
                prm[1].Value = _endDate;
                prm[2] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[2].Value = _locationId;


                DataSet ds = new DataSet();

                ds = NEXTEP.Gateway.Common.Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Reporting_LocalEndOfDay", prm);

                if (ds != null)
                {
                    ResultsWriter.WriteStartElement("VALUES");
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        AddValue(dr["label"].ToString(), null,
                               dr["data"].ToString(), dr["format"].ToString(),
                               null, null);
                    }
                    ResultsWriter.WriteEndElement();
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }
        

        private void RunDailyReportByKiosk()
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnectionByIdentifier(CompanyIdentifier);
            
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@FromDateTime", SqlDbType.DateTime);
                prm[0].Value = _startDate;
                prm[1] = new SqlParameter("@ToDateTime", SqlDbType.DateTime);
                prm[1].Value = _endDate;
                prm[2] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[2].Value = this.LocationIdentifier;
                prm[3] = new SqlParameter("@pcid", SqlDbType.VarChar, 32);
                prm[3].Value = _pcId;
                
                DataSet ds = new DataSet();

                ds = NEXTEP.Gateway.Common.Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Reporting_DailyReportByKiosk", prm);

                if (ds != null)
                {
                    ResultsWriter.WriteStartElement("VALUES");
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        AddValue(dr["title"].ToString(), null,
                               dr["value"].ToString(), dr["format"].ToString(),
                               null, null);
                    }
                    ResultsWriter.WriteEndElement();
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Helper method to execute the stored procedure and return the proper XML.
        /// </summary>
        private void RunPosSummaryRaw()
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnectionByIdentifier(CompanyIdentifier);
            Log.Logger.Publish(Log.LogLevel.Informational, "RunPosSummaryRaw has been called.");
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@FromDateTime", SqlDbType.DateTime);
                prm[0].Value = _startDate;
                prm[1] = new SqlParameter("@ToDateTime", SqlDbType.DateTime);
                prm[1].Value = _endDate;
                prm[2] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[2].Value = this.LocationIdentifier;

                DataSet ds = new DataSet();

                ds = NEXTEP.Gateway.Common.Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Reporting_POSSummary", prm);

                if (ds != null)
                {
                    ResultsWriter.WriteStartElement("VALUES");

					// Report run timestamp - Table contains one row & column
					if (ds.Tables[6].Rows.Count > 0)
					{ 
						DataRow dr = ds.Tables[6].Rows[0]; 
						string rptDate = dr["ReportDate"].ToString();
						this.AddHeader("As of "+rptDate);
					}

                    // Sales Summary - show this one first since most people are going to be printing this
                    // report looking for sales numbers.
                    if (ds.Tables[4].Rows.Count > 0)
                    {
                        // No need to display a header here. The data has headers baked into it.

                        foreach (DataRow dr in ds.Tables[4].Rows)
                        {
                            // Translate the format from the database into the format to display.
                            string label = dr["label"].ToString();
                            string data = dr["data"].ToString();
                            string formatDb = dr["format"].ToString();

                            // Translate the database format.
                            string format = GetFormat(formatDb);

                            // Header rows.
                            if (formatDb == "3")
                            {
                                // Add an extra line break before label headers.
                                label = "~" + label;

                                // Strip out the data to the right.
                                data = "";
                            }

                            // + has a special meaning in printed reports to shift a column. 
                            // Pull this character out from labels, since it unintentionally causes columns to shift.
                            // This affects the "+ Sales Tax" label, for example.
                            string labelClean = label.Replace("+", "");

                            // Since we are printing on such narrow paper, average spelled out can be too long.
                            // Use Avg. or avg. instead.
                            labelClean = labelClean.Replace("Average", "Avg.");
                            labelClean = labelClean.Replace("average", "avg.");

                            // Add the key value pair.
                            AddValue(labelClean, FORMAT_STRING,
                                data, format);
                        }
                    }

                    // Orders by time.
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        AddHeader("~Orders by Hour");
                        AddHeader("Time", "Order Count");

                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            // The first table has the number of orders by hour.
                            // The time is the hour, and the order count is how many.
                            // It is displays as 14:00-14:59 for example.
                            string timeFrom = dr["Time"] + ":00";
                            string timeTo = dr["Time"] + ":59";
                            AddValue(timeFrom + " - " + timeTo, FORMAT_STRING,
                                dr["OrderCount"].ToString(), FORMAT_INT,
                                null, null);
                        }
                    }

                    // Orders by origin.
                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        // This shows up as "Transactions by Origin" on the System Summary Screen.
                        // Show it the same way here for the printed report.
                        AddHeader("~Transactions by Origin");
                        AddHeader("Origin", "Order Count");

                        foreach (DataRow dr in ds.Tables[1].Rows)
                        {
                            string pcidWithDash = "- " + dr["Origin"];

                            AddValue(pcidWithDash, FORMAT_STRING,
                                dr["OrderCount"].ToString(), FORMAT_INT);
                        }
                    }

                    // Total number of orders and avg. fulfillment time.
                    if (ds.Tables[2].Rows.Count > 0)
                    {
                        AddHeader("~Totals");

                        foreach (DataRow dr in ds.Tables[2].Rows)
                        {
                            // Total Transactions is the label in the POS.
                            AddValue("Total Transactions:", FORMAT_STRING,
                                dr["OrderCount"].ToString(), FORMAT_INT);

                            // This table has the average transaction time per order, 
                            // the number of orders, and on time percentage.
                            AddValue("Avg. Fulfillment Time:", FORMAT_STRING,
                                dr["AvgTransactionTime"].ToString(), FORMAT_INT);

                            // This is commented out because it is not displayed in the POS,
                            // but is returned from the stored procedure.
                            // There is a TO-DO in the stored procedure to get it to work right...
                            // It seems to be always 100% at this moment, but if it is fixed, we
                            // can uncomment this.
                            // AddValue("On Time %:", FORMAT_STRING,
                            //    dr["OnTimePercent"].ToString(), FORMAT_PERCENT);
                        }
                    }

                    // Unfilfilled Items
                    if (ds.Tables[3].Rows.Count > 0)
                    {
                        // Per the stored procedure:
                        // "--return the unfulfilled items (all items that have no fulfillent
                        // --this will not be perfect because the item's fulfillment time is not stored in the trans db. 
                        AddHeader("~Unfilfilled Items");

                        foreach (DataRow dr in ds.Tables[3].Rows)
                        {
                            AddValue(dr["ItemText"].ToString(), FORMAT_STRING,
                                dr["ItemCount"].ToString(), FORMAT_INT);
                        }
                    }

                    // Employee times.
                    if (ds.Tables[5].Rows.Count > 0)
                    {
                        AddHeader("~Employee Clockin / Clockouts");
                        AddHeader("Name", "Time", "Overtime");

                        foreach (DataRow dr in ds.Tables[5].Rows)
                        {
                            // Employee clockin/clockout times.
                            string timeFrom = dr["ClockInTime"].ToString();
                            string timeTo = dr["ClockOutTime"].ToString();
                            string hoursWorked = dr["HoursWorked"].ToString();

                            // Condense the time entry.
                            // POS System Summary shows 5 columns, but this is problematic on a printed receipt.
                            // 1. AddValue currently supports 1-3 columns of data.
                            // 2. The receipts are narrow.
                            string timeEntry = timeFrom + " - " + timeTo + " (" + hoursWorked + ")";

                            AddValue(dr["EmployeeName"].ToString(), FORMAT_STRING,
                                timeEntry, FORMAT_STRING,
                               dr["OverTime"].ToString(), FORMAT_STRING);
                        }
                    }

                    ResultsWriter.WriteEndElement();
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Translate a database format.
        /// </summary>
        /// <param name="dbFormat"></param>
        /// <returns></returns>
        private string GetFormat(string dbFormat)
        {
            string result;
            //0 currency
            //1 Number
            //2 percent
            //3 header
            //4 number top border
            //5 number double top border

            switch (dbFormat)
            {
                case "0":
                    result = FORMAT_MONEY;
                    break;
                case "1":
                    result = FORMAT_INT;
                    break;
                case "2":
                    result = FORMAT_PERCENT;
                    break;
                case "3":
                    result = FORMAT_STRING;
                    break;
                case "4":
                case "5":
                    // Both of these cases are always currency totals.
                    result = FORMAT_MONEY;
                    break;
                default:
                    result = FORMAT_STRING;
                    break;
            }
            return result;
        }

        private void RunSystemSummary()
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnectionByIdentifier(CompanyIdentifier);

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@FromDateTime", SqlDbType.DateTime);
                prm[0].Value = _startDate;
                prm[1] = new SqlParameter("@ToDateTime", SqlDbType.DateTime);
                prm[1].Value = _endDate;
                prm[2] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[2].Value = this.LocationIdentifier;

                DataSet ds = new DataSet();

                ds = NEXTEP.Gateway.Common.Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Reporting_LocalSystemSummary", prm);

                if (ds != null)
                {
                    ResultsWriter.WriteStartElement("VALUES");
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        AddValue(dr["title"].ToString(), null,
                               dr["value"].ToString(), dr["format"].ToString(),
                               null, null);
                    }
					ResultsWriter.WriteEndElement();
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private void RunAuditReport()
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnectionByIdentifier(CompanyIdentifier);

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[0].Value = this.LocationIdentifier;
                prm[1] = new SqlParameter("@FromDateTime", SqlDbType.DateTime);
                prm[1].Value = _startDate;
                prm[2] = new SqlParameter("@ToDateTime", SqlDbType.DateTime);
                prm[2].Value = _endDate;
                
                DataSet ds = new DataSet();

                ds = NEXTEP.Gateway.Common.Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Audit_Search", prm);

                if (ds != null)
                {
                    ResultsWriter.WriteStartElement("VALUES");
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        AddValue(dr["DateTime"].ToString(), FORMAT_DATETIME,
                                dr["Name"].ToString(), null,
                                dr["Action"].ToString(), null);
                    }
                    ResultsWriter.WriteEndElement();
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

      
        private void AddValue(string title, string titleFormat, string value, string valueFormat, string value2=null, string value2Format=null)
        {
            ResultsWriter.WriteStartElement("VALUE");
            ResultsWriter.WriteAttributeString("title", title);
            if (titleFormat != null)
            {
                ResultsWriter.WriteAttributeString("titleformat", titleFormat);
            }
            ResultsWriter.WriteAttributeString("value", value);
            ResultsWriter.WriteAttributeString("format", (valueFormat ?? string.Empty));
            if (value2 != null)
            {
                ResultsWriter.WriteAttributeString("value2", value2);
                ResultsWriter.WriteAttributeString("value2format", (value2Format ?? string.Empty));
            }
            ResultsWriter.WriteEndElement();
        }

        private void AddHeader(string column1, string column2 = null, string column3 = null)
        {
            AddValue(column1, FORMAT_STRING, column2, FORMAT_STRING, column3, FORMAT_STRING);
        }

        private void RunDailyReportByCashier(Guid drawerAssignmentLogId, bool omitBalance = false)
        {
            DataSet ds = new DataSet();

            ds = DrawerMaintenance.RunDailyReportByCashier(CompanyIdentifier, this.LocationIdentifier, drawerAssignmentLogId, _startDate, _endDate, omitBalance);

            if (ds != null)
            {
                ResultsWriter.WriteStartElement("VALUES");

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    AddValue(dr["title"].ToString()
                            , null
                            , (!(dr["value"] is DBNull)) ? dr["value"].ToString() : string.Empty
                            , dr["format"].ToString()
                            , null
                            , null);
                }

                ResultsWriter.WriteEndElement();
            }
        }

        private void RunGeneratedReport(ReportType reportType)
        {
            ResultsWriter.WriteStartElement("REPORTDATA");
            
            //generic generated local report run. pull sp from mynextep and send back generated text by applying the transform to the dataset's xml
            //Log.Logger.Publish(Log.LogLevel.Informational, "RequestLocalReportData -  This report type is not supported: {0} ", CommandXml.DocumentElement.GetAttribute("reporttype"));
            try
            {
                
                API.Reports report = new API.Reports(Company.CompanyId, reportType);
                API.ReportSettings settings = new API.ReportSettings();
                settings.Report = report;

                settings.CompanyIdentifier = CompanyIdentifier;
                settings.Location = LocationIdentifier; //these reports are always single location
                settings.ReportName = report.Name;

                if (report.HasSetting(ReportSettingType.CompanyIdentifier))
                {
                    settings.CompanyIdentifier = CompanyIdentifier;
                }
                if (report.HasSetting(ReportSettingType.Date))
                {
                    settings.StartDate = CommandXml.DocumentElement.GetAttribute("startdate");
                    settings.EndDate = CommandXml.DocumentElement.GetAttribute("enddate");

                    settings.StartTime = string.Empty;
                    settings.EndTime = string.Empty;
                }
                if (report.HasSetting(ReportSettingType.ItemClass) && CommandXml.DocumentElement.GetAttribute("itemclassid").Length > 0)
                {
                    settings.ItemClassId = new Guid(CommandXml.DocumentElement.GetAttribute("itemclassid"));
                }

                // Add other optional params here!

                API.ReportClasses.Transform.TransformResults results = API.ReportUtility.ProcessTransform(settings);

                if (results != null && results.ResultString != null && results.ResultString.Length > 0)
                {
                    byte[] bytes = Encoding.Unicode.GetBytes(results.ResultString);
                    string encoded = Convert.ToBase64String(bytes);
                    ResultsWriter.WriteAttributeString("reporttext", encoded);
                }

                ResultsWriter.WriteAttributeString("reportformat", ((int)report.Formats).ToString());
                ResultsWriter.WriteAttributeString("reporttype", ((int)reportType).ToString());
                ResultsWriter.WriteAttributeString("reportname", report.Name);

                
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
            
            ResultsWriter.WriteEndElement();
        }



    }
}
