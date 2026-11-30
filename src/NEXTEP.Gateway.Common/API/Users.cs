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
using NEXTEP.Gateway.Common.Provider;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API
{
    public class Users : System.Web.Security.MembershipUser, IDisposable
    {
        /// <summary>
        /// returns the current logged in user. will return null if not user is logged for hte current request (could happen on web service calls, etc)
        /// </summary>
        public static Users GetCurrentLoggedInUser()
        {
            if (HttpContext.Current != null && HttpContext.Current.Session != null)
            {
                return (Users)HttpContext.Current.Session["User"];
            }

            return null;
        }

        public static Guid GetCurrentLoggedInUserId()
        {
            try
            {
                if (HttpContext.Current != null && HttpContext.Current.Session != null && HttpContext.Current.Session["UserId"] != null)
                {
                    return new Guid(HttpContext.Current.Session["UserId"].ToString());
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return Guid.Empty;
        }

        #region Properties


        public bool IsSalesRep { get; set; }
        public decimal DefaultCommission { get; set; }

        public string DomainUserName { get; set; }

        private string _lastLocationIdVisited = null;
        private string _lastCompanyIdVisited = null;
        private bool disposed = false;

        public string LastVisitedTrackedPage { get; set; }
        public bool IsDomainUser { get; private set; }

        /// <summary>
        /// The user id of this user in an external system.
        /// this is used for any user enrolled in Duo to keep track of Duo's user id
        /// </summary>
        public string ExternalUserId{ get; set; }
        
        private string _UserId;
        public string UserId
        {
            get { return _UserId; }
            set { _UserId = value; }
        }

        private string _UserName;
        public override string UserName
        {
            get { return _UserName; }
           
        }

        public void SetUserName(string userName)
        {
            _UserName = userName;
        }

        private string _LoweredUserName;
        public string LoweredUserName
        {
            get { return _LoweredUserName; }
            set { _LoweredUserName = value; }
        }

        private string _CompanyId;
        public string CompanyId
        {
            get { return _CompanyId; }
            set { _CompanyId = value; }
        }

        public Company Company
        {
            get
            {
                return API.Company.GetCompany(this.CompanyId);
            }
        }
        private DataTable _CompaniesForUser;
        public DataTable CompaniesForUser
        {
            get { return _CompaniesForUser; }
            set { _CompaniesForUser = value; }
        }

        private string _Password;
        public string Password
        {
            get { return _Password; }
            set { _Password = value; }
        }

        private string _PasswordSalt;
        public string PasswordSalt
        {
            get { return _PasswordSalt; }
            set { _PasswordSalt = value; }
        }

        private int _PasswordFormat;
        public int PasswordFormat
        {
            get { return _PasswordFormat; }
            set { _PasswordFormat = value; }
        }

        private string _PasswordQuestion;
        public override string PasswordQuestion
        {
            get { return _PasswordQuestion; }
           
        }

        private string _PasswordAnswer;
        public string PasswordAnswer
        {
            get { return _PasswordAnswer; }
            set { _PasswordAnswer = value; }
        }

        private string _FirstName;
        public string FirstName
        {
            get { return _FirstName; }
            set { _FirstName = value; }
        }

        private string _LastName;
        public string LastName
        {
            get { return _LastName; }
            set { _LastName = value; }
        }

        private string _AddressLine1;
        public string AddressLine1
        {
            get { return _AddressLine1; }
            set { _AddressLine1 = value; }
        }

        private string _AddressLine2;
        public string AddressLine2
        {
            get { return _AddressLine2; }
            set { _AddressLine2 = value; }
        }

        private string _City;
        public string City
        {
            get { return _City; }
            set { _City = value; }
        }

        private string _State;
        public string State
        {
            get { return _State; }
            set { _State = value; }
        }

        private string _PostalCode;
        public string PostalCode
        {
            get { return _PostalCode; }
            set { _PostalCode = value; }
        }

        private string _Country;
        public string Country
        {
            get { return _Country; }
            set { _Country = value; }
        }

        private string _Phone;
        public string Phone
        {
            get { return _Phone; }
            set { _Phone = value; }
        }

        private string _SMS;
        public string SMS
        {
            get { return _SMS; }
            set { _SMS = value; }
        }

        private string _Email;
        public override string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }

        private string _LoweredEmail;
        public string LoweredEmail
        {
            get { return _LoweredEmail; }
            set { _LoweredEmail = value; }
        }

        private bool _isApproved;
        public override bool IsApproved
        {
            get { return _isApproved; }
            set { _isApproved = value; }
        }

        private bool _IsLockedOut;
        public new bool IsLockedOut
        {
            get { return _IsLockedOut; }
            set { _IsLockedOut = value; }
        }

        private DateTime _CreateDate;
        public DateTime CreateDate
        {
            get { return _CreateDate; }
            set { _CreateDate = value; }
        }

        private DateTime _LastActivityDate;
        public override DateTime LastActivityDate
        {
            get { return _LastActivityDate; }
            set { _LastActivityDate = value; }
        }

        private DateTime _LastLoginDate;
        public override DateTime LastLoginDate
        {
            get { return _LastLoginDate; }
            set { _LastLoginDate = value; }
        }

        private DateTime _LastPasswordChangedDate;
        public new DateTime LastPasswordChangedDate
        {
            get { return _LastPasswordChangedDate; }
            set { _LastPasswordChangedDate = value; }
        }

        private DateTime _LastLockoutDate;
        public new DateTime LastLockoutDate
        {
            get { return _LastLockoutDate; }
            set { _LastLockoutDate = value; }
        }

        private int _FailedPasswordAttemptCount;
        public int FailedPasswordAttemptCount
        {
            get { return _FailedPasswordAttemptCount; }
            set { _FailedPasswordAttemptCount = value; }
        }

        private DateTime _FailedPasswordAttemptWindowStart;
        public DateTime FailedPasswordAttemptWindowStart
        {
            get { return _FailedPasswordAttemptWindowStart; }
            set { _FailedPasswordAttemptWindowStart = value; }
        }

        private int _FailedPasswordAnswerAttemptCount;
        public int FailedPasswordAnswerAttemptCount
        {
            get { return _FailedPasswordAnswerAttemptCount; }
            set { _FailedPasswordAnswerAttemptCount = value; }
        }

        private DateTime _FailedPasswordAnswerAttemptWindowStart;
        public DateTime FailedPasswordAnswerAttemptWindowStart
        {
            get { return _FailedPasswordAnswerAttemptWindowStart; }
            set { _FailedPasswordAnswerAttemptWindowStart = value; }
        }

        private string _Comment;
        public override string Comment
        {
            get { return _Comment; }
            set { _Comment = value; }
        }

        private bool _AreLocationsActive;
        public bool AreLocationsActive
        {
            get { return _AreLocationsActive; }
            set { _AreLocationsActive = value; }
        }

        private bool _AreLocationsExpiring;
        public bool AreLocationsExpiring
        {
            get { return _AreLocationsExpiring; }
            set { _AreLocationsExpiring = value; }
        }


        private bool _changePasswordOnNextLogin = true;
        public bool ChangePasswordOnNextLogin
        {
            get
            {
                return _changePasswordOnNextLogin;
            }
            set
            {
                _changePasswordOnNextLogin = value;
            }
        }

        private Guid? _securityProfileId;

        public Guid? SecurityProfileId
        {
            get { return _securityProfileId; }
            set { _securityProfileId = value; }
        }

        /// <summary>
        /// Override at user level for password policy
        /// </summary>
        private Guid? _passwordPolicyId;

        public Guid? PasswordPolicyId
        {
            get { return _passwordPolicyId; }
            set { _passwordPolicyId = value; }
        }

        /// <summary>
        /// Returns User Over Ride Password Policy or Will Return Default Company Password Policy. 
        /// </summary>
        public PasswordPolicy PasswordPolicy {
            get {
                if(this.PasswordPolicyId != null)
                {
                    return new PasswordPolicy(this.PasswordPolicyId.Value);
                }else
                {
                    return this.Company.CompanyPasswordPolicy;
                }

            }
        }

        public bool IsApprovalUser { get; set; }

        /// <summary>
        /// true is the user has not had a single approval since the record was created
        /// </summary>
        public bool IsNew { get; set; }

        /// <summary>
        /// helper property to get a security profile objecct that this user is tied to. 
        /// </summary>
        public SecurityProfile SecurityProfile
        {
            get {
                if (_securityProfileId == null)
                {
                    return null;
                }
                return new SecurityProfile(_securityProfileId.Value);
            }
        }

        /// <summary>
        /// returns true if this user belongs to the NEXTEP (NEX) company
        /// </summary>
        public bool IsNEXTEPUser
        {
            get
            {
                Company comp = Company;
                if (comp != null && (comp.CompanyIdentifier == "NEX" || comp.CompanyIdentifier == "SIC"))
                {
                    return true;
                }

                return false;
            }
        }

        public bool IsSuperUser
        {
            get
            {
                return (IsNEXTEPUser && this.GetRights(Permissions.CustomerMaintenance_SuperUser) == PermissionRights.Full);
            }
        }

        #endregion

        #region  Constructors
        public Users()
        {
            IsNew = true;
        }

        public Users(string userName)
            : this(userName, false)
        {
            
        }

        public Users(string userName, bool isOnline) 
        {
            LoadUser(userName, null, isOnline);
        }
        
        public Users(Guid userId, bool isOnline) 
        {
            LoadUser(null, userId, isOnline);        
        }

        public Users(Guid userId): this(userId, false)
        {
        }

        private void LoadUser(string userName, Guid? userId, bool isOnline)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                prm[0].Value = userName;
                prm[1] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[1].Value = userId;
                prm[2] = new SqlParameter("@DaysToExpire", SqlDbType.Int);
                prm[2].Value = NEXTEP.Gateway.Common.Properties.Settings.Default.Location_Support_Expiration_Days;
                prm[3] = new SqlParameter("@IsOnline", SqlDbType.Bit);
                prm[3].Value = isOnline;
                prm[4] = new SqlParameter("@CurrentTimeUtc", SqlDbType.DateTime);
                prm[4].Value = DateTime.UtcNow;
                

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Users_GetUserByUserName", prm);
                DataRow dr = ds.Tables[0].Rows[0];

                PopuplateFromDataRow(dr);
            }
            finally
            {
                sqlConn.Close();
            }
        }


        #endregion


        private void PopuplateFromDataRow(DataRow dr)
        {
            this._UserId = dr["UserId"].ToString();
            this._UserName = dr["UserName"].ToString();
            this._LoweredUserName = dr["LoweredUserName"].ToString();
            this._CompanyId = dr["CompanyId"].ToString();
            this._Password = dr["Password"].ToString();
            this._PasswordSalt = dr["PasswordSalt"].ToString();
            this._PasswordFormat = Convert.ToInt32(dr["PasswordFormat"].ToString());
            this._PasswordQuestion = dr["PasswordQuestion"].ToString();
            this._PasswordAnswer = dr["PasswordAnswer"].ToString();
            this._FirstName = dr["FirstName"].ToString();
            this._LastName = dr["LastName"].ToString();
            this._AddressLine1 = dr["AddressLine1"].ToString();
            this._AddressLine2 = dr["AddressLine2"].ToString();
            this._City = dr["City"].ToString();
            this._State = dr["State"].ToString();
            this._PostalCode = dr["PostalCode"].ToString();
            this._Country = dr["Country"].ToString();
            this._Phone = dr["Phone"].ToString();
            this._SMS = dr["SMS"].ToString();
            _isApproved = Convert.ToBoolean(dr["IsApproved"].ToString());
            IsApprovalUser = Convert.ToBoolean(dr["IsApprovalUser"].ToString());
            IsNew = Convert.ToBoolean(dr["IsNew"].ToString());
            this._IsLockedOut = Convert.ToBoolean(dr["IsLockedOut"].ToString());
            this._CreateDate = Convert.ToDateTime(dr["CreateDate"].ToString());
            this._LastActivityDate = Convert.ToDateTime(dr["LastActivityDate"].ToString());
            this._LastLoginDate = Convert.ToDateTime(dr["LastLoginDate"].ToString());
            this._LastPasswordChangedDate = Convert.ToDateTime(dr["LastPasswordChangedDate"].ToString());
            this._LastLockoutDate = Convert.ToDateTime(dr["LastLockoutDate"].ToString());
            this._FailedPasswordAttemptCount = Convert.ToInt32(dr["FailedPasswordAttemptCount"].ToString());
            this._FailedPasswordAttemptWindowStart = Convert.ToDateTime(dr["FailedPasswordAttemptWindowStart"].ToString());
            this._FailedPasswordAnswerAttemptCount = Convert.ToInt32(dr["FailedPasswordAnswerAttemptCount"].ToString());
            this._FailedPasswordAnswerAttemptWindowStart = Convert.ToDateTime(dr["FailedPasswordAnswerAttemptWindowStart"].ToString());
            this._Comment = dr["Comment"].ToString();
            this._AreLocationsActive = Convert.ToBoolean(dr["AreLocationsActive"].ToString());
            this._AreLocationsExpiring = Convert.ToBoolean(dr["AreLocationsExpiring"].ToString());

            if (dr["PasswordPolicyId"] == DBNull.Value)
            {
                this.PasswordPolicyId = null;
            }
            else
            {
                this.PasswordPolicyId = new Guid(dr["PasswordPolicyId"].ToString());
            }

            if (dr["SecurityProfileId"] == DBNull.Value)
            {
                this.SecurityProfileId = null;
            }
            else
            {
                this.SecurityProfileId = new Guid(dr["SecurityProfileId"].ToString());
            }

            this._changePasswordOnNextLogin = Convert.ToBoolean(dr["ChangePasswordOnNextLogin"].ToString());

            if (dr["DomainUserName"] == DBNull.Value)
            {
                DomainUserName = null;
            }
            else
            {
                DomainUserName = dr["DomainUserName"].ToString();
            }

            if (dr["ExternalUserId"] == DBNull.Value)
            {
                ExternalUserId = string.Empty;
            }
            else
            {
                ExternalUserId = dr["ExternalUserId"].ToString();
            }


            IsSalesRep = Convert.ToBoolean(dr["IsSalesRep"].ToString());
            if (dr["DefaultCommission"] != DBNull.Value)
            {
                DefaultCommission = Convert.ToDecimal(dr["DefaultCommission"]);
            }
            else
            {
                DefaultCommission = 0;
            }
        }

        public bool Save()
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[26];
                prm[0] = new SqlParameter("@UserId", SqlDbType.VarChar, 256);
                prm[0].Value = this._UserId;
                prm[1] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
                prm[1].Value = this._CompanyId;
                prm[2] = new SqlParameter("@UserName", SqlDbType.VarChar, 128);
                prm[2].Value = this._UserName;
                prm[3] = new SqlParameter("@FirstName", SqlDbType.VarChar, 50);
                prm[3].Value = this._FirstName;
                prm[4] = new SqlParameter("@LastName", SqlDbType.VarChar, 50);
                prm[4].Value = this._LastName;
                prm[5] = new SqlParameter("@AddressLine1", SqlDbType.VarChar, 50);
                prm[5].Value = this._AddressLine1;
                prm[6] = new SqlParameter("@AddressLine2", SqlDbType.VarChar, 50);
                prm[6].Value = this._AddressLine2;
                prm[7] = new SqlParameter("@City", SqlDbType.VarChar, 50);
                prm[7].Value = this._City;
                prm[8] = new SqlParameter("@State", SqlDbType.VarChar, 2);
                prm[8].Value = this._State;
                prm[9] = new SqlParameter("@PostalCode", SqlDbType.VarChar, 10);
                prm[9].Value = this._PostalCode;
                prm[10] = new SqlParameter("@Country", SqlDbType.VarChar, 50);
                prm[10].Value = this._Country;
                prm[11] = new SqlParameter("@Phone", SqlDbType.VarChar, 25);
                prm[11].Value = this._Phone;
                prm[12] = new SqlParameter("@SMS", SqlDbType.VarChar, 25);
                prm[12].Value = this._SMS;
                prm[13] = new SqlParameter("@IsApproved", SqlDbType.Bit);
                prm[13].Value = _isApproved;
                prm[14] = new SqlParameter("@IsLockedOut", SqlDbType.Bit);
                prm[14].Value = this._IsLockedOut;
                prm[15] = new SqlParameter("@ChangePasswordOnNextLogin", SqlDbType.Bit);
                prm[15].Value = this._changePasswordOnNextLogin;
                prm[16] = new SqlParameter("@SecurityProfileId", SqlDbType.UniqueIdentifier);
                prm[16].Value = SecurityProfileId;
                prm[17] = new SqlParameter("@IsApprovalUser", SqlDbType.Bit);
                prm[17].Value = IsApprovalUser;
                prm[18] = new SqlParameter("@IsNew", SqlDbType.Bit);
                prm[18].Value = IsNew;

                prm[19] = new SqlParameter("@DomainUserName", SqlDbType.VarChar, 256);
                prm[19].Value = DomainUserName;

                prm[20] = new SqlParameter("@ExternalUserId", SqlDbType.VarChar, 128);
                prm[20].Value = ExternalUserId;
              
                prm[21] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[21].Value = Users.GetCurrentLoggedInUserId();
                
                prm[22] = new SqlParameter("@IsSalesRep", SqlDbType.Bit);
                prm[22].Value = IsSalesRep;

                prm[23] = new SqlParameter("@DefaultCommission", SqlDbType.Money);
                if (IsSalesRep)
                {
                    prm[23].Value = DefaultCommission;
                }
                else
                {
                    prm[23].Value = 0m;
                }

                prm[24] = new SqlParameter("@PasswordPolicyId", SqlDbType.UniqueIdentifier);
                prm[24].Value = this._passwordPolicyId;

                prm[25] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[25].Direction = ParameterDirection.ReturnValue;

                //make empty parameters dbnull
                SqlHelper.NullifyEmptyParameters(prm);

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Users_SaveUser", prm);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public override bool ChangePasswordQuestionAndAnswer(string password, string newPasswordQuestion, string newPasswordAnswer)
        {
            return ((NextepMembershipProvider)Membership.Provider).ChangePassword(this, password);
        }

        public override string ResetPassword()
        {
            return ResetPassword(string.Empty);
        }

        public override string ResetPassword(string passwordAnswer)
        {
            return ((NextepMembershipProvider)Membership.Provider).ResetPassword(this, passwordAnswer);
        }

        public override bool ChangePassword(string newPassword, string passwordSalt)
        {
             SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[6];
                prm[0] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                prm[0].Value = this.UserName;
                prm[1] = new SqlParameter("@NewPassword", SqlDbType.NVarChar);
                prm[1].Value = newPassword;
                prm[2] = new SqlParameter("@PasswordSalt", SqlDbType.NVarChar);
                prm[2].Value = passwordSalt;
                prm[3] = new SqlParameter("@PasswordFormat", SqlDbType.Int);
                prm[3].Value = 1; //hashed
                prm[4] = new SqlParameter("@CurrentTimeUtc", SqlDbType.DateTime);
                prm[4].Value = DateTime.UtcNow;
                prm[5] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[5].Direction = ParameterDirection.ReturnValue;

                SqlParameter p = prm[5];

                SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "Users_SetPassword", prm);
                
                int status = ((p.Value != null) ? ((int)p.Value) : -1);
                if (status != 0)
                {
                    string errText = NextepMembershipProvider.GetExceptionText(status);
                    throw new Exception(errText);
                }

                WriteToGlobalLog("mynextep.net Password Changed");
                return true;
            }
            finally
            {
                con.Close();
            }
        }

        public bool Create(string hashedPassword, string salt, string passwordquestion, string encodedPassworedAnswer)
        {
            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[17];
                prm[0] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                prm[0].Value = this.UserName;
                prm[1] = new SqlParameter("@Password", SqlDbType.NVarChar);
                prm[1].Value = hashedPassword;
                prm[2] = new SqlParameter("@PasswordSalt", SqlDbType.NVarChar);
                prm[2].Value = salt;
                prm[3] = new SqlParameter("@Email", SqlDbType.NVarChar);
                prm[3].Value = this.UserName;
                prm[4] = new SqlParameter("@PasswordQuestion", SqlDbType.NVarChar);
                prm[4].Value = passwordquestion;
                prm[5] = new SqlParameter("@PasswordAnswer", SqlDbType.NVarChar);
                prm[5].Value = encodedPassworedAnswer;
                prm[6] = new SqlParameter("@IsApproved", SqlDbType.Bit);
                prm[6].Value = IsApproved;
                prm[7] = new SqlParameter("@UniqueEmail", SqlDbType.Int);
                prm[7].Value = 1;
                prm[8] = new SqlParameter("@PasswordFormat", SqlDbType.Int);
                prm[8].Value = 1; //hashed
                prm[9] = new SqlParameter("@CurrentTimeUtc", SqlDbType.DateTime);
                prm[9].Value = DateTime.UtcNow;
                prm[10] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[10].Direction = ParameterDirection.InputOutput;
                prm[11] = new SqlParameter("@SecurityProfileId", SqlDbType.UniqueIdentifier);
                prm[11].Value = SecurityProfileId;

                prm[12] = new SqlParameter("@DomainUserName", SqlDbType.VarChar, 128);
                prm[12].Value = DomainUserName;
               
                prm[13] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[13].Value = GetCurrentLoggedInUserId();

                prm[14] = new SqlParameter("@IsSalesRep", SqlDbType.Bit);
                prm[14].Value = IsSalesRep;

                prm[15] = new SqlParameter("@DefaultCommission", SqlDbType.Money);
                if (IsSalesRep)
                {
                    prm[15].Value = DefaultCommission;
                }
                else
                {
                    prm[15].Value = 0m;
                }

                prm[16] = new SqlParameter("@PasswordPolicyId", SqlDbType.UniqueIdentifier);
                prm[16].Value = this._passwordPolicyId;

                SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "Users_CreateUser", prm);

                this.UserId = prm[10].Value.ToString();

                this.Save();
                return true;
            }
            finally
            {
                con.Close();
            }
        }
        
        public bool Copy(Guid CopyUserId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@NewUserId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(this._UserId);
                prm[1] = new SqlParameter("@CopyUserId", SqlDbType.UniqueIdentifier);
                prm[1].Value = CopyUserId;
                
                prm[2] = new SqlParameter("@@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[2].Value = Users.GetCurrentLoggedInUserId();

                prm[3] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[3].Direction = ParameterDirection.ReturnValue;

                //make empty parameters dbnull
                SqlHelper.NullifyEmptyParameters(prm);

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Users_CopyUser", prm);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }



        /// <summary>
        /// writes a message to the global log that is used for PADSS requirements
        /// really just sends a message to the locally installed server software to log the given message. 
        /// </summary>
        public void WriteToGlobalLog(string message)
        {
            try
            {
                string lastLocationId = GetLastLocationId();
                
                if (lastLocationId != null)
                {                  
                    Locations loc = Locations.GetLocation(lastLocationId);
                    message = "mynextep.net - " + UserName + " - " + loc.LocationIdentifier + " - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.ffff") + " - " + message;
                    
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
                    settings.OmitXmlDeclaration = true;
                    System.Xml.XmlWriter writer = System.Xml.XmlWriter.Create(sb, settings);
                    writer.WriteStartElement("WRITETOLOG");
                    writer.WriteAttributeString("loglevel", "Informational");
                    writer.WriteAttributeString("source", "MyNextep");
                    writer.WriteAttributeString("message", message);
                    writer.WriteEndElement();
                    writer.Close();

                    System.Threading.Tasks.Task.Factory.StartNew(new Action(() =>
                    {
                        Utilities.LicensingUtility.SendCommand(loc.CompanyIdentifier, loc.LocationIdentifier, loc.ThemeId, sb.ToString());
                    }));

               }
                
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

                

        #region Static Methods

        /// <summary>
        /// if comapnyid is passed the only users for that company are returned
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        public static DataSet GetAllUsers(Guid? companyId, string searchString, bool? active, bool? lockedOut, bool? salesReps)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection(); 
            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = companyId;
                prm[1] = new SqlParameter("@Search", SqlDbType.VarChar, 256);
                prm[1].Value = searchString;
                prm[2] = new SqlParameter("@Active", SqlDbType.Bit);
                prm[2].Value = active;
                prm[3] = new SqlParameter("@LockedOut", SqlDbType.Bit);
                prm[3].Value = lockedOut;
                prm[4] = new SqlParameter("@SalesReps", SqlDbType.Bit);
                if (salesReps != null)
                {
                    prm[4].Value = salesReps;
                }
                
                return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Users_GetAll", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }


        public static DataSet GetAllUserLocations(string userId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection(); 
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(userId);

                return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "User_GetAllLocations", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }


        public static bool Exists(string userName)
        {
            try
            {
                Users user = new Users(userName, false);
                return true;
            }
            catch
            {
                return false;
            }
        }
     
        public static string GetLastModule(string userName)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                prm[0].Value = userName;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Users_GetModuleLastVisited", prm);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    return null;
                }
                else
                {
                    return ds.Tables[0].Rows[0]["LastModuleVisited"].ToString();
                }                
            }
            catch
            {
                return null;
            }
            finally
            {
                ds.Dispose();
                sqlConn.Close();
            }
        }

        public static void SetLastModule(string userName, string moduleName)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                prm[0].Value = userName;
                prm[1] = new SqlParameter("@ModuleName", SqlDbType.VarChar, 50);
                prm[1].Value = moduleName;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Users_SetModuleLastVisited", prm);
            }
            catch
            {
                // do nothing
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public string GetLastCompanyId()
        {
            if (_lastCompanyIdVisited != null)
            {
                return _lastCompanyIdVisited;
            }

            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                prm[0].Value = UserName;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Users_GetCompanyIdLastVisited", prm);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    return null;
                }
                else
                {
                    return ds.Tables[0].Rows[0]["LastCompanyIdVisited"].ToString();
                }
            }
            catch
            {
                return null;
            }
            finally
            {
                ds.Dispose();
                sqlConn.Close();
            }
        }

        public void SetLastCompanyId(string companyId)
        {
            _lastCompanyIdVisited = companyId;

            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                prm[0].Value = UserName;
                prm[1] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
                prm[1].Value = companyId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Users_SetCompanyIdLastVisited", prm);
            }
            catch
            {
                // do nothing
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public string GetLastLocationId()
        {
            if (_lastLocationIdVisited != null)
            {
                return _lastLocationIdVisited;
            }

            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                prm[0].Value = this.UserName;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Users_GetLocationIdLastVisited", prm);
                string lastLocationIdVisited = ds.Tables[0].Rows[0]["LastLocationIdVisited"].ToString();

                if (string.IsNullOrEmpty(lastLocationIdVisited))
                {
                    return null;
                }
                return ds.Tables[0].Rows[0]["LastLocationIdVisited"].ToString();
            }
            catch
            {
                return null;
            }
            finally
            {
                ds.Dispose();
                sqlConn.Close();
            }
        }

        public void SetLastLocationId(string locationId)
        {
            _lastLocationIdVisited = locationId;
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                prm[0].Value = this.UserName;
                prm[1] = new SqlParameter("@LocationId", SqlDbType.VarChar, 256);
                if (locationId.Length == 0)
                {
                    locationId = null;
                }
                prm[1].Value = locationId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Users_SetLocationIdLastVisited", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Get all users by companyid and locationid.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="locationId"></param>
        /// <returns>UserId, LastName, FirstName, UserName, InLocationGroup </returns>
        public static DataSet GetAllUsers(Guid companyId, Guid locationId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = companyId;
                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = locationId;

                return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Users_GetUsersByLocation", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Remove the passed in user from the location specified. 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="locationId"></param>
        public static void RemoveUserFromLocation(Guid userId, Guid locationId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[0].Value = userId;
                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = locationId;

                SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Users_RemoveUserFromLocation", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Get all users by companyid, that are not in the passed in location id.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="locationId"></param>
        /// <returns>UserId, LastName, FirstName, UserName</returns>
        public static DataSet GetAllUsersNotInLocation(Guid companyId, Guid locationId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = companyId;
                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = locationId;

                return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Users_GetUsersNotInLocation", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        #endregion

        #region Dispose
        public void Dispose()
        {
            // dispose of the managed and unmanaged resources
            Dispose(true);

            // tell the GC that the Finalize process no longer needs
            // to be run for this object.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposeManagedResources)
        {
            // process only if mananged and unmanaged resources have
            // not been disposed of.
            if (!this.disposed)
            {
                if (disposeManagedResources)
                {
                    // dispose managed resources  
                    _AddressLine1 = null;
                    _AddressLine2 = null;
                    _City = null;
                    _Comment = null;
                    _CompanyId = null;
                    _Country = null;
                    _Email = null;
                    _FailedPasswordAnswerAttemptCount = 0;
                    _FailedPasswordAttemptCount = 0;
                    _FirstName = null;
                    _LastName = null;
                    _LoweredEmail = null;
                    _LoweredUserName = null;
                    _Password = null;
                    _PasswordAnswer = null;
                    _PasswordQuestion = null;
                    _PasswordSalt = null;
                    _Phone = null;
                    _PostalCode = null;
                    _State = null;
                    _UserId = null;
                    _UserName = null;
                }
                // dispose unmanaged resources
                disposed = true;
            }
            else
            {
                // do nothing
            }
        }
        #endregion

        /// <summary>
        /// returns the rights this user have for a given role
        /// </summary>
        public PermissionRights GetRights(Permissions permission)
        {
            return ((NextepRoleProvider)Roles.Provider).GetRightsForPermission(this, permission);
        }

        /// <summary>
        /// returns true if the user is a NEXTEP user and has rights to at least view customer maintenance
        /// </summary>
        public bool HasCustomerMaintenanceAccess()
        {
            return GetRights(Permissions.CustomerMaintenance_Access) != PermissionRights.None;
        }

        public bool HasAdvancedUXPreviewerAccess()
        {
            return GetRights(Permissions.MenuManagement_AdvancedUXPreviewer) != PermissionRights.None;
        }

        public bool CanAdjustRewardsPoints()
        {
            return GetRights(Permissions.Accounts_ChargeableAccountRewardPointAdjust) != PermissionRights.None;
        }

        /// <summary>
        /// unique id to track this user's current login...
        /// </summary>
        public int UserLoginTrackingId { get; set; }


        /// <summary>
        /// syncs this user to duo. This will check if the user exists in Duo 
        /// if the user does exist it will be updated, else it will be created in Duo
        /// The Duo userid will then be attached to this user's mynextep record
        /// </summary>
        public void SyncUserToDuo(string companyDuoId)
        {
            try
            {
                bool inGroup = false;
                Common.Provider.Duo.IDuoProvider duoProvider = (Common.Provider.Duo.IDuoProvider)this.PasswordPolicy.PasswordProvider;
                 
                Common.Provider.Duo.DuoApi duoApi = new Common.Provider.Duo.DuoApi(duoProvider.DuoAdminAPISettings.DuoIntegrationKey,
                                                                                   duoProvider.DuoAdminAPISettings.DuoSecretKey,
                                                                                   duoProvider.DuoAdminAPISettings.DuoAPIHostName);

                System.Collections.Generic.Dictionary<string, string> duoParams = new System.Collections.Generic.Dictionary<string, string>();
                Common.Provider.Duo.DuoResponse duoResponse;
                string duoUserId = ExternalUserId;

                //if the duo user id isn't in mynextep yet, try to pull it.
                duoParams.Add("username", this.UserName);

                //see if the user first exists in duo
                duoResponse = duoApi.JSONApiCall("GET", "/admin/v1/users", duoParams);
                if (!duoResponse.Success || !duoResponse.ReponseDictionary.ContainsKey("user_id"))
                {
                    Logger.Publish(Log.LogLevel.Informational, "User " + this.UserName + " is not yet in Duo. Will be added now");
                }
                else
                {
                    duoUserId = duoResponse.ReponseDictionary["user_id"].ToString();
                    
                    if (!string.IsNullOrEmpty(companyDuoId))
                    {
                        //user found, also grab any groups they are in...
                        if (duoResponse.ReponseDictionary.ContainsKey("groups"))
                        {
                            foreach (System.Collections.Generic.Dictionary<string, object> groupDic in ((System.Collections.ArrayList)duoResponse.ReponseDictionary["groups"]))
                            {
                                if (groupDic["name"].ToString() == Company.CompanyIdentifier)
                                {
                                    inGroup = true;
                                    break; //found matching group already for the user! 
                                }
                            }
                        }
                    }
                }


                duoParams.Clear();

                duoParams.Add("username", this.UserName);
                duoParams.Add("email", this.UserName);
                duoParams.Add("realname", this.FirstName + " " + this.LastName);

                //when a user is saved, if the profile is using DUO then the DUO admin API needs to be notified to either add the user if new or update
                if (string.IsNullOrEmpty(duoUserId) && IsApproved)
                {
                    //need to create a new user in duo and save the duo userid in the mynextep db! 
                    //only creating in duo if the user is active
                    duoParams.Add("status", this.IsApproved ? "active" : "disabled");
                    duoParams.Add("notes", "added to Duo on " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    duoResponse = duoApi.JSONApiCall("POST", "/admin/v1/users", duoParams);
                    if (duoResponse.Success)
                    {
                        duoUserId = duoResponse.ReponseDictionary["user_id"].ToString();
                    }
                }
                else
                {
                    //the user is already in duo, if active then update the user, else remove the user from duo
                    if (IsApproved)
                    {
                        duoParams.Add("status", this.IsApproved ? "active" : "disabled");
                        duoParams.Add("notes", "update in Duo on " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        duoResponse = duoApi.JSONApiCall("POST", "/admin/v1/users/" + duoUserId, duoParams);
                        if (duoResponse.Success)
                        {
                            Logger.Publish(Log.LogLevel.Informational, "User " + this.UserName + " has been updated in DUO with a status of: " + duoParams["status"]);
                        }
                    }
                    else if (!string.IsNullOrEmpty(duoUserId))
                    {
                        //user exists in duo but is not approved! delete from duo!!
                        duoParams.Clear();
                        duoResponse = duoApi.JSONApiCall("DELETE", "/admin/v1/users/" + duoUserId, duoParams);
                        if (duoResponse.Success)
                        {
                            Logger.Publish(Log.LogLevel.Informational, "User " + this.UserName + " has been removed in DUO");
                        }
                        else
                        {
                            Logger.Publish(Log.LogLevel.Informational, "User " + this.UserName + " has NOT been removed in DUO! It should have been so something went wrong.");
                        }
                    }
                }

                //if the user's current duo id doesn't match the one returned then set it! 
                if (!string.IsNullOrEmpty(duoUserId) && duoUserId != (this.ExternalUserId ?? string.Empty))
                {
                    Logger.Publish(Log.LogLevel.Informational, "User " + this.UserName + " has been updated in DUO. DUO userid: " + duoUserId);
                    this.ExternalUserId = duoUserId;
                    this.Save();
                }

                //add the user to the duo group for this company. only do is the user is approved
                if (!string.IsNullOrEmpty(companyDuoId) && !inGroup && IsApproved)
                {
                    duoParams.Clear();
                    duoParams.Add("group_id", companyDuoId);
                    duoResponse = duoApi.JSONApiCall("POST", "/admin/v1/users/" + duoUserId + "/groups", duoParams);
                    if (duoResponse.Success)
                    {
                        Logger.Publish(Log.LogLevel.Informational, "User " + this.UserName + " has been added to DUO group: " + companyDuoId);
                    }
                }

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        /// <summary>
        /// will call out to duo for a bypass code that will allow this user to login without a phone
        /// </summary>
        /// <returns></returns>
        public string CreateDuoBypassCode()
        {
            try
            {
                if (string.IsNullOrEmpty(ExternalUserId))
                {
                    Logger.Publish(Log.LogLevel.Informational, "Trying to create a duo bypass code for user: " + this.UserName + ", but the user does not have a duo user id. Going to create that first");
                    SyncUserToDuo(Company.ExternalId);

                    if (string.IsNullOrEmpty(ExternalUserId))
                    {
                        Logger.Publish(Log.LogLevel.Informational, "Failed to sync user: " + this.UserName + ", unable to create a bypass code");
                        return null;
                    }
                }


                Common.Provider.Duo.IDuoProvider duoProvider = (Common.Provider.Duo.IDuoProvider)this.PasswordPolicy.PasswordProvider;


                Common.Provider.Duo.DuoApi duoApi = new Common.Provider.Duo.DuoApi(duoProvider.DuoAdminAPISettings.DuoIntegrationKey,
                                                                                   duoProvider.DuoAdminAPISettings.DuoSecretKey,
                                                                                   duoProvider.DuoAdminAPISettings.DuoAPIHostName);

                System.Collections.Generic.Dictionary<string, string> duoParams = new System.Collections.Generic.Dictionary<string, string>();
                duoParams.Add("count", "1");
                duoParams.Add("valid_secs", "86400"); // code is only good for 25 hours (24 hours * 60 minutes * 60 seconds = 86,400 seconds per day)

                Common.Provider.Duo.DuoResponse duoResponse = duoApi.JSONApiCall("POST", "/admin/v1/users/" + ExternalUserId + "/bypass_codes", duoParams);
                if (duoResponse.Success)
                {
                    Logger.Publish(Log.LogLevel.Informational, "Bypass codes have been generated for User " + this.UserName);

                    System.Collections.ArrayList results = (System.Collections.ArrayList)duoResponse.JsonResponse["response"];
                    if (results.Count > 0)
                    {
                        string byPassCode = (string)results[0];
                        return byPassCode;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return null;
        }


        public enum UserLoginAction
        {
            LogIn = 0,
            LogInFailure = 1,
            ResetPassword = 2,
            LogOut = 3
            
        }

        public enum LoginSource
        {
            Mynextep = 0,
            Mobile = 1
        }

        public enum LoginFailureReason
        {
            InvalidUserNameOrPassword = 0,
            UserNotActive = 1,
            UserLockedOut = 2,
            NoActiveLocations = 3,
            RoleNotAllowed = 4,
            CompanyNotActive = 5
        }

        
        public static void LogUserFailedLogin(string userName, HttpContext context, LoginSource source, LoginFailureReason reason)
        {
            Users user = (Users)((NextepMembershipProvider)Membership.Provider).GetUser(userName, false);
            if (user != null)
            {
                string ip ="UNKNOWN";
                if (context != null && context.Request != null)
                {
                    ip = context.Request.UserHostAddress;
                }
                user.WriteToGlobalLog("Failed Log In From IP address: " + ip);
            }

            WriteUserLoginTrackingRecord(UserLoginAction.LogInFailure, null, userName, context, reason, source, null);

        }

        public static void LogUserLogin(Users user, HttpContext context, LoginSource source)
        {
            string ip = "UNKNOWN";
            if (context != null && context.Request != null)
            {
                ip = context.Request.UserHostAddress;
            }
            user.WriteToGlobalLog("Logged In From IP Address: " + ip);
            WriteUserLoginTrackingRecord(UserLoginAction.LogIn, new Guid(user.UserId), user.UserName, context, null, source, null); 
        }

        /// <summary>
        /// logouts are logged via the session ending
        /// </summary>
        public static void LogUserLogout(string sessionId, LoginSource source)
        {
            WriteUserLoginTrackingRecord(UserLoginAction.LogOut, null, null, null, null, source, sessionId);
        }

        public static void LogUserResetPassword(Users user, HttpContext context, LoginSource source)
        {
            user.WriteToGlobalLog("Password Reset");
            WriteUserLoginTrackingRecord(UserLoginAction.ResetPassword, new Guid(user.UserId), user.UserName, context, null, source, null); 
        }

        private static void WriteUserLoginTrackingRecord(UserLoginAction userAction, Guid? userId,string userName,HttpContext context,
                                            LoginFailureReason? loginFailureReason, LoginSource loginSource, string sessionId)
        {
            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[8];
                prm[0] = new SqlParameter("@UserAction", SqlDbType.Int);
                prm[0].Value = userAction;
                prm[1] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                if (userId != null)
                {
                    prm[1].Value = userId.Value;
                }
                prm[2] = new SqlParameter("@UserName", SqlDbType.VarChar, 512);
                prm[2].Value = userName;
                prm[3] = new SqlParameter("@IPAddress", SqlDbType.VarChar, 50);
                if (context != null && context.Request != null)
                {
                    prm[3].Value = context.Request.UserHostAddress;
                }

                prm[4] = new SqlParameter("@UserAgent", SqlDbType.VarChar, 512);
                if (context != null && context.Request != null && context.Request.UserAgent != null)
                {
                    string agent = context.Request.UserAgent;
                    if (agent.Length > 512)
                    {
                        agent = agent.Substring(0, 512);
                    }
                    prm[4].Value = agent;
                }
                
                prm[5] = new SqlParameter("@SessionId", SqlDbType.VarChar, 50);
                if (context != null && context.Session != null)
                {
                    prm[5].Value = context.Session.SessionID;
                }
                else if (sessionId != null)
                {
                    prm[5].Value = sessionId;
                }

                prm[6] = new SqlParameter("@LoginFailureReason", SqlDbType.Int);
                if (loginFailureReason != null)
                {
                    prm[6].Value = (int)loginFailureReason.Value;
                }
                prm[7] = new SqlParameter("@LoginSource", SqlDbType.Int);
                prm[7].Value = loginSource;


                SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "UserLoginTracking_Create", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                con.Close();
            }
        }


        /// <summary>
        /// updatse the user with a new password and sends the welcome email with that password
        /// </summary>
        public static void SendWelcomEmail(Users user)
        {
            try
            {
                string password = string.Empty;

                if (user.PasswordPolicy.PasswordProvider.AllowPasswordChange)
                {
                    password = Provider.NextepMembershipProvider.Provider.ResetPassword(user, null);
                    user.ChangePasswordOnNextLogin = true;
                    user.Save();
                }

                //get the email doc to send...
                string emailBody = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(Utilities.EmailTemplate.UserWelcomeEmail);

                emailBody = emailBody.Replace("[USERNAME]", user.UserName);
                emailBody = emailBody.Replace("[FIRSTNAME]", user.FirstName);
                emailBody = emailBody.Replace("[LASTNAME]", user.LastName ?? string.Empty);
                emailBody = emailBody.Replace("[PASSWORD]", password);

               string subject =Utilities.Messages.GetNotificationMessage("Users_WelcomeEmailSubject");

               Utilities.Email.SendEmail(NEXTEP.Gateway.Common.Utilities.Email.DefaultFromEmail, user.UserName, subject, emailBody, ConfigurationManager.AppSettings["nextepAlertEmail"]);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        public static void BindSalesRepsToDropdown(System.Web.UI.WebControls.DropDownList dropdown)
        {
            try
            {
                dropdown.Items.Clear();
                DataSet ds = Utilities.SqlHelper.ExecuteDataset(Utilities.Database.GetMyNextepConnectionSring(), "Users_GetSalesReps");
                dropdown.DataTextField = "Name";
                dropdown.DataValueField = "UserId";
                dropdown.DataSource = ds.Tables[0];
                dropdown.DataBind();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }
    }
}
