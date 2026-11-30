using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.ReportClasses.ZipExport
{
    public class ZipResults : ReportResults
    {

        private string _fileName = "Results.Zip";
        private string _contextType = "application/zip";

        /// <summary>
        /// The type of file to send down.
        /// </summary>
        public string ContentType
        {
            get { return _contextType; }
            set { _contextType = value; }
        }

        /// <summary>
        /// The name to give the export file 
        /// </summary>
        public string FileName
        {
            get { return _fileName; }
            set { _fileName = value; }
        }
    }
}
