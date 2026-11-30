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
    [WebService(Namespace = "http://reporting.nextepsystems.com/WebServices/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class LocationAlerts : System.Web.Services.WebService
    {

        public LocationAlerts()
        {
            //empty constructor
        }
        
        [WebMethod]
        public void SendSMS(string companyId, string locationId, int alertId, string alertMessage)
        {
            if (!PublicWSLogger.IsCallerAllowed(companyId, locationId, "LocationAlerts", "SendSMS"))
            {
                return;
            }
            PublicWSLogger.LogWebService(companyId, locationId, "LocationAlerts", "SendSMS", false);

            /*
            SqlConnection oSqlConnection = new SqlConnection(Database.GetMyNextepConnectionSring());

            try
            {
                //bail out if there is nothing to send
                if (companyId == null || companyId.Length == 0 || locationId == null || locationId.Length == 0)
                {
                    return;
                }

                SqlParameter[] oSqlParameter = new SqlParameter[3];
                oSqlParameter[0] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 10);
                oSqlParameter[0].Value = companyId;
                oSqlParameter[1] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                oSqlParameter[1].Value = locationId;
                oSqlParameter[2] = new SqlParameter("@AlertId", SqlDbType.Int);
                oSqlParameter[2].Value = alertId;

                DataSet ds = SqlHelper.ExecuteDataset(oSqlConnection, CommandType.StoredProcedure, "UserLocations_GetAlertRecipients", oSqlParameter);
                DataSet carriers = new DataSet();
                carriers.ReadXml(Server.MapPath("~") + @"/WebServices/Carriers.xml");
                oSqlConnection.Close();

                //pull from cache
                Company oCom = Company.GetCompanyFromCompanyIdentifier(companyId); // new Company(companyId, true);
                if (oCom == null)
                {
                    return;
                }
                Locations oLoc = Locations.GetLocation(oCom.CompanyId, locationId);
                
                alertMessage = alertMessage.Replace(locationId, oLoc.Name);

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    if (dr["phoneNumber"].ToString().Contains("@"))
                    {
                        SendEmail(dr["phoneNumber"].ToString(), alertMessage);
                    }
                    else
                    {
                        foreach (DataRow drc in carriers.Tables[0].Rows)
                        {
                            SendEmail(dr["phoneNumber"].ToString() + "@" + drc["domain"].ToString(), alertMessage);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (locationId == null) locationId = String.Empty;
                if (companyId == null) companyId = String.Empty;

               Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, "LocationAlerts.SendSMS threw an exception. Passed in CompanyId: " + companyId + ", LocationId: " + locationId);
                Common.API.Logger.Publish(ex);
                throw;
            }
            finally
            {
                oSqlConnection.Close();
            }
             * */
        }

        /*
        private void SendEmail(string toAddress, string body)
        {
            SmtpClient client = new SmtpClient();
            MailAddress from = new MailAddress(NEXTEP.Gateway.Common.Utilities.Email.DefaultFromEmail);
            MailAddress to = new MailAddress(toAddress);
            MailMessage msg = new MailMessage(from, to);
            msg.Body = body;
            client.Send(msg);
        }
         * */

    }
}
