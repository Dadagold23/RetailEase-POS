using System;
using System.Data;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using System.IO;
using System.Text;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.WebServices
{
    /// <summary>
    /// Summary description for LocationUsers
    /// </summary>
    [WebService(Namespace = "http://reporting.nextepsystems.com/WebServices/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class LocationUsers : System.Web.Services.WebService
    {
        /// <summary>
        /// deprecated! need to remove eventually
        /// </summary>
        [WebMethod(false)]
        public void UpdateUsers(string companyIdentifier, string locationIdentifier, string usersXml)
        {
            try
            {
                if (!PublicWSLogger.IsCallerAllowed(companyIdentifier, locationIdentifier, "LocationUsers", "UpdateUsers"))
                {
                    return;
                }

                PublicWSLogger.LogWebService(companyIdentifier, locationIdentifier, "LocationUsers", "UpdateUsers", true);

                Common.API.SystemManagement.WriteUsers(companyIdentifier, locationIdentifier, usersXml);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }
    }
}
