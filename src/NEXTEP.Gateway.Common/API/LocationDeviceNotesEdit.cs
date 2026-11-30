using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// Represents multiple location device notes that we are editing/inserting.
    /// Usually done from system management.
    /// </summary>
    public class LocationDeviceNotesEdit
    {
        const string UPDATE_PROCEDURE = "LocationDeviceNote_CreateMany";

        string _authorUserName;
        private List<LocationDeviceNote> _notesToUpdate;


        public LocationDeviceNotesEdit(string authorUserName)
        {
            _authorUserName = authorUserName;
            _notesToUpdate = new List<LocationDeviceNote>();
        }

        public void Add(LocationDeviceNote note)
        {
            if (note == null)
            {
                throw new ArgumentNullException("note");
            }
            _notesToUpdate.Add(note);
        }

        public bool Save()
        {
            return DbBulkInsert();
        }

        /// <summary>
        /// This example method generates a DataTable.
        /// </summary>
        private DataTable GetDataTable()
        {
            // Here we create a DataTable with four columns.
            DataTable table = new DataTable();
            table.Columns.Add("LocationId", typeof(string));
            table.Columns.Add("PcId", typeof(string));
            table.Columns.Add("Note", typeof(string));
            table.Columns.Add("LastChangedUserName", typeof(string));
            foreach (LocationDeviceNote note in _notesToUpdate)
            {
                table.Rows.Add(note.LocationId, note.PcId, note.NoteText, _authorUserName);
            }
            return table;
        }

        /// <summary>
        /// Create new database records.
        /// </summary>
        /// <returns></returns>
        private bool DbBulkInsert()
        {
            // Extract the data table pieces we need.
            DataTable deviceFlags = GetDataTable();

            bool result = true;
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();

            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@DeviceNotes", SqlDbType.Structured);
            prm[0].Value = deviceFlags;

            prm[1] = new SqlParameter("@OutputError", SqlDbType.VarChar, 4000);

            try
            {
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, UPDATE_PROCEDURE, prm);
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
