using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
    class SystemDiagnostics : BaseCommand
    {
        //Make the path to the directory in which we will save logs
        public string _logPath = NEXTEP.Gateway.Common.Properties.Settings.Default.SystemDiagnostics_Directory;


        public override void Parse()
        {
            string toaddress = ConfigurationManager.AppSettings["nextepAlertEmail"];
            string id = CommandXml.DocumentElement.GetAttribute("id");
            Guid idGuid;
            string notesBody = string.Empty;
            string newLinkElement = string.Empty;
            if (Guid.TryParse(id, out idGuid))
            {
                SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
                try
                {
                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@RequestId", SqlDbType.UniqueIdentifier);
                    prm[0].Value = idGuid;
                    DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "SystemDiagnostics_GetEmailsForRequestId", prm);
                    DataRow dr = ds.Tables[0].Rows[0];
                    toaddress = dr["RequestEmails"].ToString();
                    notesBody = dr["Notes"].ToString();
                }
                catch
                {
                    //TODO: Should be error level logging
                    Log.Logger.Publish(Log.LogLevel.Informational, "Unable to find id: " + id + " sending email to default email because we can't find an associated email in the table.");
                }

            }
            else
            {
                //TODO: Should be error level logging
                Log.Logger.Publish(Log.LogLevel.Informational, "Unable to parse id: " + id + " sending email to default email because we can't look it up.");
            }

            string fromaddress = NEXTEP.Gateway.Common.Properties.Settings.Default.Default_From_Email;
            _logPath = Path.Combine(_logPath, base.LocationIdentifier, DateTime.Now.ToString("yyyyMMdd"));
            if (!Directory.Exists(_logPath))
            {
                Directory.CreateDirectory(_logPath);
            }

            string subject = "Log retrieval for location - " + base.LocationIdentifier;
            string body = string.Empty;
            body += notesBody;
            XmlNodeList deviceNodes = CommandXml.DocumentElement.SelectNodes("DEVICE");
            foreach (XmlElement device in deviceNodes)
            {
                string processElement = string.Empty;
                string fileElement = string.Empty;
                string newBodyElement = string.Empty;
                XmlNodeList logNodes = device.SelectNodes("LOG");
                XmlNodeList softwareLogNodes = device.SelectNodes("SOFTWAREUPDATELOG");
                XmlNodeList proxyLogNodes = device.SelectNodes("PROXYUPDATELOG");
                XmlNodeList processNodes = device.SelectNodes("PROCESS");
                XmlNodeList fileNodes = device.SelectNodes("FILE");
                XmlElement screenshotElement = (XmlElement)device.SelectSingleNode("SCREENSHOT");
                XmlElement orderXmlNode = (XmlElement)device.SelectSingleNode("ORDERXML");


                newLinkElement = "<html><body style='font-family:\"Roboto\", Arial, Sans-Serif; font-size:11pt'><table><tr><td>Device Type:</td><td>" + device.GetAttribute("type") + "</td></tr><tr><td>ID: " + device.GetAttribute("id") + "</td></tr></table>" + Environment.NewLine;

                // Saving process in a html file 
                if (processNodes != null && processNodes.Count > 0)
                {
                    newLinkElement += "<table><tr><td></td></tr><tr><td> Process Information </td></tr>";
                    processElement = "<html><body><table><tr><td width='80'>Processes</td></tr><tr><td></td><td>Name</td><td>Number of threads</td><td>Memory Usage (MB)</td><td>Process Start time</td></tr>";
                    foreach (XmlElement process in processNodes)
                    {
                        processElement += "<tr><td></td><td>" + process.GetAttribute("name") + "</td><td>" + process.GetAttribute("threadcount") + "</td><td>" + (float.Parse(process.GetAttribute("privatebytes")) / 1048576.0f).ToString("0.00") + "MB</td><td>" + process.GetAttribute("starttime") + "</td></tr>";

                    }
                    processElement += "</table></body></html>";
                    string processFileName = Path.Combine(_logPath, device.GetAttribute("id") + "_ProcessDetails" + ".html");
                    if (SaveFileToPath(processElement, processFileName))
                    {
                        newLinkElement += "<a href= 'file://" + processFileName + "/'> " + processFileName + " </a></td></tr></table>";
                    }
                }

                // saving file details in a html file 
                if (fileNodes != null && fileNodes.Count > 0)
                {
                    newLinkElement += "<table><tr><td></td></tr><tr><td> File Information </td></tr>";
                    fileElement = "<html><body><table><tr><td width='80'>Files</td></tr><tr><td></td><td>File Path/Name</td><td>File Size (MB)</td><td>Creation Date</td><td>Last Changed Date</td><td>Version</td></tr>";
                    foreach (XmlElement fileNode in fileNodes)
                    {
                        fileElement += "<tr><td></td><td>" + fileNode.GetAttribute("path") + "</td><td>" + (float.Parse(fileNode.GetAttribute("size")) / 1048576.0f).ToString("0.00") + "MB</td><td>" + fileNode.GetAttribute("createdate") + "</td><td>" + fileNode.GetAttribute("changedate") + "</td><td>" + fileNode.GetAttribute("version") + "</td></tr>";
                    }

                    fileElement += "</table></body></html>";
                    string fileDetailsFileName = Path.Combine(_logPath, device.GetAttribute("id") + "_FileDetails" + ".html");

                    if (SaveFileToPath(fileElement, fileDetailsFileName))
                    {
                        newLinkElement += "<a href= 'file://" + fileDetailsFileName + "/'> " + fileDetailsFileName + " </a></td></tr></table>";

                    }
                }

                // logs 
                if (logNodes != null && logNodes.Count > 0)
                {
                    newLinkElement += "<table><tr><td></td></tr><tr><td> Log Files  </td></tr>";

                    foreach (XmlElement log in logNodes)
                    {
                        string logFileName = Path.Combine(_logPath, device.GetAttribute("id") + "_" + log.GetAttribute("filename")) + ".zip";
                        string logContents = log.GetAttribute("contents");

                        if (string.IsNullOrEmpty(logContents))
                        {
                            newBodyElement = "Log File: " + logFileName + " was too big to be downloaded." + Environment.NewLine + newBodyElement;
                        }
                        else if (SaveLogFileToPath(logContents, logFileName))
                        {
                            // Removed attachements and instead created a link
                            newLinkElement += "<a href= 'file://" + logFileName + "/'> " + logFileName + " </a></td><td></td></tr>";
                        }

                    }
                    newLinkElement += "</table>";

                }
                // software update logs
                if (softwareLogNodes != null && softwareLogNodes.Count > 0)
                {
                    newLinkElement += "<table><tr><td></td></tr><tr><td > Software Update Logs  </td></tr>";

                    foreach (XmlElement log in softwareLogNodes)
                    {
                        string logFileName = Path.Combine(_logPath, log.GetAttribute("filename")) + ".zip";
                        string logContents = log.GetAttribute("contents");


                        if (string.IsNullOrEmpty(logContents))
                        {
                            newBodyElement = "Log File: " + logFileName + " was too big to be downloaded." + Environment.NewLine + newBodyElement;
                        }
                        else if (SaveLogFileToPath(log.GetAttribute("contents"), logFileName))
                        {   // Remove attachements and instead create a link

                            newLinkElement += "<a href= 'file://" + logFileName + "/'> " + logFileName + " </a></td><td></td></tr>";

                        }
                    }
                    newLinkElement += "</table>";
                }

                // proxy logs
                if (proxyLogNodes != null && proxyLogNodes.Count > 0)
                {
                    newLinkElement += "<table><tr><td></td></tr><tr><td> Proxy Log Files </td></tr>";
                    foreach (XmlElement log in proxyLogNodes)
                    {
                        string logFileName = Path.Combine(_logPath, log.GetAttribute("filename")) + ".zip";
                        string logContents = log.GetAttribute("contents");

                        if (string.IsNullOrEmpty(logContents))
                        {
                            newBodyElement = "Log File: " + logFileName + " was too big to be downloaded." + Environment.NewLine + newBodyElement;
                        }
                        else if (SaveLogFileToPath(log.GetAttribute("contents"), logFileName))
                        { // Remove attachements and instead create a link

                            newLinkElement += "<a href= 'file://" + logFileName + "/'> " + logFileName + " </a></td><td></td></tr>";
                        }
                    }
                    newLinkElement += "</table>";
                }

                // screenshot    
                if (screenshotElement != null)
                {
                    newLinkElement += "<table><tr><td></td></tr><tr><td> Screen Shot </td></tr>";
                    string screenShotPath = Path.Combine(_logPath, "Screenshot" + screenshotElement.GetAttribute("capturedate").Replace(" ", "-").Replace(":", "") + ".jpg");

                    if (SaveScreenshotToPath(screenshotElement.GetAttribute("contents"), screenShotPath))
                    {
                        newLinkElement += "<a href= 'file://" + screenShotPath + "/'> " + screenShotPath + " </a></td></tr></table>";

                    }

                    newLinkElement += "</table>";
                }


                // Orderxml 
                if (orderXmlNode != null)
                {
                    newLinkElement += "<table><tr><td></td></tr><tr><td> OrderXml </td></tr>";
                    string orderFileName = Path.Combine(_logPath, orderXmlNode.GetAttribute("filename"));
                    string orderContents = orderXmlNode.GetAttribute("contents");
                    if (string.IsNullOrEmpty(orderContents))
                    {
                        newBodyElement = "Log File: " + orderFileName + " was not found." + Environment.NewLine + newBodyElement;
                    }
                    else if (SaveFileToPath(orderContents, orderFileName))
                    {
                        newLinkElement += "<a href= 'file://" + orderFileName + "/'> " + orderFileName + " </a></td></tr></table>";
                    }
                }


                if (String.IsNullOrEmpty(body))
                {
                    body = newLinkElement + Environment.NewLine;
                }
                else
                {
                    body = body + Environment.NewLine + newLinkElement + Environment.NewLine;
                }
            }

            // Need to check for mobile logs
            XmlNode customerLogsNode = CommandXml.DocumentElement.SelectSingleNode("CUSTOMERLOGS");

            if (customerLogsNode != null)
            {

                newLinkElement += "<table><tr><td></td></tr><tr><td> Customer Log Files  </td></tr>";

                XmlNodeList customerLog = customerLogsNode.SelectNodes("CUSTOMERLOG");

                foreach (XmlElement log in customerLog)
                {
                    string newBodyElement = string.Empty;

                    string logFileName = Path.Combine(_logPath, log.GetAttribute("filename")) + ".zip";
                    string logContents = log.GetAttribute("contents");

                    if (string.IsNullOrEmpty(logContents))
                    {
                        newBodyElement = "Log File: " + logFileName + " was too big to be downloaded." + Environment.NewLine + newBodyElement;
                    }
                    else if (SaveLogFileToPath(logContents, logFileName))
                    {
                        // Removed attachements and instead created a link
                        newLinkElement += "<a href= 'file://" + logFileName + "/'> " + logFileName + " </a></td><td></td></tr>";
                    }

                    newLinkElement += "</table>";

                    if (String.IsNullOrEmpty(body))
                    {
                        body = newLinkElement + Environment.NewLine;
                    }
                    else
                    {
                        body = body + Environment.NewLine + newLinkElement + Environment.NewLine;
                    }
                }
            }

            NEXTEP.Gateway.Common.Utilities.Email.SendEmail(fromaddress, toaddress, subject, body, 0, null);
        }

        // saving contents to file for logs
        public bool SaveLogFileToPath(string logFileData, string path)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(logFileData);
                File.WriteAllBytes(path, bytes);
                return true;
            }
            catch (Exception ex)
            {
                //TODO: Should be error level logging
                Log.Logger.Publish(Log.LogLevel.Informational, "Unable to save zipped log to path " + path);
                Log.Logger.Publish(ex);
                return false;
            }
        }

        public bool SaveScreenshotToPath(string screenshotData, string path)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(screenshotData);
                File.WriteAllBytes(path, bytes);
                return true;
            }
            catch (Exception ex)
            {
                //TODO: Should be error level logging
                Log.Logger.Publish(Log.LogLevel.Informational, "Unable to save screen shot to path " + path);
                Log.Logger.Publish(ex);
                return false;
            }
        }

        // saving contenets to file for orderXml, Process and fileInfo
        public bool SaveFileToPath(string orderXmlData, string path)
        {
            try
            {
                File.WriteAllText(path, orderXmlData);
                return true;
            }
            catch (Exception ex)
            {
                //TODO: Should be error level logging
                Log.Logger.Publish(Log.LogLevel.Informational, "Unable to save OrderXml to path " + path);
                Log.Logger.Publish(ex);
                return false;
            }
        }
    }
}
