using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Script.Services;
using System.Xml;
using System.Xml.Serialization;
using NEXTEP.Gateway.Common.API.Universe;
using NEXTEP.Log;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.Universe.Service {

    // These JSON web services work great at returning Universal Dashboard data in JSON format, but were not used in final implementation
    /*
    [WebService(Namespace = "http://127.0.0.1/mynextepdev/Web/Universe/Service/DataProvider")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [System.Web.Script.Services.ScriptService]
    //[System.Web.Script.Services.ScriptServiceAttribute]
    public class DataProvider : System.Web.Services.WebService
    {
        //private class CompanyData
        //{
        //    public string CompanyName;
        //    public string City;
        //}

        public DataProvider()
        {
            string logPrefix = "NEXTEP.Gateway.Web.Universe.Service.DataProvider.constructor: ";

            Logger.Publish(LogLevel.Debug, logPrefix + "Starting");

        }  // DataProvider constructor


        [WebMethod(EnableSession=true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public Dictionary<string, object> GetCompanyData(int startRowIndex, int maximumRows, List<GridSortExpression> sortExpression, List<GridFilterExpression> filterExpression)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();

            UniverseData universeData = new UniverseData();
            //DataTable companyData = universeData.GetCompanyData();
            List<object> companyData = universeData.GetCompanyDataObjects();

            data.Add("Data", companyData);
            data.Add("Count", companyData.Count);

            return data;

        }  // GetCompanyData



        [WebMethod(EnableSession=true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public Dictionary<string, object> GetLocationData(int startRowIndex, int maximumRows, List<GridSortExpression> sortExpression, List<GridFilterExpression> filterExpression)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();

            UniverseData universeData = new UniverseData();
            List<object> locationData = universeData.GetCompanyDataObjects();

            data.Add("Data", locationData);
            data.Add("Count", locationData.Count);

            return data;

        }  // GetLocationData



        //[WebMethod(EnableSession=true)]
        //[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        //public string GetDeviceData(string locationId, string deviceId)
        //{
        //    string response = UniverseData.GetDeviceDataJson(locationId, deviceId);

        //    return response;

        //}  // GetDeviceData

    }  // DataProvider
    */
}
