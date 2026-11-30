using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// Represents a single note at the location level.
    /// </summary>
    public class LocationNote
    {
        // Note: LocationNotes are never read one at a time from the database.
        // All the location notes for a given location are read at once.
        // Also, it is a business rule that they are never updated, even for typos. 
        // To effectively update a location note, the old one must be removed, and the new one added.

        // Constants
        private const string CREATE_PROCEDURE = "LocationNote_Create";
        private const string DELETE_PROCEDURE = "LocationNote_Delete";

        // Properties
        public Guid LocationId { get; set; }
        public int? NoteId { get; set; } // null for a new location note  
        public string Note { get; set; }
        public Guid LastChangedUser { get; set; }
        public string LastChangedUserName { get; set; }
        public DateTime LastChangedDate { get; set; } 
        public bool Deleted { get; set; }

        /// <summary>
        /// Empty constructor.
        /// </summary>
        public LocationNote()
        {

        }

        /// <summary>
        /// Constructor for deleting a note
        /// </summary>
        public LocationNote(int noteId)
        {
            NoteId = noteId;
        }


        /// <summary>
        /// Constructor for creating a new location note.
        /// </summary>
        public LocationNote(Guid locationId, string note, Guid lastChangedUser)
        {
            if (note == null)
            {
                throw new ArgumentNullException("note");
            }
            if (String.IsNullOrWhiteSpace(note))
            {
                throw new ArgumentException("note");
            }

            LocationId = locationId;
            Note = note;
            LastChangedUser = lastChangedUser;
        }

        /// <summary>
        /// Delete a note.
        /// </summary>
        /// <returns></returns>
        public bool Delete()
        {
            if (NoteId == null)
            {
                throw new Exception("NoteId must be set to delete the note.");
            }
            return DbDelete();
        }

        /// <summary>
        /// Create a new note.
        /// </summary>
        /// <returns></returns>
        public bool Create()
        {
            if (String.IsNullOrEmpty(Note)) {
                throw new Exception("Note text must be set to create a new note.");
            }
            return DbCreate();
        }

        /// <summary>
        /// Create a new note in the database.
        /// </summary>
        /// <returns></returns>
        private bool DbCreate()
        {
            bool result = true;
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            SqlParameter[] prm = new SqlParameter[4];

            prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
            prm[0].Value = LocationId;

            prm[1] = new SqlParameter("@NoteText", SqlDbType.VarChar, 1024);
            prm[1].Value = Note;

            prm[2] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
            prm[2].Value = LastChangedUser;

            prm[3] = new SqlParameter("@OutputError", SqlDbType.VarChar, 4000);

            try
            {
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, CREATE_PROCEDURE, prm);
            }
            catch (Exception ex)
            {
                result = false;
                Logger.Publish(ex);
            }

            string outputError = prm[3].Value.ToString();
            if (!String.IsNullOrEmpty(outputError))
            {
                result = false;
                Logger.Publish(NEXTEP.Log.LogLevel.Informational, outputError);
            }
            return result;
        }

        /// <summary>
        /// Delete a note in the database with the specified note id.
        /// </summary>
        /// <returns></returns>
        private bool DbDelete()
        {
            bool result = true;
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();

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
