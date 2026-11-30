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
    public class CompanyTrainingMaterials : IDisposable
    {
        public enum VideoType
        {
            General = 0,
            EditMenuAndItems = 1,
            EditAds = 2,
            RunReports = 4,

            PrinterPaperChange = 8,
            PrinterPaperJam = 16,
            PrinterHealthCheck = 32,
            CashCoinLoad = 64,
            CashCoinJam = 128,

            AddEditImage = 256, 

            NEXTEPU = 512 //nextep U videos are global for everyone
        }


        private bool disposed = false;
        SqlConnection _sqlConn;

        public CompanyTrainingMaterials()
        {
            _sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
        }

        public bool CompanyTrainingMaterialsExists(string companyName, string reportName)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@CompanyName", SqlDbType.VarChar, 256);
                prm[0].Value = companyName;
                prm[1] = new SqlParameter("@MaterialName", SqlDbType.VarChar, 256);
                prm[1].Value = reportName;
                prm[2] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prm[2].Direction = ParameterDirection.ReturnValue;

                SqlHelper.ExecuteNonQuery(_sqlConn, CommandType.StoredProcedure, "CompanyTrainingMaterials_IsCompanyInTrainingMaterials", prm);
                if (Convert.ToInt32(prm[2].Value) == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            finally
            {
                _sqlConn.Close();
            }
        }

        public bool ToggleCompanyTrainingMaterials(string companyName, string reportName)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@CompanyName", SqlDbType.VarChar, 256);
                prm[0].Value = companyName;
                prm[1] = new SqlParameter("@MaterialName", SqlDbType.VarChar, 256);
                prm[1].Value = reportName;
                prm[2] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prm[2].Direction = ParameterDirection.ReturnValue;
                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(_sqlConn, CommandType.StoredProcedure, "CompanyTrainingMaterials_ToggleCompanyTrainingMaterials", prm);
                if (Convert.ToInt32(prm[2].Value) == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            finally
            {
                _sqlConn.Close();
            }
        }

        public bool ToggleAllCompanyTrainingMaterials(string companyName, bool toggleOn)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@CompanyName", SqlDbType.VarChar, 256);
                prm[0].Value = companyName;
                prm[1] = new SqlParameter("@ToggleOn", SqlDbType.Bit);
                prm[1].Value = toggleOn;
                prm[2] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prm[2].Direction = ParameterDirection.ReturnValue;
                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(_sqlConn, CommandType.StoredProcedure, "CompanyTrainingMaterials_ToggleAllCompanyTrainingMaterials", prm);
                if (Convert.ToInt32(prm[2].Value) == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            finally
            {
                _sqlConn.Close();
            }
        }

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
                    _sqlConn = null;
                }
                // dispose unmanaged resources
                disposed = true;
            }
            else
            {
                // do nothing
            }
        }

        /// <summary>
        /// returns all available training materials for this company
        /// </summary>
        public static DataTable GetTrainingMaterials(Guid? companyId, VideoType? videoType, bool includeGlobal)
        {
            SqlConnection sqlConn = Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                if (companyId != null)
                {
                    prm[0].Value = companyId.Value;
                }
                prm[1] = new SqlParameter("@VideoType", SqlDbType.Int);
                if (videoType != null)
                {
                    prm[1].Value = (int)videoType.Value;
                }
                prm[2] = new SqlParameter("@IncludeGlobal", SqlDbType.Bit);
                prm[2].Value = includeGlobal;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "CompanyTrainingMaterials_GetAll", prm);

                if (ds.Tables.Count > 0)
                {
                    return ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return null;
        }
    }
}
