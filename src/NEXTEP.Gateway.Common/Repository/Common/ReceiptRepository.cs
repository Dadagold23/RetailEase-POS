using System;
using System.Data;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using Dapper;
using NEXTEP.Gateway.Common.Repository.DataTransferObjects;

namespace NEXTEP.Gateway.Common.Repository.Common
{
    class ReceiptRepository
    {
        public static int InsertUrlShortenerData(NEXTEP.Gateway.Common.Access.UrlShorten.UrlShortenUsageType shortenType, Guid companyId, int referenceId, string referenceValue, Guid locationId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Usage", (int)shortenType);
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@LocationId", locationId);
            parameters.Add("@ReferenceId", referenceId);
            parameters.Add("@ReferenceValue", referenceValue);
            int urlKey = Database.QuerySingleMynextep<int>("InsertUrlShortenerData", parameters);
            return urlKey;
        }

        public static UrlDataDto GetUrlShortenerData(int urlId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UrlId", urlId);
            UrlDataDto urlData = new UrlDataDto();
            try
            {
                urlData = Database.QuerySingleMynextep<UrlDataDto>("GetUrlShortenerData", parameters);
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
            return urlData;
        }

        public static XmlDocument GetReceipt(string companyId, int orderIntId)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@OrderIntId", orderIntId);
                using (IDbConnection con = Database.GetTransDBSqlConnection(companyId))
                {
                    return Database.QuerySingle<XmlDocument>(con, "GetReceipt", parameters);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                return new XmlDocument();
            }
        }

        public static int InsertUrlShortenerTracking(int urlShortenerId, string iPAddress, string userAgent)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UrlShortenerId", urlShortenerId);
            parameters.Add("@IPAddress", iPAddress);
            parameters.Add("@UserAgent", userAgent);
            parameters.Add("@TimeStamp", DateTime.Now);
            int urlTrackingKey = Database.QuerySingleMynextep<int>("InsertUrlShortenerTracking", parameters);
            return urlTrackingKey;
        }
    }
}
