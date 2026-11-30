using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// This class will return the settings required for use after report class is called
    /// </summary>
    public class ReportResults
    {

        private string _dsName;
        private DataSet _dsResults;
        
        /// <summary>
        /// This is the name of the dataset that will be returned
        /// </summary>
        public string DataSetName
        {
            get
            {
                return _dsName;
            }
            set
            {
                _dsName = value;
            }
        }

        public DataSet DataResults
        {
            get
            {
                return _dsResults;
            }
            set
            {
                _dsResults = value;
            }
        }


        /// <summary>
        /// This is the class constructor
        /// </summary>
        public ReportResults()
        {
        }

    }
}
