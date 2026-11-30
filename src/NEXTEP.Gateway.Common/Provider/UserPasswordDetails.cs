using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Provider
{
    public class UserPasswordDetails
    {
        public int Status { get; set; }
        public string Password { get; set; }
        public int PasswordFormat { get; set; }
        public string PasswordSalt { get; set; }
        public int FailedPasswordAttemptCount { get; set; }
        public int FailedPasswordAnswerAttemptCount { get; set; }
        public bool IsApproved { get; set; }
        public DateTime LastLoginDate { get; set; }
        public DateTime LastActivityDate { get; set; }
        public int LockOutMinutes { get; set; }
        public string CompanyId { get; set; }
        public string DomainUserName { get; set; }

        public UserPasswordDetails()
        {
            Password = null;
            PasswordFormat = 0;
            PasswordSalt = null;
            FailedPasswordAttemptCount = 0;
            FailedPasswordAnswerAttemptCount = 0;
            IsApproved = false;
            LastLoginDate = DateTime.UtcNow;
            LastActivityDate = DateTime.UtcNow;
            LockOutMinutes = 0;
            CompanyId = string.Empty;
            DomainUserName = string.Empty;
        }
    }
}
