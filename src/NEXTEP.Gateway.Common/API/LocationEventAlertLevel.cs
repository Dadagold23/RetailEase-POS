using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    [Serializable]
    public class LocationEventAlertLevel
    {

        public enum AlertDeliveryType
        {
            Email =0,
            SMS = 1
        }

        public static DataSet GetAllLocationEventAlertLevels(Guid locationId, Guid eventId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1] = new SqlParameter("@EventId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationId;
                prm[1].Value = eventId;
                return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationEventAlertLevels_GetAllEventAlertLevels", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void DisableLocationEventAlertLevels(Guid locationId, Guid eventId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1] = new SqlParameter("@EventId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationId;
                prm[1].Value = eventId;
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationEventAlertLevels_DisableEventAlertLevels", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void DeleteLevels(Guid locationId, Guid eventId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1] = new SqlParameter("@EventId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationId;
                prm[1].Value = eventId;
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationEventAlertLevels_DeleteLevels", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

		public static void MigrateNotificationUser(Guid locationid, Guid fromUser, Guid toUser)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
			try
			{
				SqlParameter[] prm = new SqlParameter[3];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = locationid;

				prm[1] = new SqlParameter("@toUserId", SqlDbType.UniqueIdentifier);
				prm[1].Value = toUser;

				prm[2] = new SqlParameter("@fromUserId", SqlDbType.UniqueIdentifier);
				prm[2].Value = fromUser;

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationEventAlertLevels_MigrateUser", prm);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static DataSet GetUsersAssignedToLocationEventAlertsForLocation(Guid locationId)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = locationId;

				return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetUsersAssignedToLocationEventAlerts", prm);
			}
			finally
			{
				sqlConn.Close();
			}
			
		}

        //public LocationEventAlertLevel(Guid locationId, int level, Guid eventId)
        //{
        //    LocationId = locationId;
        //    EventId = eventId;
        //    Level = level;
        //
        //    SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
        //    DataSet ds;
        //    try
        //    {
        //        SqlParameter[] prm = new SqlParameter[3];
        //        prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
        //        prm[1] = new SqlParameter("@EventId", SqlDbType.UniqueIdentifier);
        //        prm[2] = new SqlParameter("@Level", SqlDbType.Int);
        //        prm[0].Value = locationId;
        //        prm[1].Value = eventId;
        //        prm[2].Value = level;
        //        ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationEventAlertLevels_GetEventAlertLevels", prm);
        //
        //        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        //        {
        //            IsEnabled = Convert.ToBoolean(ds.Tables[0].Rows[0]["IsEnabled"]);
        //            Level = Convert.ToInt32(ds.Tables[0].Rows[0]["Level"]);
        //            if (ds.Tables[0].Rows[0]["UserId"] != DBNull.Value)
        //            {
        //                UserId = new Guid(Convert.ToString(ds.Tables[0].Rows[0]["UserId"]));
        //            }
        //            DeliveryType = (AlertDeliveryType)Convert.ToInt32(ds.Tables[0].Rows[0]["Type"]);
        //            Minutes = Convert.ToInt32(ds.Tables[0].Rows[0]["Minutes"]);
        //            IsNextep = Convert.ToBoolean(ds.Tables[0].Rows[0]["IsNextep"]);
        //            LocationEventAlertLevelId = new Guid(Convert.ToString(ds.Tables[0].Rows[0]["LocationEventAlertLevelId"])); 
        //        }
        //    }
        //    finally
        //    {
        //        sqlConn.Close();
        //    }
        //}

        #region Properties

        private Guid _locationEventAlertLevelId;

        public Guid LocationEventAlertLevelId
        {
            get { return _locationEventAlertLevelId; }
            set { _locationEventAlertLevelId = value; }
        }

        private bool _isEnabled;

        public bool IsEnabled
        {
            get { return _isEnabled; }
            set { _isEnabled = value; }
        }

        private bool _isNextep;

        public bool IsNextep
        {
            get { return _isNextep; }
            set { _isNextep = value; }
        }

        private int _level;

        public int Level
        {
            get { return _level; }
            set { _level = value; }
        }

        private int _minutes;

        public int Minutes
        {
            get { return _minutes; }
            set { _minutes = value; }
        }

        private Guid _userId;

        public Guid UserId
        {
            get { return _userId; }
            set { _userId = value; }
        }

        private AlertDeliveryType _deliveryType;

        public AlertDeliveryType DeliveryType
        {
            get { return _deliveryType; }
            set { _deliveryType = value; }
        }

        private Guid _locationId;

        public Guid LocationId
        {
            get { return _locationId; }
            set { _locationId = value; }
        }

        private Guid _eventId;

        public Guid EventId
        {
            get { return _eventId; }
            set { _eventId = value; }
        }

        #endregion

        public void Save()
        {
            SqlParameter[] prm = new SqlParameter[9];
               
            //if this a new or update?
            if (LocationEventAlertLevelId == Guid.Empty)
            {
                prm[0] = new SqlParameter("@LocationEventAlertLevelId", SqlDbType.UniqueIdentifier);
                prm[0].Direction = ParameterDirection.Output;
            }
            else
            {
                prm[0] = new SqlParameter("@LocationEventAlertLevelId", SqlDbType.UniqueIdentifier);
                prm[0].Value = LocationEventAlertLevelId;
            }

            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

            try
            {
                prm[1] = new SqlParameter("@Level", SqlDbType.SmallInt);
                prm[1].Value = Level;
                prm[2] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[2].Value = UserId;
                prm[3] = new SqlParameter("@Type", SqlDbType.SmallInt);
                prm[3].Value = (int)DeliveryType;
                prm[4] = new SqlParameter("@Minutes", SqlDbType.Int);
                prm[4].Value = Minutes;
                prm[5] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[5].Value = LocationId;
                prm[6] = new SqlParameter("@EventId", SqlDbType.UniqueIdentifier);
                prm[6].Value = EventId;
                prm[7] = new SqlParameter("@IsEnabled", SqlDbType.Bit);
                prm[7].Value = IsEnabled;
                prm[8] = new SqlParameter("@IsNextep", SqlDbType.Bit);
                prm[8].Value = IsNextep;

                // Make empty parameters DbNull.
                SqlHelper.NullifyEmptyParameters(prm);

                if (LocationEventAlertLevelId == Guid.Empty)
                {
                    // Execute stored procedure.
                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationEventAlertLevels_CreateLocationEventAlertLevel", prm);
                    LocationEventAlertLevelId = (Guid)prm[0].Value;
                }
                else
                {
                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationEventAlertLevels_UpdateLocationEventAlertLevel", prm);
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
