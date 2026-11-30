using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.API.GuestAccountLocalVouchers;
using NEXTEP.Log;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
    /// <summary>
    /// called from the TM to validate a GuestAccountLocal record's available balance
    /// </summary>
    public class AccountLookup : BaseCommand
    {
        private GuestAccountLocal _guestAccountLocal;
        private GuestAccount _guestAccount;
        private GuestAccountLocalType _guestAccountLocalType;
        private GuestAccountLocalVoucherRepo _guestAccountLocalVoucherRepo;
        private bool _isMock = false;

        private List<string> GetDayPartNames()
        {
            List<string> dayparts = new List<string>();
            foreach (XmlElement daypartXml in CommandXml.GetElementsByTagName("DAYPART"))
            {
                dayparts.Add(daypartXml.GetAttribute("name").ToString());
            }
            return dayparts;
        }

        private void WriteGuestAccountPreviousOrders(GuestAccount ga)
        {
            foreach (GuestAccountPreviousOrder po in ga.PreviousOrders)
            {
                ResultsWriter.WriteStartElement("PREVIOUSORDER");
                ResultsWriter.WriteAttributeString("orderid", po.OrderId);
                ResultsWriter.WriteAttributeString("orderintid", po.OrderIntId.ToString());
                ResultsWriter.WriteAttributeString("ordernumber", po.OrderNumber);
                ResultsWriter.WriteAttributeString("date", po.OrderDateTime.ToShortDateString());
                ResultsWriter.WriteAttributeString("time", po.OrderDateTime.ToShortTimeString());
                ResultsWriter.WriteRaw(po.CompleteOrderXml.DocumentElement.SelectSingleNode("./ORDER").OuterXml);
                ResultsWriter.WriteEndElement();
            }
        }
        private void WriteGuestAccountLocalVoucher(GuestAccountLocal guestAccountLocal)
        {
            DateTime tmDate = Convert.ToDateTime(CommandXml.DocumentElement.GetAttribute("timestamp"));
            List<GuestAccountLocalVoucher> voucherList = _guestAccountLocalVoucherRepo.GetGuestAccountLocalVouchersByGuestAccountLocal(guestAccountLocal, tmDate, Location.LocationId, Company.CompanyIdentifier);

            if (voucherList.Count > 0)
            {
                ResultsWriter.WriteStartElement("VOUCHERS");
                foreach (GuestAccountLocalVoucher voucher in voucherList)
                {
                    Logger.Publish(LogLevel.Debug, $"Voucher Inquiry: ID:{voucher.VoucherId}; GALId:{voucher.GuestAccountLocalId}; AcctNum: {guestAccountLocal.AccountNumber}; status:{voucher.Status}; Value:{voucher.Value}; start date:{voucher.StartDate.ToString()}; exp date:{voucher.ExpirationDate.ToString()}; Location: {Location.LocationIdentifier}; TM Lookup Time: {tmDate.ToString()}");

                    ResultsWriter.WriteStartElement("V");
                    ResultsWriter.WriteAttributeString("id", voucher.VoucherId.ToString());
                    ResultsWriter.WriteAttributeString("gid", voucher.GuestAccountLocalId.ToString());
                    ResultsWriter.WriteAttributeString("s", voucher.StartDate.ToString());
                    ResultsWriter.WriteAttributeString("e", voucher.ExpirationDate.ToString());
                    ResultsWriter.WriteAttributeString("a", voucher.Value.ToString());
                    ResultsWriter.WriteAttributeString("t", ((int)voucher.Status).ToString());
                    ResultsWriter.WriteAttributeString("rc", voucher.ReasonCodeId.ToString());

                    if (voucher.ValidFromTime != null && voucher.ValidToTime != null)
                    {
                        ResultsWriter.WriteAttributeString("vf", voucher.ValidFromTime.ToString());
                        ResultsWriter.WriteAttributeString("vt", voucher.ValidToTime.ToString());
                    }

                    ResultsWriter.WriteEndElement();
                }
                ResultsWriter.WriteEndElement();
            }
        }

        public AccountLookup()
        {
            _guestAccountLocal = new GuestAccountLocal();
            _guestAccount = new GuestAccount();
            _guestAccountLocalType = new GuestAccountLocalType();
            _guestAccountLocalVoucherRepo = new GuestAccountLocalVoucherRepo();
        }

        private void SetupAccountLookupStubs()
        {
            _guestAccountLocal = new GuestAccountLocalStub(CommandXml.DocumentElement);
            _guestAccount = new GuestAccountStub();
            _guestAccountLocalType = new GuestAccountLocalTypeStub();
            _guestAccountLocalVoucherRepo = new GuestAccountLocalVoucherRepoStub();
        }

        public override void Parse()
        {
            bool success = false;
            bool successWritten = false;
            bool writeVouchers = false;
            ResultsWriter.WriteStartElement("ACCOUNTLOOKUPRESPONSE");

            try
            {

                if (IsAMock())
                {
                    SetupAccountLookupStubs();
                }

                List<string> dayparts = GetDayPartNames();

                //look up and validate that the guest has not reached a funding limit based on the type of account
                int guestAccountLocalId = 0;
                if (!int.TryParse(CommandXml.DocumentElement.GetAttribute("guestaccountlocalid"), out guestAccountLocalId))
                {
                    guestAccountLocalId = -1;
                }

                string pcid = CommandXml.DocumentElement.GetAttribute("pcid");

                //going to charge payment. if there is an amount. if no amount than this is just a lookup
                bool preAuth = false;
                decimal amount;
                if (decimal.TryParse(CommandXml.DocumentElement.GetAttribute("amount"), out amount))
                {
                    preAuth = amount > 0.0m;//count as preauth if amount > $0. this will lock the account.
                }

                bool validateOnly = CommandXml.DocumentElement.GetAttribute("validateonly") == "true";

                if (validateOnly)
                {
                    preAuth = false;
                }

                string phone = CommandXml.DocumentElement.GetAttribute("phone");
                int localTypeId;
                int.TryParse(CommandXml.DocumentElement.GetAttribute("localtypeid"), out localTypeId);

                XmlElement orderXml = (XmlElement)CommandXml.DocumentElement.SelectSingleNode("./ORDER");
                Logger.Publish(LogLevel.Informational, $"AccountLookup - start: Location: {CompanyIdentifier}/{LocationIdentifier}, AccountId: {guestAccountLocalId}, PreAuth: {preAuth}, Phone:{phone}, LocalTypeId: {localTypeId}");

                GuestAccountLocal guestAccountLocal = null;
                if (guestAccountLocalId > 0)
                {
                    guestAccountLocal = _guestAccountLocal.CallGetById(CompanyIdentifier, guestAccountLocalId);
                }
                else if (!string.IsNullOrEmpty(phone) && localTypeId > 0)
                {
                    //lookup using phone number and account type. this will return only validate accounts
                    guestAccountLocal = _guestAccountLocal.CallGetByAccountTypeAndPhone(CompanyIdentifier, localTypeId, phone);
                }

                //validate that the 1. account exists, 2. is active, 3. is allowed for the given location
                if (guestAccountLocal == null)
                {
                    Logger.Publish(LogLevel.Informational, "AccountLookup - {0}, guestaccountlocal record {1} does not exist", CompanyIdentifier, guestAccountLocalId);
                    return;
                }

                //fail lookup for locked or archived accounts
                if (guestAccountLocal.Status == StatusType.Locked
                    || guestAccountLocal.Status == StatusType.Archived
                    || guestAccountLocal.Status == StatusType.Deactivated)
                {
                    Logger.Publish(LogLevel.Informational, "AccountLookup - {0}, guestaccountlocal record {1} is not active. Status: {2}", CompanyIdentifier, guestAccountLocalId, guestAccountLocal.Status);
                    return;
                }

                if (guestAccountLocal.Status == StatusType.PendingActivation)
                {
                    validateOnly = true;//can only validate if not yet activated (prevents the use of offers on the account
                }

                GuestAccount ga;
                string returnPrevOrderValue = CommandXml.DocumentElement.GetAttribute("returnpreviousorders").ToString();
                if (!string.IsNullOrWhiteSpace(returnPrevOrderValue) && returnPrevOrderValue == "true")
                {
                    // if we want previous orders then grab them based on the count
                    int returnPreviousOrdersCount;
                    if (!int.TryParse(CommandXml.DocumentElement.GetAttribute("count"), out returnPreviousOrdersCount))
                    {
                        returnPreviousOrdersCount = 5;
                    }

                    ga = _guestAccount.CallGetById(CompanyIdentifier, guestAccountLocal.GuestAccountId.ToString(), returnPreviousOrdersCount, false, false, true, null, Location.LocationId, pcid, dayparts);
                }
                else
                {
                    ga = _guestAccount.CallGetById(CompanyIdentifier, guestAccountLocal.GuestAccountId.ToString(), 0, false, false, true, null, Location.LocationId, pcid, dayparts);

                }

                if (ga == null)
                {
                    Logger.Publish(LogLevel.Informational, "AccountLookup - {0}, guestaccountlocal record {1} could not find guestaccount id: {2}.", CompanyIdentifier, guestAccountLocalId, guestAccountLocal.GuestAccountId);
                    return;
                }

                bool found = false;
                if (!_isMock)
                {
                    List<string> guestAccountLocations = ga.GetRelatedLocations();
                    foreach (string locationId in guestAccountLocations) //change guestaccount local types
                    {
                        if (Location.LocationId.ToUpper() == locationId.ToUpper())
                        {
                            found = true;
                            break;
                        }
                    }
                }
                else
                {
                    found = true;
                }

                if (!found)
                {
                    Logger.Publish(LogLevel.Informational, "AccountLookup - {0}, guestaccountlocal record {1} is not authorized for location {2}", CompanyIdentifier, guestAccountLocalId, LocationIdentifier);
                    return;
                }
                GuestAccountLocalType localType = _guestAccountLocalType.CallGetById(CompanyIdentifier, guestAccountLocal.LocalTypeId);
                bool lockSuccessful = true;
                bool unlock = false;

                if (!validateOnly)
                {
                    #region Balance Lookup
                    //any types using rewards programs or inclining/declining are locked
                    if (preAuth
                        && (guestAccountLocal.UsageType != GuestAccountLocalUsageType.Open || localType.RewardsProgramId != null))
                    {
                        //lock the record... if already locked then return no funds available
                        lockSuccessful = _guestAccountLocal.CallLockAccount(CompanyIdentifier, guestAccountLocal.GuestAccountLocalId, Location.LocationId, pcid);
                    }
                    //based on the usage type of the account return the current balance available
                    Logger.Publish(LogLevel.Informational, "AccountLookup - {0}, guestaccountlocal record {1} found and available. Usage type: {2}, lock acquired: {3}", CompanyIdentifier, guestAccountLocalId, guestAccountLocal.UsageType, lockSuccessful);

                    if (lockSuccessful)
                    {
                        // write out some generic stuff about the guest
                        ResultsWriter.WriteAttributeString("guestaccountid", ga.GuestAccountId.ToString());
                        ResultsWriter.WriteAttributeString("name", ga.FirstName + " " + ga.LastName);
                        ResultsWriter.WriteAttributeString("email", ga.Email);
                        ResultsWriter.WriteAttributeString("usage", ((int)guestAccountLocal.UsageType).ToString());
                        ResultsWriter.WriteAttributeString("guestaccountlocalid", guestAccountLocal.GuestAccountLocalId.ToString());
                        ResultsWriter.WriteAttributeString("originatingphone", _guestAccountLocal.CallGetOriginatingPhone(CompanyIdentifier, guestAccountLocal.GuestAccountLocalId));

                        switch (guestAccountLocal.UsageType)
                        {
                            case GuestAccountLocalUsageType.Open:
                                //open accounts have no validation... just return good to go
                                success = true;
                                break;
                            case GuestAccountLocalUsageType.IncliningBalance:
                                //inclining balance accounts have a current balance and a balance limit. return both numbers

                                DateTime? forDate = null;
                                decimal balanceLimit = 0m;
                                decimal dailyLimit = 0m;
                                if (guestAccountLocal.UsageAmount != null)
                                {
                                    balanceLimit = guestAccountLocal.NoDefaultLimit ? 10000m : guestAccountLocal.UsageAmount.Value;
                                }
                                else if (guestAccountLocal.TypeUsageAmount != null)
                                {
                                    balanceLimit = guestAccountLocal.NoDefaultLimit ? 10000m : guestAccountLocal.TypeUsageAmount.Value;
                                }
                                if (localType.DailyUsageAmount != null)
                                {
                                    dailyLimit = localType.DailyUsageAmount.Value;
                                }
                                decimal? incliningDailyBalanceOverride = localType.GetLocationAndIncliningDailyBalanceOverride(CompanyIdentifier, LocationIdentifier);
                                if (incliningDailyBalanceOverride.HasValue)
                                {
                                    dailyLimit = (decimal)incliningDailyBalanceOverride;
                                }

                                //daily usage limit is enabled for this type. 
                                if (dailyLimit > 0)
                                {
                                    DateTime tmp;
                                    if (DateTime.TryParse(CommandXml.DocumentElement.GetAttribute("currentdate"), out tmp))
                                    {
                                        forDate = tmp;
                                    }
                                }

                                // figure out the the current usages 
                                GuestAccountLocal.UsagesValues usageValues = _guestAccountLocal.CallGetCurrentIncliningBalanceUsage(CompanyIdentifier, guestAccountLocalId, forDate);
                                decimal balanceUsage = usageValues.TotalUsage == null ? 0m : usageValues.TotalUsage.Value;
                                decimal dailyBalanceUsage = usageValues.DailyUsage == null ? 0m : usageValues.DailyUsage.Value;
                                decimal maxCharge = balanceLimit - balanceUsage;

                                ResultsWriter.WriteAttributeString("usagebalance", balanceUsage.ToString("0.00"));
                                ResultsWriter.WriteAttributeString("usagelimit", guestAccountLocal.NoDefaultLimit?"10000.00":balanceLimit.ToString("0.00"));
                                ResultsWriter.WriteAttributeString("accountnumber", guestAccountLocal.AccountNumber);
                                ResultsWriter.WriteAttributeString("accounttype", localType.Name);

                                if (usageValues.DailyUsage != null)
                                {
                                    ResultsWriter.WriteAttributeString("dailyusagebalance", usageValues.DailyUsage.Value.ToString("0.00"));
                                    ResultsWriter.WriteAttributeString("dailyusagelimit", dailyLimit.ToString("0.00"));
                                }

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

                                DateTime commandDate;
                                if (DateTime.TryParse(CommandXml.DocumentElement.GetAttribute("timestamp"), out commandDate))
                                {
                                    if (localType.TimeIsOutsideActivePeriod(commandDate.TimeOfDay))
                                    {
                                        maxCharge = 0;
                                    }
                                }

                                if (maxCharge < 0)
                                {
                                    maxCharge = 0;
                                }

                                if (maxCharge <= 0)
                                {
                                    unlock = true;
                                }

                                // If GuestAccountLocalType has a set limit and has been charged that many times set maxCharge to 0 to make it unusable
                                if (localType.DailyTransactionLimit != null && localType.DailyTransactionLimit.Value > 0)
                                {
                                    int dailyTransactionCount = _guestAccountLocal.CallGetCurrentTransactionCount(CompanyIdentifier, guestAccountLocalId, forDate);
                                    if (dailyTransactionCount >= localType.DailyTransactionLimit.Value)
                                    {
                                        maxCharge = 0;
                                    }
                                }

                                if (guestAccountLocal.RequireOptIn && !guestAccountLocal.OptedIn)
                                {
                                    maxCharge = 0;
                                }

                                ResultsWriter.WriteAttributeString("maxcharge", maxCharge.ToString("0.00"));
                                success = true;

                                Logger.Publish(LogLevel.Informational, $"AccountLookup - { CompanyIdentifier }, guestaccountlocalId: { guestAccountLocalId } limit: { balanceLimit.ToString("0.00") }, daily limit: { dailyLimit.ToString("0.00") }, total: { balanceUsage.ToString("0.00") }, daily: { dailyBalanceUsage.ToString("0.00") }, max charge: { maxCharge.ToString("0.00") }");

                                break;

                            case GuestAccountLocalUsageType.DecliningBalance:
                                //for declining, the limit, usage limit, and max charge are all based on the funds available for the account
                                ResultsWriter.WriteAttributeString("maxallowablebalance", guestAccountLocal.TypeUsageAmount.ToString());
                                decimal decliningRemaining = _guestAccountLocal.CallGetCurrentDecliningBalanceUsage(CompanyIdentifier, guestAccountLocalId);

                                if (guestAccountLocal.RequireOptIn && !guestAccountLocal.OptedIn)
                                {
                                    decliningRemaining = 0m;
                                }

                                ResultsWriter.WriteAttributeString("usagebalance", decliningRemaining.ToString("0.00"));
                                ResultsWriter.WriteAttributeString("usagelimit", decliningRemaining.ToString("0.00"));
                                ResultsWriter.WriteAttributeString("maxcharge", decliningRemaining.ToString("0.00"));
                                ResultsWriter.WriteAttributeString("accountnumber", guestAccountLocal.AccountNumber);
                                ResultsWriter.WriteAttributeString("accounttype", localType.Name);

                                Logger.Publish(LogLevel.Informational, $"AccountLookup - { CompanyIdentifier }, guestaccountlocalId: { guestAccountLocalId } declining remaining: { decliningRemaining.ToString("0.00") }");

                                if (decliningRemaining <= 0)
                                {
                                    unlock = true;
                                }

                                success = true;
                                break;
                            case GuestAccountLocalUsageType.RewardsOnly:
                                ResultsWriter.WriteAttributeString("usagebalance", "0.00");
                                ResultsWriter.WriteAttributeString("usagelimit", "0.00");
                                ResultsWriter.WriteAttributeString("maxcharge", "0.00");
                                ResultsWriter.WriteAttributeString("accountnumber", guestAccountLocal.AccountNumber);
                                ResultsWriter.WriteAttributeString("accounttype", localType.Name);
                                success = true;
                                break;
                            case GuestAccountLocalUsageType.Voucher:
                                ResultsWriter.WriteAttributeString("usagebalance", "0.00");
                                ResultsWriter.WriteAttributeString("usagelimit", "0.00");
                                ResultsWriter.WriteAttributeString("maxcharge", "0.00");
                                ResultsWriter.WriteAttributeString("accountnumber", guestAccountLocal.AccountNumber);
                                ResultsWriter.WriteAttributeString("accounttype", localType.Name);
                                if (guestAccountLocal.RequireOptIn && !guestAccountLocal.OptedIn)
                                {
                                    writeVouchers = false;
                                }
                                else
                                {
                                    writeVouchers = true;
                                }
                                success = true;
                                break;
                        }
                    }
                    else
                    {
                        success = false; //no lock, no good. fail back to caller
                    }

                    #endregion
                }
                else
                {
                    success = true;

                    ResultsWriter.WriteAttributeString("maxcharge", "0.00");

                    if (ga != null)
                    {
                        ResultsWriter.WriteAttributeString("guestaccountid", ga.GuestAccountId.ToString());
                        ResultsWriter.WriteAttributeString("name", ga.FirstName + " " + ga.LastName);
                        ResultsWriter.WriteAttributeString("email", ga.Email);
                    }
                    if (guestAccountLocal != null)
                    {
                        ResultsWriter.WriteAttributeString("guestaccountlocalid", guestAccountLocal.GuestAccountLocalId.ToString());

                        ResultsWriter.WriteAttributeString("usage", ((int)guestAccountLocal.UsageType).ToString());

                        ResultsWriter.WriteAttributeString("originatingphone", GuestAccountLocal.GetOriginatingPhone(CompanyIdentifier, guestAccountLocal.GuestAccountLocalId));
                    }
                }

                if (guestAccountLocal.RequireOptIn && !guestAccountLocal.OptedIn)
                {
                    success = false;
                }

                ResultsWriter.WriteAttributeString("guestaccountlocaltypeid", localTypeId.ToString());
                ResultsWriter.WriteAttributeString("success", success.ToString().ToLower());
                successWritten = true;

                ///only set offers if it was successful and not validate only
                if (success && lockSuccessful && !validateOnly)
                {
                    bool offersExist = false;
                    //found the account, pull any available reward offers and write them to the xml as well
                    Rewards.Programs.BaseRewardsProgram program = localType.GetRewardsProgram();
                    if (program != null)
                    {
                        //if preauthing then also "lock" the offers so nothing else can pull then unless this tender is removed or the lock times out
                        ResultsWriter.WriteAttributeString("pendingpoints", program.GetPendingPointsForOrder(guestAccountLocal.GuestAccountLocalId, orderXml, LocationIdentifier).ToString("0.00"));
                        ResultsWriter.WriteAttributeString("rewardspoints", program.GetPoints(guestAccountLocal.GuestAccountLocalId).ToString("0.00"));
                        offersExist = program.WriteOffersToXml(guestAccountLocal.GuestAccountLocalId, ResultsWriter, orderXml, LocationIdentifier);
                    }

                    if (lockSuccessful && unlock && !offersExist)
                    {
                        //unlock right away if it was locked, there is no money available, and offers do not exist
                        _guestAccountLocal.CallUnlockAccount(CompanyIdentifier, guestAccountLocal.GuestAccountLocalId);
                    }
                }

                if (!string.IsNullOrWhiteSpace(returnPrevOrderValue) && returnPrevOrderValue == "true")
                {
                    WriteGuestAccountPreviousOrders(ga);
                }

                if(writeVouchers)
                {
                    WriteGuestAccountLocalVoucher(guestAccountLocal);
                }
            }
            finally
            {
                if (!successWritten)
                {
                    ResultsWriter.WriteAttributeString("success", success.ToString().ToLower());
                }

                ResultsWriter.WriteEndElement();
            }
        }

        public bool IsAMock()
        {
            string mockAttribute = CommandXml.DocumentElement.GetAttribute("mocktype");
            _isMock = !string.IsNullOrWhiteSpace(mockAttribute);
            return _isMock;
        }

        public bool IsANoLimitAccount()
        {
            string ndlAttribute = CommandXml.DocumentElement.GetAttribute("nodefaultlimit");
            if (string.IsNullOrEmpty(ndlAttribute))
            {
                return false;
            }
            return bool.Parse(ndlAttribute);
        }
    }
}
