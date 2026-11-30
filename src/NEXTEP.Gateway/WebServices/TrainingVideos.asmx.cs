using System;
using System.Data;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using System.Xml;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Text;
using System.IO;
using System.Configuration;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.WebServices
{
    /// <summary>
    /// Summary description for TrainingVideos
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class TrainingVideos : System.Web.Services.WebService
    {

        [WebMethod]
        public string GetTrainingVideos(string companyId)
        {
            PublicWSLogger.LogWebService(companyId, string.Empty, "TrainingVideos", "GetTrainingVideos", false);
            return string.Empty;
            /*
            return NEXTEP.Gateway.Common.API.TrainingVideos.GetTrainingVideos(companyId);
             * */
        }
    }
}
