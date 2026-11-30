using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace NEXTEP.Gateway.Common.Provider
{

    public class PasswordPolicyException : Exceptions.BusinessRuleException
    {
        public PasswordPolicyException() : base()
        {
        }

        public PasswordPolicyException(string policyError) 
            : base(policyError)
        {
        }
    }
    

    /// <summary>
    /// password policy that a company's users must follow
    /// 
    ///DB Schema: 
    ///PasswordPolicyId uniqueidentifier NOT NULL,
    ///Name varchar(50) NOT NULL,
    ///MinLength int NOT NULL,
    ///UniqueHistory int NOT NULL,
    ///Expiration int NOT NULL,
    ///Regex varchar(50) NULL,
    ///SessionTimeOut int NOT NULL,
    ///MaxAttempts int NOT NULL,
    ///LockOutDuration int NOT NULL
    ///
    /// </summary>
    public class PasswordPolicy
    {
        public PasswordProviders.BasePasswordProvider PasswordProvider { get; private set; }

        public Guid PasswordPolicyId { get; set; }

        public string Name { get; set; }
        /// <summary>The min password length</summary>
        public int MinLength { get; set; }
        /// <summary>how many historical passwords that must be unique/summary>
        public int UniqueHistory { get; set; }
        /// <summary>The number of days until the current password expires</summary>
        public int Expiration { get; set; }
        /// <summary>optional regular expression that can be enforced on the password</summary>
        public string Regex { get; set; }
        /// <summary>optional error message shown to the user if the regular expression is not passed</summary>
        public string RegexMessage { get; set; }
        /// <summary>The number of minutes of inactivity before the user's session is timed out</summary>
        public int SessionTimeout { get; set; }
        /// <summary>The max number of incorrect password attempts beforet the account is locked</summary>
        public int MaxAttempts { get; set; }
        /// <summary>then nuumber of minutes that an account is locked for after MaxAttempts failed log ins</summary>
        public int LockOutDuration { get; set; }
        public bool IsDefault { get; set; }
        public int PasswordProviderId { get; set; }
        

        /// <summary>
        /// default constructor will create a defult policy for use on customers who do not have one set
        /// </summary>
        public PasswordPolicy()
        {
            PasswordPolicyId = Guid.Empty;
            SessionTimeout = 20; //20 minute default
            LockOutDuration = int.MaxValue; //default to lock the account out forever
            MaxAttempts = 5;//allow up to 5 failed attempts
            RegexMessage = "Invalid Password";
            Expiration = int.MaxValue;//by default there is no password expiration
            MinLength = 7;
            UniqueHistory = 0; //by default allow unlimited reuse 
            PasswordProviderId = -1;
        }

         /// <summary>
        /// Initializes an PasswordPolicy object with data from the db.
        /// </summary>
        public PasswordPolicy(Guid passwordPolicyId)
            : this()
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@PasswordPolicyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = passwordPolicyId;

                ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "PasswordPolicy_Get", prm);
                DataRow dr = ds.Tables[0].Rows[0];

                PasswordPolicyId = passwordPolicyId;

                PopulateFromDataRow(dr);
            }
            finally
            {
                sqlConn.Close();
            }
        }


        private void PopulateFromDataRow(DataRow dr)
        {
            this.Expiration = Convert.ToInt32(dr["Expiration"]);
            this.LockOutDuration = Convert.ToInt32(dr["LockOutDuration"]);
            this.MaxAttempts = Convert.ToInt32(dr["MaxAttempts"]);
            this.MinLength = Convert.ToInt32(dr["MinLength"]);
            this.Name = dr["Name"].ToString();
            if (dr["Regex"] != DBNull.Value)
            {
                this.Regex = dr["Regex"].ToString();
            }
            if (dr["RegexMessage"] != DBNull.Value)
            {
                this.RegexMessage = dr["RegexMessage"].ToString();
            }
            this.SessionTimeout = Convert.ToInt32(dr["SessionTimeout"]);
            this.UniqueHistory = Convert.ToInt32(dr["UniqueHistory"]);

            if (dr["PasswordProviderId"] != DBNull.Value)
            {
                PasswordProviderId = Convert.ToInt32(dr["PasswordProviderId"]);
            }
            else
            {
                PasswordProviderId = 0;
            }

            this.IsDefault = Convert.ToBoolean(dr["IsDefault"]);

            Enumerations.AuthenticationType authType = Enumerations.AuthenticationType.Forms;
            
            if (dr["AuthenticationType"] != DBNull.Value)
            {
                authType = (Enumerations.AuthenticationType)Convert.ToInt32(dr["AuthenticationType"]);

                System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                doc.LoadXml(dr["Settings"].ToString());
                PasswordProvider = PasswordProviders.ProviderFactory.GetProvider(authType, doc.DocumentElement);
            }
            else
            {
                PasswordProvider = new PasswordProviders.MynextepDatabase(authType, null);
            }
        }


        /// <summary>
        /// Will throw a PasswordPolicyException if the password does not conform to the policy
        /// </summary>
        public void ValidatePassword(string password, string hashedPassword, API.Users user)
        {
            PasswordPolicyException error = new PasswordPolicyException();

            if (password.Length < MinLength)
            {
                error.RuleErrors.Add("Password must be at least " + MinLength.ToString() + " characters long");
            }

            if (this.Regex != null && this.Regex.Length > 0)
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(password, this.Regex))
                {
                    error.RuleErrors.Add(RegexMessage);
                }
            }

            //if policy errors foudn then throw the exception
            if (error.RuleErrors.Count == 0 && user != null && user.UserId != null && user.UserId.Length > 0)
            {
                SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
                try
                {
                    SqlParameter[] prm = new SqlParameter[3];
                    prm[0] = new SqlParameter("@PasswordPolicyId", SqlDbType.UniqueIdentifier);
                    prm[0].Value = this.PasswordPolicyId;
                    prm[1] = new SqlParameter("@Password", SqlDbType.NVarChar, 128);
                    prm[1].Value = hashedPassword;
                    prm[2] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                    prm[2].Value = new Guid(user.UserId);
                    
                    DataSet ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "PasswordPolicy_ValidateHistory", prm);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        error.RuleErrors.Add(ds.Tables[0].Rows[0]["Error"].ToString());
                    }
                }
                finally
                {
                    sqlConn.Close();
                }
            }

            if (error.RuleErrors.Count > 0)
            {
                throw error;
            }
        }


        public bool Save()
        {
            bool update = true;
            string sp = "PasswordPolicy_Update";
            Guid id = PasswordPolicyId;
            if (PasswordPolicyId == Guid.Empty)
            {
                update = false;
                sp = "PasswordPolicy_Create";
                id = Guid.NewGuid();
            }

            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[13];
                prm[0] = new SqlParameter("@PasswordPolicyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = id;

                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 16);
                prm[1].Value = Name;

                prm[2] = new SqlParameter("@MinLength", SqlDbType.Int);
                prm[2].Value = MinLength;

                prm[3] = new SqlParameter("@UniqueHistory", SqlDbType.Int);
                prm[3].Value = UniqueHistory;
                prm[4] = new SqlParameter("@Expiration", SqlDbType.Int);
                prm[4].Value = Expiration;
                prm[5] = new SqlParameter("@Regex", SqlDbType.VarChar, 16);
                prm[5].Value = Regex;
                prm[6] = new SqlParameter("@SessionTimeOut", SqlDbType.Int);
                prm[6].Value = SessionTimeout;
                prm[7] = new SqlParameter("@MaxAttempts", SqlDbType.Int);
                prm[7].Value = MaxAttempts;
                prm[8] = new SqlParameter("@LockOutDuration", SqlDbType.Int);
                prm[8].Value = LockOutDuration;
                prm[9] = new SqlParameter("@RegexMessage", SqlDbType.VarChar, 256);
                prm[9].Value = RegexMessage;
                prm[10] = new SqlParameter("@IsDefault", SqlDbType.Bit);
                prm[10].Value = this.IsDefault;
                prm[11] = new SqlParameter("@PasswordProviderId", SqlDbType.Int);
                if (PasswordProviderId > 0)
                {
                    prm[11].Value = PasswordProviderId;
                }

                prm[12] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[12].Direction = ParameterDirection.ReturnValue;

                Utilities.SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, sp, prm);
                int ret = (int)prm[12].Value;

                if (ret != 0)
                {
                    return false;
                }
                else
                {
                    PasswordPolicyId = id;
                    if (update)
                    {
                        API.Company.ForceCacheRefresh();
                    }
                    return true;
                }
            }
            finally
            {
                con.Close();
            }
        }

        public static void Delete(Guid passwordPolicyId)
        {
            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@PasswordPolicyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = passwordPolicyId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                Utilities.SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "PasswordPolicy_Delete", prm);
                int ret = (int)prm[1].Value;

                if (ret != 0)
                {
                    throw new Exceptions.BusinessRuleException("Unable to delete, password policy is in use.");
                }

                API.Company.ForceCacheRefresh();
            }
            finally
            {
                con.Close();
            }
        }

        public static bool CopyFrom(Guid passwordPolicyId)
        {
            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@PasswordPolicyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = passwordPolicyId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                Utilities.SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "PasswordPolicy_Copy", prm);
                int ret = (int)prm[1].Value;
               
                if (ret != 0)
                {
                    return false;
                }
            }
            finally
            {
                con.Close();
            }

            return true;
        }

        public static DataTable GetAllPasswordPolicies()
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;

            try
            {
                ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "PasswordPolicy_Search");
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// returns 3 columns: Name, Type, Settings
        /// </summary>
        /// <returns></returns>
        public static DataTable GetAllPasswordProviders()
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;

            try
            {
                ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "PasswordProvider_Search");
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
