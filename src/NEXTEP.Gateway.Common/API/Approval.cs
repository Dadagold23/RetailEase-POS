using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API
{
    public class Approval
    {
        public enum ApprovalType
        {
            Location = 0
        }

        public enum ApprovalResult
        {
            Pending = 0,
            Approved = 1,
            Denied = 2, 
            Cancelled = 3 
        }

        /// <summary>
        /// Will send an email to a user to notify them that there is an approval request pending in mynextep that they can take action on
        /// </summary>
        public static void SendApprovalEmail(string userName, string firstName, string lastName)
        {
            try
            {
                string emailBody = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(Utilities.EmailTemplate.UserApprovalAlert);
                string emailSubject = Utilities.Messages.GetNotificationMessage("Approval_PendingApprovals_EmailSubject");

                /*
                emailBody = emailBody.Replace("UPDATEDUSER_FIRSTNAME", updatedUser.FirstName);
                emailBody = emailBody.Replace("UPDATEDUSER_LASTNAME", updatedUser.LastName);
                emailBody = emailBody.Replace("UPDATEDUSER_USERNAME", updatedUser.UserName);
                */

                emailBody = emailBody.Replace("FIRSTNAME", firstName);
                emailBody = emailBody.Replace("LASTNAME", lastName);
                emailBody = emailBody.Replace("USERNAME", userName);

                Utilities.Email.SendEmail(Utilities.Email.DefaultFromEmail, userName, emailSubject, emailBody);
            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        /// <summary>
        /// Will send an email if a new user is created with an unlisted email domain
        /// </summary>
        public static void SendUnknownDomainEmail(Users user, string newUserName, string newUserCompany, string approvers)
        {
            try
            {
                string emailBody = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(Utilities.EmailTemplate.UserEmailDomainConfirmation);
                string emailSubject = Utilities.Messages.GetNotificationMessage("Invalid_DomainApprovals_EmailSubject");

                emailBody = emailBody.Replace("FIRSTNAME", user.FirstName);
                emailBody = emailBody.Replace("LASTNAME", user.LastName);
                emailBody = emailBody.Replace("USERNAME", newUserName);
                emailBody = emailBody.Replace("COMPANYNAME", newUserCompany);
                emailBody = emailBody.Replace("APPROVEREMAIL", approvers);

                Utilities.Email.SendEmail(Utilities.Email.DefaultFromEmail, user.UserName, emailSubject, emailBody);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        /// <summary>
        /// returns all approval records for a given user.
        /// </summary>
        public static DataTable GetApprovalsForUser(Users user, ApprovalType? type, ApprovalResult? result)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(user.UserId);
                prm[1] = new SqlParameter("@ApprovalType", SqlDbType.Int);
                if (type != null)
                {
                    prm[1].Value = (int)type.Value;
                }
                prm[2] = new SqlParameter("@Result", SqlDbType.Int);
                if (result != null)
                {
                    prm[2].Value = (int)result.Value;
                }

                DataSet ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Approval_GetAllForUser", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// update (approve or deny) an approval. The passed in user must be an approval user
        /// </summary>
        public static void UpdateApproval(Guid approvalId, Users user, ApprovalResult result, string reason)
        {
            //TODO: should reason be required when denying an approval request? 
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@ApprovalId", SqlDbType.UniqueIdentifier);
                prm[0].Value = approvalId;
                prm[1] = new SqlParameter("@Result", SqlDbType.Int);
                prm[1].Value = (int)result;
                prm[2] = new SqlParameter("@ApprovingUserId", SqlDbType.UniqueIdentifier);
                prm[2].Value = new Guid(user.UserId);
                prm[3] = new SqlParameter("@Reason", SqlDbType.VarChar, 256);
                prm[3].Value = reason;

                DataSet ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Approval_Update", prm);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (result == ApprovalResult.Denied)
                    {
                        SendDenyEmail(user, ds.Tables[0].Rows[0]);
                    }
                    else if (result == ApprovalResult.Approved && Convert.ToBoolean(ds.Tables[0].Rows[0]["IsNew"]))
                    {
                        //if the user is in new mode then this is the first approval so send the welcome email and turn off the isnew flag
                        Users welcomUser = new Users(ds.Tables[0].Rows[0]["UserName"].ToString());
                        welcomUser.IsNew = false;
                        welcomUser.Save();
                        //send the welcome email on the first approval for a new user
                        Users.SendWelcomEmail(welcomUser);
                        welcomUser.Dispose();
                    }
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static bool IsCompanyDomainByApprovalId(Guid ApprovalId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@ApprovalId", SqlDbType.UniqueIdentifier);
                prm[0].Value = ApprovalId;

                DataSet ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetCompanyDomainByApprovalId", prm);

                if (Convert.ToInt16(ds.Tables[0].Rows[0]["DomainCount"]) > 0 && Convert.ToInt16(ds.Tables[0].Rows[0]["IsDomain"]) == 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataTable IsCompanyDomainByUserId(Guid UserId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[0].Value = UserId;

                DataSet ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetCompanyDomainByUserId", prm);

                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private static void SendDenyEmail(Users denyingUser, DataRow approvalRecord)
        {
            try
            {
                string emailBody = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(Utilities.EmailTemplate.LocationApprovalDenied);
                string emailSubject = Utilities.Messages.GetNotificationMessage("Approval_DeniedApproval_EmailSubject");

                emailBody = emailBody.Replace("UPDATEDUSER_FIRSTNAME", approvalRecord["FirstName"].ToString());
                emailBody = emailBody.Replace("UPDATEDUSER_LASTNAME", approvalRecord["LastName"].ToString());
                emailBody = emailBody.Replace("UPDATEDUSER_USERNAME", approvalRecord["UserName"].ToString());


                emailBody = emailBody.Replace("FIRSTNAME", denyingUser.FirstName);
                emailBody = emailBody.Replace("LASTNAME", denyingUser.LastName);
                emailBody = emailBody.Replace("USERNAME", denyingUser.UserName);


                emailBody = emailBody.Replace("REASON", approvalRecord["Reason"].ToString());

                if (approvalRecord["LocationId"] != DBNull.Value)
                {
                    Locations loc = Locations.GetLocation(approvalRecord["LocationId"].ToString());
                    emailBody = emailBody.Replace("LOCATION", loc.Name);
                    emailBody = emailBody.Replace("COMPANY", loc.Company.Name);

                    emailBody = emailBody.Replace("LOCATIONID", loc.LocationIdentifier);
                    emailBody = emailBody.Replace("COMPANYID", loc.Company.CompanyIdentifier);
                }

                Utilities.Email.SendEmail(Utilities.Email.DefaultFromEmail, ConfigurationManager.AppSettings["nextepAlertEmail"], emailSubject, emailBody);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }
    }
}
