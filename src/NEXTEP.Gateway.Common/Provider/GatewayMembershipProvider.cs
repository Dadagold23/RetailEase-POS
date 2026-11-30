using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Configuration.Provider;
using System.Security.Cryptography;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.Provider
{
    public class GatewayMembershipProvider : MembershipProvider
    {
        const int SALT_BYTES = 16;

        #region \\\\\ Properties \\\\\
        private bool _enablePasswordRetrieval;
        public override bool EnablePasswordRetrieval 
        { 
            get { return _enablePasswordRetrieval; } 
        }

        private bool _enablePasswordReset;
        public override bool EnablePasswordReset 
        { 
            get { return _enablePasswordReset; } 
        }

        private bool _requiresQuestionAndAnswer;
        public override bool RequiresQuestionAndAnswer 
        { 
            get { return _requiresQuestionAndAnswer; } 
        }

        private bool _requiresUniqueEmail;
        public override bool RequiresUniqueEmail 
        { 
            get { return _requiresUniqueEmail; } 
        }

        private MembershipPasswordFormat _passwordFormat;
        public override MembershipPasswordFormat PasswordFormat 
        { 
            get { return _passwordFormat; } 
        }

        private int _maxInvalidPasswordAttempts;
        public override int MaxInvalidPasswordAttempts 
        { 
            get { return _maxInvalidPasswordAttempts; } 
        }

        private int _passwordAttemptWindow;
        public override int PasswordAttemptWindow 
        { 
            get { return _passwordAttemptWindow; } 
        }

        private int _minRequiredPasswordLength;
        public override int MinRequiredPasswordLength
        {
            get { return _minRequiredPasswordLength; }
        }

        private int _minRequiredNonAlphanumericCharacters;
        public override int MinRequiredNonAlphanumericCharacters
        {
            get { return _minRequiredNonAlphanumericCharacters; }
        }

        private string _passwordStrengthRegularExpression;
        public override string PasswordStrengthRegularExpression
        {
            get { return _passwordStrengthRegularExpression; }
        }

        /// <summary>
        /// This property is not used because the gateway application does not have multiple applications.
        /// </summary>
        public override string ApplicationName
        {
            get
            {
                throw new Exception("The property ApplicationName is not implemented.");
            }
            set
            {
                throw new Exception("The property ApplicationName is not implemented.");
            }
        }

        private string _connectionStringName;
        private string _HashAlgorithmType;
        private int _ApplicationId = 0;
        private DateTime _ApplicationIDCacheDate;
        #endregion

        #region \\\\\ Initialize \\\\\
        public override void Initialize(string name, NameValueCollection config)
        {
            if (config == null)
                throw new ArgumentNullException("config");
            if (String.IsNullOrEmpty(name))
                name = "GatewayMembershipProvider";
            if (string.IsNullOrEmpty(config["description"]))
            {
                config.Remove("description");
                config.Add("description", "Membership $safeprojectname$ Provider");
            }
            base.Initialize(name, config);

            _enablePasswordRetrieval = SecurityHelper.GetBooleanValue(config, "enablePasswordRetrieval", false);
            _enablePasswordReset = SecurityHelper.GetBooleanValue(config, "enablePasswordReset", true);
            _requiresQuestionAndAnswer = SecurityHelper.GetBooleanValue(config, "requiresQuestionAndAnswer", true);
            _requiresUniqueEmail = SecurityHelper.GetBooleanValue(config, "requiresUniqueEmail", true);
            _maxInvalidPasswordAttempts = SecurityHelper.GetIntValue(config, "maxInvalidPasswordAttempts", 5, false, 0);
            _passwordAttemptWindow = SecurityHelper.GetIntValue(config, "passwordAttemptWindow", 10, false, 0);
            _minRequiredPasswordLength = SecurityHelper.GetIntValue(config, "minRequiredPasswordLength", 7, false, 128);
            _minRequiredNonAlphanumericCharacters = SecurityHelper.GetIntValue(config, "minRequiredNonalphanumericCharacters", 1, true, 128);

            _HashAlgorithmType = config["hashAlgorithmType"];
            if (String.IsNullOrEmpty(_HashAlgorithmType))
            {
                _HashAlgorithmType = "SHA1";
            }

            _passwordStrengthRegularExpression = config["passwordStrengthRegularExpression"];
            if (_passwordStrengthRegularExpression != null)
            {
                _passwordStrengthRegularExpression = _passwordStrengthRegularExpression.Trim();
                if (_passwordStrengthRegularExpression.Length != 0)
                {
                    try
                    {
                        Regex regex = new Regex(_passwordStrengthRegularExpression);
                    }
                    catch (ArgumentException e)
                    {
                        throw new ProviderException(e.Message, e);
                    }
                }
            }
            else
            {
                _passwordStrengthRegularExpression = string.Empty;
            }

            string strTemp = config["passwordFormat"];
            if (strTemp == null)
                strTemp = "Hashed";

            switch (strTemp)
            {
                case "Clear":
                    _passwordFormat = MembershipPasswordFormat.Clear;
                    break;
                case "Encrypted":
                    _passwordFormat = MembershipPasswordFormat.Encrypted;
                    break;
                case "Hashed":
                    _passwordFormat = MembershipPasswordFormat.Hashed;
                    break;
                default:
                    throw new ProviderException("Bad password format");
            }

            if (_passwordFormat == MembershipPasswordFormat.Hashed && _enablePasswordRetrieval)
                throw new ProviderException("Provider cannot retrieve hashed password");

            _connectionStringName = config["connectionStringName"];
            if (_connectionStringName == null || _connectionStringName.Length < 1)
                throw new ProviderException("Connection name not specified");

            config.Remove("connectionStringName");
            config.Remove("enablePasswordRetrieval");
            config.Remove("enablePasswordReset");
            config.Remove("requiresQuestionAndAnswer");
            config.Remove("applicationName");
            config.Remove("requiresUniqueEmail");
            config.Remove("maxInvalidPasswordAttempts");
            config.Remove("passwordAttemptWindow");
            config.Remove("passwordFormat");
            config.Remove("name");
            config.Remove("description");
            config.Remove("minRequiredPasswordLength");
            config.Remove("minRequiredNonalphanumericCharacters");
            config.Remove("passwordStrengthRegularExpression");
            config.Remove("hashAlgorithmType");
            if (config.Count > 0)
            {
                string attribUnrecognized = config.GetKey(0);
                if (!String.IsNullOrEmpty(attribUnrecognized))
                    throw new ProviderException("Provider unrecognized attribute: " + attribUnrecognized);
            }
        }
        #endregion

        #region \\\\\ Methods \\\\\

        public override MembershipUser CreateUser(string username, string password, string email, string pwdQuestion, string pwdAnswer, bool isApproved, object providerUserKey, out MembershipCreateStatus status)
        {
            if (username != null) username = username.Trim();
            if (password != null) password = password.Trim();
            if (email != null) email = email.Trim();
            if (pwdQuestion != null) pwdQuestion = pwdQuestion.Trim();
            if (pwdAnswer != null) pwdAnswer = pwdAnswer.Trim();

            /* some initial validation */
            if (username == null || username.Length == 0 || username.Length > 256 || username.IndexOf(",") != -1)
            {
                status = MembershipCreateStatus.InvalidUserName;
                return null;
            }
            if (password == null || password.Length == 0 || password.Length > 128)
            {
                status = MembershipCreateStatus.InvalidPassword;
                return null;
            }
            if (!CheckPassword(password))
            {
                status = MembershipCreateStatus.InvalidPassword;
                return null;
            }
            if (providerUserKey != null && !(providerUserKey is Guid))
            {
                status = MembershipCreateStatus.InvalidProviderUserKey;
                return null;
            }

            /* encode our password "passwordFormat" configuration option */
            string passwordSalt = "";

            RandomNumberGenerator rng = RandomNumberGenerator.Create();
            byte[] salt = new byte[SALT_BYTES];
            rng.GetBytes(salt);
            passwordSalt = Convert.ToBase64String(salt);

            password = EncryptedPassword(password, passwordSalt);

            /* make sure the hashed/encrypted password is still under 128 characters. */
            if (password.Length > 128)
            {
                status = MembershipCreateStatus.InvalidPassword;
                return null;
            }

            using (SqlConnection connection = new SqlConnection())
            {
                SqlConnection sqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["nexgatway"].ConnectionString);
                SqlTransaction sqlTrans = connection.BeginTransaction();

                try
                {
                    Guid userId;

                    /* check for unique username */
                    SqlParameter[] prm1 = new SqlParameter[1];
                    prm1[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 50);
                    prm1[0].Value = username;

                    if (0 != (int)SqlHelper.ExecuteScalar(sqlConnection, CommandType.StoredProcedure, "UsersGetByUserName", prm1))
                    {
                        status = MembershipCreateStatus.DuplicateUserName;
                        sqlTrans.Rollback();
                        return null;
                    }


                    /* write to the Users table */
                    SqlParameter [] prm2 = new SqlParameter[8];

                    SqlCommand command = new SqlCommand();
                    command.Connection = connection;
                    command.Transaction = sqlTrans;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "UsersSave";
                    command.Parameters = prm2;
                    if (command.ExecuteNonQuery() != 1)
                    {
                        status = MembershipCreateStatus.UserRejected;
                        trans.Rollback();
                        return null;
                    }

                    trans.Commit();
                    status = MembershipCreateStatus.Success;
                    return GetUser(username, false);
                }
                catch
                {
                    status = MembershipCreateStatus.ProviderError;
                    trans.Rollback();
                    return null;
                }
            }
        }

        public override bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            //TODO: Change Password
            throw new Exception("The method or operation is not implemented.");
        }

        public override bool UnlockUser(string userName)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 50);
                prm[0].Value = userName;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "@UsersUnlock");
                return true;
            }
            catch
            {
                return false;
            }
        }        

        public override bool ValidateUser(string username, string password)
        {
            MembershipUser user = GetUser(username, false);

            /* if the user is not found, return false immediately */
            if (user == null)
                return false;

            /* if the user is locked out, return false immediately */
            if (user.IsLockedOut)
                return false;

            /* if the user is not yet approved, return false */
            if (!user.IsApproved)
                return false;


            //Check if password is valid
            using (SqlConnection connection = new SqlConnection())
            {

                SqlTransaction sqlTrans = connection.BeginTransaction();

                try
                {
                    MembershipPasswordFormat passwordFormat;
                    string salt;

                    bool valid = ValidateUsingPassword(sqlTrans, username, password, out passwordFormat, out salt);
                    if (valid)
                    {
                        SqlParameter[] prm = new SqlParameter[2];
                        prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 50);
                        prm[0].Value = username;
                        prm[1] = new SqlParameter("@Now", SqlDbType.DateTime);
                        prm[1].Value = DateTime.Now;

                        SqlCommand command = new SqlCommand();
                        command.Connection = connection;
                        command.Transaction = sqlTrans;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "UsersUpdateActivity";
                        command.ExecuteNonQuery();
                    }
                    sqlTrans.Commit();
                    return valid;
                }
                catch
                {
                    sqlTrans.Rollback();
                    throw;
                }
            }
        }

        private bool ValidateUsingPassword(SqlTransaction trans, string username, string password, out MembershipPasswordFormat passwordFormat, out string salt)
        {
            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 50);
            prm[0].Value = username;

            SqlDataReader reader = SqlHelper.ExecuteReader(sqlConnection, CommandType.StoredProcedure, "UsersGetByUsername");

            reader.Read();
            db_password = reader.GetString(0);
            passwordFormat = (MembershipPasswordFormat)reader.GetInt32(1);
            salt = reader.GetString(2);
            reader.Close();

            //compare the password given to the stored password
            password = EncryptedPassword(password, salt);

            bool valid = (password == db_password);

            if (!valid)
                IncrementFailureAndMaybeLockout(trans, username, "FailedPasswordAttemptCount", "FailedPasswordAttemptWindowStart");

            return valid;
        }

        private string GenerateSalt()
        {
            byte[] buf = new byte[SALT_BYTES];
            (new RNGCryptoServiceProvider()).GetBytes(buf);
            return Convert.ToBase64String(buf);
        }

        /// <summary>
        /// Encrypts the users password.
        /// </summary>
        /// <param name="password">The plain text version of the users password.</param>
        /// <param name="passwordFormat">The format of the users password.</param>
        /// <param name="salt">The salt code used to encrypt the users password.</param>
        /// <returns>(string) Encrypted version of the user's password</returns>
        private string EncryptedPassword(string password, string salt)
        {
            int passwordFormat = 1;
            
            
            byte[] bIn = System.Text.Encoding.Unicode.GetBytes(password);
            byte[] bSalt = Convert.FromBase64String(salt);
            byte[] bAll = new byte[bSalt.Length + bIn.Length];
            byte[] bRet = null;

            Buffer.BlockCopy(bSalt, 0, bAll, 0, bSalt.Length);
            Buffer.BlockCopy(bIn, 0, bAll, bSalt.Length, bIn.Length);
            if (passwordFormat == 1)
            { // MembershipPasswordFormat.Hashed
                HashAlgorithm s = HashAlgorithm.Create(_HashAlgorithmType);

                // If the hash algorithm is null (and came from config), throw a config exception
                if (s == null)
                {
                    throw new ProviderException("Could not create a hash algorithm");
                }
                bRet = s.ComputeHash(bAll);
            }
            else
            {
                bRet = EncryptPassword(bAll);
            }

            return Convert.ToBase64String(bRet);
        }

        /// <summary>
        /// Decrypts the users password.
        /// </summary>
        /// <param name="password">The plain text version of the users password.</param>
        /// <param name="passwordFormat">The format of the users password.</param>
        /// <returns>(string) Decrypted version of the user's password.</returns>
        private string DecryptedPassword(string pass, int passwordFormat)
        {
            switch (passwordFormat)
            {
                case 0: // MembershipPasswordFormat.Clear:
                    return pass;
                case 1: // MembershipPasswordFormat.Hashed:
                    throw new ProviderException("Provider can not decode hashed password");
                default:
                    byte[] bIn = Convert.FromBase64String(pass);
                    byte[] bRet = DecryptPassword(bIn);
                    if (bRet == null)
                        return null;
                    return System.Text.Encoding.Unicode.GetString(bRet, SALT_BYTES, bRet.Length - SALT_BYTES);
            }
        }
        #endregion

        #region \\\\\ Unimplemented Methods \\\\\
        public override bool ChangePasswordQuestionAndAnswer(string username, string password, string newPasswordQuestion, string newPasswordAnswer)
        {
            throw new Exception("The method ChangePasswordQuestionAndAnswer is not implemented.");
        }

        public override bool DeleteUser(string username, bool deleteAllRelatedData)
        {
            throw new Exception("The method DeleteUser is not implemented.");
        }

        public override MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize, out int totalRecords)
        {
            throw new Exception("The method FindUsersByEmail is not implemented.");
        }

        public override MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
        {
            throw new Exception("The method FindUsersByName is not implemented.");
        }

        public override MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
        {
            throw new Exception("The method GetAllUsers is not implemented.");
        }

        public override int GetNumberOfUsersOnline()
        {
            throw new Exception("The method GetNumberOfUsersOnline is not implemented.");
        }

        public override string GetPassword(string username, string answer)
        {
            throw new Exception("The method GetPassword is not implemented.");
        }

        public override MembershipUser GetUser(string username, bool userIsOnline)
        {
            throw new Exception("The method GetUser is not implemented.");
        }

        public override MembershipUser GetUser(object providerUserKey, bool userIsOnline)
        {
            throw new Exception("The method GetUser is not implemented.");
        }

        public override string GetUserNameByEmail(string email)
        {
            throw new Exception("The method GetUserNameByEmail is not implemented.");
        }

        public override string ResetPassword(string username, string answer)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override void UpdateUser(MembershipUser user)
        {
            throw new Exception("The method UpdateUser is not implemented.");
        }
        #endregion
    }
}
