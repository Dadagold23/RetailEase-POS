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
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using System.IO;
using System.Text;

namespace NEXTEP.Gateway.WebServices
{
    /// <summary>
    /// Summary description for LocationEvents
    /// </summary>
    [WebService(Namespace = "http://reporting.nextepsystems.com/WebServices/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class LocationOrders : System.Web.Services.WebService
    {

        /// <summary>
        /// still used by legacy deli SUP customer
        /// </summary>
        [WebMethod]
        public void Write(string companyIdentifier, string locationIdentifier, string orderXml)
        {
            try
            {
                if (!PublicWSLogger.IsCallerAllowed(companyIdentifier, locationIdentifier, "LocationOrders", "Write"))
                {
                    return;
                }

                PublicWSLogger.LogWebService(companyIdentifier, locationIdentifier, "LocationOrders", "Write", true);
                int orderId;
                NEXTEP.Gateway.Common.API.OrderManagement.ProcessOrders(companyIdentifier, locationIdentifier, orderXml, out orderId);
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        /// <summary>
        /// still used by legacy deli SUP customer
        /// </summary>
        [WebMethod]
        public string CloseOrderWithParms(string companyIdentifier, string orderId, StoredProcedureLayout[] parms)
        {
            if (!PublicWSLogger.IsCallerAllowed(companyIdentifier, string.Empty, "LocationOrders", "CloseOrderWithParms"))
            {
                return string.Empty;
            }
            PublicWSLogger.LogWebService(companyIdentifier, string.Empty, "LocationOrders", "CloseOrderWithParms", true);

            string transactionDBConnectionString =Common.API.Modules.GetSettingByCompanyIdentifier(companyIdentifier, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);

            try
            {
                SqlParameter[] prm = new SqlParameter[parms.Length];

                int index = 0;

                foreach (StoredProcedureLayout spl in parms)
                {
                    if (spl.Length > 0)
                    {
                        prm[index] = new SqlParameter(spl.ColumnName, spl.DataType, spl.Length);
                    }
                    else
                    {
                        prm[index] = new SqlParameter(spl.ColumnName, spl.DataType);
                    }

                    Logger.Publish(NEXTEP.Log.LogLevel.Debug, "Adding parm...." + spl.ColumnName + ", " + spl.DataType.ToString() + ", " + spl.Value);

                    switch(spl.DataType)
                    {

                        case SqlDbType.DateTime:
                            prm[index].Value = DateTime.Parse(spl.Value);
                            break;
                        case SqlDbType.Int:
                            prm[index].Value = int.Parse(spl.Value);
                            break;
                        case SqlDbType.Bit:
                            switch(spl.Value.ToLower())
                            {
                                case "false":
                                    prm[index].Value = 0;
                                    break;
                                case "true":
                                    prm[index].Value = 1;
                                    break;
                            }
                            break;
                        case SqlDbType.UniqueIdentifier:
                            prm[index].Value = new Guid(spl.Value);
                            break;
                        case SqlDbType.VarChar:
                            prm[index].Value = spl.Value;
                            break;
                        default:
                            prm[index].Value = spl.Value;
                            break;

                    }

                    index++;
                }
                
                SqlHelper.NullifyEmptyParameters(prm);

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "ChangeOrderStatusParms", prm);

                return string.Empty;
            }
            catch (Exception ex)
            {
                if (companyIdentifier == null) companyIdentifier = String.Empty;
                if (orderId == null) orderId = String.Empty;

               Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "LocationOrders.CloseOrderWithParms threw an exception. Passed in companyIdentifier: " + companyIdentifier + ", orderId: " + orderId);
                Common.API.Logger.Publish(ex);
                return ex.ToString();
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
