using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// Used for updating multiple location devices.
    /// </summary>
    public class LocationDevicesEdit
    {
        private const string UPDATE_PROCEDURE = "LocationDevice_UpdateMany"; // also called for insert

        string _authorUserName;
        List<LocationDevice> _devicesToUpdate;

        /// <summary>
        /// Constructor.
        /// </summary>
        public LocationDevicesEdit(string usernamePerformingUpdate)
        {
            if (usernamePerformingUpdate == null)
            {
                throw new ArgumentNullException("usernamePerformingUpdate");
            }
            if (String.IsNullOrEmpty(usernamePerformingUpdate))
            {
                throw new ArgumentException("usernamePerformingUpdate");
            }
            _authorUserName = usernamePerformingUpdate;
            _devicesToUpdate = new List<LocationDevice>();
        }

        /// <summary>
        /// Add a single, already initialized, location device object to the list.
        /// </summary>
        /// <param name="device"></param>
        public void Add(LocationDevice device)
        {
            if (device == null)
            {
                throw new ArgumentNullException("device");
            }
            _devicesToUpdate.Add(device);
        }


        /// <summary>
        /// Persist changes to the database.
        /// </summary>
        /// <returns></returns>
        public bool Save()
        {
            return DbUpdateAll();
        }

        /// <summary>
        /// This method generates a DataTable.
        /// </summary>
        private DataTable GetDataTable()
        {
            // Here we create a DataTable with four columns.
            DataTable table = new DataTable();
            table.Columns.Add("LocationId", typeof(Guid));
            table.Columns.Add("PcId", typeof(string));
            table.Columns.Add("HasNonNextepHardware", typeof(bool));
            table.Columns.Add("LastChangedUserName", typeof(string));
            foreach (LocationDevice device in _devicesToUpdate)
            {
                DataRow dr = table.NewRow();
                dr["LocationId"] = device.LocationId;
                dr["PcId"] = device.PcId;
                dr["HasNonNextepHardware"] = device.HasNonNextepHardware;
                dr["LastChangedUserName"] = _authorUserName;
                table.Rows.Add(dr);
                
            }
            return table;
        }

        /// <summary>
        /// Create new database records or update existing one.
        /// </summary>
        /// <returns></returns>
        private bool DbUpdateAll()
        {
            // Extract the data table pieces we need.
            DataTable deviceFlags = GetDataTable();

            bool result = true;
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();

            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@DeviceFlags", SqlDbType.Structured);
            prm[0].Value = deviceFlags;
            prm[0].TypeName = "LocationDeviceType";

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
