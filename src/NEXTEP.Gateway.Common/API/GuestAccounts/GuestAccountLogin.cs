using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLogin
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsLockedOut { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public DateTime? LastLockoutDate { get; set; }
        public string FailedPasswordAttemptCount { get; set; }
        public string PasswordQuestion { get; set; }
        public string PasswordAnswer { get; set; }
        public int FailedPasswordAnswerAttemptCount { get; set; }
        public bool ChangePasswordOnNextLogin { get; set; }
        public bool IsDemoMode { get; set; }
        public bool IsGuest { get; set; }
        public DateTime? LastChangePasswordDate { get; set; }

        public GuestAccountLogin(DataRow dr)
        {
            if (dr["UserName"] != DBNull.Value)
            {
                UserName = dr["UserName"].ToString();
            }
            if (dr["Password"] != DBNull.Value)
            {
                Password = dr["Password"].ToString();
            }
            if (dr["IsLockedOut"] != DBNull.Value)
            {
                IsLockedOut = Convert.ToBoolean(dr["IsLockedOut"]);
            }
            if (dr["LastLoginDate"] != DBNull.Value)
            {
                LastLoginDate = Convert.ToDateTime(dr["LastLoginDate"]);
            }
            if (dr["LastLockoutDate"] != DBNull.Value)
            {
                LastLockoutDate = Convert.ToDateTime(dr["LastLockoutDate"]);
            }
            if (dr["FailedPasswordAttemptCount"] != DBNull.Value)
            {
                FailedPasswordAttemptCount = dr["FailedPasswordAttemptCount"].ToString();
            }
            if (dr["PasswordQuestion"] != DBNull.Value)
            {
                PasswordQuestion = dr["PasswordQuestion"].ToString();
            }
            if (dr["PasswordAnswer"] != DBNull.Value)
            {
                PasswordAnswer = dr["PasswordAnswer"].ToString();
            }
            if (dr["ChangePasswordOnNextLogin"] != DBNull.Value)
            {
                ChangePasswordOnNextLogin = Convert.ToBoolean(dr["ChangePasswordOnNextLogin"]);
            }
            if (dr["IsDemoMode"] != DBNull.Value)
            {
                IsDemoMode = Convert.ToBoolean(dr["IsDemoMode"]);
            }
            if (dr["IsGuest"] != DBNull.Value)
            {
                IsGuest = Convert.ToBoolean(dr["IsGuest"]);
            }
            if (dr["LastChangePasswordDate"] != DBNull.Value)
            {
                LastChangePasswordDate = Convert.ToDateTime(dr["LastChangePasswordDate"]);
            }
        }

        public GuestAccountLogin()
        {
            
        }
    }
}
