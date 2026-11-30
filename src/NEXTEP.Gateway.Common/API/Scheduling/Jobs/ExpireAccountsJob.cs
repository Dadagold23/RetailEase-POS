using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.API.Scheduling.Schedulers;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.Scheduling.Jobs
{
    public class ExpireAccountsJob : ScheduleJob
    {
        public override ScheduleJobResult Execute(string connectionString, Scheduler scheduler)
        {
            ScheduleJobResult result = new ScheduleJobResult(ScheduleJobId, this.ScheduleJobResultId);
            // Subtract some hours so we don't expire accounts early. 
            // If account is set to expire on 1/15 and the job runs at 12:01am on 1/15, it shouldn't expire the accounts set to expire on 1/15
            // since those accounts should last through the end of the day.
            DateTime currentDate = DateTime.Now.AddHours(-12); 

            try
            {
                // Get all the companies
                // Check each company for any guests that have a local account to expire
                // Archive any accounts past the expiration date
                // Publish the guest account
                DataSet companies = Company.GetAllCompanies();
                Parallel.ForEach(companies.Tables[0].AsEnumerable(), (DataRow company) =>
                {
                   string companyCode = company["CompanyIdentifier"].ToString();
                   Logger.Publish(Log.LogLevel.Informational, "Starting to check for accounts to expire for company " + companyCode);
                    try
                    {
                        using (SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
                        {
                            int accountsPublished = 0;
                            try
                            {
                                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_GetForExpiring");

                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    foreach (DataRow dr in ds.Tables[0].Rows)
                                    {
                                        GuestAccount guestAccount = GuestAccount.GetById(companyCode, dr["GuestAccountId"].ToString(), 0, false, true, true, "", "");

                                        foreach (GuestAccountLocal guestAccountLocal in guestAccount.ChargeableLocalAccounts)
                                        {
                                            if (guestAccountLocal.ExpirationDate < currentDate)
                                            {
                                                guestAccountLocal.Status = StatusType.Archived;
                                                guestAccountLocal.ExpirationDate = null;
                                                guestAccountLocal.Save(companyCode, "This account was archived automatically due to set expiration date.");
                                            }
                                        }

                                        GuestAccountLocal.PublishAccount(guestAccount, null, companyCode);
                                        accountsPublished++;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Logger.Publish(ex);
                            }

                            Logger.Publish(Log.LogLevel.Informational, "Finished checking for accounts to expire for company " + companyCode + ". Published " + accountsPublished.ToString() + " accounts.");
                        }
                    }
                    catch(Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                });

                result.Result = ResultType.Success;
                result.ErrorMessage = "Success";
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                result.Result = ResultType.Failure;
                result.ErrorMessage = ex.Message;
            }
            return result;
        }
    }
}

