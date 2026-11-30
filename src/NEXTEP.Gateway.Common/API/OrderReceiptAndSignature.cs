using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API
{
    public class OrderReceiptAndSignature
    {
        public OrderReceiptAndSignature()
        {
            this.Signatures = new List<Signature>();
        }

        public string KitchenReceipt { get; set; }
        public string CustomerReceipt { get; set; }
        public List<Signature> Signatures { get; set; }
    }

    public class Signature
    {
        public string CardType { get; set; }
        public string CardNumber { get; set; }
        public string Amount { get; set; }
        public string Base64EncodedSignatureData { get; set; }
    }
}
