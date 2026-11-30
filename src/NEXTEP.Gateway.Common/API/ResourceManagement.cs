using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace NEXTEP.Gateway.Common.API
{
    public class ResourceManagement : IDisposable
    {
        #region Fields

            private bool disposed = false;

        #endregion

        #region Constructors
        public ResourceManagement()
        {

        }
        #endregion

        #region Methods

        public DataSet Resources(Guid companyId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = companyId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Resources_GetResources", prm);
            }
            finally
            {
                sqlConn.Close();
            }

            return ds;
        }

        public string GetResourceFileName(string name)
        {
            string resourceFileName = String.Empty;
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[0].Value = name;
                resourceFileName = (String)SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "Resources_GetResourceByName", prm);
            }
            catch
            {

            }
            return resourceFileName;
        }
        #endregion

        #region Dispose

        public void Dispose()
        {
            // dispose of the managed and unmanaged resources
            Dispose(true);

            // tell the GC that the Finalize process no longer needs
            // to be run for this object.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposeManagedResources)
        {
            // process only if mananged and unmanaged resources have
            // not been disposed of.
            if (!this.disposed)
            {
                if (disposeManagedResources)
                {
                    // dispose managed resources
                }
                // dispose unmanaged resources
                disposed = true;
            }
            else
            {
                // do nothing
            }
        }

        #endregion

    }
}
