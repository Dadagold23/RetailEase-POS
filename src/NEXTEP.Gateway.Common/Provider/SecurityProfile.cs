using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
namespace NEXTEP.Gateway.Common.Provider
{
    public class SecurityProfile
    {

        private string _name;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        private bool _isActive = true;

        public bool IsActive
        {
            get { return _isActive; }
            set { _isActive = value; }
        }

        private Guid _companyId = Guid.Empty;

        public Guid CompanyId
        {
            get { return _companyId; }
            set { _companyId = value; }
        }

        private Guid _securityProfileId = Guid.Empty;

        public Guid SecurityProfileId
        {
            get { return _securityProfileId; }
            set { _securityProfileId = value; }
        }

        /// <summary>
        /// create an empty security profile for use when adding a new record
        /// </summary>
        public SecurityProfile()
        {

        }

        /// <summary>
        /// loads up a securityprofile record using the given id
        /// </summary>
        public SecurityProfile(Guid securityProfileId)
        {
            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@SecurityProfileId", SqlDbType.UniqueIdentifier);
                prm[0].Value = securityProfileId;

                DataSet ds = Utilities.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SecurityProfile_Get", prm);

                DataRow dr = ds.Tables[0].Rows[0];

                this.SecurityProfileId = new Guid(dr["SecurityProfileId"].ToString());
                this.CompanyId = new Guid(dr["CompanyId"].ToString());
                this.Name = dr["Name"].ToString();
                this.IsActive = Convert.ToBoolean(dr["IsActive"]);
            }
            finally
            {
                con.Close();
            }
        }


        private void Validate()
        {
            if (Name == null || Name.Length == 0)
            {
                throw new Exceptions.BusinessRuleException("Name is required");
            }

            if (CompanyId == Guid.Empty)
            {
                throw new Exceptions.BusinessRuleException("Company is required");
            }
        }

        /// <summary>
        /// save the security profile, will throw a BusinessRuleException if there is an error saving due to a rule failure
        /// </summary>
        public void Save()
        {
            Validate();

            if (SecurityProfileId == Guid.Empty)
            {
                Create();
            }
            else
            {
                Update();
            }
        }

        private void Create()
        {
            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                Guid id = Guid.NewGuid();

                SqlParameter[] prm = new SqlParameter[6];
                prm[0] = new SqlParameter("@SecurityProfileId", SqlDbType.UniqueIdentifier);
                prm[0].Value = id;
                prm[1] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[1].Value = CompanyId;
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[2].Value = Name;
                prm[3] = new SqlParameter("@IsActive", SqlDbType.Bit);
                prm[3].Value = IsActive;
                prm[4] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[4].Direction = ParameterDirection.ReturnValue;
                prm[5] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[5].Value = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId();


                Utilities.SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "SecurityProfile_Create", prm);
                int ret = (int)prm[4].Value;

                if (ret == -1)
                {
                    throw new Exceptions.BusinessRuleException("Name must be unique");
                }
                else if (ret != 0)
                {
                    throw new Exceptions.BusinessRuleException("Unable to save");
                }

                SecurityProfileId = id;
            }
            finally
            {
                con.Close();
            }
        }

        private void Update()
        {
            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@SecurityProfileId", SqlDbType.UniqueIdentifier);
                prm[0].Value = SecurityProfileId;
                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[1].Value = Name;
                prm[2] = new SqlParameter("@IsActive", SqlDbType.Bit);
                prm[2].Value = IsActive;
                prm[3] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[3].Direction = ParameterDirection.ReturnValue;

                Utilities.SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "SecurityProfile_Update", prm);
                int ret = (int)prm[3].Value;
                if (ret == -1)
                {
                    throw new Exceptions.BusinessRuleException("Name must be unique");
                }
                else if (ret != 0)
                {
                    throw new Exceptions.BusinessRuleException("Unable to save");
                }
            }
            finally
            {
                con.Close();
            }
        }
        
        /// <summary>
        /// returns all security profiles available for a given company
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        public static DataTable GetSecurityProfiles(Guid companyId)
        {
            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = companyId;

                DataSet ds = Utilities.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SecurityProfile_GetAll", prm);
                return ds.Tables[0];
            }
            finally
            {
                con.Close();
            }
        }


        public static void CopyFrom(Guid securityProfileId)
        {
            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@SecurityProfileId", SqlDbType.UniqueIdentifier);
                prm[0].Value = securityProfileId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;
                prm[2] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[2].Value = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId();

                Utilities.SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "SecurityProfile_Copy", prm);
                int ret = (int)prm[1].Value;
               
                if (ret != 0)
                {
                    throw new Exceptions.BusinessRuleException("Unable to copy");
                }
            }
            finally
            {
                con.Close();
            }
        }


        public static void Delete(Guid securityProfileId)
        {
            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@SecurityProfileId", SqlDbType.UniqueIdentifier);
                prm[0].Value = securityProfileId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                Utilities.SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "SecurityProfile_Delete", prm);
                int ret = (int)prm[1].Value;
               
                if (ret == -1)
                {
                    throw new Exceptions.BusinessRuleException("Security profile is tied to users and cannot be deleted. ");
                }
                else if (ret != 0)
                {
                    throw new Exceptions.BusinessRuleException("Unable to delete");
                }
            }
            finally
            {
                con.Close();
            }
        }

        
    }
}

   