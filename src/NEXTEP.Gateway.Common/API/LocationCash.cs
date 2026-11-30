using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
    public class LocationCash
    {
        private const string TENDERTABELNAME = "CASH";
        private const string CASHTRANSACTIONLOGTABLENAME = "CASHTRANSACTIONLOG";
        private const string CASHLEVELSTABLENAME = "CASHLEVELS";
        private const string ORDERTABLENAME = "ORDER";

        public enum CASH_UPDATE_RETURN_CODE
        {
            RC_ERROR,
            RC_SUCCESS,
            RC_INVALID_XML,
            RC_INVALID_DATA,
            RC_UNABLE_TO_PROCESS_CASHLEVELS,
            RC_UNABLE_TO_PROCESS_CASHTRANSACTIONLOG,
            RC_UNABLE_TO_PROCESS_CASHTENDERED,
        }

        public static CASH_UPDATE_RETURN_CODE CashUpdate(string companyIdentifier, string locationIdentifier, string updateXMLData)
        {
             try
            {
                DataSet ds = new DataSet();
                ASCIIEncoding encoding = new ASCIIEncoding();
                MemoryStream ms = new MemoryStream(encoding.GetBytes(updateXMLData)); 
            
                try
                {
                    ds.ReadXml(ms);
                }
                catch (XmlException)
                {
                    // There is something wrong with the xml format.
                    return CASH_UPDATE_RETURN_CODE.RC_INVALID_XML; 
                }

                string orderId = "";

                if (ds.Tables.Contains(ORDERTABLENAME) == true)
                {
                    orderId = ds.Tables[ORDERTABLENAME].Rows[0]["unique-id"].ToString();
                }

                if (ds.Tables.Contains(TENDERTABELNAME) == true)
                {
                    foreach (DataRow dr in ds.Tables[TENDERTABELNAME].Rows)
                    {
                        // Process the CashTendered
                        if (UpdateCashTendered(companyIdentifier, locationIdentifier, orderId, dr) != CASH_UPDATE_RETURN_CODE.RC_SUCCESS)
                        {
                            return CASH_UPDATE_RETURN_CODE.RC_UNABLE_TO_PROCESS_CASHTENDERED;
                        }
                    }
                }

                if (ds.Tables.Contains(CASHLEVELSTABLENAME) == true)
                {
                    foreach (DataRow dr in ds.Tables[CASHLEVELSTABLENAME].Rows)
                    {
                        // Process the CashLevels
                        if (UpdateCashLevels(companyIdentifier, locationIdentifier, orderId, dr) != CASH_UPDATE_RETURN_CODE.RC_SUCCESS)
                        {
                            return CASH_UPDATE_RETURN_CODE.RC_UNABLE_TO_PROCESS_CASHLEVELS;
                        }
                    }
                }

                if (ds.Tables.Contains(CASHTRANSACTIONLOGTABLENAME) == true)
                {
                    foreach (DataRow dr in ds.Tables[CASHTRANSACTIONLOGTABLENAME].Rows)
                    {
                        // Process the CashTransactionLog
                        if (UpdateCashTransactionLog(companyIdentifier, locationIdentifier, orderId, dr) != CASH_UPDATE_RETURN_CODE.RC_SUCCESS)
                        {
                            return CASH_UPDATE_RETURN_CODE.RC_UNABLE_TO_PROCESS_CASHTRANSACTIONLOG;
                        }
                    }
                }


                return CASH_UPDATE_RETURN_CODE.RC_SUCCESS; 

            }
            catch (Exception)
            {
                return CASH_UPDATE_RETURN_CODE.RC_ERROR; 
            }

        }

        private static CASH_UPDATE_RETURN_CODE UpdateCashLevels(string companyIdentifier, string locationIdentifier, string orderId, DataRow dr)
        {
            string transactionDBConnectionString = Modules.GetSettingByCompanyIdentifier(companyIdentifier, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);
            try
            {
                //run stored procedure from transaction database
                SqlParameter[] prm = new SqlParameter[21];
                prm[0] = new SqlParameter("@locationIdentifier", SqlDbType.VarChar, 256);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@CashLevelId", SqlDbType.VarChar, 256);
                prm[1].Value = dr["cash-level-id"].ToString();
                prm[2] = new SqlParameter("@PcId", SqlDbType.VarChar, 8);
                prm[2].Value = dr["pcid"].ToString();
                prm[3] = new SqlParameter("@CashDeviceId", SqlDbType.Int);
                prm[3].Value = dr["cash-device-id"].ToString();
                prm[4] = new SqlParameter("@CurrencyId", SqlDbType.Int);
                prm[4].Value = dr["currency-id"].ToString();
                prm[5] = new SqlParameter("@One", SqlDbType.Int);
                prm[5].Value = Convert.ToInt32(dr["one"].ToString());
                prm[6] = new SqlParameter("@Two", SqlDbType.Int);
                prm[6].Value = Convert.ToInt32(dr["two"].ToString());
                prm[7] = new SqlParameter("@Five", SqlDbType.Int);
                prm[7].Value = Convert.ToInt32(dr["five"].ToString());
                prm[8] = new SqlParameter("@Ten", SqlDbType.Int);
                prm[8].Value = Convert.ToInt32(dr["ten"].ToString());
                prm[9] = new SqlParameter("@Twenty", SqlDbType.Int);
                prm[9].Value = Convert.ToInt32(dr["Twenty"].ToString());
                prm[10] = new SqlParameter("@Fifty", SqlDbType.Int);
                prm[10].Value = Convert.ToInt32(dr["Fifty"].ToString());
                prm[11] = new SqlParameter("@Hundred", SqlDbType.Int);
                prm[11].Value = Convert.ToInt32(dr["Hundred"].ToString());
                prm[12] = new SqlParameter("@OneReject", SqlDbType.Int);
                prm[12].Value = Convert.ToInt32(dr["one-reject"].ToString());
                prm[13] = new SqlParameter("@TwoReject", SqlDbType.Int);
                prm[13].Value = Convert.ToInt32(dr["two-reject"].ToString());
                prm[14] = new SqlParameter("@FiveReject", SqlDbType.Int);
                prm[14].Value = Convert.ToInt32(dr["five-reject"].ToString());
                prm[15] = new SqlParameter("@TenReject", SqlDbType.Int);
                prm[15].Value = Convert.ToInt32(dr["ten-reject"].ToString());
                prm[16] = new SqlParameter("@TwentyReject", SqlDbType.Int);
                prm[16].Value = Convert.ToInt32(dr["twenty-reject"].ToString());
                prm[17] = new SqlParameter("@FiftyReject", SqlDbType.Int);
                prm[17].Value = Convert.ToInt32(dr["fifty-reject"].ToString());
                prm[18] = new SqlParameter("@HundredReject", SqlDbType.Int);
                prm[18].Value = Convert.ToInt32(dr["hundred-reject"].ToString());
                prm[19] = new SqlParameter("@ResetDateTime", SqlDbType.DateTime);
                prm[19].Value = Convert.ToDateTime(dr["reset-date-time"].ToString());
                prm[20] = new SqlParameter("@LastUpdate", SqlDbType.DateTime);
                prm[20].Value = Convert.ToDateTime(dr["last-update"].ToString());

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "UpdateCashLevels", prm);

                return CASH_UPDATE_RETURN_CODE.RC_SUCCESS;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(new Exception("LocationCash - failed to update for company: " + companyIdentifier + ", location: " + locationIdentifier, ex));
                return CASH_UPDATE_RETURN_CODE.RC_ERROR;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private static CASH_UPDATE_RETURN_CODE UpdateCashTransactionLog(string companyIdentifier, string locationIdentifier, string orderId, DataRow dr)
        {
            string transactionDBConnectionString = Modules.GetSettingByCompanyIdentifier(companyIdentifier, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);

            try
            {
                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@locationIdentifier", SqlDbType.VarChar, 256);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@TransactionId", SqlDbType.VarChar, 256);
                prm[1].Value = dr["transaction-id"].ToString();
                prm[2] = new SqlParameter("@TransactionDateTime", SqlDbType.DateTime);
                prm[2].Value = Convert.ToDateTime(dr["transaction-datetime"].ToString());
                prm[3] = new SqlParameter("@PcId", SqlDbType.VarChar, 15);
                prm[3].Value = dr["pcid"].ToString();
                prm[4] = new SqlParameter("@Message", SqlDbType.VarChar, 500);
                prm[4].Value = dr["Message"].ToString();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "UpdateCashTransactionLog", prm);

                return CASH_UPDATE_RETURN_CODE.RC_SUCCESS;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(new Exception("LocationCash - failed to update for company: " + companyIdentifier + ", location: " + locationIdentifier, ex));
                return CASH_UPDATE_RETURN_CODE.RC_ERROR;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private static CASH_UPDATE_RETURN_CODE UpdateCashTendered(string companyIdentifier, string locationIdentifier, string orderId, DataRow dr)
        {
            string transactionDBConnectionString = Modules.GetSettingByCompanyIdentifier(companyIdentifier, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);

            try
            {
                //find transaction database connection string
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@locationIdentifier", SqlDbType.VarChar, 256);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@CashTenderedId", SqlDbType.UniqueIdentifier);
                prm[1].Value = Guid.NewGuid();
                prm[2] = new SqlParameter("@OrderId", SqlDbType.VarChar, 256);
                prm[2].Value = orderId;
                prm[3] = new SqlParameter("@CashTendered", SqlDbType.Money);
                prm[3].Value = Convert.ToDecimal(dr["cash-tendered"].ToString());
                prm[4] = new SqlParameter("@CashBack", SqlDbType.Money);
                prm[4].Value = Convert.ToDecimal(dr["cash-back"].ToString());

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "UpdateCashTendered", prm);

                return CASH_UPDATE_RETURN_CODE.RC_SUCCESS;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return CASH_UPDATE_RETURN_CODE.RC_ERROR;
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
