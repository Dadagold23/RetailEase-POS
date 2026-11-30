using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalTypeFileRule
    {
        public int GuestAccountLocalTypeFileRulesId { get; set; }
        public string Name { get; set; }
        public XmlDocument RulesXml { get; set; }
        public FileActionType FileActionType { get; set; }

        public static List<GuestAccountLocalTypeFileRule> GetRulesByAction(string companyCode, FileActionType fileActionType)
        {
            List<GuestAccountLocalTypeFileRule> result = new List<GuestAccountLocalTypeFileRule>();
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@FileActionType", SqlDbType.Int);
                prm[0].Value = (int)fileActionType;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalTypeFileRules_GetByAction", prm);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach(DataRow dr in ds.Tables[0].Rows)
                    {
                        XmlDocument xmlDocument = new XmlDocument();
                        xmlDocument.LoadXml(dr["RulesXml"].ToString());
                        result.Add(new GuestAccountLocalTypeFileRule()
                        {
                            GuestAccountLocalTypeFileRulesId = (int)dr["GuestAccountLocalTypeFileRulesId"],
                            Name = dr["Name"].ToString(),
                            FileActionType = fileActionType,
                            RulesXml = xmlDocument
                        });
                    }
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static GuestAccountLocalTypeFileRule GetRulesById(string companyCode, int guestAccountLocalTypeFileRulesId)
        {
            GuestAccountLocalTypeFileRule result = null;// new GuestAccountLocalTypeFileRule();
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@GuestAccountLocalTypeFileRulesId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalTypeFileRulesId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalTypeFileRules_GetById", prm);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    XmlDocument xmlDocument = new XmlDocument();
                    xmlDocument.LoadXml(dr["RulesXml"].ToString());
                    result = new GuestAccountLocalTypeFileRule()
                    {
                        GuestAccountLocalTypeFileRulesId = (int)dr["GuestAccountLocalTypeFileRulesId"],
                        Name = dr["Name"].ToString(),
                        FileActionType = (FileActionType)dr["FileActionType"],
                        RulesXml = xmlDocument
                    };
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }
    }
}
