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
using System.Web.Script.Services;
using System.Data;
using NEXTEP.Gateway.Common.Utilities; 

namespace NEXTEP.Gateway.WebServices
{
    /// <summary>
    /// Summary description for ThemeSync
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class ThemeSync : System.Web.Services.WebService
    {

        [WebMethod]
        public string GetEntries(string themeName)
        {
            PublicWSLogger.LogWebService(string.Empty, string.Empty, "ThemeSync", "GetEntries", false);
            return string.Empty;

            /*
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@ThemeName", SqlDbType.VarChar, 256);
                prm[0].Value = themeName;

                //make empty parameters dbnull
                SqlHelper.NullifyEmptyParameters(prm);

                DataSet dsEntries = new DataSet("CompanyLocationsForTheme");

                //execute stored procedure
                dsEntries = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationsByCompanyAndTheme", prm);

                string xmlData = "";

                if (dsEntries != null)
                {
                    xmlData = dsEntries.GetXml();
                }

                return xmlData;
            }
            catch
            {
                return "";
            }
            finally
            {
                sqlConn.Close();
            }
             * */
        }

    }
}
