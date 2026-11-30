using Newtonsoft.Json;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Log;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace NEXTEP.Gateway.Web.SystemManagement
{
    public class CustomerNotification
    {
        public string CompanyId;
        public string Startdate;
        public string EndDate;
        public string Title;
        public string Text;
        public string NotificationType;
        public string NotificationTypeText;
        public string[] Revenuecenters;
        public bool Canclose;
        public bool Broadcast;
        public bool IsExpired;
        public int Index;

        private string ConvertStringArrayToCommaSeparatedString(string[] arrayToConvert)
        {
            if (arrayToConvert != null && arrayToConvert.Length > 0)
            {
                return string.Join(",", arrayToConvert);
            }
            else
            {
                return string.Empty;
            }
        }

        private List<CustomerNotification> GetCustomerNotificationsFromDataBase()
        {
            string connString = Database.GetMyNextepConnectionSring();
            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand command = new SqlCommand("dbo.CustomerNotification_Get"))
            {
                List<CustomerNotification> custNotificationList = new List<CustomerNotification>();
                try
                {
                    command.CommandType = CommandType.StoredProcedure;
                    custNotificationList = GetCustomerNotificationListFromDataTable(SqlHelper.ExecuteDataTable(conn, command));
                }
                catch (Exception ex)
                {
                    LogExceptionMessage(ex, "CustomerNotification.GetCustomerNotificationsFromDatabase() failed:");
                }
                finally
                {
                    if (conn.State == ConnectionState.Open)
                    {
                        conn.Close();
                    }

                }
                return custNotificationList;
            }
        }

        private List<CustomerNotification> GetCustomerNotificationListFromDataTable(DataTable dataTable)
        {
            List<CustomerNotification> notificationList = new List<CustomerNotification>();
            notificationList = (from row in dataTable.AsEnumerable()
                                select new CustomerNotification()
                                {
                                    Index = Convert.ToInt32(row["NotificationId"]),
                                    CompanyId = Convert.ToString(row["CompanyId"]),
                                    Startdate = Convert.ToDateTime(row["StartDate"]).ToString("g"),
                                    EndDate = Convert.ToDateTime(row["EndDate"]).ToString("g"),
                                    Title = Convert.ToString(row["Title"]),
                                    Text = Convert.ToString(row["NotificationText"]),
                                    NotificationType = Convert.ToString(row["NotificationType"]),
                                    NotificationTypeText = GetNotificationTypeText(Convert.ToString(row["NotificationType"])),
                                    Revenuecenters = Convert.ToString(row["RevenueCenters"]).Split(','),
                                    Canclose = bool.TryParse(Convert.ToString(row["CanClose"]), out Canclose) ? Canclose : false,
                                    Broadcast = bool.TryParse(Convert.ToString(row["BroadcastAll"]), out Broadcast) ? Broadcast : false,
                                    IsExpired = Convert.ToBoolean(Convert.ToString(row["IsExpired"]))
                                }).ToList();
            return notificationList;
        }

        private static string GetNotificationTypeText(string notificationType)
        {
            switch (notificationType)
            {
                case "info":
                    return "Info";

                case "warning":
                    return "Warning";

                case "error":
                    return "Critical Alert";
            }
            return "";
        }

        private static void LogExceptionMessage(Exception ex, string friendlyMessage)
        {
            Logger.Publish(LogLevel.Informational, friendlyMessage);
            Logger.Publish(LogLevel.Informational, $"{ex.Message}");
            Logger.Publish(LogLevel.Informational, $"{ex.StackTrace}");
        }

        private static DataTable FilterNotificationsForRevenueCenter(DataTable dt, string locationId, string companyId, bool isForDisplay = false)
        {
            DataTable filteredDataTable = new DataTable();
            filteredDataTable.Columns.Add("NotificationId", typeof(int));
            filteredDataTable.Columns.Add("CompanyId", typeof(string));
            filteredDataTable.Columns.Add("StartDate", typeof(DateTime));
            filteredDataTable.Columns.Add("Title", typeof(string));
            filteredDataTable.Columns.Add("NotificationText", typeof(string));
            filteredDataTable.Columns.Add("NotificationType", typeof(string));
            filteredDataTable.Columns.Add("RevenueCenters", typeof(string));
            filteredDataTable.Columns.Add("CanClose", typeof(bool));
            filteredDataTable.Columns.Add("BroadcastAll", typeof(bool));
            filteredDataTable.Columns.Add("IsExpired", typeof(bool));
            filteredDataTable.Columns.Add("EndDate", typeof(DateTime));
            foreach (DataRow dr in dt.Rows)
            {
                bool shouldAddNotification = IsNotificationValid(locationId, companyId, dr, isForDisplay);

                if (shouldAddNotification)
                {
                    filteredDataTable.Rows.Add(dr.ItemArray);
                }
            }

            return filteredDataTable;
        }

        private static bool IsNotificationValid(string locationId, string companyId, DataRow dr, bool isForDisplay)
        {
            if (isForDisplay && !IsNotificationActive(dr))
            {
                return false;
            }

            return true;
        }

        private static bool IsNotificationActive(DataRow dr)
        {
            return DateTime.Parse(Convert.ToString(dr["StartDate"])) <= DateTime.Now && DateTime.Parse(Convert.ToString(dr["EndDate"])) >= DateTime.Now;
        }

        public string SerializeNotificationListToJsonString(List<CustomerNotification> notificationList)
        {
            string returnObject = "[";
            foreach (CustomerNotification notification in notificationList)
            {
                returnObject += JsonConvert.SerializeObject(notification);
                if (notification != notificationList[notificationList.Count - 1])
                {
                    returnObject += ",";
                }
            }
            return returnObject += "]";
        }

        public virtual string GetNotificationData(string customerName, string locationId, string panelName, bool isTest)
        {
            if (panelName != "notifications")
            {
                return string.Empty;
            }
            DataTable customerNotificationTable = GetNotificationsForRevenueCenter(locationId, customerName);
            List<CustomerNotification> customerNotificationList = GetCustomerNotificationListFromDataTable(customerNotificationTable);
            return SerializeNotificationListToJsonString(customerNotificationList);
        }

        public string GetPastNotificationData(string customerName, string locationId, string panelName)
        {
            if (panelName != "notifications")
            {
                return string.Empty;
            }
            DataTable customerNotificationTable = GetPastNotificationsForRevenueCenter(locationId, customerName);
            List<CustomerNotification> customerNotificationList = GetCustomerNotificationListFromDataTable(customerNotificationTable);
            return SerializeNotificationListToJsonString(customerNotificationList);
        }

        public void SaveNotificationToDataBase(string companyId)
        {
            string connString = Database.GetMyNextepConnectionSring();
            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand command = new SqlCommand("dbo.CustomerNotification_Create"))
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[9];
                    prm[0] = new SqlParameter("@startDate", SqlDbType.DateTime);
                    prm[0].Value = DateTime.Parse(Startdate);
                    prm[1] = new SqlParameter("@title", SqlDbType.VarChar);
                    prm[1].Value = Title;
                    prm[2] = new SqlParameter("@text", SqlDbType.VarChar);
                    prm[2].Value = Text;
                    prm[3] = new SqlParameter("@type", SqlDbType.VarChar);
                    prm[3].Value = NotificationType;
                    prm[4] = new SqlParameter("@revenueCenters", SqlDbType.VarChar);
                    prm[4].Value = ConvertStringArrayToCommaSeparatedString(Revenuecenters);
                    prm[5] = new SqlParameter("@canClose", SqlDbType.Bit);
                    prm[5].Value = Canclose;
                    prm[6] = new SqlParameter("@broadcastAll", SqlDbType.Bit);
                    prm[6].Value = Broadcast;
                    prm[7] = new SqlParameter("@companyId", SqlDbType.VarChar);
                    prm[7].Value = companyId;
                    prm[8] = new SqlParameter("@endDate", SqlDbType.DateTime);
                    prm[8].Value = EndDate;
                    SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "dbo.CustomerNotification_Create", prm);
                }
                catch (Exception ex)
                {
                    LogExceptionMessage(ex, "CustomerNotification.SaveNotificationToDataBase() failed:");
                }
            }
        }

        public void UpdateCustomerNotification(string companyId)
        {
            string connString = Database.GetMyNextepConnectionSring();
            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand command = new SqlCommand("dbo.CustomerNotification_Update"))
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[10];
                    prm[0] = new SqlParameter("@startDate", SqlDbType.DateTime);
                    prm[0].Value = DateTime.Parse(Startdate);
                    prm[1] = new SqlParameter("@title", SqlDbType.VarChar);
                    prm[1].Value = Title;
                    prm[2] = new SqlParameter("@text", SqlDbType.VarChar);
                    prm[2].Value = Text;
                    prm[3] = new SqlParameter("@type", SqlDbType.VarChar);
                    prm[3].Value = NotificationType;
                    prm[4] = new SqlParameter("@revenueCenters", SqlDbType.VarChar);
                    prm[4].Value = ConvertStringArrayToCommaSeparatedString(Revenuecenters);
                    prm[5] = new SqlParameter("@canClose", SqlDbType.Bit);
                    prm[5].Value = Canclose;
                    prm[6] = new SqlParameter("@broadcastAll", SqlDbType.Bit);
                    prm[6].Value = Broadcast;
                    prm[7] = new SqlParameter("@notificationId", SqlDbType.Int);
                    prm[7].Value = Index;
                    prm[8] = new SqlParameter("@companyId", SqlDbType.VarChar);
                    prm[8].Value = companyId;
                    prm[9] = new SqlParameter("@endDate", SqlDbType.DateTime);
                    prm[9].Value = EndDate;
                    SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "dbo.CustomerNotification_Update", prm);
                }
                catch (Exception ex)
                {
                    LogExceptionMessage(ex, "CustomerNotification.UpdateCustomerNotification() failed:");
                }
            }
        }

        public static void ExpireCustomerNotification(string notificationIndex)
        {
            string connString = Database.GetMyNextepConnectionSring();
            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand command = new SqlCommand("dbo.CustomerNotification_ExpireNotification"))
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[2];
                    prm[0] = new SqlParameter("@notificationId", SqlDbType.Int);
                    prm[0].Value = int.Parse(notificationIndex);
                    prm[1] = new SqlParameter("@endDate", SqlDbType.DateTime);
                    prm[1].Value = DateTime.Now;
                    SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "dbo.CustomerNotification_ExpireNotification", prm);
                }
                catch (Exception ex)
                {
                    LogExceptionMessage(ex, "CustomerNotification.ExpireCustomerNotification() failed:");
                }
            }
        }

        public static void DeleteCustomerNotification(string notificationIndex)
        {
            string connString = Database.GetMyNextepConnectionSring();
            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand command = new SqlCommand("dbo.CustomerNotification_Delete"))
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@notificationId", SqlDbType.Int);
                    prm[0].Value = int.Parse(notificationIndex);
                    SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "dbo.CustomerNotification_Delete", prm);
                }
                catch (Exception ex)
                {
                    LogExceptionMessage(ex, "CustomerNotification.DeleteCustomerNotification() failed:");
                }
            }
        }

        public static DataTable GetNotificationsForRevenueCenter(string locationId, string companyId, bool isForDisplay = false)
        {
            string connString = Database.GetMyNextepConnectionSring();
            DataTable filteredNotificatoinDataTable = new DataTable();
            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand command = new SqlCommand("dbo.CustomerNotification_GetByCompanyAndLocation"))
            {
                try
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.VarChar, 50) { Value = companyId });
                    command.Parameters.Add(new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier) { Value = new Guid(locationId) });
                    command.Parameters.Add(new SqlParameter("@CurrentDate", SqlDbType.DateTime) { Value = DateTime.Now });
                    DataTable dt = SqlHelper.ExecuteDataTable(conn, command);
                    filteredNotificatoinDataTable = FilterNotificationsForRevenueCenter(dt, locationId, companyId, isForDisplay);
                }
                catch(Exception ex)
                {
                    LogExceptionMessage(ex, "CustomerNotification.GetNotificationsForRevenueCenter failed.");
                }
            }
            return filteredNotificatoinDataTable;
        }

        public static DataTable GetActiveNotificationsForRevenueCenter(string locationId, string companyId)
        {
            string connString = Database.GetMyNextepConnectionSring();
            DataTable result = new DataTable();
            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand command = new SqlCommand("dbo.CustomerNotification_GetActiveNotifications"))
            {
                try
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.VarChar, 50) { Value = companyId });
                    command.Parameters.Add(new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier) { Value = new Guid(locationId) });
                    command.Parameters.Add(new SqlParameter("@CurrentDate", SqlDbType.DateTime) { Value = DateTime.Now });
                    result = SqlHelper.ExecuteDataTable(conn, command);
                }
                catch (Exception ex)
                {
                    LogExceptionMessage(ex, "CustomerNotification.GetActiveNotificationsForRevenueCenter failed.");
                }
            }
            return result;
        }

        public static DataTable GetPastNotificationsForRevenueCenter(string locationId, string companyId)
        {
            string connString = Database.GetMyNextepConnectionSring();
            DataTable result = new DataTable();
            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand command = new SqlCommand("dbo.CustomerNotification_GetPastNotifications"))
            {
                try
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.VarChar, 50) { Value = companyId });
                    command.Parameters.Add(new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier) { Value = new Guid(locationId) });
                    command.Parameters.Add(new SqlParameter("@CurrentDate", SqlDbType.DateTime) { Value = DateTime.Now });
                    result = SqlHelper.ExecuteDataTable(conn, command);
                }
                catch (Exception ex)
                {
                    LogExceptionMessage(ex, "CustomerNotification.GetPastNotificationsForRevenueCenter failed.");
                }
            }
            return result;
        }
    }
}