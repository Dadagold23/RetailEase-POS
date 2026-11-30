using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.IO;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Common.Commands
{
    public abstract class BaseCommand
    {

        private string _companyIdentifier;
        private int _errorCode = -1;
        private string _errorMessage = string.Empty;
        private string _locationIdentifier;
        private string _themeName;
        private string _commandXmlString;
        private XmlDocument _commandXml = null;
        private XDocument _commandXDoc = null;
        private XmlWriter _resultsWriter = null;
        private StringBuilder _resultsBuilder = null;
        private string _setResultString = null;
      

        public string CompanyIdentifier
        {
            get { return _companyIdentifier; }
        }

        public string LocationIdentifier
        {
            get { return _locationIdentifier; }
        }

        public string ThemeName
        {
            get { return _themeName; }
        }

        public string CommandXmlString
        {
            get { return _commandXmlString; }
        }

        public XmlDocument CommandXml
        {
            get {
                if (_commandXml == null)
                {
                    _commandXml = new XmlDocument();
                    _commandXml.LoadXml(_commandXmlString);
                }
                return _commandXml; 
            }
            set
            {
                _commandXml = value;
            }
        }

        public XDocument CommandXDoc
        {
            get
            {
                if (_commandXDoc == null)
                {
                    _commandXDoc = XDocument.Parse(_commandXmlString);
                }
                return _commandXDoc;
            }
        }

        public API.Company Company
        {
            get
            {
                return API.Company.GetCompanyFromCompanyIdentifier(CompanyIdentifier);
            }
        }

        public API.Locations Location
        {
            get
            {
                if (Company != null && LocationIdentifier != null && LocationIdentifier.Length > 0 )
                {
                    return API.Locations.GetLocation(Company.CompanyId, LocationIdentifier);
                }

                return null;
            }
        }

        public void Init(string companyIdentifier, string locationIdenfitier, string themeName, string commandXml)
        {
            _companyIdentifier = companyIdentifier;
            _locationIdentifier = locationIdenfitier;
            _themeName = themeName;
            _commandXmlString = commandXml;
        }

        public abstract void Parse();


        protected XmlWriter ResultsWriter
        {
            get
            {
                if (_resultsWriter == null)
                {
                    XmlWriterSettings settings = new XmlWriterSettings();
                    settings.OmitXmlDeclaration= true;
                    _resultsBuilder = new StringBuilder();
                    _resultsWriter = XmlTextWriter.Create(_resultsBuilder, settings);
                }

                return _resultsWriter;
            }
        }

        public string ResultString
        {
            get
            {
                if (_setResultString != null)
                {
                    return _setResultString;
                }

                if (_resultsBuilder != null)
                {
                    if (_resultsWriter.WriteState != WriteState.Closed)
                    {
                        _resultsWriter.Close();
                    }

                    return _resultsBuilder.ToString();
                }

                return null;
            }
            set
            {
                _setResultString = value;
            }
        }

        /// <summary>
        /// call if there is an error message to return.. Error code must be >=0 else it will not be recongnized as an error 
        /// </summary>
        protected void SetErrorResult(int errorCode, string errorMessage)
        {
            _errorCode = errorCode;
            _errorMessage = errorMessage;
        }

        
        public CommandResult GetCommandResult()
        {
            CommandResult result = new CommandResult();
            result.Result = ResultString;
            result.ErrorCode = _errorCode;
            result.ExceptionMessage = _errorMessage;
            result.Success = (_errorCode == -1);
     
            return result;
        }
    }
}
