using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class StringUtility
    {
        public static string FormatMoney(string value)
        {
            int pos = value.IndexOf(".");

            string moneyValue = string.Empty;

            if (pos == -1)
            {
                moneyValue = value + ".00";
            }
            else
            {
                moneyValue = value.Substring(0, pos + 3);
            }


            decimal amount = 0.00M;

            decimal.TryParse(moneyValue, out amount);

            return amount.ToString("C", CultureInfo.CreateSpecificCulture("en-US"));
        }

        public static string Base64Encode(string plainText)
        {
            byte[] plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        public static string Base64Decode(string base64EncodedData)
        {
            byte[] base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }
    }
}
