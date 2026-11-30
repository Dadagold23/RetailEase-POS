using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class PaymentMethodEmployee
    {
        private const string EMPLOYEE_DATA = @"<EMPLOYEE number='{0}' pin='{1}' customer='{2}' paymenttype='{3}' />";

        public string Customer { get; set; }
        public string Number { get; set; }
        public string Pin { get; set; }
        public string PaymentType { get; set; }

        public string ToXmlString()
        {
            return string.Format(EMPLOYEE_DATA, Number, Pin, Customer, PaymentType);
        }
    }
}
