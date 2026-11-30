using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using System.IO;

namespace NEXTEP.Gateway.Common.API
{
    public class LocationDBMaintenanceInfo
    {
        private Locations _location;
        private string _transactionDBConnectionString;
        private Modules.DataBaseType _locationDBType;

        public LocationDBMaintenanceInfo(Locations location)
        {
            _location = location;
            _transactionDBConnectionString = Common.API.Modules.GetSettingByCompanyIdentifier(location.Company.CompanyIdentifier, "TransactionDatabase");
            _locationDBType = Common.API.Modules.GetDataBaseType(location.Company.CompanyId);
        }

        public string CompanyName
        {
            get { return string.Format("{0} ({1})", _location.Company.Name, _location.Company.CompanyIdentifier); }
        }
        public string LocationName
        {
            get { return _location.Name; }
        }

        public string DBName
        {
            get
            {

                String[] dbConn = _transactionDBConnectionString.Split(';');
                if (dbConn.Length == 3)
                {
                    return dbConn[0].Split('=')[1];
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        public string DBCatalog
        {
            get
            {

                String[] dbConn = _transactionDBConnectionString.Split(';');
                if (dbConn.Length == 3)
                {
                    return dbConn[1].Split('=')[1];
                }
                else
                {
                    return string.Empty;
                }
            }
        }
        public string CompanyId
        {
            get{
                return _location.CompanyId;
            }
        }
        public string LocationId
        {
            get
            {
                return _location.LocationId;
            }
        }
        public string LocationDBType
        {
            get
            {
                return _locationDBType.ToString();
            }
        }

        public string ConnectionString
        {
            get
            {
                return _transactionDBConnectionString;
            }
        }


    }
}