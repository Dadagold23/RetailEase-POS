using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class LocationSurvey
    {
        public Guid LocationId { get; set; }
        public Guid SurveyId { get; set; }
        public string SurveyName { get; set; }
        public bool IsEnabled { get; set; }
        public bool ActiveOnKiosk { get; set; }
        public bool ActiveOnOnline { get; set; }
        public bool ActiveOnMobile { get; set; }
        public string QuestionsForRatingXml { get; set; }
        public string QuestionsForFreeFormXml { get; set; }
        public DateTime SaveDate { get; set; }
        public Guid UserId { get; set; }

        public bool CreateLocationSurvey(string companyId)
        {
            var result = false;
            var sqlConn = Database.GetTransDBSqlConnection(companyId);
            try
            {
                var prm = new SqlParameter[11];
                prm[0] = new SqlParameter("@SurveyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = Guid.NewGuid();

                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = LocationId;

                prm[2] = new SqlParameter("@SurveyName", SqlDbType.VarChar, 100);
                prm[2].Value = SurveyName;

                prm[3] = new SqlParameter("@IsEnabled", SqlDbType.Bit);
                prm[3].Value = IsEnabled;

                prm[4] = new SqlParameter("@ActiveOnKiosk", SqlDbType.Bit);
                prm[4].Value = ActiveOnKiosk;

                prm[5] = new SqlParameter("@ActiveOnOnline", SqlDbType.Bit);
                prm[5].Value = ActiveOnOnline;

                prm[6] = new SqlParameter("@ActiveOnMobile", SqlDbType.Bit);
                prm[6].Value = ActiveOnMobile;

                prm[7] = new SqlParameter("@QuestionsForRatingXml", SqlDbType.Xml);
                prm[7].Value = QuestionsForRatingXml;

                prm[8] = new SqlParameter("@QuestionsForFreeFormXml", SqlDbType.Xml);
                prm[8].Value = QuestionsForFreeFormXml;

                prm[9] = new SqlParameter("@SaveDate", SqlDbType.DateTime);
                prm[9].Value = SaveDate;

                prm[10] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[10].Value = UserId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationSurveys_Create", prm);
                result = true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                result = false;
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public bool UpdateLocationSurvey(string companyId)
        {
            var result = false;
            var sqlConn = Database.GetTransDBSqlConnection(companyId);
            try
            {
                var prm = new SqlParameter[11];
                prm[0] = new SqlParameter("@SurveyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = SurveyId;

                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = LocationId;

                prm[2] = new SqlParameter("@SurveyName", SqlDbType.VarChar, 100);
                prm[2].Value = SurveyName;

                prm[3] = new SqlParameter("@IsEnabled", SqlDbType.Bit);
                prm[3].Value = IsEnabled;

                prm[4] = new SqlParameter("@ActiveOnKiosk", SqlDbType.Bit);
                prm[4].Value = ActiveOnKiosk;

                prm[5] = new SqlParameter("@ActiveOnOnline", SqlDbType.Bit);
                prm[5].Value = ActiveOnOnline;

                prm[6] = new SqlParameter("@ActiveOnMobile", SqlDbType.Bit);
                prm[6].Value = ActiveOnMobile;

                prm[7] = new SqlParameter("@QuestionsForRatingXml", SqlDbType.Xml);
                prm[7].Value = QuestionsForRatingXml;

                prm[8] = new SqlParameter("@QuestionsForFreeFormXml", SqlDbType.Xml);
                prm[8].Value = QuestionsForFreeFormXml;

                prm[9] = new SqlParameter("@SaveDate", SqlDbType.DateTime);
                prm[9].Value = SaveDate;

                prm[10] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[10].Value = UserId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationSurveys_Update", prm);
                result = true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                result = false;
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static List<LocationSurvey> GetLocationSurveysByLocation(string companyId, string locationId)
        {
            var result = new List<LocationSurvey>();
            var sqlConn = Database.GetTransDBSqlConnection(companyId);
            try
            {
                var prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);

                var ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationSurveys_GetByLocation", prm);

                if (ds.Tables.Count > 0)
                {
                    var dt = ds.Tables[0];
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            var locationSurvey = GetLocationSurveyFromDataRow(dr);
                            result.Add(locationSurvey);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static LocationSurvey GetLocationSurveyBySurveyId(string companyId, string surveyId)
        {
            var result = new LocationSurvey();
            var sqlConn = Database.GetTransDBSqlConnection(companyId);
            try
            {
                var prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@SurveyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(surveyId);

                var ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationSurveys_GetBySurveyId", prm);

                if (ds.Tables.Count > 0)
                {
                    var dt = ds.Tables[0];
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        var dr = dt.Rows[0];
                        result = GetLocationSurveyFromDataRow(dr);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static bool UpdateLocationSurveyStatus(string companyId, string userId, string surveyId, bool isEnabled)
        {
            var result = false;
            var sqlConn = Database.GetTransDBSqlConnection(companyId);
            try
            {
                var prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@SurveyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(surveyId);

                prm[1] = new SqlParameter("@IsEnabled", SqlDbType.Bit);
                prm[1].Value = isEnabled;

                prm[2] = new SqlParameter("@SaveDate", SqlDbType.DateTime);
                prm[2].Value = DateTime.UtcNow;

                prm[3] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = new Guid(userId);

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationSurveys_UpdateStatus", prm);
                result = true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                result = false;
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static bool DeleteLocationSurvey(string companyId, string surveyId)
        {
            var result = false;
            var sqlConn = Database.GetTransDBSqlConnection(companyId);
            try
            {
                var prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@SurveyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(surveyId);

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationSurveys_Delete", prm);
                result = true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                result = false;
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        private static LocationSurvey GetLocationSurveyFromDataRow(DataRow dr)
        {
            return new LocationSurvey
            {
                SurveyId = (Guid)dr["SurveyId"],
                LocationId = (Guid)dr["LocationId"],
                SurveyName = dr["SurveyName"].ToString(),
                IsEnabled = (bool)dr["IsEnabled"],
                ActiveOnKiosk = (bool)dr["ActiveOnKiosk"],
                ActiveOnOnline = (bool)dr["ActiveOnOnline"],
                ActiveOnMobile = (bool)dr["ActiveOnMobile"],
                QuestionsForRatingXml = dr["QuestionsForRatingXml"]?.ToString(),
                QuestionsForFreeFormXml = dr["QuestionsForFreeFormXml"]?.ToString(),
                SaveDate = (DateTime)dr["SaveDate"],
                UserId = (Guid)dr["UserId"],
            };
        }
    }
}
