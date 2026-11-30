using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;


namespace NEXTEP.Gateway.Common.API.ReportClasses.ZipExport
{
    public class ZipReport : ReportClass
    {
        protected ZipResults _results;

        public override ReportResults Init(System.Data.SqlClient.SqlConnection sqlConnection, string[] prms)
        {
            _results = new ZipResults();
            _results.FileName = GetFileName();
            _results.ContentType = GetContentType();

            //pull the dataset automatically if there is a storeprocedure setup
            DataSet ds = null;
            if (_settings.Report.StoredProcedure != null)
            {
                ds = AutoRetrieveData();
            }

            return _results;
        }


        protected virtual string GetFileName()
        {
            //defautl from settings
            return _settings.Report.ExportFileName;
        }

        protected virtual string GetContentType()
        {
            return "application/zip";
        }
    }

   


    

}
