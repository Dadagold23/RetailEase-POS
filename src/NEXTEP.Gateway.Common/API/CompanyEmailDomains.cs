using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class CompanyEmailDomains : IDisposable
    {
        #region Fields

        private bool disposed = false;

        #endregion

        #region Constructors

        public CompanyEmailDomains()
        {

        }

        #endregion

        #region Methods

        public DataSet EmailDomains(Guid companyId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = companyId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Company_GetCompanyDomainsByCompanyId", prm);
            }
            finally
            {
                sqlConn.Close();
            }

            return ds;
        }

        public void AddDomain(Guid companyId, string domain, string userid)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@CompanyDomainId", SqlDbType.UniqueIdentifier);
                prm[0].Value = Guid.NewGuid();
                prm[0].Direction = ParameterDirection.InputOutput;
                prm[1] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[1].Value = companyId;
                prm[2] = new SqlParameter("@EmailDomain", SqlDbType.VarChar, 50);
                prm[2].Value = domain;
                prm[3] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = new Guid(userid);

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Company_AddCompanyDomain", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public void DeleteDomain(Guid companyId, string domainFacingDeletion, string userid)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = companyId;
                prm[1] = new SqlParameter("@EmailDomain", SqlDbType.VarChar);
                prm[1].Value = domainFacingDeletion;
                prm[2] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[2].Value = new Guid(userid);

                sqlConn.Open();
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Company_DeleteCompanyDomain", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public bool DomainAlreadyExists(Guid companyId, string domain)
        {
            DataSet ds = new DataSet();
            ds = EmailDomains(companyId);

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                if (dr.ToString() == domain)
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
