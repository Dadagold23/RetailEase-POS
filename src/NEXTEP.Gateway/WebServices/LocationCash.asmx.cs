using System;
using System.Net.Mail;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;


namespace NEXTEP.Gateway.WebServices
{
    /// <summary>
    /// This service will update the following tables with data from the Kiosks.
    /// CashLevels
    /// CashTransactionLog
    /// CasTendered
    /// </summary>
    [WebService(Namespace = "http://reporting.nextepsystems.com/WebServices/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class LocationCash : System.Web.Services.WebService
    {
 
      

        [WebMethod]
        public NEXTEP.Gateway.Common.API.LocationCash.CASH_UPDATE_RETURN_CODE CashUpdate(string companyIdentifier, string locationIdentifier, string updateXMLData)
        {
            if (!PublicWSLogger.IsCallerAllowed(companyIdentifier, locationIdentifier, "LocationCash", "CashUpdate"))
            {
                return Common.API.LocationCash.CASH_UPDATE_RETURN_CODE.RC_SUCCESS;
            }

            PublicWSLogger.LogWebService(companyIdentifier, locationIdentifier, "LocationCash", "CashUpdate", true);

            return NEXTEP.Gateway.Common.API.LocationCash.CashUpdate(companyIdentifier, locationIdentifier, updateXMLData);  
        }

     
    }
}
