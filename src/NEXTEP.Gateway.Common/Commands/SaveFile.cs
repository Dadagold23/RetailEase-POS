using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Xml;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Common.API;
namespace NEXTEP.Gateway.Common.Commands
{
    class SaveFile: BaseCommand
    {
        public override void Parse()
        {
            string xml = CommandXmlString;
            base.ResultString = Process(CompanyIdentifier, LocationIdentifier, xml);
        }


        public static string Process(string companyIdentifier, string locationIdentifier, string xml)
        {
            string retstring = "fail";
            //just skip if the companyid is bad
            Common.API.Company comp = Common.API.Company.GetCompanyFromCompanyIdentifier(companyIdentifier);

            if (comp == null)
            {
                return retstring;
            }

            Locations loc = Common.API.Locations.GetLocation(comp.CompanyId, locationIdentifier);
            if (loc == null)
            {
                return retstring;
            }

            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, "SaveFile called. companyIdentifier: " + companyIdentifier + ", locationIdentifier: " + locationIdentifier);
            string transactionDBConnectionString = Common.API.Modules.GetSettingByCompanyIdentifier(companyIdentifier, "TransactionDatabase");
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnectionByIdentifier(companyIdentifier);
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xml);
                foreach (XmlElement fileDetail in doc.GetElementsByTagName("SAVEFILE"))
                {
                    try
                    {
                        //find transaction database connection string
                        SqlParameter[] prm = new SqlParameter[6];

                        prm[0] = new SqlParameter("@LocationID", SqlDbType.UniqueIdentifier);
                        Guid locationGuid;
                        if (!Guid.TryParse(loc.LocationId, out locationGuid))
                        {
                            Logger.Publish(NEXTEP.Log.LogLevel.Informational, "SaveFile LocationID: " + loc.LocationId);
                            locationGuid = Guid.NewGuid();
                        }
                        prm[0].Value = locationGuid;

                        prm[1] = new SqlParameter("@FileType", SqlDbType.VarChar, 16);
                        prm[1].Value = fileDetail.GetAttribute("filetype");

                        prm[2] = new SqlParameter("@FileName", SqlDbType.VarChar, 255);
                        prm[2].Value = fileDetail.GetAttribute("filename");

                        prm[3] = new SqlParameter("@FileDate", SqlDbType.DateTime);
                        prm[3].Value = fileDetail.GetAttribute("filedate");

                        prm[4] = new SqlParameter("@TransId", SqlDbType.VarChar, 16);
                        prm[4].Value = fileDetail.GetAttribute("transid");


                        prm[5] = new SqlParameter("@Content", SqlDbType.Text);

                        byte[] bytes = Convert.FromBase64String(fileDetail.GetAttribute("content"));
                        string fileContents = System.Text.UTF8Encoding.UTF8.GetString(bytes);
                        prm[5].Value = fileContents;

                        int ret = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Add_LocationFileDetails", prm);
                        retstring = "success";

                    }
                    catch (Exception ex)
                    {
                        if (locationIdentifier == null) locationIdentifier = String.Empty;
                        if (companyIdentifier == null) companyIdentifier = String.Empty;

                        Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "SaveFile threw an exception. Passed in companyIdentifier: " + companyIdentifier + ", locationIdentifier: " + locationIdentifier);
                        Common.API.Logger.Publish(ex);
                        throw;
                    }

                }
            }
            finally
            {
                sqlConn.Close();
            }


            return retstring;
        }
    }

}
