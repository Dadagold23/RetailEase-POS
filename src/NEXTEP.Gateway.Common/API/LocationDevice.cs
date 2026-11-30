using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Collections.Generic;
using System.Net;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// Represents a single location device. Has a child object of all its notes.
    /// </summary>
    public class LocationDevice
    {
        private const string READ_PROCEDURE = "LocationDevice_Read"; 
        private const string READ_PROCEDURE_SHOW_WARNING = "LocationDevice_ShowWarning";
        private const string UPDATE_PROCEDURE = "LocationDevice_Update"; // also called for insert

        public Guid LocationId { get;  set; }
        public string PcId { get;  set; }
        public bool HasNonNextepHardware { get; set; }
        //public List<LocationDeviceNote> Notes { get; set; }
        public Guid LastChangedUser { get; set; }
        public string LastChangedUserName { get; set; }
        public DateTime LastChangedDate { get;  set; }

        // Child object. Manages all the notes on the existing location.
        public LocationDeviceNotesInfo ChildNotes { get; set; }

        /// <summary>
        /// Constructor for loading an existing location device.
        /// </summary>
        public LocationDevice(Guid locationId, string pcid)
        {
            LocationId = locationId;
            PcId = pcid;
            ChildNotes = new LocationDeviceNotesInfo();
        }


        /// <summary>
        /// Constructor for creating a new location device or updating an existing one.
        /// </summary>
        /// <param name="locationId"></param>
        /// <param name="pcid"></param>
        /// <param name="hasNonNextepHardware"></param>
        /// <param name="lastChangedUser"></param>
        public LocationDevice(Guid locationId, string pcid, bool hasNonNextepHardware, Guid lastChangedUser)
        {
            if (locationId == null)
            {
                throw new ArgumentNullException("locationId");
            }
            if (pcid == null)
            {
                throw new ArgumentNullException("pcid");
            }
            if (lastChangedUser == null)
            {
                throw new ArgumentNullException("lastChangedUser");
            }

            LocationId = locationId;
            PcId = pcid;
            HasNonNextepHardware = hasNonNextepHardware;
            LastChangedUser = lastChangedUser;
        }

        /// <summary>
        /// Returns a list in the format location.device for locations and devices that may need special attention. 
        /// We will show a warning symbol, for example, next to that location or device.
        /// </summary>
        /// <param name="companyId"></param>
        public static List<string> SpecialAttention(Guid companyId)
        {
            List<string> list =  new List<string>();
            DataSet dataSet = DbShowWarning(companyId);

            if (dataSet.Tables.Count > 0)
            {
                DataTable dataTable = dataSet.Tables[0];
                foreach (DataRow row in dataTable.Rows)
                {
                    string rowData = (string)row["result"];
                    if (!String.IsNullOrEmpty(rowData)) {
                        list.Add(rowData.ToUpper());
                    }
                }
            }
            return list;
        }

        private bool ContainsColumn(string columnName, DataTable table)
        {
            bool result = false;
            DataColumnCollection columns = table.Columns;

            if (columns.Contains(columnName))
            {
                result = true;
            }
            return result;
        }

        /// <summary>
        /// Load records from the database.
        /// </summary>
        public void Load()
        {
            DataSet dataSet = DbRead();

            if (dataSet.Tables.Count > 0)
            {
                DataTable dataTable = dataSet.Tables[0];
                if (dataTable.Rows.Count > 0)
                {
                    // These columns are at the device level.
                    DataRow firstRow = dataTable.Rows[0];
                    HasNonNextepHardware = (bool)firstRow["Device_HasNonNextepHardware"];
                    LastChangedUserName = (string)firstRow["Device_LastChangedUserName"];
                    LastChangedDate = (DateTime)firstRow["Device_LastChangedDate"];

                    foreach (DataRow row in dataTable.Rows)
                    {
                        if (ContainsColumn("Note_Deleted", dataTable))
                        {
                        // Ignore deleted notes.
                        LocationDeviceNote note = new LocationDeviceNote();
                            try
                            {
                                note.Deleted = (bool) (row["Note_Deleted"] ?? false);
                            }
                            catch (InvalidCastException)
                            {
                                note.Deleted = true;
                            }
                        if (!note.Deleted)
                        {
                                note.NoteId = (int) row["Note_NoteId"];
                            note.LocationId = LocationId;
                            note.PcId = PcId;
                                note.NoteText = WebUtility.HtmlEncode((string) row["Note_NoteText"]);
                            //note.LastChangedUserId = (Guid)dataRow["Note_LastChangedUserId"];
                                note.LastChangedUserName = (string) row["Note_LastChangedUserName"];
                                note.LastChangedDate = (DateTime) row["Note_LastChangedDate"];

                            ChildNotes.Add(note);
                        }
                    }
                    }

                }
            }
        }

        /// <summary>
        /// Persist changes to the database.
        /// </summary>
        /// <returns></returns>
        public bool Save()
        {
            return DbUpdate();
        }
        
        private DataSet DbRead()
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();

            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
            prm[0].Value = LocationId;

            prm[1] = new SqlParameter("@PcId", SqlDbType.VarChar, 100);
            prm[1].Value = PcId;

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

        private static DataSet DbShowWarning(Guid companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();

            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
            prm[0].Value = companyId;

            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, READ_PROCEDURE_SHOW_WARNING, prm);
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

        /// <summary>
        /// Create a new database record or update an existing one.
        /// </summary>
        /// <returns></returns>
        private bool DbUpdate()
        {
            bool result = true;
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();

            SqlParameter[] prm = new SqlParameter[5];
            prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
            prm[0].Value = LocationId;

            prm[1] = new SqlParameter("@PcId", SqlDbType.VarChar, 100);
            prm[1].Value = PcId;

            prm[2] = new SqlParameter("@HasNonNextepHardware", SqlDbType.Bit);
            prm[2].Value = HasNonNextepHardware;

            prm[3] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
            prm[3].Value = LastChangedUser;

            prm[4] = new SqlParameter("@OutputError", SqlDbType.VarChar, 4000);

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

            string outputError = prm[4].Value.ToString();
            if (!String.IsNullOrEmpty(outputError))
            {
                result = false;
                Logger.Publish(NEXTEP.Log.LogLevel.Informational, outputError);
            }

            return result;
        }
    }
}
