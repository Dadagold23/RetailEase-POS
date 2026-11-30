using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Collections;
using System.Xml;
using Microsoft.Reporting.WebForms;
using NEXTEP.Gateway.Common.Utilities;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Common.API
{
	public class ReportUtility
	{

		/// <summary>
		/// processes an export report and saves the export to the tempFile location
		/// </summary>
		public static API.ReportClasses.Export.ExportResults ProcessExport(ReportSettings settings, string tempFile, string exportFolderPath)
		{
			settings.TempFileName = tempFile;
			settings.ExportFolderPath = exportFolderPath;
			return (API.ReportClasses.Export.ExportResults)ReportUtility.GetReportResults(settings);

		}


		public static API.ReportClasses.Transform.TransformResults ProcessTransform(ReportSettings settings)
		{
			return (API.ReportClasses.Transform.TransformResults)ReportUtility.GetReportResults(settings);
		}



		public static API.ReportClasses.ZipExport.ZipResults ProcessReportResults(ReportSettings settings)
		{
			return (API.ReportClasses.ZipExport.ZipResults)ReportUtility.GetReportResults(settings);
		}

		/// <summary>
		/// Executes a report as a local report object using the given report class and params.
		/// </summary>
		/// <returns></returns>
		public static bool ProcessReport(LocalReport report, ReportSettings settings)
		{
			try
			{
				report.EnableExternalImages = true;
				// Call the init method that will setup the class.
				Common.API.ReportResults rs = ReportUtility.GetReportResults(settings);
				if (report.ReportPath == null || report.ReportPath.Length == 0)
				{
					report.ReportPath = settings.GetFullFilePath();
				}
				report.DataSources.Clear();

				// Support multiple tables of results from the report stored procedure.
				int i = 0;
				foreach (DataTable dt in rs.DataResults.Tables)
				{
					string dsName = rs.DataSetName;
					if (i > 0)
					{
						dsName = rs.DataSetName + (i + 1).ToString();
					}
					report.DataSources.Add(new ReportDataSource(dsName, dt));
					i++;
				}
				
				report.SetParameters(settings.GetReportParams());

				return true;
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}

			return false;
		}

        public static bool ProcessReport(ServerReport serverReport, ReportSettings reportSettings)
        {
            bool success = true;
            try
            {
                DateTime executeBegin = DateTime.Now;
                Guid reportId = new Guid(reportSettings.Report.ReportId);
                Guid userId;
                int source;
                if (reportSettings.UserId != null)
                {
                    userId = reportSettings.UserId.Value;
                    source = 1;
                }
                else
                {
                    userId = Users.GetCurrentLoggedInUserId();
                    source = 0;
                }
                string parameters = reportSettings.ToXml();

                serverReport.ReportServerUrl = reportSettings.ReportServer;

                string reportPath = reportSettings.GetReportFileName();

                serverReport.ReportPath = reportPath;
                
                Tuple<List<ReportParameter>, string, string> serverReportSettings = reportSettings.GetServerReportParameters(GetReportParameterName(serverReport));

                serverReport.SetParameters(serverReportSettings.Item1);
                
                DataSourceCredentials[] dataSources = new DataSourceCredentials[serverReport.GetDataSources().Count];
                int dataSourceCount = 0;
                foreach (ReportDataSourceInfo dataSource in serverReport.GetDataSources())
                {
                    DataSourceCredentials cred = new DataSourceCredentials();
                    cred.Name = dataSource.Name;
                    cred.UserId = serverReportSettings.Item2.ToString();
                    cred.Password = serverReportSettings.Item3.ToString();

                    dataSources[dataSourceCount] = cred;
                    dataSourceCount++;
                }

                //serverReport.SetDataSourceCredentials(new[] { new DataSourceCredentials() { Name = "DummyDataSource", UserId = serverReportSettings.Item2.ToString(), Password = serverReportSettings.Item3.ToString() } });
                serverReport.SetDataSourceCredentials(dataSources);

                int executionDuration = (int)DateTime.Now.Subtract(executeBegin).TotalMilliseconds;
                LogReport(reportId, userId, executeBegin, executionDuration, parameters, source);
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, ex.ToString());
                success = false;
            }

            return success;
        }

        private static List<string> GetReportParameterName(ServerReport serverReport)
        {
            List<string> paramterNames = new List<string>();
            foreach (ReportParameterInfo param in serverReport.GetParameters())
            {
                paramterNames.Add(param.Name);
            }
            return paramterNames;
        }

        private static ReportResults GetReportResults(ReportSettings settings)
		{
			//ready values to log report usage
			Guid reportId;
			Guid userId;
			int source;

            if (settings.Report.ReportId == null)
            {
                return null;
            }
            else
            {
                reportId = new Guid(settings.Report.ReportId);
            }

			if (settings.UserId != null)
			{
				userId = settings.UserId.Value;
				source = 1;
			}
			else
			{
				userId = Users.GetCurrentLoggedInUserId();
				source = 0;
			}
			string parameters = settings.ToXml();
			DateTime executeBegin = DateTime.Now;
			Common.API.ReportClass reportData = null;
			string conString = settings.GetConnectionString();
			SqlConnection sqlConn = new SqlConnection(conString);

			try
			{

				if (settings.Report.Formats == Reports.ReportFormats.Export)
				{
					//exports are handled a bit differently.
					ReportClasses.Export.ExportResults exportResults;
					ReportClasses.Export.ExportReport exportReport;

					if (settings.Report.DataSource != null)
					{
						exportReport = (ReportClasses.Export.ExportReport)settings.GetReportClass();
					}
					else
					{
						//export reports always use the base export report class if no datasource is provided
						exportReport = new ReportClasses.Export.ExportReport();
					}

					exportReport.Settings = settings;
					exportResults = (ReportClasses.Export.ExportResults)exportReport.Init(sqlConn, settings.GetDBParams());
					exportReport.Dispose();
					return exportResults;
				}

				else if (settings.Report.Formats == Reports.ReportFormats.GenerateZip)
				{

					ReportClasses.ZipExport.ZipReport zipReport = null;
					ReportClasses.ZipExport.ZipResults zipResults = null;
					// If there is a class set, then create the class and use it to get the datasource;
					// otherwise call the stored procedure dynamically based on the settings.
					if (settings.Report.DataSource != null)
					{
						 zipReport = (ReportClasses.ZipExport.ZipReport)settings.GetReportClass();
					}
					else
					{    //export reports always use the base export report class if no datasource is provided
						zipReport = new ReportClasses.ZipExport.ZipReport();
					}

					zipReport.Settings = settings;
					zipResults = (ReportClasses.ZipExport.ZipResults)zipReport.Init(sqlConn, settings.GetDBParams());
					zipReport.Dispose();
					return zipResults;
				}


				else if (settings.Report.Formats == Reports.ReportFormats.TransformHtml || settings.Report.Formats == Reports.ReportFormats.TransformWPF)
				{
					//transforms are handled differently.
					ReportClasses.Transform.TransformResults transformResults;
					ReportClasses.Transform.TransformReport transformReport;

					if (settings.Report.DataSource != null)
					{
						transformReport = (ReportClasses.Transform.TransformReport)settings.GetReportClass();
					}
					else
					{
						//transform reports always use the standard transform report class if no datasource is provided
						transformReport = new ReportClasses.Transform.TransformReport();
					}

					transformReport.Settings = settings;
					transformResults = (ReportClasses.Transform.TransformResults)transformReport.Init(sqlConn, settings.GetDBParams());
					transformReport.Dispose();
					return transformResults;
				}
				else
				{
					 //Common.API.ReportClass reportData = null;

					// If there is a class set, then create the class and use it to get the datasource;
					// otherwise call the stored procedure dynamically based on the settings.
					if (settings.Report.DataSource != null)
					{
						reportData = settings.GetReportClass();
						//copy all the settings over...
						reportData.Settings = settings;
						ReportResults results = reportData.Init(sqlConn, settings.GetDBParams());

						//allow override of the dataset name other than what the class sets.
						if (settings.Report.DataSetName != null)
						{
							results.DataSetName = settings.Report.DataSetName;
						}
						reportData.Dispose();
						return results;
					}
					else
					{
						System.Collections.Generic.List<SqlParameter> sqlParams = settings.GetDBSQLParams();
						ReportResults rs = new ReportResults();
						SqlParameter[] prm = sqlParams.ToArray();
						rs.DataSetName = settings.Report.DataSetName;
						rs.DataResults = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, settings.Report.StoredProcedure, prm);
						return rs;
					}
				}
			}
		  

			catch (Exception ex)
			{
				Log.Logger.Publish(ex);
				return null;
			}
		  
			finally
			{
				int executionDuration = (int)DateTime.Now.Subtract(executeBegin).TotalMilliseconds;
				LogReport(reportId, userId, executeBegin, executionDuration, parameters, source);
				sqlConn.Close();
			}
		}

		public static void LogReport(Guid reportId, Guid userId, DateTime began, int span, string parameters, int source)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
			try
			{
				SqlParameter[] prm = new SqlParameter[6];
				prm[0] = new SqlParameter("@ReportId", SqlDbType.UniqueIdentifier);
				prm[0].Value = reportId;
				prm[1] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
				prm[1].Value = userId;
				prm[2] = new SqlParameter("@ExecuteTime", SqlDbType.DateTime);
				prm[2].Value = began;
				prm[3] = new SqlParameter("@Duration", SqlDbType.Int);
				prm[3].Value = span;
				prm[4] = new SqlParameter("@Parameters", SqlDbType.Xml);
				prm[4].Value = parameters;
				prm[5] = new SqlParameter("@Source", SqlDbType.Int);
				prm[5].Value = source;

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Reports_LogReport", prm);
			}
			catch(Exception ex)
			{
				Log.Logger.Publish(ex);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static byte[] ProcessAndRenderReport(LocalReport report, ReportSettings settings, ReportSettings.ReportRenderFormat format)
		{
			byte[] bytes = new byte[0];

			if (ReportUtility.ProcessReport(report, settings))
			{
				Warning[] warnings;
				string[] streamids;
				string mimeType;
				string encoding;
				string extension;

				string renderMode;
				switch (format)
				{
					case ReportSettings.ReportRenderFormat.Excel:
						renderMode = "Excel";
						break;
					case ReportSettings.ReportRenderFormat.Image:
						renderMode = "Image";
						break;
					case ReportSettings.ReportRenderFormat.Word:
						renderMode = "Word";
						break;
					case ReportSettings.ReportRenderFormat.CSV:
						renderMode = "text/csv";
						break;
					case ReportSettings.ReportRenderFormat.PDF:
					default:
						renderMode = "PDF";
						break;
				}

				bytes = report.Render(renderMode, null, out mimeType, out encoding, out extension, out streamids, out warnings);
			}

			return bytes;
		}

        public static byte[] ProcessAndRenderReport(ServerReport report, ReportSettings settings, ReportSettings.ReportRenderFormat format)
        {
            byte[] bytes = new byte[0];
            if(ReportUtility.ProcessReport(report, settings))
            {
                Warning[] warnings;
                string[] streamids;
                string mimeType;
                string encoding;
                string extension;
                string renderMode;

                switch (format)
                {
                    case ReportSettings.ReportRenderFormat.Excel:
                        renderMode = "Excel";
                        break;
                    case ReportSettings.ReportRenderFormat.Image:
                        renderMode = "Image";
                        break;
                    case ReportSettings.ReportRenderFormat.Word:
                        renderMode = "Word";
                        break;
                    case ReportSettings.ReportRenderFormat.CSV:
                        renderMode = "text/csv";
                        break;
                    case ReportSettings.ReportRenderFormat.PDF:
                    default:
                        renderMode = "PDF";
                        break;
                }

                bytes = report.Render(renderMode, null, out mimeType, out encoding, out extension, out streamids, out warnings);

            }

            return bytes;
        }
	}
}
