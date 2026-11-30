using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
    public class AdminTool
    {
        private const string AUDIT_TABLE_NAME = "Table";


        public static Boolean AddAuditsFromXml(string companyIdentifier, string auditXMLData)
        {
            try
            {
                Boolean errorOccured = false;

                Logger.Publish(Log.LogLevel.Informational, "writing audits: " + auditXMLData);

                if (auditXMLData.StartsWith("<AUDIT"))
                {

                    XmlDocument auditDoc = new XmlDocument();
                    auditDoc.LoadXml(auditXMLData);
                    XmlNodeList auditList = auditDoc.DocumentElement.SelectNodes("./AUDIT");
                    for (int i = 0; i < auditList.Count; i++)
                    {
                        XmlElement auditxml = (XmlElement)auditList[i];
                        AdminTool.AddAudit(companyIdentifier,
                                        auditxml.GetAttribute("locationid"),
                                        auditxml.GetAttribute("id"),
                                        auditxml.GetAttribute("userid"),
                                        auditxml.GetAttribute("action"),
                                        DateTime.Parse(auditxml.GetAttribute("datetime")));
                    }

                    
                }
                else
                {

                    DataSet ds = new DataSet();
                    ASCIIEncoding encoding = new ASCIIEncoding();
                    MemoryStream ms = new MemoryStream(encoding.GetBytes(auditXMLData));

                    try
                    {
                        ds.ReadXml(ms);
                    }
                    catch (XmlException xmlex)
                    {
                        Common.API.Logger.Publish(xmlex);
                        // There is something wrong with the xml format.
                        return false;
                    }

                   
                    // Make sure the table exists first
                    if (ds.Tables.Contains(AUDIT_TABLE_NAME) == true)
                    {
                        foreach (DataRow dr in ds.Tables[AUDIT_TABLE_NAME].Rows)
                        {
                            if (AdminTool.AddAudit(companyIdentifier, dr) == false)
                            {
                                errorOccured = true;
                            }
                        }
                    }
                }


                // Check to see if any of them failed.
                if (errorOccured == true)
                {
                    return false;
                }
                else
                {
                    return true;
                }

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return false;
            }
        }

        private static Boolean AddAudit(string companyIdentifier, DataRow dr)
        {
            return AddAudit(companyIdentifier, string.Empty, dr["AuditID"].ToString(), dr["UserID"].ToString(), dr["Action"].ToString(), DateTime.Parse(dr["DateTime"].ToString()));
        }
        private static Boolean AddAudit(string companyIdentifier, string locationId, string auditId, string userId, string action, DateTime dateTime)
        {
            string transactionDBConnectionString = Common.API.Modules.GetSettingByCompanyIdentifier(companyIdentifier, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);

            try
            {
                SqlParameter[] prm = new SqlParameter[6];
                prm[0] = new SqlParameter("@AuditID", SqlDbType.VarChar, 256);
                prm[0].Value = auditId;
                prm[1] = new SqlParameter("@UserID", SqlDbType.VarChar, 256);
                prm[1].Value = userId;
                prm[2] = new SqlParameter("@Action", SqlDbType.VarChar, 32);
                prm[2].Value = action;
                prm[3] = new SqlParameter("@DateTime", SqlDbType.DateTime);
                prm[3].Value = dateTime;
                prm[4] = new SqlParameter("@IsLogged", SqlDbType.Bit);
                prm[4].Value = 1;
                prm[5] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[5].Value = locationId;
                
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "AddAudit", prm);

                return true;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataTable GetAudits(string companyIdentifier, string locationIdentifier, DateTime startDate, DateTime endDate)
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnectionByIdentifier(companyIdentifier);
            DataTable dt = null;
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@DateTime", SqlDbType.DateTime);
                prm[1].Value = startDate;
                prm[2] = new SqlParameter("@DateTime", SqlDbType.DateTime);
                prm[2].Value = endDate;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Audit_Search", prm);

                if (ds.Tables.Count > 0)
                {
                    dt = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return dt;
        }
    }
}
