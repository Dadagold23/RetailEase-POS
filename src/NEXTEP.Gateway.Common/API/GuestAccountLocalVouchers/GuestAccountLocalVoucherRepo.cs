using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace NEXTEP.Gateway.Common.API.GuestAccountLocalVouchers
{
	public class GuestAccountLocalVoucherRepo
	{
		private static void LogException(Exception ex)
		{
			Log.Logger.Publish(Log.LogLevel.Informational, $"Exception type: {ex.GetType().Name}; Message: {ex.Message}; Stack Trace: {ex.StackTrace}");
		}

		public virtual DataSet SearchForVouchers(string companyId, string acctNameEmailText, int? voucherTypeId, int status, string billingCode, DateTime start, DateTime end)
		{
			DataSet resultSet = null;
			try
			{
				using (SqlConnection conn = GuestAccount.GuestAccountController.GetDBConnection(companyId))
				using (SqlCommand command = new SqlCommand("GuestAccountLocalVouchers_Search", conn))
				{
					command.CommandType = CommandType.StoredProcedure;

					SqlParameter[] prm = new SqlParameter[6];

					prm[0] = new SqlParameter("@AcctEmailNameSearchText", SqlDbType.NVarChar, 150);
					if (!string.IsNullOrWhiteSpace(acctNameEmailText))
					{
						prm[0].Value = acctNameEmailText;
					}
					else
					{
						prm[0].Value = DBNull.Value;
					}

					prm[1] = new SqlParameter("@Status", SqlDbType.Int)
					{
						Value = status
					};

					prm[2] = new SqlParameter("@VoucherTypeId", SqlDbType.Int);
					if (voucherTypeId != null)
					{
						prm[2].Value = (int)voucherTypeId;
					}
					else
					{
						prm[2].Value = DBNull.Value;
					}

					prm[3] = new SqlParameter("@StartDate", SqlDbType.DateTime)
					{
						Value = start
					};

					prm[4] = new SqlParameter("@EndDate", SqlDbType.DateTime)
					{
						Value = end
					};

					prm[5] = new SqlParameter("@BillingCodes", SqlDbType.NVarChar, 50);
					if (!string.IsNullOrWhiteSpace(billingCode) && billingCode != "All Codes")
					{
						prm[5].Value = billingCode;
					}
					else
					{
						prm[5].Value = DBNull.Value;
					}

					resultSet = SqlHelper.ExecuteDataset(conn, command.CommandType, command.CommandText, prm);
				}
			}
			catch (Exception ex)
			{
				LogException(ex);
			}

			return resultSet;
		}

		public static List<GuestAccountLocalVoucher> GetVouchersByGuestAccountLocal(GuestAccountLocal guestAccountLocal, DateTime? tmDate, string locationId, string companyIdentifier, bool includeFuture = false)
		{
			return new GuestAccountLocalVoucherRepo().GetGuestAccountLocalVouchersByGuestAccountLocal(guestAccountLocal, tmDate, locationId, companyIdentifier, includeFuture);
		}

		public virtual List<GuestAccountLocalVoucher> GetGuestAccountLocalVouchersByGuestAccountLocal(GuestAccountLocal guestAccountLocal, DateTime? tmDate, string locationId, string companyIdentifier, bool includeFuture = false)
		{
			List<GuestAccountLocalVoucher> voucherList = new List<GuestAccountLocalVoucher>();
			try
			{
				using (SqlConnection conn = GuestAccount.GuestAccountController.GetDBConnection(companyIdentifier))
				using (SqlCommand command = new SqlCommand("GuestAccountLocalVoucher_GetActiveVouchers", conn))
				{
					command.CommandType = CommandType.StoredProcedure;

					SqlParameter[] prm = new SqlParameter[6];

					prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int)
					{
						Value = guestAccountLocal?.GuestAccountId
					};
					prm[1] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int)
					{
						Value = guestAccountLocal?.GuestAccountLocalId
					};
					prm[2] = new SqlParameter("@TMLookupTime", SqlDbType.DateTime)
					{
						Value = tmDate
					};
					prm[3] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier)
					{
						Value = (string.IsNullOrWhiteSpace(locationId) ? (object)DBNull.Value : new Guid(locationId))
					};
					prm[4] = new SqlParameter("@UseServerTime", SqlDbType.Bit)
					{
						Value = tmDate == null
					};
					prm[5] = new SqlParameter("@IncludeFuture", SqlDbType.Bit)
					{
						Value = includeFuture
					};

					DataSet ds = SqlHelper.ExecuteDataset(conn, command.CommandType, command.CommandText, prm);

					if(ds.Tables.Count > 0)
					{
						foreach(DataRow row in ds.Tables[0].Rows)
						{
							GuestAccountLocalVoucher voucher = new GuestAccountLocalVoucher
							{
								VoucherId = Convert.ToInt32(row["VoucherId"].ToString()),
								GuestAccountLocalId = Convert.ToInt32(row["GuestAccountLocalId"].ToString()),
								StartDate = Convert.ToDateTime(row["StartDate"].ToString()),
								ExpirationDate = Convert.ToDateTime(row["ExpirationDate"].ToString()),
								Value = Math.Round(Convert.ToDecimal(row["Value"].ToString()), 2),
								Status = (VoucherStatus)Enum.Parse(typeof(VoucherStatus), row["Status"].ToString()),
								ReasonCodeId = Convert.ToInt32(row["ReasonCodeId"].ToString()),
								Type = (VoucherType)Enum.Parse(typeof(VoucherType), row["VoucherType"].ToString())
							};
							if (row["ValidFromTime"] != DBNull.Value && row["ValidToTime"] != DBNull.Value)
							{
								voucher.ValidFromTime = TimeSpan.Parse(row["ValidFromTime"].ToString());
								voucher.ValidToTime = TimeSpan.Parse(row["ValidToTime"].ToString());
                            }
							voucherList.Add(voucher);
						}
					}
				}
			}
			catch (Exception ex)
			{
				LogException(ex);
			}

			return voucherList.OrderBy(x => x.ExpirationDate).ToList();
		}

		public virtual int GetLastAssignedAccountNumber(string companyId, int localTypeId, string accountPrefix)
		{
			int lastAccountNumber = -1;
			try
			{
				using (SqlConnection conn = GuestAccount.GuestAccountController.GetDBConnection(companyId))
				using (SqlCommand command = new SqlCommand("GuestAccountLocal_GetLastAssignedAnonAcctNumByType", conn))
				{
					command.CommandType = CommandType.StoredProcedure;

					SqlParameter[] prm = new SqlParameter[2];

					prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int)
					{
						Value = localTypeId
					};
					prm[1] = new SqlParameter("@AccountPrefix", SqlDbType.NVarChar, 10)
					{
						Value = accountPrefix
					};
					lastAccountNumber = Convert.ToInt32(SqlHelper.ExecuteScalar(conn, command.CommandType, command.CommandText, prm));
				}
			}
			catch (Exception ex)
			{
				LogException(ex);
			}

			return lastAccountNumber;
		}

		public static int SaveVoucherToDB(string companyCode, GuestAccountLocalVoucher guestAccount, int source)
		{
			SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
			int voucherId = 0;
			try
			{
				SqlParameter[] prm = new SqlParameter[15];
				prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
				prm[0].Value = guestAccount.GuestAccountLocalId;
				prm[1] = new SqlParameter("@StartDate", SqlDbType.DateTime);
				prm[1].Value = guestAccount.StartDate;
				prm[2] = new SqlParameter("@ExpirationDate", SqlDbType.DateTime);
				prm[2].Value = guestAccount.ExpirationDate;
				prm[3] = new SqlParameter("@ValidFromTime", SqlDbType.Time);
				prm[3].Value = guestAccount.ValidFromTime;
				prm[4] = new SqlParameter("@ValidToTime", SqlDbType.Time);
				prm[4].Value = guestAccount.ValidToTime;
				prm[5] = new SqlParameter("@VoucherType", SqlDbType.Int);
				prm[5].Value = guestAccount.Type;
				prm[6] = new SqlParameter("@Value", SqlDbType.Money);
				prm[6].Value = guestAccount.Value;
				prm[7] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
				prm[7].Value = Users.GetCurrentLoggedInUserId();
				prm[8] = new SqlParameter("@ReasonCodeId", SqlDbType.Int);
				prm[8].Value = guestAccount.ReasonCodeId;
				prm[9] = new SqlParameter("@Status", SqlDbType.Int);
				prm[9].Value = 0;
				prm[10] = new SqlParameter("@Notes", SqlDbType.VarChar, 4000);
				prm[10].Value = guestAccount.Notes;
				prm[11] = new SqlParameter("@Source", SqlDbType.Int);
				prm[11].Value = source;
				prm[12] = new SqlParameter("@GuestAccountLocalVoucherId", SqlDbType.Int);
				prm[12].Direction = ParameterDirection.Output;
				prm[13] = new SqlParameter("@EmailSubject", SqlDbType.VarChar, 100);
				prm[13].Value = guestAccount.EmailSubject;
				prm[14] = new SqlParameter("@EmailBody", SqlDbType.VarChar, 500);
				prm[14].Value = guestAccount.EmailBody;
				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalVoucher_Create", prm);
				voucherId = Convert.ToInt32(prm[12].Value);
			}
			catch (SqlException ex)
			{
				Logger.Publish(ex);
			}
			finally
			{
				sqlConn.Close();
			}

			return voucherId;
		}

		public class GuestAccountLocalVoucherRepoCallException : Exception { }

		public class GuestAccountLocalVoucherRepoDataException : Exception
		{
			public GuestAccountLocalVoucherRepoDataException(string message) : base(message) { }
		}
	}
}
