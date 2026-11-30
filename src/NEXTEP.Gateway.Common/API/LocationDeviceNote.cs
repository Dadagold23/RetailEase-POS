using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// Represents a single location device note.
    /// </summary>
    public class LocationDeviceNote
    {
        private const string CREATE_PROCEDURE = "LocationDeviceNote_Create";
        private const string DELETE_PROCEDURE = "LocationDeviceNote_Delete";

        public int? NoteId { get; set; }
        public Guid LocationId { get; set; }
        public string PcId { get; set; }
        public string NoteText { get; set; }
        //public List<LocationDeviceNote> Notes { get; set; }
        public Guid LastChangedUserId { get; set; }
        public string LastChangedUserName { get; set; }
        public DateTime LastChangedDate { get; set; }
        public bool Deleted { get; set; }



        /// <summary>
        /// Empty constructor.
        /// </summary>
        public LocationDeviceNote()
        {

        }

        /// <summary>
        /// Constructor for deleting a note.
        /// </summary>
        public LocationDeviceNote(int noteId)
        {
            NoteId = noteId;
        }

        /// <summary>
        /// Constructor for creating a note.
        /// </summary>
        public LocationDeviceNote(Guid locationId, string pcid, string noteText, Guid lastChangedUserId)
        {
            LocationId = locationId;
            PcId = pcid;
            NoteText = noteText;
            LastChangedUserId = lastChangedUserId;
        }


        /// <summary>
        /// Delete a device note in the database.
        /// </summary>
        /// <returns></returns>
        public bool Delete()
        {
            if (NoteId == null)
            {
                throw new Exception("NoteId must be specified to delete a note.");
            }
            return DbDelete();
        }

        /// <summary>
        /// Create a new device note in the database.
        /// </summary>
        /// <returns></returns>
        public bool Create()
        {
            return DbCreate();
        }


        /// <summary>
        /// Call the stored procedure for inserting a new device note record.
        /// </summary>
        /// <returns></returns>
        private bool DbCreate()
        {
            bool result = true;
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();

            SqlParameter[] prm = new SqlParameter[5];
            prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
            prm[0].Value = LocationId;

            prm[1] = new SqlParameter("@PcId", SqlDbType.VarChar, 100);
            prm[1].Value = PcId;

            prm[2] = new SqlParameter("@NoteText", SqlDbType.VarChar, 1024);
            prm[2].Value = NoteText;

            prm[3] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
            prm[3].Value = LastChangedUserId;

            prm[4] = new SqlParameter("@OutputError", SqlDbType.VarChar, 4000);

            try
            {
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, CREATE_PROCEDURE, prm);
            }
            catch (Exception ex)
            {    
                result = false;
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            string outputError = prm[4].Value.ToString();
            if (!String.IsNullOrEmpty(outputError))
            {
                result = false;
                Logger.Publish(NEXTEP.Log.LogLevel.Informational, outputError);
            }

            return result;

        }

        /// <summary>
        /// Call the stored procedure for deleting a device note record.
        /// </summary>
        /// <returns></returns>
        private bool DbDelete()
        {
            bool result = true;
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();

            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@NoteId", SqlDbType.Int);
            prm[0].Value = NoteId;

            prm[1] = new SqlParameter("@OutputError", SqlDbType.VarChar, 4000);

            try
            {
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, DELETE_PROCEDURE, prm);
            }
            catch (Exception ex)
            {
                result = false;
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            string outputError = prm[1].Value.ToString();
            if (!String.IsNullOrEmpty(outputError))
            {
                result = false;
                Logger.Publish(NEXTEP.Log.LogLevel.Informational, outputError);
            }

            return result;
        }
    }
}
