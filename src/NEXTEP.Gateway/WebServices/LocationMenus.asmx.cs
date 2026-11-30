using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Xml;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using NEXTEP.Gateway.Common.Utilities;
using System.IO;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.WebServices
{
    /// <summary>
    /// Summary description for LocationEvents
    /// </summary>
    [WebService(Namespace = "http://reporting.nextepsystems.com/WebServices/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class LocationMenus : System.Web.Services.WebService
    {

        public LocationMenus()
        {
            //empty constructor
        }

        [WebMethod]
        public void Write(string companyIdentifier, string locationIdentifier, string menusXml, string itemsXml, string daypartsXml, string udfXml, string templatesXml, string mediaXml, string systemXml)
        {
            try
            {
                if (!PublicWSLogger.IsCallerAllowed(companyIdentifier, locationIdentifier, "LocationMenus", "Write"))
                {
                    return;
                }
                PublicWSLogger.LogWebService(companyIdentifier, locationIdentifier, "LocationMenus", "Write", true);

                Locations loc = Locations.GetLocation(Company.GetCompanyFromCompanyIdentifier(companyIdentifier).CompanyId, locationIdentifier);
                string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(loc.Company, loc.LocationId);
                Common.API.MenuManagement.UpdateWaitingFlag(loc, locationMenuId, false, MenuManagement.WaitingFlagSetReasons.WebServiceReturn, DateTime.Now);
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        [WebMethod]
        public void Write2(string companyIdentifier, string locationIdentifier, string menusXml, string itemsXml, string daypartsXml,
            string udfXml, string templatesXml, string mediaXml, string systemXml, string menuBoardTemplatesXml, string menuBoardXml)
        {
            try
            {
                if (!PublicWSLogger.IsCallerAllowed(companyIdentifier, locationIdentifier, "LocationMenus", "Write2"))
                {
                    return;
                }
                PublicWSLogger.LogWebService(companyIdentifier, locationIdentifier, "LocationMenus", "Write2", true);

                Locations loc = Locations.GetLocation(Company.GetCompanyFromCompanyIdentifier(companyIdentifier).CompanyId, locationIdentifier);
                string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(loc.Company, loc.LocationId);
                Common.API.MenuManagement.UpdateWaitingFlag(loc, locationMenuId, false, MenuManagement.WaitingFlagSetReasons.WebServiceReturn, DateTime.Now);
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        [WebMethod]
        public void LocationMedia(string companyIdentifier, string locationIdentifier, string mediaXml)
        {
            try
            {
                if (!PublicWSLogger.IsCallerAllowed(companyIdentifier, locationIdentifier, "LocationMenus", "LocationMedia"))
                {
                    return;
                }
                PublicWSLogger.LogWebService(companyIdentifier, locationIdentifier, "LocationMenus", "LocationMedia", false);
                //Common.API.MenuManagement.LocationMedia(companyIdentifier, locationIdentifier, mediaXml);
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                throw;
            }
        }


        [WebMethod]
        public void WriteLocationXml(string companyIdentifier, string locationIdentifier, LocationXmlFiles xmlFiles)
        {
            try
            {
                if (!PublicWSLogger.IsCallerAllowed(companyIdentifier, locationIdentifier, "LocationMenus", "WriteLocationXml"))
                {
                    return;
                }
                PublicWSLogger.LogWebService(companyIdentifier, locationIdentifier, "LocationMenus", "WriteLocationXml", false);

                /*
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, string.Format("LocationMenus.WriteLocationXml has been called for Company: {0}, Location {1}", companyIdentifier, locationIdentifier));
                
                Locations loc = Locations.GetLocation(Company.GetCompanyFromCompanyIdentifier(companyIdentifier).CompanyId, locationIdentifier);
                Common.API.Audit audit = new Common.API.Audit(Common.API.Audit.AuditAction.Publish, "LocationMenus", new Guid(loc.LocationId), "Location Xml updated from web service for " + locationIdentifier);
                audit.Save();

                Common.API.MenuManagement.SaveToLive(true, DateTime.MinValue, companyIdentifier, locationIdentifier, xmlFiles.MenusXml, xmlFiles.ItemsXml, xmlFiles.DaypartsXml,
                                                                        null, xmlFiles.SystemXml, xmlFiles.MenuBoardXml, null, xmlFiles.EOSMenusXml, null, null, audit.AuditId);
                */
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }
    }


    public class LocationXmlFiles
    {
        private string _menusXml;
        private string _itemsXml;
        private string _daypartsXml;
        //private string _udfXml;
        private string _templatesXml;
       // private string _mediaXml;
        private string _systemXml;
        private string _menuBoardTemplatesXml;
        private string _menuBoardXml;

        private string _eosMenusXml;
        private string _eosTemplatesXml;
        
        public string MenusXml 
        { 
            get {return _menusXml;}
            set {_menusXml = value;}
        }
        public string ItemsXml
        {
            get { return _itemsXml; }
            set { _itemsXml = value; }
        }
        public string DaypartsXml
        {
            get { return _daypartsXml; }
            set { _daypartsXml = value; }
        }
       
        public string TemplatesXml
        {
            get { return _templatesXml; }
            set { _templatesXml = value; }
        }
      
        public string SystemXml
        {
            get { return _systemXml; }
            set { _systemXml = value; }
        }
        public string MenuBoardTemplatesXml
        {
            get { return _menuBoardTemplatesXml; }
            set { _menuBoardTemplatesXml = value; }
        }
        public string MenuBoardXml
        {
            get { return _menuBoardXml; }
            set { _menuBoardXml = value; }
        }

        public string EOSMenusXml
        {
            get { return _eosMenusXml; }
            set { _eosMenusXml = value; }
        }
        public string EOSTemplatesXml
        {
            get { return _eosTemplatesXml; }
            set { _eosTemplatesXml = value; }
        }
    }

}
