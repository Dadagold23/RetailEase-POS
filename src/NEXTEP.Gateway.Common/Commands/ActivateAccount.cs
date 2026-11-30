using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API.GuestAccounts;

namespace NEXTEP.Gateway.Common.Commands
{
    /// <summary>
    /// called from the TM to reload an existing ChargeableAccount (Declining Balance)
    /// </summary>
    class ActivateAccount : BaseCommand
    {
        public override void Parse()
        {
            bool success = false;
            StringBuilder sb = new StringBuilder();
            ResultsWriter.WriteStartElement("ACTIVATEACCOUNTRESPONSE");
            try
            {
                AccountActionType action = (AccountActionType)Convert.ToInt32(CommandXml.DocumentElement.GetAttribute("action"));
                string number = CommandXml.DocumentElement.GetAttribute("number");
                string type = CommandXml.DocumentElement.GetAttribute("type");
                string typeid = CommandXml.DocumentElement.GetAttribute("typeid");
                if (!string.IsNullOrWhiteSpace(typeid))
                {
                    type = GuestAccountLocalType.GetById(Company.CompanyIdentifier, int.Parse(typeid)).Name;
                }
                string creditcardlogid = CommandXml.DocumentElement.GetAttribute("creditcardlogid");
                int source = int.TryParse(CommandXml.DocumentElement.GetAttribute("source"), out source) ? source : 2;
                decimal amount = Convert.ToDecimal(CommandXml.DocumentElement.GetAttribute("amount"));
                string orderid = CommandXml.DocumentElement.GetAttribute("orderid");
                string uniqueorderitemid = CommandXml.DocumentElement.GetAttribute("uniqueorderitemid");
                decimal balance = 0;
                string cleanCommandXml = System.Net.WebUtility.HtmlDecode(CommandXml.OuterXml);
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(cleanCommandXml);
                string creditCardXml = "";
                if (doc.SelectSingleNode("./ACTIVATEACCOUNT/CREDITDEBIT") != null)
                {
                    creditCardXml = doc.SelectSingleNode("./ACTIVATEACCOUNT/CREDITDEBIT").OuterXml ?? string.Empty;
                }

                ResultsWriter.WriteAttributeString("action", ((int)action).ToString());
                ResultsWriter.WriteAttributeString("type", type);
                ResultsWriter.WriteAttributeString("amount", amount.ToString());
                ResultsWriter.WriteAttributeString("orderid", orderid);
                ResultsWriter.WriteAttributeString("number", number);

                int? guestAccountLocalId = GuestAccountLocal.GetIdByChargeableAccountTypeAndId(Location.LocationId, type, number, GuestAccountLocalUsageType.DecliningBalance);
                ResultsWriter.WriteAttributeString("validaccount", guestAccountLocalId.HasValue.ToString().ToLower());

                if (guestAccountLocalId.HasValue)
                {
                    decimal previousBalance = GuestAccountLocal.GetCurrentDecliningBalanceUsage(CompanyIdentifier, guestAccountLocalId.Value);
                    ResultsWriter.WriteAttributeString("previousbalance", previousBalance.ToString("0.00"));

                    switch (action)
                    {
                        case AccountActionType.Reload:
                            decimal newBalance = GuestAccountLocal.ReloadDecliningBalance(Location.LocationId, guestAccountLocalId.Value, amount, creditcardlogid, creditCardXml, uniqueorderitemid, source);

                            success = newBalance != previousBalance;
                            if (!success) { sb.AppendFormat("{0}", "Exceeds account balance limitations"); }
                            balance = newBalance;
                            ResultsWriter.WriteAttributeString("balance", balance.ToString("0.00"));

                            break;
                        case AccountActionType.VoidReload:
                            decimal refundAmount = GuestAccountLocal.RefundDecliningBalance(Location.LocationId, guestAccountLocalId.Value, amount);
                            success = refundAmount != 0;
                            if (!success) { sb.AppendFormat("{0}", "Card balance does not allow refund"); }
                            balance = previousBalance - refundAmount;
                            ResultsWriter.WriteAttributeString("balance", balance.ToString("0.00"));
                            ResultsWriter.WriteAttributeString("refundamount", refundAmount.ToString("0.00"));
                            break;
                    }
                }
                else
                {
                    sb.AppendFormat("{0}", "Account unable to be located");
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
            finally
            {
                ResultsWriter.WriteAttributeString("success", success.ToString().ToLower());
                ResultsWriter.WriteAttributeString("error", sb.ToString());
                ResultsWriter.WriteEndElement();
            }
        }
    }
}
