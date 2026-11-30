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
    public class CompanyNotes
    {
        public enum CompanyNotesApplicationType
        {
            None = -1,
            MenuManagement = 0,
            ControlPannel = 1
        }
        
        SqlConnection _sqlConn;


        private string _companyId;
        public string CompanyId
        {
            get { return _companyId; }
            set { _companyId = value; }
        }

        private CompanyNotesApplicationType _application;
        public CompanyNotesApplicationType Application
        {
            get { return _application; }
            set { _application = value; }
        }

        private string _notes;
        public string Notes
        {
            get { return _notes; }
            set { _notes = value; }
        }

        public CompanyNotes()
        {
            _sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
        }

        public CompanyNotes(string companyId, CompanyNotesApplicationType applicationType) : this()
        {
            _companyId = companyId;
            _application = applicationType;

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value =  new Guid(_companyId);

                prm[1] = new SqlParameter("@Application", SqlDbType.Int);
                prm[1].Value = _application;

                DataSet ds = SqlHelper.ExecuteDataset(_sqlConn, CommandType.StoredProcedure, "Company_GetNotes", prm);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    _notes = ds.Tables[0].Rows[0]["Notes"].ToString();
                }
                else
                {
                    _notes = String.Empty;
                }
            }
            finally
            {
                _sqlConn.Close();
            }
        }

        /// <summary>
        /// Saves the current notes object. the CompanyId, Application, and Notes fields should all be saved prior to calling update
        /// </summary>
        /// <returns>true if update was successfull</returns>
        public bool Update()
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(_companyId);

                prm[1] = new SqlParameter("@Application", SqlDbType.Int);
                prm[1].Value = _application;

                prm[2] = new SqlParameter("@Notes", SqlDbType.VarChar, 8000);
                prm[2].Value = _notes;

                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(_sqlConn, CommandType.StoredProcedure, "Company_UpdateNotes", prm);

                return true;
            }
            finally
            {
                _sqlConn.Close();
            }
        }
    }
}
