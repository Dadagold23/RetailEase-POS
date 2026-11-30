using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Utilities;
using System.IO;
using System.Xml;
using System.Xml.Xsl;

namespace NEXTEP.Gateway.Common.API
{
    public abstract class ReportClass
    {
        protected bool disposed = false;
        protected ReportSettings _settings = null;

        public ReportSettings Settings
        {
            get { return _settings; }
            set { _settings = value; }
        }

        public abstract ReportResults Init(SqlConnection sqlConnection, string[] prms);

        public void Dispose()
        {
            // Dispose of the managed and unmanaged resources
            Dispose(true);

            // Tell the GC that the Finalize process no longer needs
            // to be run for this object.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposeManagedResources)
        {
            // Process only if mananged and unmanaged resources have
            // not been disposed of.
            if (!this.disposed)
            {
                if (disposeManagedResources)
                {
                    // Dispose managed resources.
                    _settings = null;
                }
                // Dispose unmanaged resources.
                disposed = true;
            }
            else
            {
                // do nothing
            }
        }

        protected virtual DataSet AutoRetrieveData()
        {
            string conString = _settings.GetConnectionString();
            SqlConnection sqlConn = new SqlConnection(conString);
            try
            {
                System.Collections.Generic.List<SqlParameter> sqlParams = _settings.GetDBSQLParams();
                SqlParameter[] prm = sqlParams.ToArray();
                return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, _settings.Report.StoredProcedure, prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// applies the xsl transform on the report data set and returns the resulting string
        /// </summary>
        /// <returns></returns>
        protected string ApplyTransform(DataSet ds, string xslFilePath)
        {
            try
            {
                //pull the xslt file...
                if (File.Exists(xslFilePath))
                {
                    // Set default column values so that null values get included in the export (so all <Table> child elements are exactly the same list)
                    foreach (DataTable dt in ds.Tables) {
                        foreach (DataColumn dc in dt.Columns) {
                                 if (dc.DataType == System.Type.GetType("System.String"))   dc.DefaultValue = String.Empty;
                            else if (dc.DataType == System.Type.GetType("System.DateTime")) dc.DefaultValue = null;
                            else if (dc.DataType == System.Type.GetType("System.Int32"))    dc.DefaultValue = 0;
                            else if (dc.DataType == System.Type.GetType("System.Decimal"))  dc.DefaultValue = 0;
                        }
                    }

                    System.Text.StringBuilder xmlDataString = new System.Text.StringBuilder();
                    XmlWriter dataWriter = XmlWriter.Create(xmlDataString);
                    ds.WriteXml(dataWriter, XmlWriteMode.IgnoreSchema);
                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(xmlDataString.ToString());

                    //take the xml and apply the xslt
                    XslCompiledTransform trans = new XslCompiledTransform();
                    XsltSettings xslSettings = new XsltSettings(true, true);  // enable Document() function
                    XmlUrlResolver res = new XmlUrlResolver();
                    res.Credentials = null;
                    trans.Load(xslFilePath, xslSettings, res);

                    System.Text.StringBuilder resultString = new System.Text.StringBuilder();
                    StringWriter resultWriter = new StringWriter(resultString);
                    trans.Transform(doc.DocumentElement, null, resultWriter);

                    return resultString.ToString();
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, "Cannot apply transform to report: '" + _settings.ReportName + "' the xsl file: '" + xslFilePath + "' could not be found.");
                }

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return string.Empty;
        }

    }
}
