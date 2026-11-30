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
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
    public class LocationMSRStats : IDisposable
    {
        #region \\\\\ Properties \\\\\
        private bool disposed = false;
        #endregion

        #region \\\\\ Methods \\\\\
        public static int Create(string companyIdentifier, string locationIdentifier, string pcid, DateTime date, int success, int failure)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[6];
                prm[0] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 256);
                prm[0].Value = companyIdentifier;
                prm[1] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 256);
                prm[1].Value = locationIdentifier;
                prm[2] = new SqlParameter("@PcId", SqlDbType.VarChar, 25);
                prm[2].Value = pcid;
                prm[3] = new SqlParameter("@Date", SqlDbType.DateTime);
                prm[3].Value = date;
                prm[4] = new SqlParameter("@Success", SqlDbType.Int);
                prm[4].Value = success;
                prm[5] = new SqlParameter("@Failure", SqlDbType.Int);
                prm[5].Value = failure;

                //make empty parameters dbnull
                SqlHelper.NullifyEmptyParameters(prm);

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMSRStats_SaveLocationMSRStat", prm);

                return 0;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return 1;
            }
            finally
            {
                sqlConn.Close();
            }
        }
        #endregion

        #region \\\\\ Dispose \\\\\
        public void Dispose()
        {
            // dispose of the managed and unmanaged resources
            Dispose(true);

            // tell the GC that the Finalize process no longer needs
            // to be run for this object.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposeManagedResources)
        {
            // process only if mananged and unmanaged resources have
            // not been disposed of.
            if (!this.disposed)
            {
                if (disposeManagedResources)
                {
                    // dispose managed resources                    
                }
                // dispose unmanaged resources
                disposed = true;
            }
            else
            {
                // do nothing
            }
        }
        #endregion

        public static void WriteFromXml(string companyIdentifier, string locationIdentifier, string eventXML)
        {
            try
            {

                //load eventXML as an xml document
                XmlDocument oDoc = new XmlDocument();
                oDoc.LoadXml(eventXML);

                //define the element as the document element
                XmlElement oElement = oDoc.DocumentElement;

                // Create XmlAttribute objects
                XmlAttribute _datetime;
                XmlAttribute _pcid;
                XmlAttribute _date;
                XmlAttribute _success;
                XmlAttribute _failure;

                string LocationPcid = "";
                string LocationDate = "";
                string LocationSuccess = "";
                string LocationFailure = "";
                string LocationDateTime = "";


                // Select all msrstats/device nodes
                XmlNodeList oNodeList = oElement.SelectNodes("//device");

                // Loop through each item
                foreach (XmlNode oNode in oNodeList)
                {
                    // Get threshold settings from the database using a stored procedure
                    int thresholdSwipes = GetThresholdSwipes(companyIdentifier);
                    int thresholdFailRate = GetThresholdFailRate(companyIdentifier);

                    // Create and intitalize the counters
                    decimal successCount = 0;
                    decimal failCount = 0;
                    decimal totalCount = 0;

                    // Get attributes from XML document
                    _datetime = oNode.ParentNode.Attributes["datetime"];
                    _pcid = oNode.Attributes["pcid"];
                    _date = oNode.Attributes["date"];
                    _success = oNode.Attributes["success"];
                    _failure = oNode.Attributes["failure"];

                    LocationPcid = _pcid.Value;
                    LocationDate = _date.Value;
                    LocationFailure = _failure.Value;
                    LocationSuccess = _success.Value;
                    LocationDateTime = _datetime.Value;

                    //convert success and failure to integers
                    if (_success.Value != String.Empty)
                    {
                        successCount = successCount + Convert.ToInt32(_success.Value);
                    }
                    if (_failure.Value != String.Empty)
                    {
                        failCount = failCount + Convert.ToInt32(_failure.Value);
                    }

                    // Keep track of numbe of transactions
                    totalCount = successCount + failCount;

                    // Determine if the msr stat meets the threshold fail rate
                    int failPercent = Convert.ToInt32(((failCount / totalCount) * 100));

                    //determine if the msr stat meets the threshold number of swipes
                    if (totalCount >= thresholdSwipes)
                    {
                        if (failPercent >= thresholdFailRate)
                        {
                            // Check to see if any events are already there.
                            if (Common.API.LocationEvents.GetEventCount(companyIdentifier, locationIdentifier, LocationPcid, 5) <= 0)
                            {
                                //write an event
                                Common.API.LocationEvents.Create(companyIdentifier, locationIdentifier, LocationPcid, Convert.ToDateTime(LocationDateTime), 1, 0, 5, "The Magnetic Stripe Reader has a " + failPercent.ToString() + "% failure rate.", null);
                            }
                        }
                    }

                    //write to msr stats
                    Common.API.LocationMSRStats.Create(companyIdentifier, locationIdentifier, LocationPcid, Convert.ToDateTime(LocationDate), Convert.ToInt32(LocationSuccess), Convert.ToInt32(LocationFailure));
                }
            }
            catch (Exception ex)
            {
                if (locationIdentifier == null) locationIdentifier = String.Empty;
                if (companyIdentifier == null) companyIdentifier = String.Empty;

                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, "LocationMSRStats.Write threw an exception. Passed in companyIdentifier: " + companyIdentifier + ", locationIdentifier: " + locationIdentifier);
                Common.API.Logger.Publish(ex);
                throw;
            }
        }

        private static int GetThresholdSwipes(string companyIdentifier)
        {
            try
            {
                return Convert.ToInt32(Common.API.Modules.GetSettingByCompanyIdentifier(companyIdentifier, "ThresholdMSRSwipes"));
            }
            catch
            {
                return 20;
            }
        }

        private static int GetThresholdFailRate(string companyIdentifier)
        {
            try
            {
                return Convert.ToInt32(Common.API.Modules.GetSettingByCompanyIdentifier(companyIdentifier, "ThresholdMSRFailRate"));
            }
            catch
            {
                return 20;
            }
        }
    }
}
