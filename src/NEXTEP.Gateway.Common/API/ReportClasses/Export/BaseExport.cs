using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Common.Process;

namespace NEXTEP.Gateway.Common.API.ReportClasses.Export
{
    public class ExportReport : ReportClass
    {
        protected ExportResults _results;

        public override ReportResults Init(System.Data.SqlClient.SqlConnection sqlConnection, string[] prms)
        {
            InitStart();

            //pull the dataset automatically if there is a storeprocedure setup
            DataSet ds = null;
            if (_settings.Report.StoredProcedure != null)
            {
                ds = AutoRetrieveData();
            }
            else
            {
                ds = GetData(sqlConnection, prms);
            }

            InitFinish(ds);

            return _results;
        }

        protected virtual DataSet GetData(System.Data.SqlClient.SqlConnection sqlConnection, string[] prms)
        {
            return null;
        }


        // For use when data is already retrieved
        public virtual ReportResults Init(DataSet ds)
        {
            InitStart();
            InitFinish(ds);

            return _results;
        }


        protected virtual void InitStart()
        {
            _results = new ExportResults();
            _results.FileName = GetFileName();
            _results.ContentType = GetContentType();
        }


        protected virtual void InitFinish(DataSet ds)
        {
            if(_settings.TempFileName.Length <= 0 )
            {
                _settings.TempFileName = TempFileCleanUp.GetProcess().CreateTempFileForSession(Guid.NewGuid().ToString(), "export.tmp");
            }

                using (StreamWriter writer = new StreamWriter(_settings.TempFileName, false, GetEncoding()))
            {
                ExportFilePreProcessing(writer, ds);

                //call to the child class to create the file.
                //no need to override if doing an xsl export...
                CreateExportFile(writer, ds);

                ExportFilePostProcessing(writer, ds);
            }
            
        }


        /// <summary>
        /// override to to processing before creating the file
        /// </summary>
        /// <param name="ds"></param>
        protected virtual void ExportFilePreProcessing(StreamWriter writer, DataSet ds)
        {

        }

        /// <summary>
        /// override to do processing after the file has been written and the stream closed.
        /// </summary>
        /// <param name="ds"></param>
        protected virtual void ExportFilePostProcessing(StreamWriter writer, DataSet ds)
        {

        }

        /// <summary>
        /// override to return a custom encoding
        /// </summary>
        /// <returns></returns>
        protected virtual Encoding GetEncoding()
        {
            return System.Text.Encoding.GetEncoding("utf-8");
        }


        /// <summary>
        /// override in child class to write out the export file to the _settings.TempFileName
        /// ds will set if the storeprocedurename column is filled, else it will be null and child must fill
        /// 
        /// default behavior for the export is to load up a an xsl that matches the report name (without spaces) and to appy it to the xml representation of the returned dataset. 
        /// </summary>
        protected virtual void CreateExportFile(StreamWriter writer, DataSet ds)
        {
            string transformPath = Settings.GetXslFullFilePath();
            if (System.IO.File.Exists(transformPath))
            {
                writer.Write(base.ApplyTransform(ds, transformPath));
            }
        }

        /// <summary>
        /// The name (name and extension) the user will see when the the file is downloaded
        /// </summary>
        protected virtual string GetFileName()
        {
            //defautl from settings
            return _settings.Report.ExportFileName;
        }


        protected virtual string GetContentType()
        {
            return "text/plain";
        }
    }
}
