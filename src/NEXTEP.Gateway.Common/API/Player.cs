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
using System.Web.Caching;
using System.Collections.Generic;
using NEXTEP.Gateway.Common.Provider;
using System.Collections;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
    class Player
    {
        public string CompanyId { get; set; }

        public void ProcessMergedPlayerFile(string companyIdentifier, XmlDocument mergedPlayerFile)
        {
            try
            {
                CompanyId = companyIdentifier;
                XmlNodeList players = mergedPlayerFile.SelectNodes("//player");
                Log.Logger.Publish(Log.LogLevel.Debug, "player file being merged: " + mergedPlayerFile.InnerXml);
                foreach (XmlNode player in players)
                {
                    string fileNumber = string.Empty;
                    string employeeNumber = string.Empty;
                    if (player.Attributes["playerid"] != null)
                    {
                        employeeNumber = player.Attributes["playerid"].Value;
                    }
                    if (player.Attributes["filenumber"] != null)
                    {
                        fileNumber = player.Attributes["filenumber"].Value;
                    }
                    else if (player.Attributes["cardid0"] != null)
                    {
                        fileNumber = player.Attributes["cardid0"].Value;
                    }
                    if (fileNumber.Length > 0 && employeeNumber.Length > 0)
                    {
                        AddEmployeeFileNumber(employeeNumber, fileNumber);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Debug, "Exception ocurred processing merged players: " + ex.ToString());
            }
        }

        private void AddEmployeeFileNumber(string employeeNumber, string fileNumber)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnectionByIdentifier(CompanyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@EmployeeNumber", SqlDbType.VarChar, 32);
                prm[0].Value = employeeNumber;
                prm[1] = new SqlParameter("@FileNumber", SqlDbType.VarChar, 32);
                prm[1].Value = fileNumber;
                
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Employee_FileNumberSave", prm);

            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
