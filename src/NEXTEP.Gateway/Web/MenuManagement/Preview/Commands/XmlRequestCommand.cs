using System;
using System.Xml;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public abstract class XmlRequestCommand
    {
        protected XmlDocument _xml;
        protected string _locationId;
        protected string _sessionId;

        public XmlRequestCommand(XmlDocument xml)
        {
            _xml = xml;
        }

        // abstract properties and methods
        public abstract string Name { get;}
        protected abstract string Parse();

        public string Execute()
        {

            try
            {
                _sessionId = this._xml.DocumentElement.GetAttribute("sessionid");
                
                

                _locationId = this._xml.DocumentElement.GetAttribute("locationid");
                
                return this.Parse();
            }
            catch (Exception e)
            {
                Logger.Publish(e);
                throw;
            }
        }

        public string ThemeName
        {
            get
            {
                return Preview.Utility.ThemeName;
            }
        }

        public string CompanyIdentifier
        {
            get
            {
                return Preview.Utility.CompanyIdentifier;
            }
        }

        public string SessionId
        {
            get
            {
                return _sessionId;
            }
        }
    }

    public class XmlCommandException : Exception
    {
        public XmlCommandException(string message)
            : base(message)
        {
        }
    }
}
