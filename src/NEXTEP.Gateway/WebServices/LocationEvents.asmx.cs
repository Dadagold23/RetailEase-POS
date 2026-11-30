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
    /// Summary description for LocationEvents
    /// </summary>
    [WebService(Namespace = "http://reporting.nextepsystems.com/WebServices/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class LocationEvents : System.Web.Services.WebService
    {

        public LocationEvents()
        {
            //empty constructor
        }
    
        [WebMethod]
        public void Write(string companyIdentifier, string locationIdentifier, string eventXML)
        {
            if (!PublicWSLogger.IsCallerAllowed(companyIdentifier, locationIdentifier, "LocationEvents", "Write"))
            {
                return;
            }

            PublicWSLogger.LogWebService(companyIdentifier, locationIdentifier, "LocationEvents", "Write", true);

            NEXTEP.Gateway.Common.API.LocationEvents.WriteFromXml(companyIdentifier, locationIdentifier, eventXML);
        }
   
    }
}
