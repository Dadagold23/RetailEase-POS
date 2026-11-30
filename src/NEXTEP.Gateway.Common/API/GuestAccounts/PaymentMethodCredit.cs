using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class PaymentMethodCredit
    {
        private const string CREDIT_CARD = @"<CREDITCARD cardnumber='{0}' name='{1}' expmonth='{2}' expyear='{3}' cardtype='{4}' address1='{5}' city='{6}' state='{7}' postalcode='{8}'/>";

        public string CardNumber { get; set; }
        public string CardHolderName { get; set; }
        public string Address1 { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public int ExpirationMonth { get; set; }
        public int ExpirationYear { get; set; }


        public CreditCardType CardType { get; set; }

        public string ToXmlString()
        {
            return string.Format(CREDIT_CARD, CardNumber, CardHolderName, ExpirationMonth.ToString(), ExpirationYear.ToString(), ((int)CardType).ToString(), Address1, City, State, PostalCode);
        }
    }
}
