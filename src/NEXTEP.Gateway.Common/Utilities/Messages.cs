using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class Messages
    {
        private static System.Resources.ResourceManager _errorManager;
        private static System.Resources.ResourceManager _notificationManager;

        static Messages()
        {
            string appPath = Utilities.WebFilePathUtility.AppPath;
            _errorManager = new System.Resources.ResourceManager("Resources.ErrorMessages", System.Reflection.Assembly.Load("App_GlobalResources"));
            _notificationManager = new System.Resources.ResourceManager("Resources.NotificationMessages", System.Reflection.Assembly.Load("App_GlobalResources"));
        }
     
        /// <summary>
        /// returns a resource string from the global error message resource
        /// </summary>
        public static string GetErrorMessage(string key)
        {
            try
            {
                return _errorManager.GetString(key);
            }
            catch (Exception ex)
            {
                API.Logger.Publish(Log.LogLevel.Informational, "Message - no error message found for key: " + (key ?? "NULL") + ", ex: " + ex.Message);
            }

            return key;
        }

        /// <summary>
        /// returns a resource string from the global notification message resource
        /// </summary>
        public static string GetNotificationMessage(string key)
        {
            try
            {
                return _notificationManager.GetString(key);
            }
            catch (Exception ex)
            {
                API.Logger.Publish(Log.LogLevel.Informational, "Message - no notification message found for key: " + (key ?? "NULL") + ", ex: " + ex.Message);
            }

            return key;
        }
   
    }
}
