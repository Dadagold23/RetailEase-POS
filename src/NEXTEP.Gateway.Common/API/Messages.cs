using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Data;
using NEXTEP.Gateway;

namespace NEXTEP.Gateway.Common.API
{
    public class Messages
    {
        private string _messageId;
        private string _subject;
        private string _description;
        private string _production;
        private string _effectiveDate;
        private bool _isArchive;
        private string _companyId;
        private string _createdBy;
        private DateTime _createdDateAndTime;


        public DateTime CreatedDateAndTime
        {
            get { return _createdDateAndTime; }
            set { _createdDateAndTime = value; }
        }

        public string CreatedBy
        {
            get { return _createdBy; }
            set { _createdBy = value; }
        }

        public string CompanyId
        {
            get { return _companyId; }
            set { _companyId = value; }
        }

        public bool IsArchive
        {
            get { return _isArchive; }
            set { _isArchive = value; }
        }

        public string EffectiveDate
        {
            get { return _effectiveDate; }
            set { _effectiveDate = value; }
        }

        public string Production
        {
            get { return _production; }
            set { _production = value; }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public string Subject
        {
            get { return _subject; }
            set { _subject = value; }
        }

        public string MessageId
        {
            get { return _messageId; }
            set { _messageId = value; }
        }



        public static DataSet GetFoundationOrDeliMessages(string production)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;

            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@Production", SqlDbType.VarChar);
            prm[0].Value = production;
            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Messages_getFoundationOrDeliMessages", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return ds;
        }


        public static DataSet GetMessages()
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;

            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Messages_getAllMessages");
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return ds;
        }

        public static DataSet GetArchivedMessages()
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;

            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Messages_getArchivedMessages");
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return ds;
        }


        public static void DelMessage(Guid id)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;

            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier);
            prm[0].Value = id;
            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Messages_delMessage", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);

            }
            finally
            {
                sqlConn.Close();

            }

        }

        private static Messages FillFromRow(DataRow row)
        {
            try
            {
                Messages mess = new Messages();
                mess._messageId = row["MessageId"].ToString();
                mess._subject = row["Subject"].ToString();
                mess._description = row["Description"].ToString();
                mess._production = row["Production"].ToString();
                mess._effectiveDate = row["EffectiveDate"].ToString();
                mess._isArchive = bool.Parse(row["IsArchived"].ToString());
                mess._companyId = row["CompanyId"].ToString();
                mess._createdBy = row["CreatedBy"].ToString();
                mess._createdDateAndTime = DateTime.Parse(row["CreatedDateTime"].ToString());

                return mess;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
            }
        }

        public static Messages getMessage(Guid id)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier);
                prm[0].Value = id;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Messages_getMessage", prm);

                return FillFromRow(ds.Tables[0].Rows[0]);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static bool SaveNewMessage(Messages mess)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                Guid id = Guid.NewGuid();
                mess._messageId = id.ToString();

                SqlParameter[] prm = new SqlParameter[9];

                prm[0] = new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier);
                prm[0].Value = id;

                prm[1] = new SqlParameter("@Subject", SqlDbType.VarChar);
                prm[1].Value = mess._subject;

                prm[2] = new SqlParameter("@Description", SqlDbType.VarChar);
                prm[2].Value = mess._description;

                prm[3] = new SqlParameter("@Production", SqlDbType.VarChar);
                prm[3].Value = mess._production;

                prm[4] = new SqlParameter("@EffectiveDate", SqlDbType.DateTime);
                prm[4].Value = DateTime.Parse(mess._effectiveDate.ToString());

                prm[5] = new SqlParameter("@IsArchived", SqlDbType.Bit);
                prm[5].Value = 0;

                prm[6] = new SqlParameter("@CompanyId", SqlDbType.VarChar);
                prm[6].Value = mess._companyId;

                prm[7] = new SqlParameter("@CreatedBy", SqlDbType.VarChar);
                prm[7].Value = mess._createdBy;

                prm[8] = new SqlParameter("@CreatedDateAndTime", SqlDbType.DateTime);
                prm[8].Value = mess._createdDateAndTime;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Messages_SaveNewMessage", prm);

                return true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }
            finally
            {
                sqlConn.Close();

            }
        }

       public static bool UpdateMessage(Messages mess)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[9];
                prm[0] = new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(mess._messageId);

                prm[1] = new SqlParameter("@Subject", SqlDbType.VarChar);
                prm[1].Value = mess._subject;

                prm[2] = new SqlParameter("@Description", SqlDbType.VarChar);
                prm[2].Value = mess._description;

                prm[3] = new SqlParameter("@Production", SqlDbType.VarChar);
                prm[3].Value = mess._production;

                prm[4] = new SqlParameter("@EffectiveDate", SqlDbType.DateTime);
                prm[4].Value = DateTime.Parse(mess._effectiveDate.ToString());

                prm[5] = new SqlParameter("@IsArchived", SqlDbType.Bit);
                prm[5].Value = 0;

                prm[6] = new SqlParameter("@CompanyId", SqlDbType.VarChar);
                prm[6].Value = mess._companyId;

                prm[7] = new SqlParameter("@CreatedBy", SqlDbType.VarChar);
                prm[7].Value = mess._createdBy;

                prm[8] = new SqlParameter("@CreatedDateTime", SqlDbType.VarChar);
                prm[8].Value = mess._createdDateAndTime;
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Messages_UpdateMessage", prm);
                return true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
