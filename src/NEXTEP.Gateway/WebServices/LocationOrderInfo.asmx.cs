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
    /// Summary description for LocationOrderInfo
    /// </summary>
    [WebService(Namespace = "http://reporting.nextepsystems.com/WebServices/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class LocationOrderInfo : System.Web.Services.WebService
    {

        [WebMethod]
        public void WriteOrderTime(string companyIdentifier, string locationIdentifier, string orderTimeXml)
        {
            if (!PublicWSLogger.IsCallerAllowed(companyIdentifier, locationIdentifier, "LocationOrderInfo", "WriteOrderTime"))
            {
                return;
            }
            
            PublicWSLogger.LogWebService(companyIdentifier, locationIdentifier, "LocationOrderInfo", "WriteOrderTime", true);
            NEXTEP.Gateway.Common.API.OrderManagement.WriteOrderTime(companyIdentifier, locationIdentifier, orderTimeXml);
        }

        [WebMethod]
        public void WriteImpressions(string companyIdentifier, string locationIdentifier, string impressionXml)
        {
            if (!PublicWSLogger.IsCallerAllowed(companyIdentifier, locationIdentifier, "LocationOrderInfo", "WriteImpressions"))
            {
                return;
            }

            PublicWSLogger.LogWebService(companyIdentifier, locationIdentifier, "LocationOrderInfo", "WriteImpressions", true);
            NEXTEP.Gateway.Common.API.Impression.WriteImpressions(companyIdentifier, locationIdentifier, impressionXml);
        }
    }
}
