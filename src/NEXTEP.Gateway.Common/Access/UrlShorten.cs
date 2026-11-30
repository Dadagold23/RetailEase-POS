using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.Repository;
using NEXTEP.Gateway.Common.Repository.DataTransferObjects;
using NEXTEP.Gateway.Common.Repository.Common;
using System.Xml;

namespace NEXTEP.Gateway.Common.Access
{
    public class UrlShorten
    {

        public enum UrlShortenUsageType
        {
            Orders = 0,
            RewardsActivation = 1,
            Locker = 2
        }

        //Do Not Change. Will break all exsisting URLS. 
        public static readonly string KeyString = "uVwXyZiJmNoPq348kLMnOpTC657dEfGhIjKlaRsBcDeFgHQrStUvWxYz012Ab9";
        public static readonly int Base = KeyString.Length;
        public static readonly string Url = NEXTEP.Gateway.Common.Properties.Settings.Default.PublicReceiptUrl;

        public static string EncodeId(int unencodedInt)
        {
            if (unencodedInt == 0) return KeyString[0].ToString();

            string returnString = string.Empty;

            while (unencodedInt > 0)
            {
                returnString += KeyString[unencodedInt % Base];
                unencodedInt = unencodedInt / Base;
            }

            return string.Join(string.Empty, returnString.Reverse());
        }

        public static int DecodeId(string encodedString)
        {
            int returnInt = 0;

            foreach (char character in encodedString)
            {
                returnInt = (returnInt * Base) + KeyString.IndexOf(character);
            }

            return returnInt;
        }

        public static string CreateUrl(UrlShortenUsageType shortenType, Guid companyId, int referenceId, string referenceValue, Guid locationId)
        {
            int dbRecordId = ReceiptRepository.InsertUrlShortenerData(shortenType, companyId,referenceId, referenceValue, locationId);
            string returnUrl = Url + EncodeId(dbRecordId);
            return returnUrl;
        }
        

        public static UrlDataDto GetUrlData(string encodedId)
        {
            int decodedId = UrlShorten.DecodeId(encodedId);
            return ReceiptRepository.GetUrlShortenerData(decodedId);
        }

        public static XmlDocument GetReceipt(int orderIntId, Guid companyId)
        {
            return ReceiptRepository.GetReceipt(companyId.ToString(), orderIntId);
        }

        public static int UrlTracking (int urlShortenerId, string iPAddress, string userAgent)
        {
            return ReceiptRepository.InsertUrlShortenerTracking(urlShortenerId, iPAddress, userAgent);
        }

    }
}
