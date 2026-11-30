using System;
using System.Xml;
using NEXTEP.Common.Ordering;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class MenuStackReset: XmlRequestCommand
    {
        public MenuStackReset(XmlDocument xml)
            : base(xml)
        {

        }

        public override string Name
        {
            get
            {
                return "MENUSTACKRESET";
            }
        }

        protected override string Parse()
        {
            try
            {
                Order order = Utility.CurrentOrder;
                if (order != null)
                {
                    order.ResetCurrentItem(true);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }

            return string.Empty;
        }
    }
}
