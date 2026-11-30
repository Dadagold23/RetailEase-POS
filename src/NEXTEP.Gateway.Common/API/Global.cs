using System;
using System.Collections.Generic;
using System.Text;

namespace NEXTEP.Gateway.Common.API
{
    public class Global
    {
        protected Global()
        {
        }

        private static System.Web.Caching.Cache _cache;
        public static System.Web.Caching.Cache Cache
        {
            get
            {
                return _cache;
            }
            set
            {
                _cache = value;
            }
        }
    }
}
