using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NEXTEP.Log;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using System.Xml;
using NEXTEP.Gateway.Common.API;
using NEXTEP.PriceFormula.Data;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.Commands
{
    class ChargeableAccountLookup : BaseCommand
    {
        public override void Parse()
        {
            try
            {
                string accountNumber = CommandXml.DocumentElement.GetAttribute("account");
                string accountType = CommandXml.DocumentElement.GetAttribute("accounttype");

                int? guestAccountLocalId = null;

                foreach (GuestAccountLocalUsageType usageType in (GuestAccountLocalUsageType[])Enum.GetValues(typeof(GuestAccountLocalUsageType)))
                {
                    guestAccountLocalId = GuestAccountLocal.GetIdByChargeableAccountTypeAndId(Location.LocationId, accountType, accountNumber, usageType);

                    if (guestAccountLocalId.HasValue)
                    {
                        //found an account break out of foreach
                        break;
                    }
                }

                if (guestAccountLocalId.HasValue)
                {
                    GuestAccountLocal guestAccountLocal = null;
                    if (guestAccountLocalId > 0)
                    {
                        guestAccountLocal = GuestAccountLocal.GetById(CompanyIdentifier, (int)guestAccountLocalId);
                    }

                    if (guestAccountLocal == null)
                    {
                        API.Logger.Publish(LogLevel.Informational, string.Format("ChargeableAccountLookup - {0}, guestaccountlocal record {1} does not exist", CompanyIdentifier, guestAccountLocalId));
                        SetErrorResult(1, "unable to retrieve account");
                        return;
                    }

                    //fail lookup for locked or archived accounts
                    if (guestAccountLocal.Status == StatusType.Locked || guestAccountLocal.Status == StatusType.Archived || guestAccountLocal.Status == StatusType.PendingActivation)
                    {
                        API.Logger.Publish(LogLevel.Informational, string.Format("ChargeableAccountLookup - {0}, guestaccountlocal record {1} is not active. Status: {2}", CompanyIdentifier, guestAccountLocalId, guestAccountLocal.Status));
                        SetErrorResult(1, "unable to retrieve account");
                        return;
                    }

                    //locations are tied to guest account record... so pull that and validate
                    GuestAccount ga = GuestAccount.GetById(CompanyIdentifier, guestAccountLocal.GuestAccountId.ToString(), 0, false, false, true, null, null);
                    if (ga == null)
                    {
                        API.Logger.Publish(LogLevel.Informational, string.Format("ChargeableAccountLookup - {0}, guestaccountlocal record {1} could not find guestaccount id: {2}.", CompanyIdentifier, guestAccountLocalId, guestAccountLocal.GuestAccountId));
                        SetErrorResult(1, "unable to retrieve account");
                        return;
                    }

                    bool found = false;
                    foreach (string locaitonId in ga.GetRelatedLocations()) //change guestaccount local types
                    {
                        if (Location.LocationId.ToUpper() == locaitonId.ToUpper())
                        {
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        API.Logger.Publish(LogLevel.Informational, string.Format("ChargeableAccountLookup - {0}, guestaccountlocal record {1} is not authorized for location {2}", CompanyIdentifier, guestAccountLocalId, LocationIdentifier));
                        SetErrorResult(1, "unable to retrieve account");
                        return;
                    }

                    GuestAccountLocalType localType = GuestAccountLocalType.GetById(CompanyIdentifier, guestAccountLocal.LocalTypeId);

                    ResultsWriter.WriteStartElement("ACCOUNT");

                    ResultsWriter.WriteAttributeString("firstname", ga.FirstName);
                    ResultsWriter.WriteAttributeString("lastname", ga.LastName);
                    ResultsWriter.WriteAttributeString("company", ga.Company);
                    ResultsWriter.WriteAttributeString("notes", ga.Notes);
                    ResultsWriter.WriteAttributeString("account", accountNumber);

                    switch (guestAccountLocal.UsageType)
                    {
                        case GuestAccountLocalUsageType.Open:
                            //open accounts have no validation... just return good to go
                            break;
                        case GuestAccountLocalUsageType.IncliningBalance:
                            //inclining balance accounts have a current balance and a balance limit. return both numbers

                            DateTime? forDate = null;
                            decimal balanceLimit = 0m;
                            decimal dailyLimit = 0m;
                            if (guestAccountLocal.UsageAmount != null)
                            {
                                balanceLimit = guestAccountLocal.UsageAmount.Value;
                            }
                            else if (guestAccountLocal.TypeUsageAmount != null)
                            {
                                balanceLimit = guestAccountLocal.TypeUsageAmount.Value;
                            }
                            if (localType.DailyUsageAmount != null)
                            {
                                dailyLimit = localType.DailyUsageAmount.Value;
                            }

                            //daily usage limit is enabled for this type. 
                            if (dailyLimit > 0)
                            {
                                DateTime tmp = DateTime.Now;
                                if (DateTime.TryParse(CommandXml.DocumentElement.GetAttribute("currentdate"), out tmp))
                                {
                                    forDate = tmp;
                                }
                            }

                            // figure out the the current usages 
                            GuestAccountLocal.UsagesValues usageValues = GuestAccountLocal.GetCurrentIncliningBalanceUsage(CompanyIdentifier, (int)guestAccountLocalId, forDate);
                            decimal balanceUsage = usageValues.TotalUsage == null ? 0m : usageValues.TotalUsage.Value;
                            decimal dailyBalanceUsage = usageValues.DailyUsage == null ? 0m : usageValues.DailyUsage.Value;

                            decimal maxCharge = balanceLimit - balanceUsage;

                            ResultsWriter.WriteAttributeString("balance", maxCharge.ToString("0.00"));

                            if (dailyLimit > 0)
                            {
                                // there is a daily limit, so calc the max daily charge. the actual max charge is the lesser of the 
                                // daily amount available and the total amount available
                                decimal dailyMax = dailyLimit - dailyBalanceUsage;
                                if (dailyMax < maxCharge)
                                {
                                    maxCharge = dailyMax;
                                }
                            }

                            if (maxCharge < 0)
                            {
                                maxCharge = 0;
                            }

                            ResultsWriter.WriteAttributeString("dailylimit", maxCharge.ToString("0.00"));
                            API.Logger.Publish(LogLevel.Informational, $"ChargeableAccountLookup - { CompanyIdentifier }, guestaccountlocalId: { guestAccountLocalId } limit: { balanceLimit.ToString("0.00") }, daily limit: { dailyLimit.ToString("0.00") }, total: { balanceUsage.ToString("0.00") }, daily: { dailyBalanceUsage.ToString("0.00") }, max charge: { maxCharge.ToString("0.00") }");
                            break;
                        case GuestAccountLocalUsageType.DecliningBalance:
                            //for declining, the limit, usage limit, and max charge are all based on the funds available for the account
                            decimal decliningRemaining = GuestAccountLocal.GetCurrentDecliningBalanceUsage(CompanyIdentifier, (int)guestAccountLocalId);
                            ResultsWriter.WriteAttributeString("balance", decliningRemaining.ToString("0.00"));
                            ResultsWriter.WriteAttributeString("dailylimit", string.Empty);
                            API.Logger.Publish(LogLevel.Informational, $"ChargeableAccountLookup - { CompanyIdentifier }, guestaccountlocalId: { guestAccountLocalId } declining remaining: { decliningRemaining.ToString("0.00") }");
                            break;
                        case GuestAccountLocalUsageType.RewardsOnly:
                            ResultsWriter.WriteAttributeString("balance", "0.00");
                            ResultsWriter.WriteAttributeString("dailylimit", "0.00");
                            break;
                    }

                    if (CommandXml.DocumentElement.GetAttribute("tendercheck") == "true")
                    {
                        ResultsWriter.WriteStartElement("TENDER");
                        string xpath = $"./SYSTEM/TENDERS/GENERICTENDER[@guestaccountlocaltypeid='{localType.LocalTypeId}']";
                        API.Configuration c = new API.Configuration(ConfigurationFileType.SystemXml, Location);
                        XmlElement genericTenderXml = (XmlElement)c.Get().SelectSingleNode(xpath);
                        if (genericTenderXml != null)
                        {
                            ResultsWriter.WriteAttributeString("type", genericTenderXml.GetAttribute("type"));
                            ResultsWriter.WriteAttributeString("process", "true");
                            ResultsWriter.WriteStartElement("GENERIC");
                            ResultsWriter.WriteAttributeString("accountnumber", accountNumber);
                            ResultsWriter.WriteAttributeString("accountname", accountType);
                            ResultsWriter.WriteAttributeString("guestaccountid", ga.GuestAccountId.ToString());
                            ResultsWriter.WriteAttributeString("guestaccountlocalid", guestAccountLocalId.ToString());
                            ResultsWriter.WriteAttributeString("usage", guestAccountLocal.UsageType.ToString());
                            int paymenttypeid = 0;
                            int.TryParse(genericTenderXml.GetAttribute("type").ToLower().Replace("generictender", ""), out paymenttypeid);
                            ResultsWriter.WriteAttributeString("paymenttypeid", (paymenttypeid + 50).ToString());
                            ResultsWriter.WriteEndElement();
                        }
                        else
                        {
                            SetErrorResult(2, "generic tender is not loaded for this revenue center");
                        }
                        ResultsWriter.WriteEndElement();
                    }

                    ResultsWriter.WriteEndElement();
                }
                else
                {
                    SetErrorResult(1, "unable to retrieve account");
                }
            }
            catch (Exception ex)
            {
                SetErrorResult(3, "Exception Failed");
                API.Logger.Publish(ex);
            }
        }
    }
}
