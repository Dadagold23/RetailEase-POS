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
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.Process
{
    public class LocationsNotReportingEvents
    {

        private System.Threading.Timer _eventCheck;
        private volatile bool _processingEvents;


        private static LocationsNotReportingEvents _locationEvents;
       
        /// <summary>
        /// retusn the singleton instance of the LocationsNotReportingEvents
        /// </summary>
        /// <returns></returns>
        public static LocationsNotReportingEvents GetProcess()
        {
            if (_locationEvents == null)
            {
                _locationEvents = new LocationsNotReportingEvents();
            }

            return _locationEvents;

        }

        /// <summary>
        /// Starts execution of the process
        /// </summary>
        public void Start()
        {
            _processingEvents = false;
            
            //timer fire every X seconds to process/age events
            _eventCheck = new System.Threading.Timer(new TimerCallback(ProcessEvents));
            _eventCheck.Change(0, Properties.Settings.Default.LocationsNotReportingEvents_Update_Timer * 1000);

           Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "The Locations Not Reporting Events Process is now running");
        }

        /// <summary>
        /// Stops the process from executing
        /// </summary>
        public void Stop()
        {
            _eventCheck.Change(Timeout.Infinite, Timeout.Infinite);
            _eventCheck.Dispose();
            _eventCheck = null;


           Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "The Locations Not Reporting Events Process has stopped");
        }

        /// <summary>
        /// This method is called on a timer to process any alerts that are waiting to fire
        /// </summary>
        private void ProcessEvents(object state)
        {
            //check just in case timers start overlapping!
            if (_processingEvents)
            {
               Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Locations Not Reporting Events process calls are overlapping! Need to increase the delay or change processing");
                return;
            }

            SqlConnection connection = new SqlConnection(NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring());
                
            try
            {
                _processingEvents = true;

                // Create the SqlConnection and SqlCommand objects for running the stored proceedure
                SqlCommand cmd = new SqlCommand();

                // Populate the SqlCommand paramaters
                cmd.CommandText = "LocationEvents_ProcessLocationsNotReportingEvents";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = connection;

                // Open the connection run the query and close the object when done.
                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            finally
            {
                connection.Close();
                _processingEvents = false;
            }
        }

    
    }
}
