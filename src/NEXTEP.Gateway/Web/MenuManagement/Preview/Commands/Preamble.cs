using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class Preamble : XmlRequestCommand
    {
        public Preamble(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "PREAMBLE"; }
        }

        protected override string Parse()
        {
            GetUpdate cmd = new GetUpdate(_xml);
            string response = cmd.Execute();
            return response;
        }
    }
}
