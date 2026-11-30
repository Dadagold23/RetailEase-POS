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
    public class TrainingVideos
    {

        public static string GetTrainingVideos(string companyIdentifier)
        {
            SqlConnection sqlConn = Database.GetMyNextepSqlConnection();

            
            try
            {

                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 3);
                prm[0].Value = companyIdentifier;

                SqlHelper.NullifyEmptyParameters(prm);

                DataSet ds = new DataSet();

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Company_GetTrainingMaterials", prm);

                if (ds != null)
                {
                    StringBuilder sb = new StringBuilder();
                    XmlTextWriter writer = new XmlTextWriter(new StringWriter(sb));

                    //string serverURL = ConfigurationManager.AppSettings["videostreamurl"].ToString(); 
                    string serverURL = "rtmp://www.mynextep.net/training-vod/";

                    writer.WriteStartElement("TRAININGVIDEOS");
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        writer.WriteStartElement("VIDEO");
                        writer.WriteAttributeString("description", dr["description"].ToString());
                        writer.WriteAttributeString("url", serverURL + dr["filename"].ToString());
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();
                    writer.Close();


                    return sb.ToString();
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return ex.ToString();
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
