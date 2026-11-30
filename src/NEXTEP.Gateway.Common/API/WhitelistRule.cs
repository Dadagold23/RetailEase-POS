using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class WhitelistRule
    {
        public enum SQLResults
        {
            Success = 0,
            SaveFail_DuplicateWhitelistRule = -100,
            DeleteFail = -101,  // this "Something" has yet to be determined, if any!
            Fail_Other = -1
        }

    
        private Guid _ruleId = Guid.Empty;
        private string _ruleUrl;
        private string _ruleIP;

        private static List<string> _bakedURLS = new List<string>(){"support.mynextep.net",
                                                                    "license.mynextep.net",
                                                                    "www.mynextep.net",
                                                                    "dev.mynextep.net"};

        public static List<string> GetBakedURLS
        {
            get { return _bakedURLS; }
        }

        

        #region Constructors

        public WhitelistRule()
        {
        }

        public WhitelistRule(Guid ruleId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@RuleId", SqlDbType.UniqueIdentifier);
                prm[0].Value = ruleId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "WhitelistRule_Get", prm);
                DataRow dr = ds.Tables[0].Rows[0];

                _ruleId = ruleId;

                RuleUrl = dr["RuleUrl"].ToString();
                RuleIP = dr["RuleIp"].ToString();


            }
            finally
            {
                sqlConn.Close();
            }
        }

        #endregion

        #region Properties


        /// <summary>
        /// Gets the rule id (GUID).
        /// </summary>
        public Guid RuleId
        {
            get { return _ruleId; }
        }

        /// <summary>
        /// Gets or sets the rule url.
        /// </summary>
        public string RuleUrl
        {
            get { return _ruleUrl; }
            set { _ruleUrl = value; }
        }

        /// <summary>
        /// Gets or sets the rule ip address.
        /// </summary>
        public string RuleIP
        {
            get { return _ruleIP; }
            set { _ruleIP = value; }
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
                if (_ruleId == Guid.Empty)
                {
                    // Insert...
                    result = CreateRule(Guid.NewGuid());
                }
                else
                {
                    // Udpate...
                    result = UpdateRule();
                }
                return result;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return SQLResults.Fail_Other;
            }
        }

        private SQLResults CreateRule(Guid ruleId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@RuleId", SqlDbType.UniqueIdentifier);
                prm[0].Value = ruleId;
                prm[1] = new SqlParameter("@RuleUrl", SqlDbType.VarChar, 512);
                prm[1].Value = RuleUrl;
                prm[2] = new SqlParameter("@RuleIP", SqlDbType.VarChar, 512);
                prm[2].Value = RuleIP;

				                
                prm[3] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[3].Direction = ParameterDirection.ReturnValue;
                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = Users.GetCurrentLoggedInUserId();
                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "WhitelistRule_Create", prm);
                int ret = Convert.ToInt32(prm[3].Value);
                if (ret == 0)
                {
                    _ruleId = ruleId;
                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SQLResults.SaveFail_DuplicateWhitelistRule;
                    }

                    return SQLResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private SQLResults UpdateRule()
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@RuleId", SqlDbType.UniqueIdentifier);
                prm[0].Value = _ruleId;
                prm[1] = new SqlParameter("@RuleUrl", SqlDbType.VarChar, 512);
                prm[1].Value = RuleUrl;
                prm[2] = new SqlParameter("@RuleIP", SqlDbType.VarChar, 512);
                prm[2].Value = RuleIP;

                prm[3] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[3].Direction = ParameterDirection.ReturnValue;

                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = Users.GetCurrentLoggedInUserId();

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "WhitelistRule_Update", prm);
                int ret = Convert.ToInt32(prm[3].Value);
                if (ret == 0)
                {
                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SQLResults.SaveFail_DuplicateWhitelistRule;
                    }

                    return SQLResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }
        public static DataSet GetWhitelistRules(string searchString, bool getAll = false)
        {
            return GetWhitelistRules(searchString, getAll, true);
        }

        public static DataSet GetWhitelistRules(string searchString, bool getAll = false, bool getBakedRules = true)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@SearchString", SqlDbType.VarChar, 50);
                prm[0].Value = searchString;
                prm[1] = new SqlParameter("@GetAll", SqlDbType.Bit);
                prm[1].Value = getAll;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "WhitelistRule_GetAll", prm);

                if ((String.IsNullOrEmpty(searchString) || getAll) && getBakedRules)
                {
                    DataTable newDT = new DataTable();
                    newDT.Columns.Add("RuleId", Type.GetType("System.Guid"));
                    newDT.Columns.Add("RuleUrl", Type.GetType("System.String"));
                    newDT.Columns.Add("RuleIp", Type.GetType("System.String"));

             
                    foreach (string url in _bakedURLS)
                    {
                        DataRow dr = newDT.NewRow();
                        dr["RuleId"] = Guid.NewGuid();
                        dr["RuleUrl"] = url;
                        dr["RuleIp"] = String.Empty;
                        newDT.Rows.Add(dr);
                    }
                    
                    foreach (DataRow row in ds.Tables[0].Select())
                    {
                        newDT.ImportRow(row);
                    }
                    ds.Tables.RemoveAt(0);
                    ds.Tables.Add(newDT);

                }
                
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static SQLResults Delete(Guid ruleId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@RuleId", SqlDbType.UniqueIdentifier);
                prm[0].Value = ruleId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "WhitelistRule_Delete", prm);
                int ret = Convert.ToInt32(prm[1].Value);

                if (ret == 0)
                {
                   
                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -101)
                    {
                        return SQLResults.DeleteFail;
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
