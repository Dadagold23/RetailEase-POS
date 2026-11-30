//----------------------------------------------------------------------------
// Author: Christopher Brallier
// Created: January 6, 2007
// Description: Modified Membership Provider to work with nexgateway database.
//----------------------------------------------------------------------------
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Configuration.Provider;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Configuration;
using System.Web.Management;
using System.Web.Security;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Common.Provider
{
    public class NextepMembershipProvider : MembershipProvider
    {
        public static NEXTEP.Gateway.Common.Provider.NextepMembershipProvider Provider
        {
            get
            {
                return (NEXTEP.Gateway.Common.Provider.NextepMembershipProvider)Membership.Provider;
            }
        }

        #region "Properties"

        public override bool EnablePasswordRetrieval { get { return false; } }
        public override bool EnablePasswordReset { get { return true; } }
        public override bool RequiresQuestionAndAnswer { get { return false; } }
        public override bool RequiresUniqueEmail { get { return true; } }
        public override MembershipPasswordFormat PasswordFormat { get { return MembershipPasswordFormat.Hashed; } }
        public override int MaxInvalidPasswordAttempts { get { return 10; } }
        public override int PasswordAttemptWindow { get { return 10; } }
        public override int MinRequiredPasswordLength { get { return 7; } }
        public override int MinRequiredNonAlphanumericCharacters
        {
            get { 
                return 0; 
            }
        }
        public override string PasswordStrengthRegularExpression { 
            get {

                return null; 
            } 
        }
        
        public override string ApplicationName
        {
            get { return _AppName; }
            set
            {
                _AppName = value;
            }
        }

        private string _AppName = "mynextep.net";
      
        #endregion

        #region "Public Methods"

        public override void Initialize(string name, NameValueCollection config)
        {
            name = "NextepMembershipProvider";
            base.Initialize(name, config);
        }

        public bool CreateUser(API.Users user, string password, string passwordAnswer)
        {   
            string salt = GenerateSalt();
            string hashedPass = PasswordProviders.MynextepDatabase.EncodePassword(password, salt);

            return user.Create(hashedPass, salt, null, null);
        }

        public override MembershipUser CreateUser(string username, string password, string email,
                                                   string passwordQuestion, string passwordAnswer, bool isApproved,
                                                   object providerUserKey, out    MembershipCreateStatus status)
        {
            throw new Exception("not implemented");
        }


        public override bool ChangePasswordQuestionAndAnswer(string username, string password, string newPasswordQuestion, string newPasswordAnswer)
        {
            return false;
        }

        public override string GetPassword(string username, string passwordAnswer)
        {
            return string.Empty;
        }

        /// <summary>
        /// chagnes the password without worrying about what hte old password was. also, does not validate password history! 
        /// </summary>
        public bool ChangePassword(API.Users user, string newPassword)
        {
            if (user.IsDomainUser)
            {
                Logger.Publish(Log.LogLevel.Informational, "User " + user.UserName + " is a domain user and the password cannot be changed in mynextep.net");
                return false;
            }

            UserPasswordDetails details = GetPasswordDetails(user.UserName, false);

            string hashedPassword = PasswordProviders.MynextepDatabase.EncodePassword(newPassword, details.PasswordSalt);            

            user.PasswordPolicy.ValidatePassword(newPassword, hashedPassword, null);
            return user.ChangePassword(hashedPassword, details.PasswordSalt);
        }

        /// <summary>
        /// changes the password only and validates that the old password matches
        /// </summary>
        public bool ChangePassword(API.Users user, string oldPassword, string newPassword)
        {
            if (user.IsDomainUser)
            {
                Logger.Publish(Log.LogLevel.Informational, "User " + user.UserName + " is a domain user and the password cannot be changed in mynextep.net");
                return false;
            }

            string salt = null;
            int passwordFormat;
           
            if (!CheckPassword(user.UserName, oldPassword, false, false, out salt, out passwordFormat))
            {
                throw new PasswordPolicyException("Password is incorrect");
            }

            string hashedPassword = PasswordProviders.MynextepDatabase.EncodePassword(newPassword, salt);
            user.PasswordPolicy.ValidatePassword(newPassword, hashedPassword, user);
            return user.ChangePassword(hashedPassword, salt);
        }

        public override bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            return ChangePassword(new API.Users(username), oldPassword, newPassword);
        }


        /// <summary>
        /// resets the users password to a random password and returns the new password
        /// </summary>
        public string ResetPassword(API.Users user, string passwordAnswer)
        {
            UserPasswordDetails details = GetPasswordDetails(user.UserName, false);
            if (details.Status != 0)
            {
                if (IsStatusDueToBadPassword(details.Status))
                {
                    throw new MembershipPasswordException(GetExceptionText(details.Status));
                }
                else
                {
                    throw new ProviderException(GetExceptionText(details.Status));
                }
            }

            string encodedPasswordAnswer;
            if (passwordAnswer != null)
            {
                passwordAnswer = passwordAnswer.Trim();
            }
            if (!string.IsNullOrEmpty(passwordAnswer))
                encodedPasswordAnswer = PasswordProviders.MynextepDatabase.EncodePassword(passwordAnswer.ToLower(CultureInfo.InvariantCulture), details.PasswordSalt);
            else
                encodedPasswordAnswer = passwordAnswer;
            SecurityUtility.CheckParameter(ref encodedPasswordAnswer, RequiresQuestionAndAnswer, RequiresQuestionAndAnswer, false, 128, "passwordAnswer");
            string newPassword = Utilities.SecurityUtility.GenerateNewPassword(user.PasswordPolicy.MinLength, false);


            string hashedPassword = PasswordProviders.MynextepDatabase.EncodePassword(newPassword, details.PasswordSalt);
            //no need to check the policy on auto generated pwds. //user.Company.PasswordPolicy.ValidatePassword(newPassword, hashedPassword, user);
            if (user.ChangePassword(hashedPassword, details.PasswordSalt))
            {
                return newPassword;
            }

            return null;
        }


        public override string ResetPassword(string username, string passwordAnswer)
        {
            return ResetPassword(new API.Users(username), passwordAnswer);
        }
        
        public override void UpdateUser(MembershipUser user)
        {
            API.Logger.Publish(Log.LogLevel.Informational, "NextepMembershipProvider.updateUser - in updateuser");
        }
        
        public override bool ValidateUser(string username, string password)
        {
            if (SecurityUtility.ValidateParameter(ref username, true, true, true, 256) &&
                    SecurityUtility.ValidateParameter(ref password, true, true, false, 128) &&
                    CheckPassword(username, password, true, true))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public override bool UnlockUser(string username)
        {
            SecurityUtility.CheckParameter(ref username, true, true, true, 256, "username");
            try
            {
                SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("dbo.Users_UnlockUser", con);

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(CreateInputParam("@UserName", SqlDbType.NVarChar, username));

                    SqlParameter p = new SqlParameter("@ReturnValue", SqlDbType.Int);
                    p.Direction = ParameterDirection.ReturnValue;
                    cmd.Parameters.Add(p);

                    cmd.ExecuteNonQuery();

                    int status = ((p.Value != null) ? ((int)p.Value) : -1);
                    if (status == 0)
                    {
                        return true;
                    }

                    return false;
                }
                finally
                {
                    con.Close();
                }
            }
            catch
            {
                throw;
            }
        }

        public override MembershipUser GetUser(object providerUserKey, bool userIsOnline)
        {
            try
            {
                API.Users user = new API.Users(new Guid(providerUserKey.ToString()), userIsOnline);
                return user;
            }
            catch
            {
                return null;
            }
        }

        public override MembershipUser GetUser(string username, bool userIsOnline)
        {
            try
            {
                API.Users user = new API.Users(username, userIsOnline);
                return user;
            }
            catch
            {
                return null;
            }
        }

        public override string GetUserNameByEmail(string email)
        {
            API.Logger.Publish(Log.LogLevel.Informational, "NextepMembershipProvider.GetUserNameByEmail - unsupported call");
            return null;
        }

        public override bool DeleteUser(string username, bool deleteAllRelatedData)
        {
            SecurityUtility.CheckParameter(ref username, true, true, true, 256, "username");


            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("dbo.Users_DeleteUser", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(CreateInputParam("@UserName", SqlDbType.NVarChar, username));

                if (deleteAllRelatedData)
                {
                    cmd.Parameters.Add(CreateInputParam("@TablesToDeleteFrom", SqlDbType.Int, 0xF));
                }
                else
                {
                    cmd.Parameters.Add(CreateInputParam("@TablesToDeleteFrom", SqlDbType.Int, 1));
                }

                SqlParameter p = new SqlParameter("@NumTablesDeletedFrom", SqlDbType.Int);
                p.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p);
                cmd.ExecuteNonQuery();

                int status = ((p.Value != null) ? ((int)p.Value) : -1);

                return (status > 0);
            }
            finally
            {
                con.Close();
            }
        }

        public override MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
        {
            totalRecords = 0;
            return new MembershipUserCollection();
        }
        
        public override int GetNumberOfUsersOnline()
        {
            return 0;
        }

        public override MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
        {
            totalRecords = 0;
            return new MembershipUserCollection();
        }
        
        public override MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize, out int totalRecords)
        {
            totalRecords = 0;
            return new MembershipUserCollection();
        }

        #endregion

        #region "Private Methods"

        private bool CheckPassword(string username, string password, bool updateLastLoginActivityDate, bool failIfNotApproved)
        {
            string salt;
            int passwordFormat;
            return CheckPassword(username, password, updateLastLoginActivityDate, failIfNotApproved, out salt, out passwordFormat);
        }

        private bool CheckPassword(string username, string password, bool updateLastLoginActivityDate, bool failIfNotApproved,
            out string salt, out int passwordFormat)
        {
            bool isPasswordCorrect = false;
            UserPasswordDetails details = GetPasswordDetails(username, updateLastLoginActivityDate);
            salt = details.PasswordSalt;
            passwordFormat = details.PasswordFormat;

            if (details.Status == 99)
            {
                //lockout! if there is a session set the lockout minutes and a flag that the user attempt was locked out.
                if (HttpContext.Current != null && HttpContext.Current.Session != null)
                {
                    HttpContext.Current.Session["User_LockOutMinutes"] = details.LockOutMinutes;
                }
                return false;
            }
            else if (details.Status != 0)
            {
                return false;
            }

            if (!details.IsApproved && failIfNotApproved)
            {
                return false;
            }

            API.Company company = API.Company.GetCompany(details.CompanyId);
            Common.API.Users user = new Common.API.Users(username);

            PasswordProviders.BasePasswordProvider  passwordProvider = user.PasswordPolicy.PasswordProvider;
             
            isPasswordCorrect = passwordProvider.ValidateUserAndPassword(username, password, details);


            if (isPasswordCorrect && details.FailedPasswordAttemptCount == 0 && details.FailedPasswordAnswerAttemptCount == 0)
            {
                return true;
            }

            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("dbo.Users_UpdateUserInfo", con);
                DateTime dtNow = DateTime.UtcNow;
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter p;
                cmd.Parameters.Add(CreateInputParam("@UserName", SqlDbType.NVarChar, username));
                cmd.Parameters.Add(CreateInputParam("@IsPasswordCorrect", SqlDbType.Bit, isPasswordCorrect));
                cmd.Parameters.Add(CreateInputParam("@UpdateLastLoginActivityDate", SqlDbType.Bit, updateLastLoginActivityDate));
                cmd.Parameters.Add(CreateInputParam("@MaxInvalidPasswordAttempts", SqlDbType.Int, MaxInvalidPasswordAttempts));
                cmd.Parameters.Add(CreateInputParam("@PasswordAttemptWindow", SqlDbType.Int, PasswordAttemptWindow));
                cmd.Parameters.Add(CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, dtNow));
                cmd.Parameters.Add(CreateInputParam("@LastLoginDate", SqlDbType.DateTime, isPasswordCorrect ? dtNow : details.LastLoginDate));
                cmd.Parameters.Add(CreateInputParam("@LastActivityDate", SqlDbType.DateTime, isPasswordCorrect ? dtNow : details.LastActivityDate));
                
                p = new SqlParameter("@LockOutMinutes", SqlDbType.Int);
                p.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p);

                p = new SqlParameter("@IsLockedOut", SqlDbType.Bit);
                p.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p);


                p = new SqlParameter("@ReturnValue", SqlDbType.Int);
                p.Direction = ParameterDirection.ReturnValue;
                cmd.Parameters.Add(p);

                cmd.ExecuteNonQuery();

                details.Status = ((p.Value != null) ? ((int)p.Value) : -1);

                if (details.Status == 0)
                {
                    if ((bool)cmd.Parameters["@IsLockedOut"].Value)
                    {
                        //lockout! if there is a session set the lockout minutes and a flag that the user attempt was locked out.
                        if (HttpContext.Current != null && HttpContext.Current.Session != null)
                        {
                            HttpContext.Current.Session["User_LockOutMinutes"] = cmd.Parameters["@LockOutMinutes"].Value.ToString();
                        }
                    }
                }
            }
            finally
            {
                con.Close();
            }

            return isPasswordCorrect;
        }

        public static UserPasswordDetails GetPasswordDetails(string username, bool updateLastLoginActivityDate)
        {
            UserPasswordDetails details = new UserPasswordDetails();

            try
            {
                SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();
                SqlDataReader reader = null;
                SqlParameter p = null;

                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("dbo.Users_GetPasswordWithFormat", con);

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(CreateInputParam("@UserName", SqlDbType.NVarChar, username));
                    cmd.Parameters.Add(CreateInputParam("@UpdateLastLoginActivityDate", SqlDbType.Bit, updateLastLoginActivityDate));
                    cmd.Parameters.Add(CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow));

                    p = new SqlParameter("@ReturnValue", SqlDbType.Int);
                    p.Direction = ParameterDirection.ReturnValue;
                    cmd.Parameters.Add(p);

                    reader = cmd.ExecuteReader(CommandBehavior.SingleRow);

                    details.Status = -1;

                    if (reader.Read())
                    {
                        details.Password = reader.GetString(0);
                        details.PasswordFormat = reader.GetInt32(1);
                        details.PasswordSalt = reader.GetString(2);
                        details.FailedPasswordAttemptCount = reader.GetInt32(3);
                        details.FailedPasswordAnswerAttemptCount = reader.GetInt32(4);
                        details.IsApproved = reader.GetBoolean(5);
                        details.LastLoginDate = reader.GetDateTime(6);
                        details.LastActivityDate = reader.GetDateTime(7);
                        details.LockOutMinutes = reader.GetInt32(8);
                        details.CompanyId = reader.GetGuid(9).ToString();
                        details.DomainUserName = reader.GetString(10);
                    }
                }
                finally
                {
                    if (reader != null)
                    {
                        reader.Close();
                        reader = null;

                        details.Status = ((p.Value != null) ? ((int)p.Value) : -1);
                    }

                    con.Close();
                }
            }
            catch
            {
                throw;
            }

            return details;

        }

       
        private static SqlParameter CreateInputParam(string paramName, SqlDbType dbType, object objValue)
        {
            SqlParameter param = new SqlParameter(paramName, dbType);

            if (objValue == null)
            {
                param.IsNullable = true;
                param.Value = DBNull.Value;
            }
            else
            {
                param.Value = objValue;
            }

            return param;
        }

        
        public static string GetExceptionText(int status)
        {
            string key;
            switch (status)
            {
                case 0:
                    return String.Empty;
                case 1:
                    key = SR.Membership_UserNotFound;
                    break;
                case 2:
                    key = SR.Membership_WrongPassword;
                    break;
                case 3:
                    key = SR.Membership_WrongAnswer;
                    break;
                case 4:
                    key = SR.Membership_InvalidPassword;
                    break;
                case 5:
                    key = SR.Membership_InvalidQuestion;
                    break;
                case 6:
                    key = SR.Membership_InvalidAnswer;
                    break;
                case 7:
                    key = SR.Membership_InvalidEmail;
                    break;
                case 99:
                    key = SR.Membership_AccountLockOut;
                    break;
                case 100:
                    key = SR.Membership_AccountLocationsLocked;
                    break;
                case 101:
                    key = SR.Membership_AccountCustomerLocked;
                    break;
                default:
                    key = SR.Provider_Error;
                    break;
            }
            return SR.GetString(key);
        }

        public static bool IsStatusDueToBadPassword(int status)
        {
            return (status >= 2 && status <= 6 || status == 99);
        }

        #endregion

        #region "Internal Methods"

        internal string GenerateSalt()
        {
            byte[] buf = new byte[16];
            (new RNGCryptoServiceProvider()).GetBytes(buf);
            return Convert.ToBase64String(buf);
        }
        
        

        #endregion
    }
}

