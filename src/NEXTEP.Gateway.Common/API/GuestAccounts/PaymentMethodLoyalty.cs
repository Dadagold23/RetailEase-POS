using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class PaymentMethodLoyalty
    {
        private const string LOYALTY_CARD = @"<LOYALTYCARD cardnumber='{0}' pin='{1}' cardtype='{2}' />";


        public string CardNumber { get; set; }
        public string CardType { get; set; }
        public string Pin { get; set; }


        public string ToXmlString()
        {
            return string.Format(LOYALTY_CARD, CardNumber, Pin, CardType);
        }
    }
}
