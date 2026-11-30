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
    public class MenuBoardUpdated : XmlRequestCommand
    {
        public MenuBoardUpdated(XmlDocument xml)
            : base(xml)
        {
        }
        public override string Name
        {
            get { return "MENUBOARDUPDATED"; }
        }

        protected override string Parse()
        {
            return "";
        }
    }
}
