using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.WebServices
{
    /// <summary>
    /// Summary description for LocationStatus
    /// </summary>
    [WebService(Namespace = "http://reporting.nextepsystems.com/WebServices/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class LocationStatus : System.Web.Services.WebService
    {

        public LocationStatus()
        {
            //empty constructor
        }

        [WebMethod]
        public void Write(string companyId, string locationId, string statusXML)
        {
            try
            {
                if (!PublicWSLogger.IsCallerAllowed(companyId, locationId, "LocationStatus", "Write"))
                {
                    return;
                }

                PublicWSLogger.LogWebService(companyId, locationId, "LocationStatus", "Write", true);
            
                NEXTEP.Gateway.Common.API.LocationStatus.Write(companyId, locationId, statusXML, true);
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

    }
}
