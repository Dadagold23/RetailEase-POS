using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountHash
    {
        public string Hash { get; set; }
        public HashType Type { get; set; }

        public GuestAccountHash(string hash,  HashType hashType)
        {
            Hash = hash;
            Type = hashType;
        }
    }
}
