using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Log;
using System.Xml;
using System.Text;
using System.IO;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class CustomerDisplay : XmlRequestCommand
    {
        public CustomerDisplay(XmlDocument xml)
            : base(xml)
        { }

        public override string Name
        {
            get
            {
                return "CUSTOMERDISPLAY";
            }
        }

        protected override string Parse()
        {
            return string.Empty;
        }
    }
}
