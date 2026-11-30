using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class CustomFileNameTokenizer : CustomStringTokenizer
    {
        public CustomFileNameTokenizer()
        {
            _reservedWords = new Dictionary<string, string>();
            _reservedWords.Add("Short Date (M-D-YY)", "[ShortDate Month-Day-Year]");
            _reservedWords.Add("Short Date (D-M-YY)", "[ShortDate Day-Month-Year]");
            _reservedWords.Add("Short Date (YY-M-D)", "[ShortDate Year-Month-Day]");
            _reservedWords.Add("Long Date (MM-DD-YYYY)", "[LongDate Month-Day-Year]");
            _reservedWords.Add("Long Date (DD-MM-YYYY)", "[LongDate Day-Month-Year]");
            _reservedWords.Add("Long Date (YYYY-MM-DD)", "[LongDate Year-Month-Day]");
            _reservedWords.Add("Location Name", "[LocationName]");
            _reservedWords.Add("Company Name", "[CompanyName]");
        }

        public string ShortDateMDY
        {
            get { return this["[ShortDate Month-Day-Year]"]; }
            set { this["[ShortDate Month-Day-Year]"] = value; }
        }

        public string ShortDateDMY
        {
            get { return this["[ShortDate Day-Month-Year]"]; }
            set { this["[ShortDate Day-Month-Year]"] = value; }
        }

        public string ShortDateYMD
        {
            get { return this["[ShortDate Year-Month-Day]"]; }
            set { this["[ShortDate Year-Month-Day]"] = value; }
        }

        public string LongDateMDY
        {
            get { return this["[LongDate Month-Day-Year]"]; }
            set { this["[LongDate Month-Day-Year]"] = value; }
        }

        public string LongDateDMY
        {
            get { return this["[LongDate Day-Month-Year]"]; }
            set { this["[LongDate Day-Month-Year]"] = value; }
        }

        public string LongDateYMD
        {
            get { return this["[LongDate Year-Month-Day]"]; }
            set { this["[LongDate Year-Month-Day]"] = value; }
        }

        public string LocationName
        {
            get { return this["[LocationName]"]; }
            set { this["[LocationName]"] = value; }
        }

        public string CompanyName
        {
            get { return this["[CompanyName]"]; }
            set { this["[CompanyName]"] = value; }
        }
    }
}
