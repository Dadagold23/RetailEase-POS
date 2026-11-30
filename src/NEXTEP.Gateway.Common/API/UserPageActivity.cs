using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;

namespace NEXTEP.Gateway.Common.API
{
	public static class UserPageActivity
	{
		public static DataTable UpdateUserPageActivity(string folder, string page)
		{
			SqlConnection sqlConn = Database.GetMyNextepSqlConnection();
			DataSet ds = null;
			DataTable dt = null;
			
			// lets check to see if the session has a companyid
			try
			{
				if (HttpContext.Current.Session != null 
					&& HttpContext.Current.Session["CompanyId"] != null
					&& HttpContext.Current.Session["LocationId"] != null
					&& HttpContext.Current.Session["UserId"] != null)
				{
					SqlParameter[] prm = new SqlParameter[5];
					prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
					prm[0].Value = new Guid(HttpContext.Current.Session["CompanyId"].ToString());

					prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
					prm[1].Value = new Guid(HttpContext.Current.Session["LocationId"].ToString());

					prm[2] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
					prm[2].Value = new Guid(HttpContext.Current.Session["UserId"].ToString());

					prm[3] = new SqlParameter("@Folder", SqlDbType.VarChar);
					prm[3].Value = folder;

					prm[4] = new SqlParameter("@Page", SqlDbType.VarChar);
					prm[4].Value = page;

					ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "UserPageActivity_UpdateActivity", prm);

					if (ds != null && ds.Tables.Count > 0)
					{
						dt = ds.Tables[0];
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

			return dt;
		}

		public static void ClearUserPageActivity()
		{
			SqlConnection sqlConn = Database.GetMyNextepSqlConnection();
			try
			{
				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "UserPageActivity_ClearActivity");
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static void RemoveUserActivity(string UserId)
		{
			SqlConnection sqlConn = Database.GetMyNextepSqlConnection();
			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(UserId);

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "UserPageActivity_RemoveUserActivity", prm);
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static void RemoveUserActivity(Users user)
		{
			RemoveUserActivity(user.UserId);
		}

        public static List<UserPageActivityUsers> GetFolderActivity(string companyId, string locationId, string folder)
        {
            List<UserPageActivityUsers> affectedUsers = new List<UserPageActivityUsers>();

            SqlConnection sqlConn = Database.GetMyNextepSqlConnection();
            DataTable dt = null;

            // lets check to see if the session has a companyid
            try
            {
                if (companyId.Length > 0
                    && locationId.Length > 0
                    && folder.Length > 0)
                {
                    SqlCommand cmd = new SqlCommand("UserPageActivity_GetActivity", sqlConn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter[] prm = new SqlParameter[3];
                    prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                    prm[0].Value = new Guid(companyId);

                    prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                    prm[1].Value = new Guid(locationId);

                    prm[2] = new SqlParameter("@Folder", SqlDbType.VarChar);
                    prm[2].Value = folder;

                    cmd.Parameters.AddRange(prm);

                    dt = SqlHelper.ExecuteDataTable(sqlConn, cmd);

                    if (dt?.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            UserPageActivityUsers lu = new UserPageActivityUsers();

                            lu.Company = dr["Company"].ToString();
                            lu.UserName = dr["UserName"].ToString();
                            lu.UserEmail = dr["UserEmail"].ToString();

                            lu.UserId = new Guid(dr["UserId"].ToString());

                            if (!affectedUsers.Contains(lu))
                            {
                                affectedUsers.Add(lu);
                            }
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

            return affectedUsers;
        }
	}
}
