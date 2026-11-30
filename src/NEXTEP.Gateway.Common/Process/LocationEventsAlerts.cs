using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Threading;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net.Mail;

namespace NEXTEP.Gateway.Common.Process
{
    public class LocationEventsAlertsDeliveryProcess
    {
        //singleton for handling location event alerts
        private static LocationEventsAlertsDeliveryProcess _locationEventAlerts;
        
        private volatile static bool _processingEvents = false;
                
        private System.Threading.Timer _eventCheck;
       
        /// <summary>
        /// return the singleton instance of the LocationEVentsAlertsProcess
        /// </summary>
        /// <returns></returns>
        public static LocationEventsAlertsDeliveryProcess GetProcess()
        {
            if (_locationEventAlerts == null)
            {
                _locationEventAlerts = new LocationEventsAlertsDeliveryProcess();
            }

            return _locationEventAlerts;

        }

        /// <summary>
        /// Starts execution of the process
        /// </summary>
        public void Start(string carriersXmlPath)
        {
            NEXTEP.Gateway.Common.API.LocationEvents.PathToCarriersXml = carriersXmlPath;

            //timer fire every X seconds to process/age events
            _eventCheck = new System.Threading.Timer(new TimerCallback(ProcessEvents));
            _eventCheck.Change(0, Properties.Settings.Default.LocationEventAlerts_Delivery_Timer * 1000);

           Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "The Location Event Alert Delivery Process is now running");
        }

        /// <summary>
        /// Stops the process from executing
        /// </summary>
        public void Stop()
        {
            _eventCheck.Change(Timeout.Infinite, Timeout.Infinite);
            _eventCheck.Dispose();
            _eventCheck = null;

           Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "The Location Event Alert Delivery Process has stopped");
        }

    
        /// <summary>
        /// This method is called on a timer to process any alerts that are waiting to fire
        /// </summary>
        private void ProcessEvents(object state)
        {
            //check just in case timers start overlapping!
            if (_processingEvents)
            {
               Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Location Event Alert Processor events are overlapping! Need to increase the delay or change processing");
                return;
            }

            try
            {
                _processingEvents = true;
                //read from the processing table to figure out what events need process and preform any required escatations.
                //only get events that are for alerts over
                DataSet ds =Common.API.LocationEvents.GetWaitingLocationEventAlertDelivery();

                //bail out if there is nothing to process
                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    return;
                }

                string email = null;
                    
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                   Common.API.LocationEventAlertLevel.AlertDeliveryType deliveryType = (Common.API.LocationEventAlertLevel.AlertDeliveryType)Enum.Parse(typeof(Common.API.LocationEventAlertLevel.AlertDeliveryType), Convert.ToString(dr["DeliveryType"]), true);
                    if (deliveryType ==Common.API.LocationEventAlertLevel.AlertDeliveryType.SMS)
                    {
                        email = Convert.ToString(dr["SMS"]);
                        if (email == null || email.Length < 8)
                        {
                            email = Convert.ToString(dr["Email"]);
                            deliveryType = NEXTEP.Gateway.Common.API.LocationEventAlertLevel.AlertDeliveryType.Email;
                           Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, "LocationEventAlerts.ProcessEvents Changing Alert to email since SMS is not valid. Email: " + email);
                        }
                    }
                    else
                    {
                        email = Convert.ToString(dr["Email"]);
                    }

                    System.Xml.XmlElement actionStateXml = null;
                    if (dr["ActionStateXml"] != DBNull.Value && dr["ActionStateXml"].ToString().Length > 0)
                    {
                        System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                        doc.LoadXml(dr["ActionStateXml"].ToString());
                        actionStateXml = doc.DocumentElement;
                    }


                    //process the event and send the alert
                    NEXTEP.Gateway.Common.API.LocationEvents.ProcessEvent(dr["CompanyId"].ToString(),
                                                                    new Guid(dr["LocationEventAlertDeliveryId"].ToString()),
                                                                    Convert.ToString(dr["LocationIdentifier"]),
                                                                    Convert.ToString(dr["LocatonName"]),
                                                                    Convert.ToString(dr["PCid"]),
                                                                    email,
                                                                    Convert.ToString(dr["EventName"]),
                                                                    Convert.ToString(dr["EventDescription"]),
                                                                    deliveryType,
                                                                    Convert.ToDateTime(dr["EventDate"]),
                                                                    (dr["LocationActionId"] == DBNull.Value ? Guid.Empty : (Guid)dr["LocationActionId"]),
                                                                    (NEXTEP.Common.Enumerations.ActionType)Convert.ToInt32(dr["ActionType"]),
                                                                    dr["ActionDescription"].ToString(),
                                                                    actionStateXml);
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            finally
            {
                _processingEvents = false;
            }
        }


      
        
    }
}
