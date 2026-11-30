using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Common.API
{
    public class Audit
    {
        public enum AuditAction
        {
            Publish,
            Add,
            Update,
            Delete,
            Informational,
            LocalUpdate
        }

        #region Private Class for AuditDetails
        public class AuditDetails
        {
            public AuditDetails(AuditAction action, string columnName, string notes)
            {
                _action = action;
                _columnName = columnName;
                _notes = notes;
            }

            private AuditAction _action;

            public AuditAction Action
            {
                get { return _action; }
            }


            private string _notes;

            public string Notes
            {
                get { return _notes; }
            }

            private string _columnName;

            public string ColumnName
            {
                get { return _columnName; }
            }

        }

        #endregion

        private bool _saved = false;

        private DateTime _timeStamp;

        public DateTime TimeStamp
        {
            get { return _timeStamp; }
        }

        private string _tableName;

        public string TableName
        {
            get { return _tableName; }
        }

        private Guid _tableKey;

        public Guid TableKey
        {
            get { return _tableKey; }
        }


        private AuditAction _action;

        public AuditAction Action
        {
            get { return _action; }
        }


        private string _notes;

        public string Notes
        {
            get { return _notes; }
        }

        private System.Collections.Generic.List<AuditDetails> _details;

        public System.Collections.Generic.List<AuditDetails> Details
        {
            get { return _details; }
        }

        public Guid AuditId { get; set; }


        public string LastSavedUserName { get; set; }

        public string CompanyId { get; set; }

        /// <summary>
        /// create a new audit object. Add the audit details seperatety using the AddDetail method. 
        /// Audits must have at least one detail record to save!
        /// </summary>
        /// <param name="action">the action being performed on the table being audited (add, update, publish, etc)</param>
        /// <param name="tableName">the name of the table the audit if for</param>
        /// <param name="tableKey">the primarykey of the table that the audit is for</param>
        /// <param name="notes">free form notes to describe the audit</param>
        public Audit(string companyId, AuditAction action, string tableName, Guid tableKey, string notes)
        {
            CompanyId = companyId;
            _details = new System.Collections.Generic.List<AuditDetails>(5);
            _timeStamp = DateTime.Now;
            _tableName = tableName;
            _tableKey = tableKey;
            _notes = notes;
            _action = action;
            LastSavedUserName = string.Empty;
            AuditId = Guid.NewGuid();
        }

        public Audit(string companyId, DataRow dr)
        {
            CompanyId = companyId;
            _timeStamp = Convert.ToDateTime(dr["TimeStamp"]);
            _tableName = dr["TableName"].ToString();
            _tableKey = new Guid(dr["TableKey"].ToString());
            _notes = dr["Notes"].ToString();
            _action = (AuditAction)int.Parse(dr["Action"].ToString());

            LastSavedUserName = string.Empty;
            if (dr["UserName"] != DBNull.Value)
            {
                LastSavedUserName = dr["UserName"].ToString();
            }

        }

        /// <summary>
        /// Add a detail record to the audit. All audits must have at least 1 detail record
        /// </summary>
        /// <param name="action"></param>
        /// <param name="column"></param>
        /// <param name="notes"></param>
        public void AddDetail(AuditAction action, string column, string notes)
        {
            _details.Add(new AuditDetails(action, column, notes));

        }


        /// <summary>
        /// saves the audit to the database. Save can only be called once on an audit record. Audit records are ADD only, they cannot be maintainted
        /// </summary>
        public void Save(string UserId="")
        {
            SqlConnection sqlConn = Database.GetConnectionForMyMenus(CompanyId);

            try
            {
                if (!_saved)
                {

                    //save the audit record
                    SqlParameter[] prm = new SqlParameter[8];
                    prm[0] = new SqlParameter("@TimeStamp", SqlDbType.DateTime);
                    prm[0].Value = _timeStamp;

                    prm[1] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                    Guid userId = !string.IsNullOrEmpty(UserId) ? new Guid(UserId) : Users.GetCurrentLoggedInUserId();
                    if (userId != Guid.Empty)
                    {
                        prm[1].Value = userId;
                    }

                    prm[2] = new SqlParameter("@Action", SqlDbType.Int);
                    prm[2].Value = _action;

                    prm[3] = new SqlParameter("@TableName", SqlDbType.VarChar, 64);
                    prm[3].Value = _tableName;

                    prm[4] = new SqlParameter("@TableKey", SqlDbType.UniqueIdentifier);
                    prm[4].Value = _tableKey;

                    prm[5] = new SqlParameter("@Notes", SqlDbType.VarChar, 512);
                    prm[5].Value = _notes;

                    prm[6] = new SqlParameter("@AuditHeaderId", SqlDbType.UniqueIdentifier);
                    prm[6].Value = AuditId;

                    prm[7] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                    prm[7].Direction = ParameterDirection.ReturnValue;

                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Audit_AddHeader", prm);

                    if (_details != null)
                    {
                        foreach (AuditDetails detail in _details)
                        {
                            SaveDetailRecord(detail, sqlConn, AuditId);
                        }
                    }
                    _saved = true;
                }
                else
                {
                    throw new Exception("Audit was already saved. Audit cannot be updated or deleted");
                }
            }
            catch (Exception ex)
            {
                API.Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private void SaveDetailRecord(AuditDetails detail, SqlConnection sqlConn, Guid auditHeader)
        {
            SqlParameter[] prm = new SqlParameter[5];
            prm[0] = new SqlParameter("@AuditHeaderId", SqlDbType.UniqueIdentifier);
            prm[0].Value = auditHeader;

            prm[1] = new SqlParameter("@Action", SqlDbType.Int);
            prm[1].Value = detail.Action;

            prm[2] = new SqlParameter("@ColumnName", SqlDbType.VarChar, 64);
            prm[2].Value = detail.ColumnName;

            prm[3] = new SqlParameter("@Notes", SqlDbType.VarChar, 512);
            prm[3].Value = detail.Notes;

            prm[4] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
            prm[4].Direction = ParameterDirection.ReturnValue;

            SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Audit_AddDetail", prm);
        }


        /// <summary>
        /// returns a dataset with header andd detail audit records mixed together
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="tableKey"></param>
        /// <returns></returns>
        public static DataSet GetAllHeaderAndDetailRecords(string companyId, string tableName, string tableKey)
        {
            SqlConnection sqlConn = Database.GetConnectionForMyMenus(companyId); 

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@TableName", SqlDbType.VarChar, 64);
                prm[0].Value = tableName;

                prm[1] = new SqlParameter("@TableKey", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(tableKey);

                return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Audit_GetHeaderAndDetails", prm);
            }
            catch(Exception ex)
            {
                API.Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return null;
        }

        public static Dictionary<string, string>  GetAllHeaderAndDetailRecordForScheduledPublishInfo(string companyId, string tableName, Guid tableKey, Guid publishId)
        {
            SqlConnection sqlConn = Database.GetConnectionForMyMenus(companyId);
            var result = new Dictionary<string, string>(); 
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@TableName", SqlDbType.VarChar, 64);
                prm[0].Value = tableName;

                prm[1] = new SqlParameter("@TableKey", SqlDbType.UniqueIdentifier);
                prm[1].Value = tableKey;

                prm[2] = new SqlParameter("@PublishId", SqlDbType.UniqueIdentifier);
                prm[2].Value = publishId;

                var ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Audit_GetHeaderAndDetails_with_publishInfo", prm);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    result.Add("UserId", ds.Tables[0].Rows[0][0]?.ToString());
                    result.Add("AuditNotes", ds.Tables[0].Rows[0][1].ToString());
                }
            }
            catch (Exception ex)
            {
                API.Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        /// <summary>
        /// returns a single auditheader datarow
        /// </summary>
        public static Audit GetAuditHeader(string companyId, Guid auditHeaderId)
        {
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@AuditHeaderId", SqlDbType.UniqueIdentifier);
                prm[0].Value = auditHeaderId;

                DataSet ds =  SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Audit_GetAuditHeader", prm);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    Audit a = new Audit(companyId, ds.Tables[0].Rows[0]);
                    a.AuditId = auditHeaderId;
                    return a;
                }
            }
            catch (Exception ex)
            {
                API.Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return null;
        }
    }
}