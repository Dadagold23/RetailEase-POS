using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
    class RefundLoyalty : BaseCommand
    {
        public override void Parse()
        {
            try
            {
                string pcid = CommandXml.DocumentElement.GetAttribute("pcid");
                string number = CommandXml.DocumentElement.GetAttribute("number");
                int source = int.TryParse(CommandXml.DocumentElement.GetAttribute("source"), out source) ? source : 0;
                int activity = int.TryParse(CommandXml.DocumentElement.GetAttribute("activity"), out activity) ? activity : 0;
                string creditCardLogId = CommandXml.DocumentElement.GetAttribute("creditcardlogid");
                decimal amount = Convert.ToDecimal(CommandXml.DocumentElement.GetAttribute("amount"));
                DateTime tmInsertTime = Convert.ToDateTime(CommandXml.DocumentElement.GetAttribute("tminserttime"));
                Logger.Publish(Log.LogLevel.Informational, $"REFUNDLOYALTY - Loyalty Activity table input for PCID: {pcid}, Account Number: {number}, source: {source}, activity: {activity}, Credit Card Log Id: {creditCardLogId}, Amount: {amount}, TM Insert Time: {tmInsertTime}");

                string cleanCommandXml = System.Net.WebUtility.HtmlDecode(CommandXml.OuterXml);
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(cleanCommandXml);
                string creditCardXml = "";
                if (doc.SelectSingleNode("./REFUNDLOYALTY/CREDITDEBIT") != null)
                {
                    creditCardXml = doc.SelectSingleNode("./REFUNDLOYALTY/CREDITDEBIT").OuterXml ?? string.Empty;
                }

                string companyCode = Locations.GetLocation(Location.LocationId).CompanyIdentifier;

                using (SqlConnection connection = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
                {
                    using (SqlCommand command = new SqlCommand("LoyaltyActivity_Create", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        Guid? creditCardLogIdCleaned = null;
                        if (!string.IsNullOrEmpty(creditCardLogId))
                        {
                            creditCardLogIdCleaned = new Guid(creditCardLogId);
                        }
                        command.Parameters.Add(new SqlParameter("@Pcid", SqlDbType.VarChar) { Value = pcid });
                        command.Parameters.Add(new SqlParameter("@ActivityType", SqlDbType.Int) { Value = activity });
                        command.Parameters.Add(new SqlParameter("@Source", SqlDbType.Int) { Value = source });
                        command.Parameters.Add(new SqlParameter("@AccountNumber", SqlDbType.VarChar) { Value = number });
                        command.Parameters.Add(new SqlParameter("@Amount", SqlDbType.Money) { Value = amount });
                        command.Parameters.Add(new SqlParameter("@CreditCardLogId", SqlDbType.UniqueIdentifier) { Value = creditCardLogIdCleaned });
                        command.Parameters.Add(new SqlParameter("@CreditCardXml", SqlDbType.Xml) { Value = creditCardXml });
                        command.Parameters.Add(new SqlParameter("@TMInsertTime", SqlDbType.DateTime) { Value = tmInsertTime });
                        command.Parameters.Add(new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier) { Value = Guid.Parse(Location.LocationId) });

                        try
                        {
                            if (connection.State == ConnectionState.Closed)
                            {
                                connection.Open();
                            }
                            command.ExecuteNonQuery();
                        }
                        catch (Exception ex)
                        {
                            Logger.Publish(ex);
                        }
                        finally
                        {
                            connection.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "Exception in RefundLoyalty for Loyalty Activity table.");
                Logger.Publish(ex);
            }
        }
    }
}
