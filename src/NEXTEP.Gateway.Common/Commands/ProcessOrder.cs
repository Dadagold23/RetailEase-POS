using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Log;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Access;
using System.Data;
using NEXTEP.Gateway.Common.Utilities;
using System.Data.SqlClient;
using NEXTEP.Common;

namespace NEXTEP.Gateway.Common.Commands
{
    public class ProcessOrder : BaseCommand
    {
        public int OrderIntId { get; set; }
        public int GuestAccountId { get; set; }
        public bool IsInitialRewardsActivation { get; set; }

        public override void Parse()
        {
            //Logger.Publish(LogLevel.Informational, CommandXml.DocumentElement.OuterXml);
            SanitizeXml();

            string orderXml = CommandXml.DocumentElement.SelectSingleNode("ORDERS").OuterXml.ToString();
            int orderIntId = -1;
            string result = string.Empty;

            try
            {
                result = NEXTEP.Gateway.Common.API.OrderManagement.ProcessOrders(CompanyIdentifier, LocationIdentifier, orderXml, out orderIntId);
            }
            catch(Exception ex)
            {
                if (ex.Message.Contains("XML datatype instance has too many levels of nested nodes"))
                {
                    Logger.Publish(LogLevel.Informational, $"ProcessOrder is trying to auto recover from XML node depth error. {this.CompanyIdentifier}/{LocationIdentifier}");
                    XmlElement order = (XmlElement)CommandXml.DocumentElement.SelectSingleNode("./ORDERS/ORDER");
                    XmlElement completeOrder = (XmlElement)order.SelectSingleNode("./COMPLETEORDER");
                    if (completeOrder != null)
                    {
                        XmlNodeList orderItems = completeOrder.SelectNodes("./ORDERITEM");
                        for (int i = orderItems.Count-1; i >= 0; i--)
                        {
                            orderItems[i].ParentNode.RemoveChild(orderItems[i]);
                        }
                    }
                    orderXml = CommandXml.DocumentElement.SelectSingleNode("ORDERS").OuterXml.ToString();
                    result = NEXTEP.Gateway.Common.API.OrderManagement.ProcessOrders(CompanyIdentifier, LocationIdentifier, orderXml, out orderIntId);

                }
                else
                {
                    throw;
                }
            }
            //return the inventory class stuff!!
            base.ResultString = result;

            if (orderIntId > 0)
            {
                //do any need actions after the order has been inserted to the DB correctly
                // this execute on a separate thread to limit the locking on the initial request
                OrderIntId = orderIntId;
                System.Threading.ThreadPool.QueueUserWorkItem(ProcessOrderActions, this);
            }
        }

        private void SanitizeXml()
        {
            try
            {
                XmlElement orderXml = (XmlElement)CommandXml.DocumentElement.SelectSingleNode("./ORDERS/ORDER");
                //return if xmls are empty
                if (orderXml == null)
                {
                    return; //nothing to do
                }
                
                XmlElement completeOrderXml = (XmlElement)orderXml.SelectSingleNode("./COMPLETEORDER");
                if (completeOrderXml == null)
                {
                    return; //nothing to do
                }
                XmlElement customerXml = (XmlElement)completeOrderXml.SelectSingleNode("./CUSTOMER");
                if (customerXml == null)
                {
                    return; //nothing to do
                }
                if (orderXml.GetAttribute("origin") == "5"     //pos
                    || orderXml.GetAttribute("origin") == "3"  //mobile
                    || orderXml.GetAttribute("origin") == "2") //phone 
                {
                    return;// no need to sanitize POS or Web orders or phone
                }

                if (customerXml != null && customerXml.GetAttribute("guestaccountid").Length > 0)
                {
                    //is this is known guest? yes if paid with guestaccountlocalid record...else go with caution and sanitize
                    int index = CommandXmlString.IndexOf("guestaccountlocalid=\"");
                    if (index > 0)
                    {
                        int indexVal = index + 21;
                        int id;
                        string val = CommandXmlString.Substring(indexVal, 1);
                        if (int.TryParse(val, out id))
                        {
                            //a non empty guestaccountlocalid... known account, leave it alone
                            return;
                        }
                    }
                }

                XmlNodeList creditCardList = completeOrderXml.SelectNodes("./TENDER/CREDITCARD");
                XmlNodeList tenderResult = completeOrderXml.SelectNodes("./TENDERRESULT");

                XmlElement printReceiptXml = (XmlElement)orderXml.SelectSingleNode("./RECEIPT/PRINTRECEIPT");
                XmlElement printCustomerXml = (XmlElement)printReceiptXml.SelectSingleNode("./CUSTOMER");
                XmlNodeList printTenderResult = printReceiptXml.SelectNodes("./TENDERRESULT");

                //rip out first name and last name everywhere...
                SanitizeElement(customerXml, "firstname");
                SanitizeElement(customerXml, "lastname");
                if (customerXml != null)
                {
                    customerXml.SetAttribute("name", string.Empty);
                }

                SanitizeElementList(creditCardList, "nameoncard");
                SanitizeElementList(tenderResult, "nameoncard");

                if (printCustomerXml != null)
                {
                    //get names befor sanitize to look for them in the receipt
                    string firstName = printCustomerXml.GetAttribute("firstname");
                    string lastName = printCustomerXml.GetAttribute("lastname");
                    string name = printCustomerXml.GetAttribute("name");

                    SanitizeElement(printCustomerXml, "firstname");
                    SanitizeElement(printCustomerXml, "lastname");
                    printCustomerXml.SetAttribute("name", string.Empty);

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        name = firstName + " " + lastName;
                    }

                    if (name.Length > 2)
                    {
                        SanitizeReceipt(printReceiptXml, name, true);
                    }
                }

                if (printTenderResult.Count > 0)
                {
                    foreach (XmlElement tenderXml in printTenderResult)
                    {
                        SanitizeReceipt(printReceiptXml, tenderXml.GetAttribute("nameoncard"), false);
                    }
                    SanitizeElementList(printTenderResult, "nameoncard");
                }
            }
            catch (Exception ex)
            {
                NEXTEP.Log.Logger.Publish(ex);
            }
        }

        private string GetShortenedName(string name)
        {
            string shortenedName = string.Empty;
            string[] nameParts = name.Split(' ');
            if (nameParts.Length > 1)
            {
                if (nameParts[0].Length > 0)
                {
                    shortenedName = nameParts[0].Substring(0, 1) + " ";
                }

                if (nameParts[1].Length > 0)
                {
                    shortenedName += nameParts[1].Substring(0, 1);
                }
            }
            else if (nameParts.Length > 0 && nameParts[0].Length > 0)
            {
                shortenedName = nameParts[0].Substring(0, 1);
            }
            return shortenedName;
        }

        private void SanitizeReceipt(XmlElement receiptXml, string name, bool requireSpace)
        {
            try
            {
                if (name.Trim().Length > 2 && (!requireSpace || name.Trim().Contains(' ')))
                {
                    string newName = GetShortenedName(name);

                    if (receiptXml.HasAttribute("receipttext"))
                    {
                        receiptXml.SetAttribute("receipttext", receiptXml.GetAttribute("receipttext").Replace(name, newName));
                    }
                    if (receiptXml.HasAttribute("kitchentext"))
                    {
                        receiptXml.SetAttribute("kitchentext", receiptXml.GetAttribute("kitchentext").Replace(name, newName));
                    }

                    foreach (XmlElement child in receiptXml.ChildNodes)
                    {
                        if (child.HasAttribute("receipttext"))
                        {
                            child.SetAttribute("receipttext", child.GetAttribute("receipttext").Replace(name, newName));
                        }
                        if (child.HasAttribute("labeltext"))
                        {
                            child.SetAttribute("labeltext", child.GetAttribute("labeltext").Replace(name, newName));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                NEXTEP.Log.Logger.Publish(ex);
            }
        }

        private void SanitizeElementList(XmlNodeList list, string attributeName)
        {
            foreach (XmlElement element in list)
            {
                SanitizeElement(element, attributeName);
            }
        }

        private void SanitizeElement(XmlElement el, string attributeName)
        {
            string prior = string.Empty;
            if (el != null)
            {
                if (el.GetAttribute(attributeName).Length > 0)
                {
                    prior = el.GetAttribute(attributeName);
                    el.SetAttribute(attributeName, el.GetAttribute(attributeName).Substring(0, 1));
                }
            }
        }

        private static void ProcessOrderActions(object state)
        {
            try
            {
                ProcessOrder cmd = (ProcessOrder)state;

                //Proccess Guest Account must come before Process Rewards
                ProcessGuestAccount(cmd);
                //Process Rewards is a required action
                ProcessRewards(cmd);

                //These actions only run if orderXml exists. 
                XmlElement orderXml = (XmlElement)cmd.CommandXml.DocumentElement.SelectSingleNode("//COMPLETEORDER");
                if (orderXml != null)
                {
                    ProcessSmsReceipt(cmd);
                    ProcessSignatures(cmd);
                    ProcessItemNutrition(cmd);
                }
            }
            catch (Exception ex)
            {
                NEXTEP.Log.Logger.Publish(ex);
            }
        }

        private static void ProcessItemNutrition(ProcessOrder cmd)
        {
            XmlElement commandXml = cmd.CommandXml.DocumentElement;

            Nutrition nutrition = new Nutrition((XmlElement)commandXml.SelectSingleNode("//COMPLETEORDER"), cmd.Company.CompanyId);
            nutrition.Save();
        }

        /// <summary>
        /// save the order to a guest account using the new GA framework
        /// formally, all of this logic was in licensing services and it talked to the customer profiles service
        /// the customer profiles service has been replaced with the GA framework
        /// </summary>
        private static void ProcessGuestAccount(ProcessOrder cmd)
        {
            try
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "ProcessOrder Successful {0}/{1}. Order Id: {2}. Processing guest account", cmd.CompanyIdentifier, cmd.LocationIdentifier, cmd.OrderIntId);

                XmlElement commandXml = cmd.CommandXml.DocumentElement;

                string phoneNum = string.Empty;
                string smsNum = string.Empty;
                string cardHash = string.Empty;
                string prevOrderHash = string.Empty;
                string email = string.Empty;
                string guestAccountId = string.Empty;
                string faceImage = string.Empty;
                string cameraMode = string.Empty;
                bool foundById = false;

                HashType hashType = HashType.CreditCard;
                XmlElement completeOrderXml = (XmlElement)commandXml.SelectSingleNode("//COMPLETEORDER");
                XmlElement orderXml = (XmlElement)commandXml.SelectSingleNode("//ORDER");
                XmlElement customerXml = (XmlElement)commandXml.SelectSingleNode("//CUSTOMER");

                if (completeOrderXml == null || orderXml == null)
                {
                    return; //nothing to do
                }

                string deviceId = orderXml.GetAttribute("pcid");
                if (deviceId != null && deviceId.ToLower() == "api")
                {
                    return; //If this is an api order as of 3/29/2021. Then we should not proces guest account information from it. 
                }

                faceImage = orderXml.GetAttribute("faceimage");
				cameraMode = completeOrderXml.GetAttribute("cameramode");
				if (cameraMode==string.Empty)
				{
					cameraMode = orderXml.GetAttribute("cameramode");
				}

                //use hash from a phone number lookup first before using the hash from a credit card.\
                prevOrderHash = completeOrderXml.GetAttribute("previousorderhash");
                smsNum = completeOrderXml.GetAttribute("smsnumber");

                XmlAttribute cardHashXml = (XmlAttribute)commandXml.SelectSingleNode("//TENDER/@card-hash");
                if (cardHashXml != null && !string.IsNullOrWhiteSpace(cardHashXml.Value))
                {
                    cardHash = cardHashXml.Value;
                }

                if (string.IsNullOrWhiteSpace(cardHash))
                {
                    cardHashXml = (XmlAttribute)commandXml.SelectSingleNode("//CREDITCARD/@cardhash");
                    if (cardHashXml != null && !string.IsNullOrWhiteSpace(cardHashXml.Value))
                    {
                        cardHash = cardHashXml.Value;
                    }
                }

                if (string.IsNullOrWhiteSpace(cardHash) && !string.IsNullOrWhiteSpace(prevOrderHash))
                {
                    cardHash = prevOrderHash;
                }

                if (customerXml != null)
                {
                    //customer xml should exists and if it does will contain all the identifying pulled from the ordering point
                    phoneNum = customerXml.GetAttribute("phone");
                    if (phoneNum.Length > 0)
                    {
                        phoneNum = phoneNum.Replace("-", "").Replace("(", "").Replace(")", "").Replace(" ", "");
                    }
                    email = customerXml.GetAttribute("email");
                    if (email.Length == 0)
                    {
                        XmlNode receiptEmail = commandXml.SelectSingleNode("//PRINTRECEIPT/@receiptemail");
                        if (receiptEmail != null && receiptEmail.Value.Length > 0)
                        {
                            email = receiptEmail.Value;
                        }
                    }
                    guestAccountId = customerXml.GetAttribute("guestaccountid");
                    if (string.IsNullOrWhiteSpace(guestAccountId) && customerXml.GetAttribute("customerprofileid").Length > 0)
                    {
                        //some BW copat testing in case any code is still passing the customer profile id as the guest account id
                        guestAccountId = customerXml.GetAttribute("customerprofileid");
                    }
                }

                if (orderXml != null && string.IsNullOrEmpty(phoneNum))
                {
                    //deli will fall into here
                    phoneNum = orderXml.GetAttribute("previousorderssmsnumber");
                    if (string.IsNullOrEmpty(phoneNum))
                    {
                        phoneNum = orderXml.GetAttribute("smsnumber");
                    }

                    if (phoneNum.Length > 0)
                    {
                        phoneNum = phoneNum.Replace("-", "").Replace("(", "").Replace(")", "").Replace(" ", "");
                    }
                }

                //if no real phone found, but an "sms" found from a kiosk prev order that use this as the phone.
                if (phoneNum.Length == 0 && smsNum.Length > 0)
                {
                    phoneNum = smsNum;
                }

                if (string.IsNullOrWhiteSpace(guestAccountId))
                {
                    guestAccountId = completeOrderXml.GetAttribute("guestaccountid");
                }

                API.GuestAccounts.GuestAccount guestAccount = null;

                XmlElement lookupXml = (XmlElement)completeOrderXml?.SelectSingleNode("./LOOKUP");
                if (lookupXml != null)
                {
                    string lookupTypeString = lookupXml.GetAttribute("type");
                    string lookupValue = lookupXml.GetAttribute("value");
                    NEXTEP.Common.Enumerations.LookupType lookupType = NEXTEP.Common.Enumerations.LookupType.NotSet;
                    if (lookupTypeString.Length > 0)
                    {
                        lookupType = (NEXTEP.Common.Enumerations.LookupType)int.Parse(lookupTypeString);
                    }

                    switch (lookupType)
                    {
                        case NEXTEP.Common.Enumerations.LookupType.Phone:
                            phoneNum = lookupValue;
                            break;
                        case NEXTEP.Common.Enumerations.LookupType.Credit:
                            cardHash = lookupValue;
                            break;
                        default: //TODO: could optimize the other lookups and split the hash type up... might be faster and ensure no collisions....
                            cardHash = NEXTEP.Common.Cryptography.Security.CalculateHash(lookupValue);
                            hashType = HashType.OtherCardData;
                            break;
                    }
                }

                #region Find the Guest Account

                if (guestAccountId.Length == 0)
                {
                    if (cardHash.Length > 0 || phoneNum.Length > 0 || email.Length > 0)
                    {
                        List<GuestAccount> gas = GuestAccount.GetByValue(cmd.Company.CompanyIdentifier, cardHash, phoneNum, email, 0, false, false, true, null);
                        if (gas.Count > 0)
                        {
                            //find the most likely one. anyone with local/login account wins, after that anyone gets it
                            foreach (GuestAccount ga in gas)
                            {
                                if (ga.LoginAccount != null) //accounts for NEXTEP Mobile always win, take this if found
                                {
                                    guestAccount = ga;
                                    break;
                                }
                                else if (ga.ChargeableLocalAccounts.Count > 0)//local accounts win next
                                {
                                    guestAccount = ga;
                                    break;
                                }
                                else if (!string.IsNullOrWhiteSpace(ga.Email))//have an email? ok you win!
                                {
                                    guestAccount = ga;
                                    break;
                                }
                            }

                            if (guestAccount == null)
                            {
                                //just take the first one and call it good as it doesn't matter since there is no good identifier on any of the accounts found
                                guestAccount = gas[0];
                            }
                        }
                    }

                }


                //have an id but no guest yet! pull the guest and attach any hashes, email, phone, etc as well as the order to it
                if (guestAccountId.Length > 0 && guestAccount == null)
                {
                    guestAccount = GuestAccount.GetById(cmd.Company.CompanyIdentifier, guestAccountId, 0, false, true, false, null, null);
                    foundById = (guestAccount != null);
                }

                #endregion

                if (guestAccount == null)
                {
                    //no guest account found!
                    //create a new guest account if at least one valid identifier is present otherwise nothing to do
                    if (email.Length > 0
                        || phoneNum.Length > 0
                        || cardHash.Length > 0)
                    {
                        //no guest found, create a new one
                        #region "New Guest Account"

                        // Create a new guest account and set all the defaults
                        guestAccount = new GuestAccount(cmd.Company.CompanyIdentifier);
                        guestAccount.Gender = GenderType.Unknown;
                        guestAccount.Email = email;
                        guestAccount.FirstName = string.Empty;
                        guestAccount.LastName = string.Empty;

                        Log.Logger.Publish(Log.LogLevel.Informational, "ProcessOrder Successful {0}/{1}. Order Id: {2}. Creating new guest account. Email {3}, Phone {4}, Card Hash: {5}",
                                                cmd.CompanyIdentifier, cmd.LocationIdentifier, cmd.OrderIntId, (email ?? string.Empty), (phoneNum ?? string.Empty), (cardHash ?? string.Empty));

                        if (cardHash.Length > 0)
                        {
                            guestAccount.AddHash(new GuestAccountHash(cardHash, hashType));
                        }

                        if (phoneNum.Length > 0)
                        {
                            GuestAccountPhone newPhone = new GuestAccountPhone(phoneNum, PhoneType.Mobile, null);
                            guestAccount.PhoneNumbers.Add(newPhone);
                            guestAccount.ModifyPhone(newPhone);
                            //always hash and save away phone as hash too
                            guestAccount.AddHash(new GuestAccountHash(NEXTEP.Common.Cryptography.Security.CalculateHash(phoneNum), HashType.Phone));
                        }

                        if (customerXml != null)
                        {
                            guestAccount.FirstName = customerXml.GetAttribute("firstname");
                            guestAccount.LastName = customerXml.GetAttribute("lastname");
                            guestAccount.Notes = customerXml.GetAttribute("notes");

                            if (customerXml.GetAttribute("address1").Length > 0)
                            {
                                GuestAccountAddress address = new GuestAccountAddress();
                                address.Address1 = customerXml.GetAttribute("address1");
                                address.Address2 = customerXml.GetAttribute("address2");
                                address.City = customerXml.GetAttribute("city");
                                address.State = customerXml.GetAttribute("state");
                                address.PostalCode = customerXml.GetAttribute("zip");
                                guestAccount.Addresses.Add(address);
                                guestAccount.ModifyAddress(address);
                            }

                            if (guestAccount.LastName.Length == 0 && guestAccount.FirstName.Length == 0)
                            {
                                string name = customerXml.GetAttribute("name");
                                if (name.Length > 0)
                                {
                                    if (name.Contains("."))
                                    {
                                        string[] namePieces = name.Split(new Char[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
                                        if (namePieces.Length > 1)
                                        {
                                            guestAccount.FirstName = namePieces[0];
                                            guestAccount.LastName = namePieces[namePieces.Length - 1];
                                        }
                                        else
                                        {
                                            guestAccount.LastName = namePieces[0];
                                        }
                                    }
                                    else
                                    {
                                        guestAccount.LastName = name;
                                    }
                                }
                            }
                        }

                        // only saving initials from now on
                        if (guestAccount.FirstName.Length > 0)
                        {
                            guestAccount.FirstName = guestAccount.FirstName.Substring(0, 1);
                        }
                        if (guestAccount.LastName.Length > 0)
                        {
                            guestAccount.LastName = guestAccount.LastName.Substring(0, 1);
                        }
                        guestAccount.CreateWithOrder(cmd.OrderIntId, cmd.Location.LocationId);

            
                        cmd.GuestAccountId = guestAccount.GuestAccountId;

                        #endregion
                    }
                }
                else
                {
                    //guest account found! update it (if allowed) and add the previous order
                    #region "Existing Guest Account"

                    Log.Logger.Publish(Log.LogLevel.Informational, "ProcessOrder Successful {0}/{1}. Order Id: {2}. Adding to guest account: {6}. Email {3}, Phone {4}, Card Hash: {5}",
                                                cmd.CompanyIdentifier, cmd.LocationIdentifier, cmd.OrderIntId, (email ?? string.Empty), (phoneNum ?? string.Empty), (cardHash ?? string.Empty),
                                                    guestAccount.GuestAccountId);


                    if (guestAccount.ChargeableLocalAccounts.Count == 0
                        && guestAccount.LoginAccount == null)
                    {
                        if (customerXml != null)
                        {
                            //for existing guests who are not either a local or login account, allow updating fields
                            //it doesn't make sense to update fields on the fly for any "known" accounts
                            if (customerXml.GetAttribute("firstname").Length > 0)
                            {
                                guestAccount.FirstName = customerXml.GetAttribute("firstname");
                            }
                            if (customerXml.GetAttribute("lastname").Length > 0)
                            {
                                guestAccount.LastName = customerXml.GetAttribute("lastname");
                            }
                            if (customerXml.GetAttribute("address1").Length > 0)
                            {
                                GuestAccountAddress newAddress = new GuestAccountAddress();
                                bool skipAddress = false;

                                if (guestAccount.Addresses.Count == 0)
                                {
                                    guestAccount.Addresses.Add(newAddress);
                                }
                                else
                                {
                                    //for now updating the first address always, but need to work out how multiple addresses are maintained/used
                                    newAddress = guestAccount.Addresses[0];

                                    //if the new address matches exactly any existing address then skip the modify
                                    foreach (GuestAccountAddress address in guestAccount.Addresses)
                                    {
                                        if ((address.Address1 ?? string.Empty) == customerXml.GetAttribute("address1") &&
                                            (address.Address2 ?? string.Empty) == customerXml.GetAttribute("address2") &&
                                            (address.City ?? string.Empty) == customerXml.GetAttribute("city") &&
                                            (address.State ?? string.Empty) == customerXml.GetAttribute("state") &&
                                            (address.PostalCode ?? string.Empty) == customerXml.GetAttribute("zip"))
                                        {
                                            skipAddress = true;
                                        }
                                    }
                                }


                                if (!skipAddress)
                                {
                                    newAddress.Address1 = customerXml.GetAttribute("address1");
                                    newAddress.Address2 = customerXml.GetAttribute("address2");
                                    newAddress.City = customerXml.GetAttribute("city");
                                    newAddress.State = customerXml.GetAttribute("state");
                                    newAddress.PostalCode = customerXml.GetAttribute("zip");
                                    if (customerXml.HasAttribute("lastchangedemployeeid"))
                                    {
                                        Guid lastchangedemployeeidguid = new Guid();
                                        if (Guid.TryParse(customerXml.GetAttribute("lastchangedemployeeid"), out lastchangedemployeeidguid))
                                        {
                                            guestAccount.LastChangedEmployeeId = lastchangedemployeeidguid;
                                        }
                                    }
                                    guestAccount.ModifyAddress(newAddress);

                                }
                            }

                            if (customerXml.GetAttribute("notes").Length > 0)
                            {
                                guestAccount.Notes = customerXml.GetAttribute("notes");
                            }
                        }

                        if (email.Length > 0)
                        {
                            guestAccount.Email = email;
                        }

                        if (phoneNum.Length > 0)
                        {
                            bool skipPhone = false;

                            //TODO: how to handle multiple phones and phone updates... same problem as addresses
                            if (guestAccount.PhoneNumbers.Count == 0)
                            {
                                guestAccount.PhoneNumbers.Add(new GuestAccountPhone(phoneNum, PhoneType.Mobile, null));
                            }
                            else
                            {
                                //this is a generic account... not dealing with adding multiple numbers. only allow one for now
                                if (guestAccount.PhoneNumbers[0].PhoneNumber != phoneNum)
                                {
                                    guestAccount.PhoneNumbers[0].PhoneNumber = phoneNum;
                                }
                                else
                                {
                                    skipPhone = true;
                                }
                            }

                            if (!skipPhone)
                            {
                                guestAccount.ModifyPhone(guestAccount.PhoneNumbers[0]);
                            }
                        }

                        if (cardHash.Length > 0)
                        {
                            guestAccount.AddHash(new GuestAccountHash(cardHash, hashType));
                        }

                        if (phoneNum.Length > 0)
                        {
                            //always hash and save away phone as hash too
                            guestAccount.AddHash(new GuestAccountHash(NEXTEP.Common.Cryptography.Security.CalculateHash(phoneNum), HashType.Phone));
                        }

                        if (guestAccount.FirstName.Length > 0)
                        {
                            guestAccount.FirstName = guestAccount.FirstName.Substring(0, 1);
                        }
                        if (guestAccount.LastName.Length > 0)
                        {
                            guestAccount.LastName = guestAccount.LastName.Substring(0, 1);
                        }
                        guestAccount.UpdateWithOrder(cmd.OrderIntId);
                    }
                    else
                    {
                        Log.Logger.Publish(Log.LogLevel.Informational, $"Attempting to save Previous Order with orderIntId: {cmd.OrderIntId}.");
                        guestAccount.AddPreviousOrder(cmd.OrderIntId);
                        XmlNodeList guestAccountTenderNodes = orderXml.SelectNodes($"TENDER/GENERIC[@guestaccountid='{guestAccountId}' and @guestaccountlocalid]");
                        List<int> guestAccountLocalIdsUsedInTransaction = new List<int>();
                        foreach (XmlNode tenderNode in guestAccountTenderNodes)
                        {
                            int guestAccountLocalId = int.Parse(tenderNode.Attributes["guestaccountlocalid"].Value);
                            if (!guestAccountLocalIdsUsedInTransaction.Contains(guestAccountLocalId))
                            {
                                if (tenderNode.Attributes["hasoffer"] != null && tenderNode.Attributes["hasoffer"].Value.ToLower() == "true")
                                {
                                    //Don't do anything with an offer...only do something if it is funds.
                                    continue;
                                }
                                else
                                {
                                    guestAccountLocalIdsUsedInTransaction.Add(guestAccountLocalId);
									//only process a guestaccountlocalid one time.  if it is on the order twice...too bad!  We're only evaluating the autofunding once...this is to prevent multiple auto-fundings for single order, on a single chargeable account.
                                    if (guestAccount.ChargeableLocalAccounts.FirstOrDefault(u => u.GuestAccountLocalId == guestAccountLocalId) != null &&
                                        guestAccount.ChargeableLocalAccounts.FirstOrDefault(u => u.GuestAccountLocalId == guestAccountLocalId).AutoFundEnabled)
                                    {
                                        int activityId;
                                        if (!int.TryParse(tenderNode.Attributes["guestaccountlocalactivityid"].Value, out activityId))
                                        {
                                            GuestAccountLocal.EvaluateAutoFunding(guestAccountLocalId, (int)GuestAccountLocalActivityType.OrderCharge, cmd.CompanyIdentifier, true);
                                        }
                                    }
                                }
                            }
                        }
                    }

                    #endregion
                }
            }
            catch (Exception ex)
            {
                API.Logger.Publish(ex);
            }
        }

        private static void ProcessSmsReceipt(ProcessOrder cmd)
        {
            try
            {
                XmlElement commandXml = cmd.CommandXml.DocumentElement;
                XmlElement receiptXml = (XmlElement)commandXml.SelectSingleNode("//PRINTRECEIPT");
                string receiptFormat = receiptXml?.GetAttribute("receiptformat");
                //If receipt format not found return. 
                if (string.IsNullOrWhiteSpace(receiptFormat))
                {
                    return;
                }

                bool isSms = false;
                if (receiptFormat.Trim().ToLower() == "sms" || receiptFormat.Trim() == "3")
                {
                    isSms = true;
                }

                if (!isSms)
                {
                    return;//Nothing to do 
                }
                else
                {
                    Log.Logger.Publish(LogLevel.Informational, $"SMS Receipt Being Created - Receipt Format: {receiptFormat}"); // Log Format for Testing. 
                }

                Guid companyGuidId;
                Guid.TryParse(cmd.Location.CompanyId, out companyGuidId);

                //SAVE DATA and CREATE URL
                string url = UrlShorten.CreateUrl(UrlShorten.UrlShortenUsageType.Orders, companyGuidId, cmd.OrderIntId, null, new Guid(cmd.Location.LocationId));

                //SEND MESSAGE INCLUDING URL
                XmlElement customerXml = (XmlElement)commandXml.SelectSingleNode("//CUSTOMER");
                string smsnumber = customerXml?.GetAttribute("smsnumber");
                string phone = customerXml?.GetAttribute("phone");
                string phoneNumber;
                if (string.IsNullOrWhiteSpace(smsnumber))
                {
                    phoneNumber = phone;
                }
                else
                {
                    phoneNumber = smsnumber;
                }

                if (string.IsNullOrWhiteSpace(phoneNumber))
                {
                    //try to pull from complete order if it exist
                    XmlElement completeOrderXml = (XmlElement)commandXml.SelectSingleNode("./ORDERS/ORDER/COMPLETEORDER");
                    if (completeOrderXml != null)
                    {
                        phoneNumber = completeOrderXml.GetAttribute("smsnumber");
                    }
                }


                if (string.IsNullOrWhiteSpace(phoneNumber))
                {
                    return;
                }

                string message;
                XmlNode receiptSmsMessageBody = commandXml.SelectSingleNode("//PRINTRECEIPT/@receiptsmsmessagebody");
                if (receiptSmsMessageBody != null)
                {
                    message = receiptSmsMessageBody.Value + " " + url;
                }
                else
                {
                    message = "Thank You " + url;
                }
                string orderNumber = commandXml.SelectSingleNode("./ORDERS/ORDER").Attributes["unique-id"].Value;
                string locationId = cmd.Location.LocationId;
                string companyId = cmd.Company.CompanyId;

                SmsProvider smsUtil = new SmsProvider();
				smsUtil.SendSMS(phoneNumber, message);
                WriteSmsToDatabase smsWriter = new WriteSmsToDatabase(locationId, SmsContext.GreenReceipt, "Sent", orderNumber, Database.GetTransDBConnectionString(companyId));
                smsWriter.Save();
                
                Log.Logger.Publish(LogLevel.Informational, $"Green Receipt - Sent to {phoneNumber}. for order: { cmd.OrderIntId }");
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(LogLevel.Informational, $"Green Receipt - SMS Process Failure.");
                NEXTEP.Log.Logger.Publish(ex);
            }
        }

        /// <summary>
        /// will do any rewards accrual/redemption needed on the current order
        /// </summary>
        /// <param name="cmd"></param>
        private static void ProcessRewards(ProcessOrder cmd)
        {
            try
            {
                bool offersAccepted = false;
                XmlElement orderXml = (XmlElement)cmd.CommandXml.DocumentElement.SelectSingleNode("./ORDERS/ORDER");
                if (orderXml == null)
                {
                    return;
                }

                // find and process and redeemed offers
                XmlNodeList offerList = cmd.CommandXml.DocumentElement.SelectNodes("./ORDERS/ORDER/TENDER/GENERIC/OFFER");
                foreach (XmlElement offerXml in offerList)
                {
                    XmlElement genericXml = (XmlElement)offerXml.ParentNode;
                    XmlElement tenderXml = (XmlElement)genericXml.ParentNode;
                    if (genericXml.GetAttribute("guestaccountlocalid").Length > 0)
                    {
                        offersAccepted = true;
                        int id = int.Parse(genericXml.GetAttribute("guestaccountlocalid"));
                        Rewards.Programs.BaseRewardsProgram rewards = GuestAccountLocalType.GetRewardsProgramForLocalId(cmd.CompanyIdentifier, id);
                        if (rewards != null)
                        {
                            //if the tender amount is negative call the reversal
                            if (tenderXml.GetAttribute("amount").StartsWith("-"))
                            {
                                rewards.RedemptionReversal(id, cmd.OrderIntId, new Guid(tenderXml.GetAttribute("order-tender-id")), orderXml, tenderXml);
                            }
                            else
                            {
                                rewards.Redemption(id, cmd.OrderIntId, new Guid(tenderXml.GetAttribute("order-tender-id")), orderXml, tenderXml);
                            }
                        }
                    }
                }

                //only accrue on non void/refund orders
                if (!offersAccepted)
                {
                    bool reversal = (orderXml.GetAttribute("is-void").ToLower() == "true" || orderXml.GetAttribute("is-refund").ToLower() == "true");

                    // no offers redeemed... do any accruals... accruals can be on payment and non-payment tenders
                    XmlNodeList genericList = cmd.CommandXml.DocumentElement.SelectNodes("./ORDERS/ORDER/TENDER/GENERIC");
                    foreach (XmlElement genericXml in genericList)
                    {
                        ProccessGenericTenderAccrual(genericXml, cmd, orderXml, false, reversal);
                    }

                    //process accruals lastly. this will also include any newly activated accounts
                    genericList = cmd.CommandXml.DocumentElement.SelectNodes("./ORDERS/ORDER/NONPAYMENT/GENERIC");
                    foreach (XmlElement genericXml in genericList)
                    {
                        ProccessGenericTenderAccrual(genericXml, cmd, orderXml, true, reversal);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }
        
        #region signature logic
        private static void ProcessSignatures(ProcessOrder cmd)
        {
            try
            {
                XmlElement commandXml = cmd.CommandXml.DocumentElement;
                XmlNodeList creditTenders = commandXml.SelectNodes("//COMPLETEORDER/TENDER/CREDITCARD");
                if (creditTenders.Count > 0)
                {
                    foreach (XmlElement creditTender in creditTenders)
                    {
                        if (creditTender.HasAttribute("base64-encoded-signature") && !string.IsNullOrWhiteSpace(creditTender.GetAttribute("base64-encoded-signature")))
                        {
                            string sigData = creditTender.GetAttribute("base64-encoded-signature");
                            string creditCardLogId = creditTender.GetAttribute("creditcardlogid");
                            string locationId = commandXml.SelectSingleNode("//COMPLETEORDER").Attributes["locationid"].Value;
                            WriteSigToDB(creditCardLogId, sigData, cmd.Company.CompanyId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }

        private static bool WriteSigToDB(string creditCardLogId, string base64EncodedSignatureData, string companyID)
        {
            bool success = false;
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyID);

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@CreditCardLogId", SqlDbType.UniqueIdentifier);
                prm[0].Value = Guid.Parse(creditCardLogId);

                prm[1] = new SqlParameter("@ImageBytes", SqlDbType.VarBinary);
                prm[1].Value = Convert.FromBase64String(base64EncodedSignatureData);

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "CreditCardLogSignatureImages_Create", prm);
                success = true;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return success;
        }
        #endregion

        private static void ProcessGenericTenderActivation(XmlElement genericXml, XmlElement activationXml, ProcessOrder cmd, XmlElement orderXml, bool nonPayment, bool reversal)
        {
            try
            {
                /*
                <ACTIVATION phone="1234567890" firstname="" lastname="" email="" />
                */

                //1. create a pending guestaccount record
                //2. create a new chargeable account with the activation phone number tagged on the account
                //3. create a sms token that can be used to tie the account to a token
                string phone = activationXml.GetAttribute("phone");
                string email = activationXml.GetAttribute("email");
                string card = activationXml.GetAttribute("card");

                string[] names = activationXml.GetAttribute("name").Split(' ');
                string firstname = string.Empty;
                string lastname = string.Empty;
                if (names.Length > 1)
                {
                    firstname = names[0];
                    lastname = names[1];
                }
                else
                {
                    lastname = activationXml.GetAttribute("name");
                }

                XmlElement genericResponse = (XmlElement)genericXml.SelectSingleNode("./GENERICINQUIRYRESPONSE");
                if (genericResponse == null)
                {
                    return;
                }

                string typeId = genericResponse.GetAttribute("guestaccountlocaltypeid");
                string deviceId = orderXml.GetAttribute("pcid");
                Log.Logger.Publish(LogLevel.Informational, $"ProcessOrder - Creating new rewards activation for: {cmd.CompanyIdentifier}/{cmd.LocationIdentifier}, type: {typeId}, phone:{phone}, email:{email}, first:{firstname}, last:{lastname}, card: {card}");

                int localTypeId = int.Parse(typeId);

                //this call does #1 and #2 above.
                GuestAccountLocal gal = GuestAccountLocal.CreateNewActivationAccount(cmd.GuestAccountId, cmd.CompanyIdentifier, cmd.Location.LocationId, localTypeId, deviceId, phone, email, firstname, lastname, card);
                if (gal != null)
                {
                    Log.Logger.Publish(LogLevel.Informational, $"ProcessOrder - Creating new rewards activation SUCCESS for: {cmd.CompanyIdentifier}/{cmd.LocationIdentifier}, type: {typeId}, phone:{phone}, email:{email}, first:{firstname}, last:{lastname}, card: {card}. New AccountId: { gal.GuestAccountLocalId}");

                    //publish the account back to the TM so future lookups on the POS/Kiosk work. 
                    try
                    {
                        GuestAccount newGA = GuestAccount.GetById(cmd.CompanyIdentifier,
                            gal.GuestAccountId.ToString(), 0, false, true, true, null, cmd.Location.LocationId);
                        if (newGA != null)
                        {
                            GuestAccountLocal.PublishAccount(newGA, cmd.LocationIdentifier, cmd.CompanyIdentifier);
                        }
                        else
                        {
                            Log.Logger.Publish(LogLevel.Informational, $"ProcessOrder - Failed to publish account for new rewards activation SUCCESS for: {cmd.CompanyIdentifier}/{cmd.LocationIdentifier}, type: {typeId}, phone:{phone}, email:{email}, first:{firstname}, last:{lastname}, card: {card}. New AccountId: { gal.GuestAccountLocalId}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }

                    //if created then set the guest account local id to the newly created id
                    //this will ensure that any point acrrual automatically happens
                    genericXml.SetAttribute("guestaccountlocalid", gal.GuestAccountLocalId.ToString());

                    Rewards.Programs.BaseRewardsProgram rewards = GuestAccountLocalType.GetRewardsProgramForLocalId(cmd.CompanyIdentifier, gal.GuestAccountLocalId);
                    if (rewards != null)
                    {
                        //pass along the activation to the rewards program to allow to take any needed action in the initial activation
                        //some programs may want to grant a point bonus/etc when an account is first created
                        rewards.Activation(cmd.OrderIntId, orderXml, activationXml);
                        cmd.IsInitialRewardsActivation = true;
                    }

                    try
                    {
                        //grab ordernumber for db
                        XmlElement commandXml = cmd.CommandXml.DocumentElement;
                        string orderNumber = commandXml?.SelectSingleNode("./ORDERS/ORDER")?.Attributes["unique-id"]?.Value;
                        if (string.IsNullOrWhiteSpace(orderNumber))
                        {
                            orderNumber = string.Empty;
                        }
                        //#3, generate and send the SMS to the guest so the activation can be finalized
                        string url = UrlShorten.CreateUrl(UrlShorten.UrlShortenUsageType.RewardsActivation, new Guid(cmd.Company.CompanyId), gal.GuestAccountLocalId, gal.AccountNumber, new Guid(cmd.Location.LocationId));
                        string message = "Rewards Sign Up: " + url; //TODO: where does this text come from??
                        Log.Logger.Publish(LogLevel.Informational, $"ProcessOrder- Rewards signup url sending to:  {phone}. GuestAccountLocal: {gal.GuestAccountLocalId}, Url: { url}");

                        SmsProvider sms = new SmsProvider();
                        sms.SendSMS(phone, message);
                        string connString = Database.GetTransDBConnectionString(cmd.Company.CompanyId);                        
                        WriteSmsToDatabase smsWriter = new WriteSmsToDatabase(cmd.Location.LocationId, SmsContext.RewardsSignup, "Sent", orderNumber, connString);
                        smsWriter.Save();
                    }
                    catch (Exception ex2)
                    {
                        NEXTEP.Log.Logger.Publish(ex2);
                    }
                }
                else
                {
                    Log.Logger.Publish(LogLevel.Informational, $"ProcessOrder - Creating new rewards activation FAILED for: {cmd.CompanyIdentifier}/{cmd.LocationIdentifier}, type: {typeId}, phone:{phone}, email:{email}, first:{firstname}, last:{lastname}, card: {card}. No account created");
                }
            }
            catch (Exception ex)
            {
                NEXTEP.Log.Logger.Publish(ex);
            }
        }

        private static void ProccessGenericTenderAccrual(XmlElement genericXml, ProcessOrder cmd, XmlElement orderXml, bool nonPayment, bool reversal)
        {
            //process any activations first. 
            if (genericXml.GetAttribute("guestaccountlocalid").Length == 0)
            {
                //check for activation
                XmlElement activationXml = (XmlElement)genericXml.SelectSingleNode("./ACTIVATION");
                if (activationXml != null)
                {
                    ProcessGenericTenderActivation(genericXml, activationXml, cmd, orderXml, nonPayment, reversal);
                }
            }


            if (genericXml.GetAttribute("guestaccountlocalid").Length > 0)
            {
                XmlElement tenderXml = (XmlElement)genericXml.ParentNode;
                int id = int.Parse(genericXml.GetAttribute("guestaccountlocalid"));
                Rewards.Programs.BaseRewardsProgram rewards = GuestAccountLocalType.GetRewardsProgramForLocalId(cmd.CompanyIdentifier, id);
                if (rewards != null)
                {
                    //if non payment then there is no tender id saved to the db
                    if (nonPayment)
                    {
                        //non payment tenders do not get saved to ordertender table. so instead create an activity record against the order. 
                        GuestAccountLocal.UnLockAccount(cmd.CompanyIdentifier, id);
                        Guid orderId = new Guid(orderXml.GetAttribute("unique-id"));
                        GuestAccountLocalActivity.AddActivity(cmd.CompanyIdentifier, id, GuestAccountLocalActivityType.Rewards_Accrual, null, string.Empty, ActivitySourceType.LocationOrder, orderId, null);
                        tenderXml.SetAttribute("id", orderId.ToString());
                        if (reversal)
                        {
                            rewards.AccrualReversal(id, cmd.OrderIntId, orderId, orderXml, tenderXml);
                        }
                        else
                        {
                            GuestAccountLocal gal = GuestAccountLocal.GetById(cmd.CompanyIdentifier, id);
                            GuestAccountLocalType galt = GuestAccountLocalType.GetById(cmd.CompanyIdentifier, gal.LocalTypeId);
                            rewards.Accrual(id, cmd.OrderIntId, orderId, orderXml, tenderXml);
                            //if they have a rewards sign on bonus and don't have the activity for it then we need to add the sign up bonus. 
                            //This covers premade pending accounts being sent and newly created accounts. 
                            //This will not cover if a rewards program adds a sign on bonus to a already active account. This will then add it to old accounts. This would be a new use case.                             
                            if (galt.SignOnBonus>0)
                            {
                                if (!gal.HasActivityType(cmd.Location.CompanyIdentifier, GuestAccountLocalActivityType.RewardsSignUpBonus))
                                {
                                    gal.RewardPointActivity(cmd.Location.CompanyIdentifier, galt.SignOnBonus, "Sign On Bonus", null, GuestAccountLocalActivityType.RewardsSignUpBonus);
                                }
                            }
                            // resend activation text if the status is pending
                            if (gal != null && gal.Status == StatusType.PendingActivation && gal.UsageType == GuestAccountLocalUsageType.RewardsOnly && cmd.IsInitialRewardsActivation == false)
                            {
                                try
                                {
                                    XmlElement customerXml = (XmlElement)orderXml.SelectSingleNode("./COMPLETEORDER/CUSTOMER");
                                    string phone = customerXml.GetAttribute("phone");
                                    string originatingPhone = GuestAccountLocal.GetOriginatingPhone(cmd.CompanyIdentifier, gal.GuestAccountLocalId);

                                    if (!string.IsNullOrEmpty(phone) && phone != originatingPhone)
                                    {
                                        GuestAccountLocal.UpdateOriginatingPhone(cmd.CompanyIdentifier, gal.GuestAccountLocalId, phone);
                                    }

                                    Log.Logger.Publish(LogLevel.Informational, $"ProcessOrder - Resending rewards activation link: GuestAccountLocalId: {gal.GuestAccountLocalId}");
                                    GuestAccountRewardsRegistration.ResendRewardsRegistrationSMS(cmd.CompanyIdentifier, cmd.Company.CompanyId, cmd.Location.LocationId, gal.AccountNumber, gal.GuestAccountLocalId, phone, "Account pending activation");
                                }
                                catch (Exception ex)
                                {
                                    NEXTEP.Log.Logger.Publish(ex);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (reversal)
                        {
                            rewards.AccrualReversal(id, cmd.OrderIntId, new Guid(tenderXml.GetAttribute("order-tender-id")), orderXml, tenderXml);
                        }
                        else
                        {
                            rewards.Accrual(id, cmd.OrderIntId, new Guid(tenderXml.GetAttribute("order-tender-id")), orderXml, tenderXml);
                        }
                    }
                }
            }
        }
    }
}
