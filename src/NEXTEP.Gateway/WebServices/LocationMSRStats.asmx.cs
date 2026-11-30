using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Xml;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.WebServices
{
    /// <summary>
    /// Summary description for LocationMSRStats
    /// </summary>
    [WebService(Namespace = "http://www.mynextep.com/WebServices/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class LocationMSRStats : System.Web.Services.WebService
    {

        /// <summary>
        /// Class constructor.
        /// </summary>
        public LocationMSRStats()
        {
            //empty constructor
        }

        [WebMethod]
        public void Write(string companyIdentifier, string locationIdentifier, string eventXML)
        {
            if (!PublicWSLogger.IsCallerAllowed(companyIdentifier, locationIdentifier, "LocationMSRStats", "Write"))
            {
                return;
            }

            PublicWSLogger.LogWebService(companyIdentifier, locationIdentifier, "LocationMSRStats", "Write", true);

            NEXTEP.Gateway.Common.API.LocationMSRStats.WriteFromXml(companyIdentifier, locationIdentifier, eventXML);
        }

       
    }
}
