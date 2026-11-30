using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public class PriceLevelDisplay
    {
        private bool _includedOnItem;
        public bool IncludedOnItem
        {
            get
            {
                return _includedOnItem;
            }
            set
            {
                _includedOnItem = value;
            }
        }

        private string _priceLevel;
        public string PriceLevel
        {
            get
            {
                return _priceLevel;
            }
            set
            {
                _priceLevel = value;
            }
        }
    }
}