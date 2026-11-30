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
using System.Web.Caching;
using System.Web.SessionState;
using System.Collections.Generic;
using NEXTEP.Common.Enumerations;
using System.Xml;
using System.IO;
using System.Xml.Serialization;

namespace NEXTEP.Gateway.Common.API
{
    public class Locking
    {
        #region Properties
        protected bool _isStolen = false;

        protected int _delay = 0;

        protected string _area = "";
        protected string _lockedByUserName = "";

        protected Guid _lockingId = Guid.Empty;
        protected Guid _locationId = Guid.Empty;
        protected Guid _lockedByUser = Guid.Empty;
        protected Guid _stolenLockingId = Guid.Empty;

        protected DateTime _lockedDate;
        protected DateTime _createdDate;
        protected DateTime _unlockedDate;

        protected List<Guid> _affectedUsers = new List<Guid>();

        private static readonly object _cachLock = new object();
        private static Dictionary<string, string> _unlockRequests = new Dictionary<string, string>();

        [XmlIgnore]
        public bool IsStolen
        {
            get { return _isStolen; }
            set { _isStolen = value; }
        }

        public string Area
        {
            get { return _area; }
            set { _area = value; }
        }

        public int LockingDelay
        {
            get { return _delay; }
            set { _delay = value; }
        }

        [XmlIgnore]
        public string lockedByUserName
        {
            get { return _lockedByUserName; }
        }

        public Guid LockingId
        {
            get { return _lockingId; }
        }

        public Guid LocationId
        {
            get { return _locationId; }
            set { _locationId = value; }
        }

        public Guid LockedByUser
        {
            get { return _lockedByUser; }
            set { _lockedByUser = value; }
        }

        public Guid StolenLockingId
        {
            get { return _stolenLockingId; }
            set { _stolenLockingId = value; }
        }

        [XmlIgnore]
        public DateTime LockedDate
        {
            get { return _lockedDate; }
        }

        [XmlArrayItem("AffectedUser")]
        public List<Guid> AffectedUsers
        {
            get { return _affectedUsers; }
        }

        #endregion

        #region Constructors
        public Locking()
        {
            _isStolen = false;
            _stolenLockingId = Guid.Empty;

            _area = "";

            _delay = 0;

            _lockingId = Guid.Empty;
            _locationId = Guid.Empty;
            _lockedByUser = Guid.Empty;

            _affectedUsers = new List<Guid>();
        }

        public Locking(string area, int delay, Guid locationId, Guid lockedByUser)
        {
            _area = area;

            _delay = delay;

            _locationId = locationId;
            _lockedByUser = lockedByUser;
        }

        public Locking(string area, int delay, Guid locationId, Guid lockedByUser, List<Guid> affectedUsers)
        {
            _area = area;

            _delay = delay;

            _locationId = locationId;
            _lockedByUser = lockedByUser;
            _affectedUsers = affectedUsers;
        }

        public Locking(string area, int delay, Guid locationId, Guid lockedByUser, List<Guid> affectedUsers, bool isStolen, Guid stolenLockingId)
        {
            _isStolen = isStolen;
            _stolenLockingId = stolenLockingId;

            _area = area;

            _delay = delay;

            _locationId = locationId;
            _lockedByUser = lockedByUser;
            _affectedUsers = affectedUsers;
        }
        #endregion

        public static bool HasExistingLock(string locationId)
        {
            bool result = false;
            string connectionString = Utilities.Database.GetMyNextepConnectionSring();

            SqlConnection sqlConn = new SqlConnection(connectionString);

            try
            {
                SqlCommand cmd = new SqlCommand("Locking_GetByLocation", sqlConn);

                SqlParameter p = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                p.Value = new Guid(locationId);

                cmd.Parameters.Add(p);

                cmd.CommandType = CommandType.StoredProcedure;

                DataTable dt = SqlHelper.ExecuteDataTable(sqlConn, cmd);

                if (dt.Rows.Count > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static Locking GetLockByLocationId(string locationId)
        {
            string connectionString = Utilities.Database.GetMyNextepConnectionSring();

            SqlConnection sqlConn = new SqlConnection(connectionString);

            try
            {
                SqlCommand cmd = new SqlCommand("Locking_GetByLocation", sqlConn);

                SqlParameter p = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                p.Value = new Guid(locationId);

                cmd.Parameters.Add(p);

                cmd.CommandType = CommandType.StoredProcedure;

                DataTable dt = SqlHelper.ExecuteDataTable(sqlConn, cmd);

                if (dt.Rows.Count > 0)
                {
                    return LoadFromDataRow(dt.Rows[0]);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return null;
        }

        public static bool UnLock(string lockingId)
        {
            return UnlockByLockId(new Guid(lockingId));
        }

        public void AddAffectedUser(Guid userId)
        {
            if (_affectedUsers == null)
            {
                _affectedUsers = new List<Guid>();
            }

            _affectedUsers.Add(userId);
        }

        public void RemoveAffectedUser(Guid userId)
        {
            if (_affectedUsers != null && _affectedUsers.Contains(userId))
            {
                _affectedUsers.Remove(userId);
            }
        }

        public bool Create()
        {
            string lockingXml = CreateXML();

            bool result = false;

            string connectionString = Utilities.Database.GetMyNextepConnectionSring();

            SqlConnection sqlConn = new SqlConnection(connectionString);

            try
            {
                SqlCommand cmd = new SqlCommand("Locking_Create", sqlConn);

                SqlParameter p = new SqlParameter("@Locking", SqlDbType.Xml);
                p.Value = lockingXml;

                cmd.Parameters.Add(p);

                cmd.CommandType = CommandType.StoredProcedure;

                DataTable dt = SqlHelper.ExecuteDataTable(sqlConn, cmd);

                if (dt.Rows.Count > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public bool Unlock()
        {
            return UnlockByLockId(_lockingId);
        }

        public static bool AddClaimLockUser(Guid lockingId, string userId)
        {
            var result = false;
            string connectionString = Database.GetMyNextepConnectionSring();
            SqlConnection sqlConn = new SqlConnection(connectionString);

            try
            {
                var prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LockingId", SqlDbType.UniqueIdentifier);
                prm[0].Value = lockingId;

                prm[1] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(userId);

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LockingClaimLockUser_Create", prm);
                result = true;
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

            return result;
        }

        public static bool DeleteClaimLockUser(Guid lockingId)
        {
            var result = false;
            var connectionString = Database.GetMyNextepConnectionSring();
            var sqlConn = new SqlConnection(connectionString);
            try
            {
                var prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LockingId", SqlDbType.UniqueIdentifier);
                prm[0].Value = lockingId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LockingClaimLockUser_Delete", prm);
                result = true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                result = false;
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static ClaimLockUser GetClaimLockUser(Guid lockingId)
        {
            ClaimLockUser result = null;
            string connectionString = Database.GetMyNextepConnectionSring();
            SqlConnection sqlConn = new SqlConnection(connectionString);

            try
            {
                var prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LockingId", SqlDbType.UniqueIdentifier);
                prm[0].Value = lockingId;

                var ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LockingClaimLockUser_Get", prm);

                if (ds.Tables.Count > 0)
                {
                    var dt = ds.Tables[0];
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        var dr = dt.Rows[0];
                        result = new ClaimLockUser
                        {
                            LockingId = lockingId,
                            UserId = new Guid(dr["UserId"]?.ToString()),
                            UserName = dr["UserName"]?.ToString()
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static bool AddUnlockRequest(Guid lockingId, string unlockUser)
        {
            bool result = false;
            try
            {
                lock (_cachLock)
                {
                    if (!_unlockRequests.ContainsKey(lockingId.ToString()))
                    {
                        _unlockRequests.Add(lockingId.ToString(), unlockUser);
                        result = true;
                    }
                }

                System.Threading.Tasks.Task.Delay(5000).ContinueWith(t =>
                {
                    DeleteUnlockRequest(lockingId);
                });
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            return result;
        }

        public static void DeleteUnlockRequest(Guid lockingId)
        {
            try
            {
                lock (_cachLock)
                {
                    if (_unlockRequests.ContainsKey(lockingId.ToString()))
                    {
                        _unlockRequests.Remove(lockingId.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        public static string GetUnlockRequest(Guid lockingId)
        {
            string result = null;
            try
            {
                if (_unlockRequests.ContainsKey(lockingId.ToString()))
                {
                    result = _unlockRequests[lockingId.ToString()];
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            return result;
        }

        private static Locking LoadFromDataRow(DataRow dr)
        {
            Locking lo = new Locking();

            lo._area = dr["LockingArea"].ToString();
            lo._lockedByUserName = dr["LockedByUserName"].ToString();

            lo._lockingId = new Guid(dr["LockingId"].ToString());
            lo._locationId = new Guid(dr["LocationId"].ToString());
            lo._lockedByUser = new Guid(dr["LockedByUserId"].ToString());

            if (dr["StolenLockingId"] != DBNull.Value)
            {
                lo._stolenLockingId = new Guid(dr["StolenLockingId"].ToString());

                if (lo._stolenLockingId != Guid.Empty)
                {
                    lo._isStolen = true;
                }
            }

            if (dr["CreateDateTime"] != DBNull.Value)
            {
                lo._createdDate = Convert.ToDateTime(dr["CreateDateTime"]);
            }

            if (dr["UnlockedDateTime"] != DBNull.Value)
            {
                lo._unlockedDate = Convert.ToDateTime(dr["UnlockedDateTime"]);
            }

            if (dr["DelayDateTime"] != DBNull.Value)
            {
                lo._lockedDate = Convert.ToDateTime(dr["DelayDateTime"]);
            }

            return lo;
        }

        private string CreateXML()
        {
            XmlAttributeOverrides overrides = new XmlAttributeOverrides();
            XmlAttributes attribs = null;

            if (!_isStolen)
            {
                // Since we do not want the LockingId when creating just remove it.
                attribs = new XmlAttributes();
                attribs.XmlIgnore = true;
                overrides.Add(typeof(Locking), "LockingId", attribs);

                attribs = new XmlAttributes();
                attribs.XmlIgnore = true;
                overrides.Add(typeof(Locking), "StolenLockingId", attribs);
            }

            XmlSerializer mySerializer = new XmlSerializer(typeof(Locking), overrides);

            StringWriter sw = new StringWriter();

            mySerializer.Serialize(sw, this);

            return sw.ToString();
        }

        private static bool UnlockByLockId(Guid lockingId)
        {
            bool result = false;

            int retValue = 0;

            string connectionString = Utilities.Database.GetMyNextepConnectionSring();

            SqlConnection sqlConn = new SqlConnection(connectionString);

            try
            {
                SqlCommand cmd = new SqlCommand("Locking_Release", sqlConn);

                SqlParameter p = new SqlParameter("@LockingId", SqlDbType.UniqueIdentifier);
                p.Value = lockingId;

                cmd.Parameters.Add(p);

                cmd.CommandType = CommandType.StoredProcedure;

                retValue = SqlHelper.ExecuteNonQuery(sqlConn, cmd);

                if (retValue > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }
    }

    public class ClaimLockUser
    {
        public Guid LockingId { set; get; }
        public Guid UserId { set; get; }
        public string UserName { set; get; }
    }
}
