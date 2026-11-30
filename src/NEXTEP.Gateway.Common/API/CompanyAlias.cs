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

namespace NEXTEP.Gateway.Common.API
{
    public class CompanyAlias : IDisposable
    {
        #region Fields

        private bool disposed = false;

        #endregion

        #region Constructors

        public CompanyAlias()
        {

        }

        #endregion

        #region Methods

        public string AliasesConcatenated(Guid companyId)
        {

            string aliasesConcatenated = String.Empty;
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = companyId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Company_GetCompanyAliasByCompanyId", prm);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    aliasesConcatenated += dr["alias"].ToString();
                    aliasesConcatenated += "|";
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return aliasesConcatenated;
        }

        public DataSet Aliases(Guid companyId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = companyId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Company_GetCompanyAliasByCompanyId", prm);
            }
            finally
            {
                sqlConn.Close();
            }

            return ds;
        }

        public void AddAlias(Guid companyId, string alias)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@CompanyAliasId", SqlDbType.UniqueIdentifier);
                prm[0].Value = Guid.NewGuid();
                prm[0].Direction = ParameterDirection.InputOutput;
                prm[1] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[1].Value = companyId;
                prm[2] = new SqlParameter("@Alias", SqlDbType.VarChar, 50);
                prm[2].Value = alias;
                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = Users.GetCurrentLoggedInUserId();


                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Company_AddCompanyAlias", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public void DeleteAlias(Guid companyId, string aliasFacingDeletion)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = companyId;
                prm[1] = new SqlParameter("@Alias", SqlDbType.VarChar);
                prm[1].Value = aliasFacingDeletion;

                sqlConn.Open();
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Company_DeleteCompanyAlias", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public bool AliasAlreadyExists(Guid companyId, string alias)
        {
            DataSet ds = new DataSet();
            ds = Aliases(companyId);

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                if (dr.ToString() == alias)
                {
                    return true;
                }
            }

            return false;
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
