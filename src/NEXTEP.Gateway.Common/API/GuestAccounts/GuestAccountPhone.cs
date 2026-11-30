using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    [Serializable]
    public class GuestAccountPhone
    {
        public string PhoneNumberId { get; set; }
        public string PhoneNumber { get; set; }
        public string Extension { get; set; }
        public DateTime InsertDate { get; set; }
        public PhoneType Type { get; set; }
        public string TypeName
        {
            get
            {
                return Type.ToString();
            }
        }

        public string PhoneNumberHash
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(PhoneNumber))
                {
                    return NEXTEP.Common.Cryptography.Security.CalculateHash(PhoneNumber);
                }

                return string.Empty;
            }
        }


        public GuestAccountPhone(DataRow dr)
        {
            PhoneNumber = dr["PhoneNumber"].ToString();
            PhoneNumberId = PhoneNumber; // save original number in case it changes

            if (dr["PhoneType"] != DBNull.Value)
            {
                Type = (PhoneType)Convert.ToInt32(dr["PhoneType"]);
            }
            if (dr["Extension"] != DBNull.Value)
            {
                Extension = dr["Extension"].ToString();
            }
        }

        public GuestAccountPhone (string phoneNumber, PhoneType phoneType, string extension)
        {
            PhoneNumberId = string.Empty;//new record
            PhoneNumber = phoneNumber;
            Type = phoneType;
            Extension = extension;
        }

        /// <summary>
        /// empty constructor for serializing
        /// </summary>
        public GuestAccountPhone()
        {

        }
    }
}
