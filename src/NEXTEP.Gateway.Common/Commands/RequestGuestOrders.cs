using System;
using System.Collections.Generic;
using System.Linq;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using System.Diagnostics;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Log;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
	/// <summary>
	/// replaces the command REQUESTPREVIOUSORDERS
	/// this command will attempt to find a guest account optionally pull N number of previous orders for this guest account
	/// </summary>
	class RequestGuestOrders : BaseCommand
	{

		public override void Parse()
        {
            string cardHash = string.Empty;
            string email = string.Empty;
            string lastName = string.Empty;
            string firstName = string.Empty;
            string phone = string.Empty;
            bool faceSearch = false;

            string lookupTypeString = CommandXml.DocumentElement.GetAttribute("lookuptype");
            string lookupValue = CommandXml.DocumentElement.GetAttribute("lookupvalue");
            string pcid = CommandXml.DocumentElement.GetAttribute("pcid");
            List<string> dayparts =  GetDayPartNames();

            NEXTEP.Common.Enumerations.LookupType lookupType = NEXTEP.Common.Enumerations.LookupType.NotSet;
            if (lookupTypeString.Length > 0)
            {
                lookupType = (NEXTEP.Common.Enumerations.LookupType)int.Parse(lookupTypeString);
            }

            try
            {
                Debug.Assert(CommandXml.DocumentElement != null, "CommandXml.DocumentElement != null");
                Log.Logger.Publish(Log.LogLevel.Informational, "RequestGuestOrders: " + CommandXml.DocumentElement.OuterXml);

                List<GuestAccount> guestAccounts = new List<GuestAccount>(1);
                GuestAccount ga;

                bool returnface = (CommandXml.DocumentElement.GetAttribute("returnface") == "true");

                int count;
                if (!int.TryParse(CommandXml.DocumentElement.GetAttribute("count"), out count))
                {
                    count = 6;
                }

                string guestAccountId = CommandXml.DocumentElement.GetAttribute("guestaccountid");
                string source = CommandXml.DocumentElement.GetAttribute("source");

                if (guestAccountId.Length > 0)
                {
                    ga = GuestAccount.GetById(Company.CompanyIdentifier, guestAccountId, count, returnface, false, false, null, Location.LocationId, pcid, dayparts);
                    if (ga != null)
                    {
                        guestAccounts.Add(ga);
                    }
                }

                if (guestAccounts.Count == 0)
                {
                    if (lookupType == NEXTEP.Common.Enumerations.LookupType.NotSet)
                    {
                        cardHash = CommandXml.DocumentElement.GetAttribute("cardhash");
                        phone = CommandXml.DocumentElement.GetAttribute("phone");
                        firstName = CommandXml.DocumentElement.GetAttribute("firstname");
                        lastName = CommandXml.DocumentElement.GetAttribute("lastname");
                        email = CommandXml.DocumentElement.GetAttribute("email");
                    }
                    else if (lookupType == NEXTEP.Common.Enumerations.LookupType.Phone)
                    {
                        phone = lookupValue;
                        cardHash = NEXTEP.Common.Cryptography.Security.CalculateHash(phone);
                    }
                    else if (lookupType != NEXTEP.Common.Enumerations.LookupType.Face)
                    {
                        //everything else is hash compare for now...
                        //TODO: for generic tenders could actually validate directly against the chargeable account number 
                        cardHash = CommandXml.DocumentElement.GetAttribute("cardhash");
                    }

                    //if no email or hash (only a phone number), then hash the phone number...
                    //This is for Deli and Older Previous Orders
                    if (string.IsNullOrWhiteSpace(cardHash) && !string.IsNullOrWhiteSpace(phone) && string.IsNullOrWhiteSpace(email))
                    {
                        cardHash = NEXTEP.Common.Cryptography.Security.CalculateHash(phone);
                    }


                    if (!string.IsNullOrWhiteSpace(cardHash)
                        || !string.IsNullOrWhiteSpace(phone)
                        || !string.IsNullOrWhiteSpace(email) || !string.IsNullOrWhiteSpace(lastName) || !string.IsNullOrWhiteSpace(firstName))
                    {
                        guestAccounts = GuestAccount.GetByValue(Company.CompanyIdentifier, cardHash, phone, email, count, returnface, false, false, Location.LocationId, firstName, lastName, null, pcid, dayparts);
                    }
                }

                ResultsWriter.WriteStartElement("PREVIOUSORDERS");

                if (guestAccounts.Count > 0)
                {
                    //if source is 0 (kiosk) then only return 1 guest account because that is all it can handle. return the best one
                    GuestAccount guestAccountToReturn = null;

                    //write out a CUSTOMER element for each guest account found and all of it's previous orders
                    foreach (GuestAccount guestAccount in guestAccounts)
                    {
                        if (guestAccount.Status != StatusType.Archived)
                        {
                            if (source != "0")
                            {
                                WriteGuestAccount(guestAccount, faceSearch);
                            }
                            else if (guestAccountToReturn == null)
                            {
                                guestAccountToReturn = guestAccount;
                            }
                            else
                            {
                                if ((guestAccountToReturn.LoginAccount == null && guestAccount.LoginAccount != null)
                                     || (guestAccountToReturn.ChargeableLocalAccounts.Count == 0 && guestAccount.ChargeableLocalAccounts.Count > 0))
                                {
                                    guestAccountToReturn = guestAccount;
                                }
                            }
                        }
                    }

                    if (guestAccountToReturn != null)
                    {
                        WriteGuestAccount(guestAccountToReturn, faceSearch);
                    }
                }
                else
                {
                    Log.Logger.Publish(Log.LogLevel.Informational,
                                        string.Format("RequestGuestOrders Company/Location: {5}/{6} - No guest account found from passed in identifiers. id: {0}, hash: {1}, email: {2}, phone: {3}, face: {4}",
                                        guestAccountId, cardHash, email, phone, faceSearch, CompanyIdentifier, LocationIdentifier));
                }

                ResultsWriter.WriteEndElement();    // PREVIOUSORDERS
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }

        private static bool IsDeli(string companyId)
        {
            bool result = false;
            Modules.DataBaseType dbType = NEXTEP.Gateway.Common.API.Modules.GetDataBaseType(companyId);
            if (dbType == Modules.DataBaseType.Deli)
            {
                result = true;
            }
            return result;
        }

        private List<string> GetDayPartNames()
        {
            List<string> dayparts = new List<string>();
            foreach (XmlElement daypartXml in CommandXml.GetElementsByTagName("DAYPART"))
            {
                dayparts.Add((string)GetXMLPropertyValue("name", daypartXml));
            }
            return dayparts;
        }

        private void WriteGuestAccount(GuestAccount guestAccount, bool faceSearch)
		{
			//write out a node to represent the customer
			ResultsWriter.WriteStartElement("CUSTOMER");
			ResultsWriter.WriteAttributeString("guestaccountid", guestAccount.GuestAccountId.ToString());
			ResultsWriter.WriteAttributeString("firstname", guestAccount.FirstName ?? string.Empty);
			ResultsWriter.WriteAttributeString("lastname", guestAccount.LastName ?? string.Empty);
			ResultsWriter.WriteAttributeString("email", guestAccount.Email ?? string.Empty);
			ResultsWriter.WriteAttributeString("notes", guestAccount.Notes ?? string.Empty);
			ResultsWriter.WriteAttributeString("facesearch", faceSearch.ToString());

			//TODO: how to handle if the guest has multiple numbers/addresses... send them all down and let system decide?
			//for now pass the first one
			if(guestAccount.PhoneNumbers.Count > 0)
			{
				ResultsWriter.WriteAttributeString("phone", guestAccount.PhoneNumbers[0].PhoneNumber);
			}

			if(guestAccount.Addresses.Count > 0)
			{
				GuestAccountAddress address = guestAccount.Addresses[0];
				ResultsWriter.WriteAttributeString("address1", address.Address1 ?? string.Empty);
				ResultsWriter.WriteAttributeString("address2", address.Address2 ?? string.Empty);
				ResultsWriter.WriteAttributeString("city", address.City ?? string.Empty);
				ResultsWriter.WriteAttributeString("state", address.State ?? string.Empty);
				ResultsWriter.WriteAttributeString("zip", address.PostalCode ?? string.Empty);
			}

			if(!string.IsNullOrWhiteSpace(guestAccount.FaceThumbnail))
			{
				ResultsWriter.WriteAttributeString("thumbnail64", guestAccount.FaceThumbnail);
			}

			//orders are children of the CUSTOMER element
			foreach(GuestAccountPreviousOrder po in guestAccount.PreviousOrders)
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

			//active chargeable local accounts are children of the CUSTOMER element
			foreach(GuestAccountLocal account in guestAccount.ChargeableLocalAccounts.Where(account => account.Status == StatusType.Active))
			{
				ResultsWriter.WriteStartElement("ACCOUNT");
				ResultsWriter.WriteAttributeString("guestaccountlocalid", account.GuestAccountLocalId.ToString());
				ResultsWriter.WriteAttributeString("guestaccountlocaltypeid", account.LocalTypeId.ToString());
				ResultsWriter.WriteAttributeString("typename", account.TypeName);
				ResultsWriter.WriteAttributeString("usagetype", account.UsageType.ToString());
				ResultsWriter.WriteAttributeString("accountnumber", account.AccountNumber);
				ResultsWriter.WriteAttributeString("pin", account.Pin);
				ResultsWriter.WriteEndElement();
			}

			//active locations are children of the CUSTOMER element
			foreach(string locationId in guestAccount.LocationIds)
			{
				ResultsWriter.WriteStartElement("LOCATION");
				ResultsWriter.WriteAttributeString("identifier", new Locations(locationId).LocationIdentifier);
				ResultsWriter.WriteEndElement();
			}

			ResultsWriter.WriteEndElement();    // CUSTOMER
		}

        public object GetXMLPropertyValue(string property, XmlElement xml)
        {
            if (xml != null && !string.IsNullOrWhiteSpace(xml.GetAttribute(property)))
                return xml.GetAttribute(property);
            else
                return null;
        }

    }
}
