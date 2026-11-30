using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.ReportClasses.Transform
{
    class TransformReport : ReportClass
    {
        protected TransformResults _results;

        public override ReportResults Init(System.Data.SqlClient.SqlConnection sqlConnection, string[] prms)
        {
            _results = new TransformResults();
            
            
            //pull the dataset automatically if there is a storeprocedure setup
            DataSet ds = null;
            if (_settings.Report.StoredProcedure != null)
            {
                ds = AutoRetrieveData();
            }

            //apply the transform and then chill
            string transformPath = Settings.GetXslFullFilePath();
            if (System.IO.File.Exists(transformPath))
            {
                _results.ResultString = base.ApplyTransform(ds, transformPath);
            }
            else
            {
                _results.ResultString = null;
            }

            return _results;
        }

    }
}
