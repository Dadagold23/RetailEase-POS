using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Utilities
{
    public abstract class CustomStringTokenizer : Dictionary<string, string>
    {
        protected Dictionary<string, string> _reservedWords;
        public Dictionary<string, string> ReservedWords
        {
            get
            {
                return _reservedWords;
            }
        }

        public string Format(string text)
        {
            StringBuilder builder = new StringBuilder(text);

            foreach (KeyValuePair<string, string> key in this)
            {
                builder.Replace(key.Key, key.Value);
            }

            return builder.ToString();
        }
    }
}
