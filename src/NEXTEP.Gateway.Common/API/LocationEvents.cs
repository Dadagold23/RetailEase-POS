using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using NEXTEP.Gateway.Common.Utilities;
using System.Net.Mail;
using System.Xml;
using NEXTEP.Common.Enumerations;
using NEXTEP.Common;

namespace NEXTEP.Gateway.Common.API
{
    public class LocationEvents : IDisposable
    {
        private const string SUBJECT = "Location: {0}, Device: {1} has raised an event";
        private const string SMSBODY = "Location: {0} - (1), Device: {2}, Event: {3}, Event Time: {4}";
        
        private bool disposed = false;
        
        public static void  Create(string companyIdentifier, string locationIdentifier, string pcid, DateTime dateTime, int severity, int sourceType, int eventType, string description,
            System.Xml.XmlElement actionXml)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[12];
                prm[0] = new SqlParameter("@LocationEventId", SqlDbType.UniqueIdentifier);
                prm[0].Direction  = ParameterDirection.Output;
                prm[1] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 256);
                prm[1].Value = companyIdentifier;
                prm[2] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 256);
                prm[2].Value = locationIdentifier;
                prm[3] = new SqlParameter("@PcId", SqlDbType.VarChar, 25);
                prm[3].Value = pcid.Split(':')[0];
                prm[4] = new SqlParameter("@EventDate", SqlDbType.DateTime);
                prm[4].Value = dateTime;
                prm[5] = new SqlParameter("@Severity", SqlDbType.Int);
                prm[5].Value = severity;
                prm[6] = new SqlParameter("@SourceType", SqlDbType.Int);
                prm[6].Value = sourceType;
                prm[7] = new SqlParameter("@Event", SqlDbType.VarChar, 256);
                prm[7].Value = eventType;
                prm[8] = new SqlParameter("@Description", SqlDbType.VarChar, 256);
                prm[8].Value = description;
                prm[9] = new SqlParameter("@LocationEventAlertDeliveryId", SqlDbType.UniqueIdentifier);
                prm[9].Direction = ParameterDirection.Output;
                

                prm[10] = new SqlParameter("@ActionXml", SqlDbType.Xml);
                if (actionXml != null)
                {
                    prm[10].Value = actionXml.OuterXml;
                }
                prm[11] = new SqlParameter("@LocationActionId", SqlDbType.UniqueIdentifier);
                prm[11].Direction = ParameterDirection.Output;
                
                //make empty parameters dbnull
                SqlHelper.NullifyEmptyParameters(prm);

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationEvents_SaveLocationEvent", prm);

                //a location event delivery record was returned. This means that an immediate alert needs to fire.
                if (prm[9].Value != null && prm[9].Value != DBNull.Value)
                {
                    Guid locationEventAlertDeliveryId = (Guid)prm[9].Value;
                    DataRow dr = GetLocationEventAlertDelivery(locationEventAlertDeliveryId);
                    LocationEventAlertLevel.AlertDeliveryType deliveryType = (LocationEventAlertLevel.AlertDeliveryType)Enum.Parse(typeof(LocationEventAlertLevel.AlertDeliveryType), Convert.ToString(dr["DeliveryType"]), true);
                    string email;
                    if (deliveryType == LocationEventAlertLevel.AlertDeliveryType.SMS)
                    {
                        email = Convert.ToString(dr["SMS"]);
                    }
                    else
                    {
                        email = Convert.ToString(dr["Email"]);
                    }

                    Guid? actionId = null;
                    XmlElement actionStateXml = null;
                    NEXTEP.Common.Enumerations.ActionType actionType = NEXTEP.Common.Enumerations.ActionType.EnablePaymentMethod;
                    string actionDescription = null;
                    try
                    {
                        if (actionXml != null && prm[11].Value != null && prm[11].Value != DBNull.Value)
                        {
                            actionType = (NEXTEP.Common.Enumerations.ActionType)int.Parse(actionXml.GetAttribute("actiontype")); 
                            actionStateXml = (XmlElement)actionXml.FirstChild;
                            actionDescription = actionXml.GetAttribute("description");
                            actionId = (Guid)prm[11].Value;
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(new Exception("Error while parsing the action xml", ex));
                    }


                    LocationEvents.ProcessEvent( Company.GetCompanyFromCompanyIdentifier(companyIdentifier).CompanyId,
                                                                    locationEventAlertDeliveryId,
                                                                    Convert.ToString(dr["LocationIdentifier"]),
                                                                    Convert.ToString(dr["LocatonName"]),
                                                                    Convert.ToString(dr["PCid"]),
                                                                    email,
                                                                    Convert.ToString(dr["EventName"]),
                                                                    Convert.ToString(dr["EventDescription"]),
                                                                    deliveryType,
                                                                    Convert.ToDateTime(dr["EventDate"]),
                                                                    actionId, actionType, actionDescription, actionStateXml);
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataRow GetLocationEventAlertDelivery(Guid locationEventAlertDeliveryId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationEventAlertDeliveryId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationEventAlertDeliveryId;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationEvents_GetLocationEventAlertDelivery", prm);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    return ds.Tables[0].Rows[0];
                }
                else
                {
                    return null;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }


        public static DataSet GetWaitingLocationEventAlertDelivery()
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationEvents_GetWaitingLocationEventAlertDelivery");
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void CompleteLocationEventAlertDelivery(Guid locationEventAlertDeliveryId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationEventAlertDeliveryId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationEventAlertDeliveryId;
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationEvents_CompleteLocationEventAlertDelivery", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static int GetEventCount(string companyIdentifier, string locationIdentifier, string pcid, int eventType)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 256);
                prm[0].Value = companyIdentifier;
                prm[1] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 256);
                prm[1].Value = locationIdentifier;
                prm[2] = new SqlParameter("@PcId", SqlDbType.VarChar, 25);
                prm[2].Value = pcid;
                prm[3] = new SqlParameter("@Event", SqlDbType.VarChar, 256);
                prm[3].Value = eventType;

                DataSet ds;

                //execute stored procedure
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationEvents_GetLocationEventCount", prm);

                if (ds != null)
                {
                    if (ds.Tables.Contains("Table") == true)
                    {
                        int result = 0;

                        int.TryParse(ds.Tables["Table"].Rows[0]["Column1"].ToString(), out result);

                        return result;
                    }
                    else
                    {
                        return 0;
                    }
                }
                else
                {
                    return 0;
                }                
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return 0;
            }
            finally
            {
                sqlConn.Close();
            }
        }


        private static string _pathToCarriersXml;

        public static string PathToCarriersXml
        {
            get { return _pathToCarriersXml; }
            set { _pathToCarriersXml = value; }
        }

        /// <summary>
        /// a helper method to get the header from an html string
        /// </summary>
        /// <param name="html">the html to pass in with the header</param>
        /// <returns>the beginning of the html document to the </header> tag.</returns>
        private static string HelperGetHeaderFromHTMLString(string htmlTemplate)
        {
            string header = "";
            bool isHtmlStringWithHeader = htmlTemplate.IndexOf("</head>") > 0;

            if (isHtmlStringWithHeader)
            {
                header = (string)htmlTemplate.Clone();
                header = header.Substring(0, header.IndexOf("</head>") + "</head>".Length);
            }

            return header;
        }
        /// <summary>
        /// processes an alert, sends the message to the alert recipient
        /// </summary>
        /// <param name="locationEventId"></param>
        public static void ProcessEvent(string companyId, Guid locationEventAlertDeliveryId, string locationIdentifier, string location,
                                            string device, string email, string eventName, string eventDescription,
                                           Common.API.LocationEventAlertLevel.AlertDeliveryType deliveryType, DateTime eventDate,
                                            Guid? locationActionId, NEXTEP.Common.Enumerations.ActionType actionType,
                                            string actionDescription, XmlElement actionStateXml)
        {
            //process the event and send the message
            if (email == null || email.Length < 5)
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "LocationEventAlerts.ProcessEvent Invalid email address for event. Email: " + email + ", locationEventAlertDeliveryId: " + locationEventAlertDeliveryId);
                Common.API.LocationEvents.CompleteLocationEventAlertDelivery(locationEventAlertDeliveryId);
                return;
            }

            Locations loc = Locations.GetLocation(companyId, locationIdentifier);

            //don't deliver an event to NEXTEP if outside of the location's support hours
            if (email.ToLower() == ConfigurationManager.AppSettings["nextepAlertEmail"] && !loc.IsCurrentlyWithinSupportedHours)
            {
                Common.API.LocationEvents.CompleteLocationEventAlertDelivery(locationEventAlertDeliveryId);
                return;
            }

            string subject = string.Format(SUBJECT, location, device);
            string body;

            if (deliveryType == NEXTEP.Gateway.Common.API.LocationEventAlertLevel.AlertDeliveryType.Email)
            {
                if (locationActionId != null && locationActionId != Guid.Empty)
                {
                    //build the link for the action if one exists
                    string actionLink = LocationAction.GetLinkForAction(locationActionId.Value, actionType, actionDescription, actionStateXml);

                    //Getting a formatting error because single { or } make the format command think it needs to replace it. 
                    // we are going to handle the problem by spliting the head from the html, send the body that contains the string replace {} 
                    //  characters to the format command, and then prepend back on the header.
                    string htmlTemplate = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(EmailTemplate.LocationEventEmailWithAction);

                    string header = HelperGetHeaderFromHTMLString(htmlTemplate);


                    bool isHtmlStringWithHeader = htmlTemplate.IndexOf("</head>") > 0;

                    if (!String.IsNullOrWhiteSpace(header))
                    {
                        htmlTemplate = htmlTemplate.Substring(header.Length, htmlTemplate.Length - header.Length);
                    }

                    body = string.Format(htmlTemplate,
                                    location, locationIdentifier, device, eventName, eventDescription, eventDate.ToString("MM/dd/yyyy hh:mm:ss tt"), actionLink);

                    body = header + body;
                }
                else
                {
                    string htmlTemplate = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(EmailTemplate.LocationEventEmail);

                    string header = HelperGetHeaderFromHTMLString(htmlTemplate);


                    bool isHtmlStringWithHeader = htmlTemplate.IndexOf("</head>") > 0;

                    if (!String.IsNullOrWhiteSpace(header))
                    {
                        htmlTemplate = htmlTemplate.Substring(header.Length, htmlTemplate.Length - header.Length);
                    }


                    body = string.Format(htmlTemplate,
                                    location, locationIdentifier, device, eventName, eventDescription, eventDate.ToString("MM/dd/yyyy hh:mm:ss tt"));
                    body = header + body;
                }
                SendEmail(email, subject, body, true);
            }
            else
            {

                body = string.Format(SMSBODY, location, locationIdentifier, device, eventDescription, eventDate);
                try
                {
                    string toNumber = email;
                    SmsProvider sms = new SmsProvider();
                    sms.SendSMS(toNumber, body);
                    string connString = Database.GetTransDBConnectionString(companyId);
                    WriteSmsToDatabase smsWriter = new WriteSmsToDatabase(locationIdentifier, SmsContext.LocationMessages, "Sent", string.Empty, connString);
                    smsWriter.Save();
                }
                catch (Exception ex)
                {
                    Logger.Publish(new Exception("Error while sending SMS", ex));
                }
                
            }

            //update the processed event to be completed
            Common.API.LocationEvents.CompleteLocationEventAlertDelivery(locationEventAlertDeliveryId);
        }

        /// <summary>
        /// sends an email
        /// </summary>
        private static void SendEmail(string toAddress, string subject, string body, bool html)
        {
            try
            {
                SmtpClient client = new SmtpClient();
                MailAddress from = new MailAddress(NEXTEP.Gateway.Common.Properties.Settings.Default.Default_From_Email);
                MailAddress to = new MailAddress(toAddress);
                MailMessage msg = new MailMessage(from, to);
                msg.Body = body;
                msg.Subject = subject;
                msg.IsBodyHtml = html;
                client.Send(msg);
                client.Dispose();
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }


        #region \\\\\ Dispose \\\\\
        public void Dispose()
        {
            // dispose of the managed and unmanaged resources
            Dispose(true);

            // tell the GC that the Finalize process no longer needs
            // to be run for this object.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposeManagedResources)
        {
            // process only if mananged and unmanaged resources have
            // not been disposed of.
            if (!this.disposed)
            {
                if (disposeManagedResources)
                {
                    // dispose managed resources                    
                }
                // dispose unmanaged resources
                disposed = true;
            }
            else
            {
                // do nothing
            }
        }
        #endregion


        public static int MaxLocationEventAge
        {
            get
            {
                return Properties.Settings.Default.Max_Location_Event_Age;
            }
        }


        public static void WriteFromXml(string companyIdentifier, string locationIdentifier, string eventXML)
        {
            try
            {
                //just skip if the companyid is bad
                if (Common.API.Company.GetCompanyFromCompanyIdentifier(companyIdentifier) == null)
                {
                    return;
                }

                //load eventXML as an xml document
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(eventXML);

                int oldEvents = 0;
                int maxAge = Common.API.LocationEvents.MaxLocationEventAge;

                //select all event nodes 
                XmlNodeList nodes = doc.DocumentElement.SelectNodes("//event");
                if (nodes.Count == 0)
                {
                    nodes = doc.DocumentElement.SelectNodes("//EVENT");
                }

                foreach (XmlElement eventXml in nodes)
                {
                    DateTime eventDate = Convert.ToDateTime(eventXml.GetAttribute("datetime"));
                    
                    if (Math.Abs(DateTime.Now.Subtract(eventDate).TotalDays) > maxAge)
                    {
                        oldEvents++;
                    }
                    else
                    {
                        XmlElement actionXml = (XmlElement)eventXml.SelectSingleNode("./ACTION");
                        Common.API.LocationEvents.Create(companyIdentifier, locationIdentifier, eventXml.GetAttribute("pcid"), eventDate,
                            Convert.ToInt32(eventXml.GetAttribute("severity")), Convert.ToInt32(eventXml.GetAttribute("sourcetype")),
                            Convert.ToInt32(eventXml.GetAttribute("event")), eventXml.GetAttribute("description"), actionXml);
                    }
                }

                if (oldEvents > 0)
                {
                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "LocationEvents.Write - companyIdentifier: " + companyIdentifier + ", locationIdentifier: " + locationIdentifier + ", have reported " + oldEvents.ToString() + " events with an old event date");
                }
            }
            catch (Exception ex)
            {
                if (locationIdentifier == null) locationIdentifier = String.Empty;
                if (companyIdentifier == null) companyIdentifier = String.Empty;

                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "LocationEvents.Write threw an exception. Passed in companyIdentifier: " + companyIdentifier + ", locationIdentifier: " + locationIdentifier);
                Common.API.Logger.Publish(ex);
                throw;
            }
        }
    }
}
