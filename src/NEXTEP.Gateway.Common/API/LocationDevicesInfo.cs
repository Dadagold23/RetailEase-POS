using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// Get info on the location devices.
    /// </summary>
    public class LocationDevicesInfo
    {
        private const string PROCEDURE_PCID_LIST = "LocationDevice_HasNonNextepHardware";

        private string _companyId;
        private List<string> _locationPcidList;

        /// <summary>
        /// Constructor.
        /// </summary>
        public LocationDevicesInfo(string companyId)
        {
            _companyId = companyId;
            _locationPcidList = new List<string>();
        }

        public void Load()
        {
            DataSet dataSet = DbRead();
            if (dataSet.Tables.Count > 0)
            {
                DataTable dataTable = dataSet.Tables[0];
                if (dataTable.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable.Rows)
                    {
                        string result = (string) row[0];
                        _locationPcidList.Add(result.ToUpper());
                    }
                }
            }
        }

        public bool Contains(string locationId, string pcid)
        {
            string search = locationId + '.' + pcid;
            return _locationPcidList.Contains(search.ToUpper());
        }
        /// <summary>
        /// Read database records.
        /// </summary>
        /// <returns></returns>
        private DataSet DbRead()
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();

            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
            prm[0].Value = new Guid(_companyId);

            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, PROCEDURE_PCID_LIST, prm);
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
