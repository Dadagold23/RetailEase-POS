using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Data;

namespace NEXTEP.Gateway.Common.API
{
	public class Notifications
	{
		private string _notificationId;
		private string _startDate;
		private string _endDate;
		private string _title;
		private string _text;
		private int _placement;
		private string _type;
		private string _companyid;
		private bool _dismissible;
        private string _messageId;
        private bool _broadcastToCompany;




        public string MessageId
        {
            get { return _messageId; }
            set { _messageId = value; }
        }

        public bool Dismissible { 
			get { return _dismissible; } 
			set { _dismissible = value; } 
		}

        public bool BroadcastToCompany
        {
            get { return _broadcastToCompany; }
            set { _broadcastToCompany = value; }
        }

        public string CompanyId
		{
			get { return _companyid; }
			set { _companyid = value; }
		}

		public string Type
		{
			get { return _type; }
			set { _type = value; }
		}

		public int Placement
		{
			get { return _placement; }
			set { _placement = value; }
		}

		public string Text
		{
			get { return _text; }
			set { _text = value; }
		}

		public string Title
		{
			get { return _title; }
			set { _title = value; }
		}

		public string EndDate
		{
			get { return _endDate; }
			set { _endDate = value; }
		}

		public string StartDate
		{
			get { return _startDate; }
			set { _startDate = value; }
		}



		public static DataSet GetTopNotifications(string ComapnyId)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds = null;

			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(ComapnyId);

				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Notifications_getTopNotifications", prm);
            }
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
			finally
			{
				sqlConn.Close();
			}

			return ds;
		}

		public static DataSet GetToastNotifications(string companyId)
		{
            if (string.IsNullOrWhiteSpace(companyId))
            {
                return null;
            }

			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds = null;

			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(companyId);

				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Notifications_getToastNotifications", prm);
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
			finally
			{
				sqlConn.Close();
			}

			return ds;
		}

		public static DataSet GetPastNotifications()
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds = null;

			try
			{
				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Notifications_getPastNotifications");
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
			finally
			{
				sqlConn.Close();
			}

			return ds;
		}

		public static DataSet GetCurrentAndFutureNotifications()
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds = null;

			try
			{
				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Notifications_getCurrentAndFutureNotifications");
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
			finally
			{
				sqlConn.Close();
			}

			return ds;
		}

		public static DataSet GetActiveNotifications()
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds = null;

			try
			{
				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Notifications_getActiveNotifications");
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
			finally
			{
				sqlConn.Close();
			}

			return ds;
		}

		public static DataSet GetFutureNotifications()
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds = null;

			try
			{
				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Notifications_getFutureNotifications");
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
			finally
			{
				sqlConn.Close();
			}

			return ds;
		}


		public static Notifications getNotification(Guid id)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds = null;

			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@NotificationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = id;

				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Notifications_getNotification", prm);

				return FillFromRow(ds.Tables[0].Rows[0]);
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return null;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		private static Notifications FillFromRow(DataRow row)
		{
			try
			{
				Notifications not = new Notifications();
				not._notificationId = row["NotificationId"].ToString();
				not._startDate = row["StartDate"].ToString();
				not._endDate = row["EndDate"].ToString();
				not._title = row["Title"].ToString();
				not._text = row["NotificationText"].ToString();
				not._placement = int.Parse(row["Placement"].ToString());
				not._type = row["Type"].ToString();
				not._companyid = row["CompanyId"].ToString();
				not._dismissible = bool.Parse(row["Dismissible"].ToString());
                not._messageId = row["MessageId"].ToString();
                bool.TryParse(row["BroadcastToCompany"].ToString(),out not._broadcastToCompany);
                return not;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return null;
			}
		}


		public static bool UpdateNotification(Notifications not,string userId)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SqlParameter[] prm = new SqlParameter[13];
				prm[0] = new SqlParameter("@NotificationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(not._notificationId);

				prm[1] = new SqlParameter("@StartDate", SqlDbType.DateTime);
				prm[1].Value = DateTime.Parse(not._startDate);

				prm[2] = new SqlParameter("@EndDate", SqlDbType.DateTime);
				prm[2].Value = DateTime.Parse(not._endDate);

				prm[3] = new SqlParameter("@Title", SqlDbType.VarChar);
				prm[3].Value = not._title;

				prm[4] = new SqlParameter("@Text", SqlDbType.VarChar);
				prm[4].Value = not._text;

				prm[5] = new SqlParameter("@Type", SqlDbType.VarChar);
				prm[5].Value = not._type;

				prm[6] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				if (string.IsNullOrEmpty(not._companyid))
				{
					prm[6].Value = DBNull.Value;
				}
				else
				{
					prm[6].Value = new Guid(not._companyid);
				}

				prm[7] = new SqlParameter("@Placement", SqlDbType.Int);
				prm[7].Value = not._placement;
				
				prm[8] = new SqlParameter("@Dismissible", SqlDbType.Bit);
				prm[8].Value = not._dismissible;

                prm[9] = new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier);
                if (string.IsNullOrEmpty(not._messageId))
                {
                    prm[9].Value = DBNull.Value;
                }
                else
                {
                    prm[9].Value = new Guid(not._messageId);
                }



                prm[10] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                if (string.IsNullOrEmpty(not._messageId))
                {
                    prm[10].Value = DBNull.Value;
                }
                else
                {
                    prm[10].Value = new Guid(userId);
                }

                prm[11] = new SqlParameter("@BroadcastToCompany", SqlDbType.Bit);
                prm[11].Value = not._broadcastToCompany;

                prm[12] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[12].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Notifications_UpdateNotification", prm);
				return true;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return false;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static bool SaveNewNotification(Notifications not, string userId)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SqlParameter[] prm = new SqlParameter[11];
				prm[0] = new SqlParameter("@StartDate", SqlDbType.DateTime);
				prm[0].Value = DateTime.Parse(not._startDate);

				prm[1] = new SqlParameter("@EndDate", SqlDbType.DateTime);
				prm[1].Value = DateTime.Parse(not._endDate);

				prm[2] = new SqlParameter("@Title", SqlDbType.VarChar);
				prm[2].Value = not._title;

				prm[3] = new SqlParameter("@Text", SqlDbType.VarChar);
				prm[3].Value = not._text;

				prm[4] = new SqlParameter("@Type", SqlDbType.VarChar);
				prm[4].Value = not._type;

				prm[5] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				if (string.IsNullOrEmpty(not._companyid))
				{
					prm[5].Value = DBNull.Value;
				}
				else
				{
					prm[5].Value = new Guid(not._companyid);
				}

				prm[6] = new SqlParameter("@Placement", SqlDbType.Int);
				prm[6].Value = not._placement;

				prm[7] = new SqlParameter("@Dismissible ", SqlDbType.Bit);
				prm[7].Value = not._dismissible;

                prm[8] = new SqlParameter("@UserId ", SqlDbType.VarChar);
                prm[8].Value = userId;

                prm[9] = new SqlParameter("@BroadcastToCompany", SqlDbType.Bit);
                prm[9].Value = not._broadcastToCompany;

                prm[10] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[10].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Notifications_SaveNewNotification", prm);
				return true;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return false;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static int GetActiveNotificationCount(string companyId)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(companyId);

				return (int)SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "Notifications_ActiveNotificationCount", prm);
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return 0;
			}
			finally
			{
				sqlConn.Close();
			}
		}
		
	}
}
