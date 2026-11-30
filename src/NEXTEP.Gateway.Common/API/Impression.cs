using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Xml;


namespace NEXTEP.Gateway.Common.API
{
    public class Impression
    {

        public static void WriteImpressions(string companyIdentifier, string locationIdentifier, string impressionXml)
        {
            //find transaction database connection string
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnectionByIdentifier(companyIdentifier);

            try
            {
                // Save each impression to the database
                XmlDocument impressions = new XmlDocument();
                impressions.LoadXml(impressionXml);
                XmlNodeList impressionList = impressions.SelectNodes("//IMPRESSION");

                foreach (XmlNode impression in impressionList)
                {
                    //run stored procedure from transaction database
                    SqlParameter[] prm = new SqlParameter[3];
                    prm[0] = new SqlParameter("@locationIdentifier", SqlDbType.VarChar, 256);
                    prm[0].Value = locationIdentifier;
                    prm[1] = new SqlParameter("@impressionXml", SqlDbType.Xml);
                    prm[1].Value = impression.OuterXml;
                    prm[2] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                    prm[2].Direction = ParameterDirection.ReturnValue;

                    Utilities.SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "SaveImpression", prm);
                    if (((int)(prm[2].Value)) != 0)
                        throw new Exception("Stored procedure failed with error code: " + prm[2].Value.ToString());
                }
            }
            catch (Exception ex)
            {
                if (locationIdentifier == null) locationIdentifier = String.Empty;
                if (companyIdentifier == null) companyIdentifier = String.Empty;

                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, "Impression.WriteImpressions threw an exception. Passed in companyIdentifier: " + companyIdentifier + ", locationIdentifier: " + locationIdentifier);
                Common.API.Logger.Publish(ex);
                throw;
            }
            finally
            {
                sqlConn.Close();
            }
        }

    }
}
