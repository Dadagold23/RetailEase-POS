using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Net;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// Represents multiple notes at the location level.
    /// </summary>
    public class LocationNotes
    {
        private const string READ_PROCEDURE = "LocationNote_ReadAll";

        private Guid _locationId;
        public List<LocationNote> ExistingLocationNotes;

        public LocationNotes(Guid locationId)
        {
            _locationId = locationId;
            ExistingLocationNotes = new List<LocationNote>();
        }

        public void Load()
        {
            DataSet dataSet = DbRead();

            if (dataSet.Tables.Count > 0)
            {
                DataTable dataTable = dataSet.Tables[0];

                if (dataTable.Rows.Count > 0)
                {
                    foreach(DataRow dataRow in dataTable.Rows)
                    {
                        // Ignore deleted notes.
                        LocationNote note = new LocationNote();
                        note.Deleted = (bool)dataRow["Deleted"];
                        if (!note.Deleted)
                        {
                            note.LocationId = _locationId;
                            note.NoteId = (int)dataRow["NoteId"];
                            note.Note = WebUtility.HtmlEncode((string)dataRow["NoteText"]);
                            note.LastChangedUserName = (string)dataRow["LastChangedUserName"];
                            note.LastChangedDate = (DateTime)dataRow["LastChangedDate"];

                            ExistingLocationNotes.Add(note);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Read all the notes from the database with the specified location id.
        /// </summary>
        /// <returns></returns>
        private DataSet DbRead()
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();
            SqlParameter[] prm = new SqlParameter[1];
            
            prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
            prm[0].Value = _locationId;

            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, READ_PROCEDURE, prm);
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
    }
}
