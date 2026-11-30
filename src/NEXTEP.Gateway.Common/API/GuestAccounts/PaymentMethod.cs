using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class PaymentMethod
    {
        public int PaymentMethodId { get; set; }

        public PaymentMethodTypes PaymentType { get; set; }

        public PaymentMethodCredit CreditCard { get; set; }
        public PaymentMethodLoyalty LoyaltyCard { get; set; }
        public PaymentMethodEmployee EmployeeData { get; set; }
        public string FriendlyName { get; set; }

        public int GuestAccountId { get; private set; }
        public bool IsPrimary { get; set; }

        /// <summary>
        /// creates a new payment method object for the given guest account
        /// </summary>
        public PaymentMethod(int guestAccountId)
        {
            GuestAccountId = guestAccountId;

        }

        public PaymentMethod(int guestAccountId, XmlElement paymentMethodXml) 
                : this(guestAccountId)
        {
            //parse out from the payment xml...
            /*
            <PAYMENTMETHOD paymentmethodid="1" type="0" friendlyname="" isprimary="1" >
                <CREDIT />
            </ PAYMENTMETHOD>
            */

            PaymentMethodId = int.Parse(paymentMethodXml.GetAttribute("paymentmethodid"));
            FriendlyName = paymentMethodXml.GetAttribute("friendlyname");
            IsPrimary = paymentMethodXml.GetAttribute("isprimary") == "true";
            PaymentType = (PaymentMethodTypes)int.Parse(paymentMethodXml.GetAttribute("type"));

            //load the details
            LoadPaymentFromXml((XmlElement)paymentMethodXml.FirstChild);
        }
        

 

        /// <summary>
        /// commits the payment method to the guest account by calling the Payment Service
        /// </summary>
        public bool Save(string licenseKey, string locationCode, string companyCode)
        {
            //send command to payment service to save this guy...
            //call the new Payment service and build a list of all available payment methods
            try
            {
                StringBuilder cmd = new StringBuilder();
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                XmlWriter writer = XmlWriter.Create(cmd, settings);

                writer.WriteStartElement("ADDPAYMENTMETHOD");
                writer.WriteAttributeString("guestaccountid", GuestAccountId.ToString());
                writer.WriteAttributeString("type", ((int)PaymentType).ToString());
                if (FriendlyName != null)
                {
                    writer.WriteAttributeString("friendlyname", FriendlyName.ToString());
                }
                writer.WriteAttributeString("isprimary", IsPrimary.ToString().ToLower());

                string secure = GetSecurePaymentXml();
                writer.WriteRaw(secure);

                writer.WriteEndElement();
                writer.Close();

                string response = PaymentMethod.SendMessageToPaymentService(companyCode, locationCode, licenseKey, "ADDPAYMENTMETHOD", cmd.ToString());

                //parse out the response
                if (!string.IsNullOrWhiteSpace(response))
                {
                    XmlDocument paymentDoc = new XmlDocument();
                    paymentDoc.LoadXml(response);

                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return false;
        }


        public static string SendMessageToPaymentService(string customerCode, 
                                                        string locationCode, string licenseKey, 
                                                        string commandName, string commandXml)
        {
            try
            {
                /* example execute xml. the commandXml passed into this method should be the element that is a child of <COMMAND>
                <EXECUTE>
                    <CUSTOMER id="ndv" locationid="JMMZOU01" licensekey="guid" />
                    <COMMAND name="MYCOMMAND" >
                        <MYCOMMAND stuff="" />
                    </COMMAND>
                </EXECUTE>
                */

                PaymentService.CommandClient client = new PaymentService.CommandClient();

                StringBuilder excuteString = new StringBuilder();
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                XmlWriter writer = XmlWriter.Create(excuteString, settings);
                writer.WriteStartElement("EXECUTE");

                writer.WriteStartElement("CUSTOMER");
                writer.WriteAttributeString("id", customerCode);
                writer.WriteAttributeString("locationid", locationCode);
                writer.WriteAttributeString("licensekey", licenseKey);
                writer.WriteEndElement();

                writer.WriteStartElement("COMMAND");
                writer.WriteAttributeString("name", commandName);
                writer.WriteRaw(commandXml);
                writer.WriteEndElement(); //COMMAND

                writer.WriteEndElement(); //EXECUTE
                
                writer.Close();

                Logger.Publish(Log.LogLevel.Informational, string.Format("Sending command to payment service for customer {0}, location {1}, key: {2}, command name {3}, command length {4}",
                                        customerCode, locationCode, licenseKey, commandName, commandXml.Length));

                string response = client.Execute(excuteString.ToString());
                if (response == null)
                {
                    response = string.Empty;
                }

                Logger.Publish(Log.LogLevel.Informational, string.Format("Received response from payment service for customer {0}, location {1}, key: {2}, command name {3}, response length {4}",
                                        customerCode, locationCode, licenseKey, commandName, response.Length));

                return response;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            return null;
        }


        private void LoadPaymentFromXml(XmlElement secureDataXml)
        {
            switch (PaymentType)
            {
                case PaymentMethodTypes.CreditCard:
                    CreditCard = new PaymentMethodCredit();
                    CreditCard.CardNumber = secureDataXml.GetAttribute("cardnumber");
                    CreditCard.CardHolderName = secureDataXml.GetAttribute("name");
                    CreditCard.ExpirationMonth = int.Parse(secureDataXml.GetAttribute("expmonth"));
                    CreditCard.ExpirationYear = int.Parse(secureDataXml.GetAttribute("expyear"));
                    int cardType = (int)CreditCardType.Unknown;
                    int.TryParse(secureDataXml.GetAttribute("cardtype"), out cardType);
                    CreditCard.CardType = (CreditCardType)cardType;

                    CreditCard.Address1 = secureDataXml.GetAttribute("address1");
                    CreditCard.City = secureDataXml.GetAttribute("city");
                    CreditCard.State = secureDataXml.GetAttribute("state");
                    CreditCard.PostalCode = secureDataXml.GetAttribute("postalcode");
                    break;

                case PaymentMethodTypes.Loyalty:
                    LoyaltyCard = new PaymentMethodLoyalty();
                    LoyaltyCard.CardNumber = secureDataXml.GetAttribute("cardnumber");
                    LoyaltyCard.Pin = secureDataXml.GetAttribute("pin");
                    LoyaltyCard.CardType = secureDataXml.GetAttribute("cardtype");
                    break;

                case PaymentMethodTypes.Employee:
                    EmployeeData = new PaymentMethodEmployee();
                    EmployeeData.Number = secureDataXml.GetAttribute("number");
                    EmployeeData.Pin = secureDataXml.GetAttribute("pin");
                    EmployeeData.Customer = secureDataXml.GetAttribute("customer");
                    EmployeeData.PaymentType = secureDataXml.GetAttribute("paymenttype");
                    break;
            }
        }


        private string GetSecurePaymentXml()
        {
            switch (PaymentType)
            {
                case PaymentMethodTypes.CreditCard:
                    return CreditCard.ToXmlString();

                case PaymentMethodTypes.Loyalty:
                    return LoyaltyCard.ToXmlString();

                case PaymentMethodTypes.Employee:
                    return EmployeeData.ToXmlString();
            }

            return string.Empty;
        }


    }
}
