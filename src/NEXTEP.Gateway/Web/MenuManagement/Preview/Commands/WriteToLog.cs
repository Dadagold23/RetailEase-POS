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

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    /// <summary>
    /// Summary description for WriteToLog
    /// </summary>
    public class WriteToLog : XmlRequestCommand
    {
        public WriteToLog(XmlDocument xml)
            : base(xml)
        { }

        public override string Name
        {
            get
            {
                return "WRITETOLOG";
            }
        }


        protected override string Parse()
        {
            LogLevel level = (LogLevel)Enum.Parse(typeof(LogLevel), _xml.DocumentElement.GetAttribute("loglevel"), true);
            string message = _xml.DocumentElement.GetAttribute("message");
           Common.API.Logger.Publish(level, message);

            return "";
        }
    }
}
