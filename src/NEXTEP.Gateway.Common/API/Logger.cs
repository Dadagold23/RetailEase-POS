using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Log;

namespace NEXTEP.Gateway.Common.API
{
    public class Logger
    {

        /// <summary>
        /// Wrapper for the NEXEP.Log.Logger.Publish method. adds the current session and user to the log entry
        /// </summary>
        /// <param name="logLevel"></param>
        /// <param name="message"></param>
        public static void Publish(NEXTEP.Log.LogLevel logLevel, string message)
        {
            

            if (HttpContext.Current != null )
            {
                string sessionId;
                if (HttpContext.Current.Session != null)
                {
                    sessionId = HttpContext.Current.Session.SessionID;
                }
                else
                {
                    sessionId = string.Empty;
                }

                string userName;


                if (HttpContext.Current.User != null && HttpContext.Current.User.Identity != null)
                {
                    userName = HttpContext.Current.User.Identity.Name;
                }
                else
                {
                    userName = string.Empty;
                }

                message = string.Format("{0}\t{1}\t{2}", sessionId, userName, message);
            }

            NEXTEP.Log.Logger.Publish(logLevel, message);
        }

        public static void Publish(Exception ex)
        {
            if (HttpContext.Current != null)
            {
                Publish(NEXTEP.Log.LogLevel.Informational, "Exception!");
            }

            NEXTEP.Log.Logger.Publish(ex);
        }
    }
}
