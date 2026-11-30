using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class Positions
    {
        public enum SQLResults
        {
            Success = 0,
            SaveFail_DuplicatePositionCode = -100,
            DeleteFail_PositionTiedToSomething = -101,  // this "Something" has yet to be determined, if any!
            Fail_Other = -1
        }

    
        private Guid _positionId = Guid.Empty;
        private string _positionName;
        private string _positionCode;
        private bool _enabled;
        private string _companyId;
        private string _locationIdentifier;
        private int _color;
        public bool _isTimeOff;
        private string _defaultHourlyRate;
        private string _defaultOverTimeRate;



        #region Constructors

        public Positions(string companyId, string locationIdentifier)
        {
            _companyId = companyId;
            _locationIdentifier = locationIdentifier;
        }

        public Positions(Guid positionId, string companyId)
        {
            _companyId = companyId;
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@PositionId", SqlDbType.UniqueIdentifier);
                prm[0].Value = positionId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Positions_Get", prm);
                DataRow dr = ds.Tables[0].Rows[0];

                _positionId = positionId;
                _locationIdentifier = dr["LocationNumber"].ToString();

                PositionName = dr["PositionName"].ToString();
                PositionCode = dr["PositionCode"].ToString();
                Enabled = Convert.ToBoolean(dr["Enabled"]);
                IsTimeOff = Convert.ToBoolean(dr["IsTimeOff"]);
                IsDriver = Convert.ToBoolean(dr["IsDriver"]);
                Color = Convert.ToInt32(dr["Color"]);


            }
            finally
            {
                sqlConn.Close();
            }
        }

        #endregion

        #region Properties

        public bool IsDriver { get; set; }

        /// <summary>
        /// Gets the position id (GUID).
        /// </summary>
        public Guid PositionId
        {
            get { return _positionId; }
        }

        /// <summary>
        /// Gets or sets the position name.
        /// </summary>
        public string PositionName
        {
            get { return _positionName; }
            set { _positionName = value; }
        }

        /// <summary>
        /// Gets or sets the position code.
        /// </summary>
        public string PositionCode
        {
            get { return _positionCode; }
            set { _positionCode = value; }
        }


        public string   DefaultHourlyRate
        {
            get { return _defaultHourlyRate; }
            set { _defaultHourlyRate = value; }
        }

        public string DefaultOverTimeRate
        {
            get { return _defaultOverTimeRate; }
            set { _defaultOverTimeRate = value; }
        }


        /// <summary>
        /// Gets or sets whether the position is enabled.
        /// </summary>
        public bool Enabled
        {
            get { return _enabled; }
            set { _enabled = value; }
        }

        /// <summary>
        /// Gets the location identifier as the 8 characters long unique code.
        /// </summary>
        public string LocationIdentifier
        {
            get { return _locationIdentifier; }
        }

        public int Color
        {
            get { return _color; }
            set { _color = value; }
        }


        /// <summary>
        /// Gets the Location object this employee is bound with.
        /// </summary>
        public Locations Location
        {
            get
            {
                return API.Locations.GetLocation(_companyId, _locationIdentifier);
            }
        }


        public bool IsTimeOff
        {
            get { return _isTimeOff; }
            set { _isTimeOff = value; }
        }

        #endregion

        /// <summary>
        /// Will insert or update the record...
        /// </summary>
        public SQLResults Save()
        {
            try
            {
                SQLResults result = SQLResults.Success;
                if (_positionId == Guid.Empty)
                {
                    // Insert...
                    result = CreatePosition(Guid.NewGuid());
                }
                else
                {
                    // Udpate...
                    result = UpdatePosition();
                }
                return result;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return SQLResults.Fail_Other;
            }
        }

        private SQLResults CreatePosition(Guid positionId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[11];
                prm[0] = new SqlParameter("@PositionId", SqlDbType.UniqueIdentifier);
                prm[0].Value = positionId;
                prm[1] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[1].Value = _locationIdentifier;
                prm[2] = new SqlParameter("@PositionName", SqlDbType.VarChar, 32);
                prm[2].Value = PositionName;
                prm[3] = new SqlParameter("@PositionCode", SqlDbType.VarChar, 8);
                prm[3].Value = PositionCode;
                prm[4] = new SqlParameter("@Enabled", SqlDbType.Bit);
                prm[4].Value = Enabled ? 1 : 0;
                prm[5] = new SqlParameter("@Color", SqlDbType.Int);
                prm[5].Value = Color;
                prm[6] = new SqlParameter("@IsTimeOff", SqlDbType.Bit);
                prm[6].Value = IsTimeOff;

                prm[7] = new SqlParameter("@IsDriver", SqlDbType.Bit);
                prm[7].Value = IsDriver;
				                
                prm[8] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[8].Direction = ParameterDirection.ReturnValue;

                prm[9] = new SqlParameter("@DefaultHourlyRate", SqlDbType.Money);
                prm[9].Value = DefaultHourlyRate;

                prm[10] = new SqlParameter("@DefaultOverTimeRate", SqlDbType.Money);
                prm[10].Value = DefaultOverTimeRate;

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Positions_Create", prm);
                int ret = Convert.ToInt32(prm[8].Value);
                if (ret == 0)
                {
                    _positionId = positionId;
                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SQLResults.SaveFail_DuplicatePositionCode;
                    }

                    return SQLResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private SQLResults UpdatePosition()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[10];
                prm[0] = new SqlParameter("@PositionId", SqlDbType.UniqueIdentifier);
                prm[0].Value = _positionId;
                prm[1] = new SqlParameter("@PositionName", SqlDbType.VarChar, 32);
                prm[1].Value = PositionName;
                prm[2] = new SqlParameter("@PositionCode", SqlDbType.VarChar, 8);
                prm[2].Value = PositionCode;
                prm[3] = new SqlParameter("@Enabled", SqlDbType.Bit);
                prm[3].Value = Enabled ? 1 : 0;
                prm[4] = new SqlParameter("@Color", SqlDbType.Int);
                prm[4].Value = Color;
                prm[5] = new SqlParameter("@IsTimeOff", SqlDbType.Bit);
                prm[5].Value = IsTimeOff;
                prm[6] = new SqlParameter("@IsDriver", SqlDbType.Bit);
                prm[6].Value = IsDriver;
                prm[7] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[7].Direction = ParameterDirection.ReturnValue;
                prm[8] = new SqlParameter("@DefaultHourlyRate", SqlDbType.Money);

                if (String.IsNullOrEmpty(DefaultHourlyRate))
                {
                    prm[8].Value = null;
                }
                else
                {

                    prm[8].Value = DefaultHourlyRate;
                }

                prm[9] = new SqlParameter("@DefaultOverTimeRate", SqlDbType.Money);
                if (String.IsNullOrEmpty(DefaultOverTimeRate))
                {
                    prm[9].Value = null;
                }
                else
                {
                    prm[9].Value = DefaultOverTimeRate;
                }
                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Positions_Update", prm);
                int ret = Convert.ToInt32(prm[7].Value);
                if (ret == 0)
                {
                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SQLResults.SaveFail_DuplicatePositionCode;
                    }

                    return SQLResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }


        public static DataSet GetPositionDefaultHourlyRates(string positionId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@PositionId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(positionId);

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Position_getDefaultHourlyRates", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }


       public static DataSet GetPositionDefaultOverTimeRates(string positionId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@PositionId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(positionId);

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Position_getDefaultOverTimeRates", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }


        public static DataSet GetPositionsForLocation(string companyId, string locationIdentifier, string searchString, bool getAll = false)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@SearchString", SqlDbType.VarChar, 50);
                prm[1].Value = searchString;
                prm[2] = new SqlParameter("@GetAll", SqlDbType.Bit);
                prm[2].Value = getAll;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Positions_GetForLocation", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static SQLResults Delete(Guid positionId, string companyId, string locationIdentifier)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@PositionId", SqlDbType.UniqueIdentifier);
                prm[0].Value = positionId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Positions_Delete", prm);
                int ret = Convert.ToInt32(prm[1].Value);

                if (ret == 0)
                {
                    LaborChangeTracking.TrackLaborChange(companyId, locationIdentifier, LaborChangeTracking.LaborCategory.Employee, true, false);
                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -101)
                    {
                        return SQLResults.DeleteFail_PositionTiedToSomething;
                    }

                    return SQLResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
