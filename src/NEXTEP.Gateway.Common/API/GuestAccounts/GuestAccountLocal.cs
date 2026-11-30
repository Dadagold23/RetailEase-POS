using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Xml;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Threading;
using System.Linq;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    [Serializable]
    public class GuestAccountLocal : IGuestAccountLocal
    {
        private Queue<GuestAccountLocalActivity> _pendingActivityQueue = new Queue<GuestAccountLocalActivity>();

        private static List<GuestAccountLocalActivityType> _activityTypesToCauseAutofunding = new List<GuestAccountLocalActivityType>()
            {
                GuestAccountLocalActivityType.AutoFundingEnabled,
                GuestAccountLocalActivityType.OrderCharge
            };

        public int GuestAccountId { get; set; }
        public int GuestAccountLocalId { get; set; }
        public string AccountNumber { get; set; }
        public string Pin { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int LocalTypeId { get; set; }
        public bool AutoFundEnabled { get; set; }
        public GuestAccountLocalUsageType UsageType { get; set; }
        public StatusType Status { get; set; }
        public bool IsPrimaryAccountType { get; set; }
        public bool IsSecondaryAccountType { get; set; }
		public bool RequireOptIn { get; set; }
		public bool OptedIn { get; set; }

        public List<GuestAccountLocalAttribute> Attributes { get; set; }
        public GuestAccountLocalAutoFunding AutoFundingData { get; set; }
        public Queue<GuestAccountLocalActivity> PendingImportActivityQueue
        {
            get
            {
                return _pendingActivityQueue;
            }
            set
            {
                _pendingActivityQueue = value;
            }
        }
        public bool NoDefaultLimit { get; set; }
        /// <summary>
        /// optional amount. this is amount is used differently depending on the usage type tied to the localtypeid
        /// For an inclining balance account, this amount is the max amount that can be charged
        /// </summary>
        public decimal? UsageAmount { get; set; }

        /// <summary>
        /// the default amount tied to the type (this is the default if the UsageAmount for the account itself is null)
        /// </summary>
        public decimal? TypeUsageAmount { get; set; }

        /// <summary>
        /// The name of the type. this comes from the GuestAccountLocalType table
        /// </summary>
        public string TypeName { get; set; }

        public List<GuestAccountLocalVoucher> Vouchers { get; set; }


        public GuestAccountLocal(DataRow dr)
        {
            GuestAccountLocalId = Convert.ToInt32(dr["GuestAccountLocalId"]);
            GuestAccountId = Convert.ToInt32(dr["GuestAccountId"]);

            if (dr["AccountNumber"] != DBNull.Value)
            {
                AccountNumber = dr["AccountNumber"].ToString();
            }
            if (dr["LocalTypeId"] != DBNull.Value)
            {
                LocalTypeId = Convert.ToInt32(dr["LocalTypeId"]);
            }
            if (dr["Pin"] != DBNull.Value)
            {
                Pin = dr["Pin"].ToString();
            }

            if (dr.Table.Columns.Contains("ExpirationDate") &&  dr["ExpirationDate"] != DBNull.Value)
            {
                ExpirationDate = Convert.ToDateTime(dr["ExpirationDate"]);
            }

            if (dr["UsageAmount"] != DBNull.Value)
            {
                UsageAmount = Convert.ToDecimal(dr["UsageAmount"]);
            }

            if (dr["TypeUsageAmount"] != DBNull.Value)
            {
                TypeUsageAmount = Convert.ToDecimal(dr["TypeUsageAmount"]);
            }

            if (dr["AutoFundEnabled"] != DBNull.Value)
            {
                AutoFundEnabled = Convert.ToBoolean(dr["AutoFundEnabled"]);
            }

            Status = (StatusType)Convert.ToInt32(dr["Status"]);
            UsageType = (GuestAccountLocalUsageType)Convert.ToInt32(dr["UsageType"]);
            TypeName = dr["TypeName"].ToString();

            if (dr.Table.Columns.Contains("NoDefaultLimit") && dr["NoDefaultLimit"] != DBNull.Value)
            {
                NoDefaultLimit = Convert.ToBoolean(dr["NoDefaultLimit"]);
            }
            else
            {
                NoDefaultLimit = false;
            }

            if (dr.Table.Columns.Contains("RequireOptIn") && dr["RequireOptIn"] != DBNull.Value)
			{
                RequireOptIn = Convert.ToBoolean(dr["RequireOptIn"]);
			}
            else
			{
                RequireOptIn = false;
			}

            if(dr.Table.Columns.Contains("OptedIn") && dr["OptedIn"] != DBNull.Value)
			{
                OptedIn = Convert.ToBoolean(dr["OptedIn"]);
			}
            else
			{
                OptedIn = false;
			}

            IsPrimaryAccountType = dr.Table.Columns.Contains("IsPrimaryType") && Convert.ToBoolean(dr["IsPrimaryType"]);
            IsSecondaryAccountType = dr.Table.Columns.Contains("IsSecondaryType") && Convert.ToBoolean(dr["IsSecondaryType"]);

        }

     
        public GuestAccountLocal() { }

        public static GuestAccountLocal GetbyAccountNumber(string customerId, string badgeNumber, int guestAccountLocalTypeId)
        {
            GuestAccountLocal result = null;
            using (SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(customerId))
            {
                DataSet ds = new DataSet();
                try
                {
                    SqlParameter[] prm = new SqlParameter[2];
                    prm[0] = new SqlParameter("@AccountNumber", SqlDbType.VarChar);
                    prm[0].Value = badgeNumber;

                    prm[1] = new SqlParameter("@GuestAccountLocalTypeId", SqlDbType.Int);
                    prm[1].Value = guestAccountLocalTypeId;

                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_GetbyAccountNumber", prm);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        result = new GuestAccountLocal(ds.Tables[0].Rows[0]);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return result;
        }

        public void ProcessImportActivityQueue()
        {
            while (PendingImportActivityQueue.Count > 0)
            {
                GuestAccountLocalActivity activityToProcess = PendingImportActivityQueue.Dequeue();
                try
                {
                    switch (activityToProcess.GuestAccountLocalActivityType)
                    {
                        case GuestAccountLocalActivityType.DecliningBalance_Reset:
                            GuestAccountLocalActivity.AddActivity(
                                activityToProcess.CompanyCode,
                                this.GuestAccountLocalId,
                                activityToProcess.GuestAccountLocalActivityType,
                                activityToProcess.Amount,
                                activityToProcess.Notes,
                                activityToProcess.ActivitySourceType,
                                activityToProcess.OrderTenderId,
                                activityToProcess.CreditCardLogId,
                                activityToProcess.GuestAccountLocalTypeLocationJobResultId,
                                activityToProcess.FromAutoFund
                                );
                            break;
                        case GuestAccountLocalActivityType.RewardsPointReset:
                            GuestAccountLocalActivity.AddActivity_RewardPointsReset(
                                activityToProcess.CompanyCode,
                                this.GuestAccountLocalId,
                                activityToProcess.GuestAccountLocalActivityType,
                                activityToProcess.Amount,
                                activityToProcess.Notes,
                                activityToProcess.ActivitySourceType,
                                activityToProcess.OrderTenderId,
                                activityToProcess.CreditCardLogId,
                                activityToProcess.GuestAccountLocalTypeLocationJobResultId,
                                activityToProcess.FromAutoFund
                                );
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Log.Logger.Publish(ex);
                }
            }
        }

        public bool UpdateAutoFunding(string companyCode, decimal threshold, decimal fundingAmount, int paymentMethod, bool enabled, string locationId, out bool isNew)
        {
            bool result = false;
            isNew = false;
            using (SqlConnection connection = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                using (SqlCommand command = new SqlCommand("GuestAccountLocal_UpdateAutoFunding", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@GuestAccountLocalId", SqlDbType.Int) { Value = GuestAccountLocalId });
                    command.Parameters.Add(new SqlParameter("@Threshold", SqlDbType.Money) { Value = threshold });
                    command.Parameters.Add(new SqlParameter("@FundingAmount", SqlDbType.Money) { Value = fundingAmount });
                    command.Parameters.Add(new SqlParameter("@PaymentMethodId", SqlDbType.Int) { Value = paymentMethod });
                    command.Parameters.Add(new SqlParameter("@Enabled", SqlDbType.Bit) { Value = enabled });
                    command.Parameters.Add(new SqlParameter("@LocationId", SqlDbType.VarChar) { Value = locationId });
                    command.Parameters.Add(new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier) { Value = Users.GetCurrentLoggedInUserId() });
                    command.Parameters.Add(new SqlParameter("@IsNew", SqlDbType.Bit) { Direction = ParameterDirection.Output });

                    try
                    {
                        if (connection.State == ConnectionState.Closed)
                        {
                            connection.Open();
                        }
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0) result = true;
                        isNew = (bool)command.Parameters["@IsNew"].Value;
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                    finally
                    {
                        connection.Close();
                    }

                    return result;
                }
            }
        }

        internal static DataSet PendingAutoFundingActivity(string companyCode, int? guestAccountLocalId)
        {
            DataSet ds = new DataSet();
            using (SqlConnection connection = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                try
                {
                    SqlParameter[] sqlParams = new SqlParameter[1];
                    sqlParams[0] = new SqlParameter();
                    sqlParams[0].ParameterName = "@GuestAccountLocalId";
                    sqlParams[0].IsNullable = true;
                    sqlParams[0].Value = guestAccountLocalId;
                    ds = SqlHelper.ExecuteDataset(connection, CommandType.StoredProcedure, "GuestAccountLocal_PendingAutoFundingActivities", sqlParams);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return ds;
        }

        public static decimal ReloadDecliningBalance(string locationId, int guestAccountLocalId, decimal amount, string creditCardLogId = "", string creditCardXml = "", string uniqueOrderItemId = "", int source = 2)
        {
            decimal result = 0;
            string companyCode = Locations.GetLocation(locationId).CompanyIdentifier;

            using (SqlConnection connection = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                using (SqlCommand command = new SqlCommand("GuestAccountLocal_ReloadDecliningBalance", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    Guid? creditCardLogIdCleaned = null;
                    if (!string.IsNullOrEmpty(creditCardLogId))
                    {
                        creditCardLogIdCleaned = new Guid(creditCardLogId);
                    }
                    Guid? uniqueOrderItemIdCleaned = null;
                    if (!string.IsNullOrEmpty(uniqueOrderItemId))
                    {
                        uniqueOrderItemIdCleaned = new Guid(uniqueOrderItemId);
                    }
                    command.Parameters.Add(new SqlParameter("@GuestAccountLocalId", SqlDbType.Int) { Value = guestAccountLocalId });
                    command.Parameters.Add(new SqlParameter("@Amount", SqlDbType.Money) { Value = amount });
                    command.Parameters.Add(new SqlParameter("@CreditCardLogId", SqlDbType.UniqueIdentifier) { Value = creditCardLogIdCleaned });
                    command.Parameters.Add(new SqlParameter("@CreditCardXml", SqlDbType.Xml) { Value = creditCardXml });
                    command.Parameters.Add(new SqlParameter("@UniqueOrderItemId", SqlDbType.UniqueIdentifier) { Value = uniqueOrderItemIdCleaned });
                    command.Parameters.Add(new SqlParameter("@Source", SqlDbType.Int) { Value = source });
                    command.Parameters.Add(new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier) { Value = Guid.Parse(locationId) });
                    SqlParameter output = new SqlParameter("@newBalance", SqlDbType.Money) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(output);

                    try
                    {
                        if (connection.State == ConnectionState.Closed)
                        {
                            connection.Open();
                        }
                        command.ExecuteNonQuery();
                        result = (decimal)command.Parameters["@newBalance"].Value;
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                    finally
                    {
                        connection.Close();
                    }

                    return result;
                }
            }
        }

        public bool AdjustRewardPoints(string locationId, decimal pointsToAdjust, string notes, Guid? userId)
        {
            bool result = false;
            string companyCode = Locations.GetLocation(locationId).CompanyIdentifier;

            using (SqlConnection connection = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                using (SqlCommand command = new SqlCommand("GuestAccountLocal_AdjustRewardPoints", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@GuestAccountLocalId", SqlDbType.Int) { Value = this.GuestAccountLocalId });
                    command.Parameters.Add(new SqlParameter("@RewardPoints", SqlDbType.Decimal) { Value = pointsToAdjust });
                    command.Parameters.Add(new SqlParameter("@Notes", SqlDbType.VarChar) { Value = notes });
                    command.Parameters.Add(new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId });

                    try
                    {
                        if (connection.State == ConnectionState.Closed)
                        {
                            connection.Open();
                        }
                        command.ExecuteNonQuery();
                        result = true;
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                    finally
                    {
                        connection.Close();
                    }

                    return result;
                }
            }
        }

        public bool RewardPointActivity(string companyCode, decimal pointsToAdjust, string notes, Guid? userId, GuestAccountLocalActivityType activity)
        {
            bool result = false;

            using (SqlConnection connection = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                using (SqlCommand command = new SqlCommand("GuestAccountLocal_RewardPointActivity", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@GuestAccountLocalId", SqlDbType.Int) { Value = this.GuestAccountLocalId });
                    command.Parameters.Add(new SqlParameter("@RewardPoints", SqlDbType.Decimal) { Value = pointsToAdjust });
                    command.Parameters.Add(new SqlParameter("@Notes", SqlDbType.VarChar) { Value = notes });
                    command.Parameters.Add(new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId });
                    command.Parameters.Add(new SqlParameter("@ActivityType", SqlDbType.Int) { Value = activity });

                    try
                    {
                        if (connection.State == ConnectionState.Closed)
                        {
                            connection.Open();
                        }
                        command.ExecuteNonQuery();
                        result = true;
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                    finally
                    {
                        connection.Close();
                    }

                    return result;
                }
            }
        }
        public bool HasActivityType(string companyCode, GuestAccountLocalActivityType activity)
        {
            bool result = false;

            using (SqlConnection connection = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                using (SqlCommand command = new SqlCommand("GuestAccountLocalActivity_HasActivtiyType", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@GuestAccountLocalId", SqlDbType.Int) { Value = this.GuestAccountLocalId });
                    command.Parameters.Add(new SqlParameter("@ActivityType", SqlDbType.Int) { Value = activity });
                    SqlParameter output = new SqlParameter("@HasActivity", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(output);
                    try
                    {
                        if (connection.State == ConnectionState.Closed)
                        {
                            connection.Open();
                        }
                        command.ExecuteNonQuery();
                        result = (bool)command.Parameters["@HasActivity"].Value;
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                    finally
                    {
                        connection.Close();
                    }

                    return result;
                }
            }
        }


        public static decimal RefundDecliningBalance(string locationId, int guestAccountLocalId, decimal amount)
        {
            decimal refundAmount = 0;
            string companyCode = Locations.GetLocation(locationId).CompanyIdentifier;

            using (SqlConnection connection = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                using (SqlCommand command = new SqlCommand("GuestAccountLocal_RefundDecliningBalance", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@GuestAccountLocalId", SqlDbType.Int) { Value = guestAccountLocalId });
                    command.Parameters.Add(new SqlParameter("@Amount", SqlDbType.Money) { Value = amount });
                    SqlParameter output = new SqlParameter("@refundAmount", SqlDbType.Money) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(output);

                    try
                    {
                        if (connection.State == ConnectionState.Closed)
                        {
                            connection.Open();
                        }
                        command.ExecuteNonQuery();
                        refundAmount = (decimal)command.Parameters["@refundAmount"].Value;
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                    finally
                    {
                        connection.Close();
                    }

                    return refundAmount;
                }
            }
        }

        public GuestAccountLocal(int guestAccountId)
        {
            GuestAccountId = guestAccountId;
            IsPrimaryAccountType = false;
            IsSecondaryAccountType = false;
        }

        public void Save(string companyCode, string activityNote = null)
        {
            if (GuestAccountLocalId <= 0)
            {
                Insert(companyCode);
                if (IsPrimaryAccountType)
                {
                    CreateLinkedSecondaryAccounts(companyCode);
                }
            }
            else
            {
                CheckIfAutoFundingWasDisabled(companyCode);

                if (IsPrimaryAccountType)
                {
                    UpdateLinkedSecondaryAccounts(companyCode);
                }
                Update(companyCode, activityNote);

                if (!AutoFundEnabled)
                {
                    CancelPendingAutoFundingActivities(companyCode);
                }
            }

            if (Attributes != null)
            {
                ApplyAttributes(companyCode);
            }
        }

        private void CreateLinkedSecondaryAccounts(string companyCode)
        {
            GuestAccountLocalType localType = GuestAccountLocalType.GetById(companyCode, LocalTypeId);
            List<LinkedSecondaryLocalType> secondaryLocalTypes = localType.GetLinkedSecondaryLocalTypes(companyCode, LocalTypeId);
            foreach (LinkedSecondaryLocalType secondaryType in secondaryLocalTypes)
            {
                GuestAccountLocalType secondaryGuestAccountLocalType = GuestAccountLocalType.GetById(companyCode, secondaryType.LocalTypeId);
                GuestAccountLocal secondaryAccount = new GuestAccountLocal(GuestAccountId)
                {
                    Pin = Pin,
                    AccountNumber = AccountNumber,
                    LocalTypeId = secondaryType.LocalTypeId,
                    Status = Status,
                    IsPrimaryAccountType = false,
                    IsSecondaryAccountType = true,
                    AutoFundEnabled = false,
                    Attributes = Attributes,
                    UsageAmount = UsageAmount,
                    TypeUsageAmount = TypeUsageAmount,
                    TypeName = secondaryType.Name,
                    ExpirationDate = ExpirationDate,
                    NoDefaultLimit = secondaryGuestAccountLocalType.NoDefaultLimit                    
                };
                secondaryAccount.Save(companyCode);
            }
        }
        private void UpdateLinkedSecondaryAccounts(string companyCode)
        {
            List<GuestAccountLocal> linkedAccounts = GetLinkedSecondaryAccounts(companyCode, GetById(companyCode, GuestAccountLocalId));
            foreach (GuestAccountLocal gal in linkedAccounts)
            {
                gal.Pin = Pin;
                gal.AccountNumber = AccountNumber;
                gal.Status = Status;
                gal.IsPrimaryAccountType = false;
                gal.IsSecondaryAccountType = true;
                gal.AutoFundEnabled = false;
                gal.Attributes = Attributes;
                gal.UsageAmount = UsageAmount;
                gal.TypeUsageAmount = TypeUsageAmount;
                gal.Save(companyCode);
                gal.ExpirationDate = ExpirationDate;
            }
        }

        private void CheckIfAutoFundingWasDisabled(string companyCode)
        {
            try
            {
                GuestAccountLocalAutoFunding previousAutoFundingSettings = this.GetAutoFundingData(companyCode);

                if (previousAutoFundingSettings.Enabled && !this.AutoFundEnabled)
                {
                    GuestAccountLocalActivity.AddActivity(
                        companyCode,
                        this.GuestAccountLocalId,
                        GuestAccountLocalActivityType.AutoFundingDisabled,
                        null,
                        "AutoFunding Disabled through myNEXTEP",
                        ActivitySourceType.UserInterface,
                        null,
                        null);

                    GuestAccount ga = GuestAccount.GetById(companyCode, GuestAccountId.ToString(), 0, false, false, false, null, null);

                    GuestAccountLocalAutoFunding.SendDisabledEmail(this, ga, DateTime.Now);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }
        private void CancelPendingAutoFundingActivities(string companyCode)
        {
            DataSet autoFundingData = PendingAutoFundingActivity(companyCode, GuestAccountLocalId);

            if (autoFundingData.Tables.Count > 0 && autoFundingData.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in autoFundingData.Tables[0].Rows)
                {
                    GuestAccountLocalAutoFundingActivity activityToCancel = new GuestAccountLocalAutoFundingActivity(dr);
                    activityToCancel.Cancel(companyCode, activityToCancel.GuestAccountLocalAutoFundingActivityId.Value);
                }
            }
        }
        private void ApplyAttributes(string companyCode)
        {
            foreach (GuestAccountLocalAttribute attribute in this.Attributes)
            {
                GuestAccountLocalAttribute.Save(attribute, companyCode, GuestAccountLocalId);
            }
        }

        public static List<GuestAccountLocal> GetLinkedSecondaryAccounts(string companyCode, GuestAccountLocal primaryAccount)
        {
            List<GuestAccountLocal> linkedAccounts = new List<GuestAccountLocal>();
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@PrimaryGuesAccotuntLocalId", SqlDbType.Int);
                prm[1] = new SqlParameter("@AccountNumber", SqlDbType.NVarChar, 50);
                prm[2] = new SqlParameter("@GuestAccountId", SqlDbType.Int);

                prm[0].Value = primaryAccount.GuestAccountLocalId;
                prm[1].Value = primaryAccount.AccountNumber;
                prm[2].Value = primaryAccount.GuestAccountId;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_GetLinkedSecondaryAccounts", prm);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        GuestAccountLocal linkedAccount = new GuestAccountLocal(row)
                        {
                            IsSecondaryAccountType = true
                        };
                        linkedAccounts.Add(linkedAccount);
                    }
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return linkedAccounts;
        }

        private void Insert(string companyCode)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[11];
                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[1] = new SqlParameter("@AccountNumber", SqlDbType.VarChar, 50);
                prm[2] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[3] = new SqlParameter("@Pin", SqlDbType.VarChar, 50);
                prm[4] = new SqlParameter("@Status", SqlDbType.Int);
                prm[5] = new SqlParameter("@UsageAmount", SqlDbType.Money);
                prm[6] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[7] = new SqlParameter("@IsALinkedAccount", SqlDbType.Bit);
                prm[8] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int); //added output value to retrieve the newly added PK.  This will allow the necessary attributes to be added immediately.
                prm[9] = new SqlParameter("@NoDefaultLimit", SqlDbType.Bit);
                prm[10] = new SqlParameter("@ExpirationDate", SqlDbType.DateTime);
                prm[0].Value = GuestAccountId;
                prm[1].Value = AccountNumber;
                prm[2].Value = LocalTypeId;
                prm[3].Value = Pin;
                prm[4].Value = Status;
                if (UsageAmount != null)
                {
                    prm[5].Value = UsageAmount;
                }
                prm[6].Value = Users.GetCurrentLoggedInUserId();
                prm[7].Value = IsSecondaryAccountType;
                prm[8].Direction = ParameterDirection.Output;
                prm[9].Value = NoDefaultLimit;
                if (ExpirationDate != null)
                {
                    prm[10].Value = ExpirationDate;
                }

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_Create", prm);

                GuestAccountLocalId = Convert.ToInt32(prm[8].Value);
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("UNIQUE KEY"))
                {
                    throw new Common.Exceptions.BusinessRuleException("Account Numbers must be unique by type");
                }
                else if (ex.Message.Contains("This account number is already in use by another active account of the same type."))
                {
                    throw new Common.Exceptions.BusinessRuleException("Account Numbers must be unique by type");
                }
                else
                {
                    throw;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }
        private void Update(string companyCode, string activityNote = null)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[11];
                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[1] = new SqlParameter("@AccountNumber", SqlDbType.VarChar, 50);
                prm[2] = new SqlParameter("@Pin", SqlDbType.VarChar, 50);
                prm[3] = new SqlParameter("@Status", SqlDbType.Int);
                prm[4] = new SqlParameter("@UsageAmount", SqlDbType.Money);
                prm[5] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[6] = new SqlParameter("@AutoFundEnabled", SqlDbType.Bit);
                prm[7] = new SqlParameter("@IsALinkedAccount", SqlDbType.Bit);
                prm[8] = new SqlParameter("@NoDefaultLimit", SqlDbType.Bit);
                prm[9] = new SqlParameter("@ExpirationDate", SqlDbType.DateTime);
                prm[10] = new SqlParameter("@ActivityNote", SqlDbType.VarChar, 512);

                prm[0].Value = GuestAccountLocalId;
                prm[1].Value = AccountNumber;
                prm[2].Value = Pin;
                prm[3].Value = Status;
                if (UsageAmount != null)
                {
                    prm[4].Value = UsageAmount;
                }
                prm[5].Value = Users.GetCurrentLoggedInUserId();
                prm[6].Value = AutoFundEnabled;
                prm[7].Value = IsSecondaryAccountType;
                prm[8].Value = NoDefaultLimit;
                if (ExpirationDate != null)
                {
                    prm[9].Value = ExpirationDate;
                }
                if (activityNote != null)
                {
                    prm[10].Value = activityNote;
                }

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_Update", prm);
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("UNIQUE KEY"))
                {
                    throw new Common.Exceptions.BusinessRuleException("Account Numbers must be unique by  type");
                }
                if (ex.Message.Contains("This account number is already in use by another active account of the same type."))
                {
                    throw new Common.Exceptions.BusinessRuleException("Account Numbers must be unique by  type");
                }
                else
                {
                    throw;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }


        /// <summary>
        /// remove a GuestACcountLocal record... will archive if data is tied to it
        /// </summary>
        public static void Delete(string companyCode, int guestAccountLocalId)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_Delete", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public virtual GuestAccountLocal CallGetById(string companyCode, int guestAccountLocalId)
        {
            return GetById(companyCode, guestAccountLocalId);
        }

        public static GuestAccountLocal GetById(string companyCode, int guestAccountLocalId)
        {
            GuestAccountLocal result = null;
            using (SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                DataSet ds = new DataSet();
                try
                {
                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                    prm[0].Value = guestAccountLocalId;

                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_Get", prm);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        result = new GuestAccountLocal(ds.Tables[0].Rows[0]);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return result;
        }

        public virtual GuestAccountLocal CallGetByAccountTypeAndPhone(string companyCode, int localTypeId, string phone)
        {
            return GetByAccountTypeAndPhone(companyCode, localTypeId, phone);
        }

        public static GuestAccountLocal GetByAccountTypeAndPhone(string companyCode, int localTypeId, string phone)
        {
            GuestAccountLocal result = null;
            using (SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                DataSet ds = new DataSet();
                try
                {
                    SqlParameter[] prm = new SqlParameter[2];
                    prm[0] = new SqlParameter("@GuestAccountLocalTypeIdId", SqlDbType.Int);
                    prm[0].Value = localTypeId;
                    prm[1] = new SqlParameter("@Phone", SqlDbType.VarChar, 12);
                    prm[1].Value = phone;

                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_GetByTypeAndPhone", prm);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        result = new GuestAccountLocal(ds.Tables[0].Rows[0]);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return result;
        }

        public GuestAccountLocalAutoFunding GetAutoFundingData(string companyCode)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = this.GuestAccountLocalId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalAutoFunding_Get", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            if (ds.Tables[0].Rows.Count > 0)
            {
                return new GuestAccountLocalAutoFunding(ds.Tables[0].Rows[0]);
            }
            else
            {
                return new GuestAccountLocalAutoFunding(this.GuestAccountLocalId);
            }
        }

        public virtual string CallGetOriginatingPhone(string companyCode, int guestAccountLocalId)
        {
            return GetOriginatingPhone(companyCode, guestAccountLocalId);
        }

        public static string GetOriginatingPhone(string companyCode, int guestAccountLocalId)
        {
            string origPhone = string.Empty;
            using (SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                DataSet ds = new DataSet();
                try
                {
                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                    prm[0].Value = guestAccountLocalId;

                    object val = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_GetOriginatingPhone", prm);

                    if (val != null && val != DBNull.Value)
                    {
                        origPhone = val.ToString();
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return origPhone;
        }

        public static void UpdateOriginatingPhone(string companyCode, int guestAccountLocalId, string originatingPhone)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;
                prm[1] = new SqlParameter("@Phone", SqlDbType.VarChar);
                prm[1].Value = originatingPhone;
                prm[2] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[2].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_UpdateOriginatingPhone", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public struct UsagesValues
        {
            public decimal? TotalUsage;
            public decimal? DailyUsage;
        }

        public UsagesValues CallGetCurrentIncliningBalanceUsage(string companyCode, int guestAccountLocalId, DateTime? forDate)
        {
            return GetCurrentIncliningBalanceUsage(companyCode, guestAccountLocalId, forDate);
        }

        /// <summary>
        /// returns the current running inclining balance for this chargeable local account. 
        /// The local account should be tied to a LocalType whose usage is "Inclining Balance"
        /// </summary>
        public static UsagesValues GetCurrentIncliningBalanceUsage(string companyCode, int guestAccountLocalId, DateTime? forDate, bool returnBalance = false)
        {
            UsagesValues usageValues = new UsagesValues();
            GuestAccountLocal gal = GuestAccountLocal.GetById(companyCode, guestAccountLocalId);
            // current balance is the sum of all charges 
            // against the account since the account was opened or since the last full credit, 
            // minus any partial credit made to the account. 
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;

                prm[1] = new SqlParameter("@ForDate", SqlDbType.DateTime);
                if (forDate != null)
                {
                    prm[1].Value = forDate.Value.Date;
                }

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_GetCurrentIncliningBalance", prm);

                DataRow dr = ds.Tables[0].Rows[0];
                if (dr["Balance"] != DBNull.Value)
                {
                    if (gal.NoDefaultLimit && !returnBalance)
                    {
                        usageValues.TotalUsage = null;
                    }
                    else
                    {
                        usageValues.TotalUsage = Convert.ToDecimal(dr["Balance"]);

                    }
                }
                if (dr["DailyBalance"] != DBNull.Value)
                {
                    usageValues.DailyUsage = Convert.ToDecimal(dr["DailyBalance"]);
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return usageValues;
        }

        public virtual decimal CallGetCurrentDecliningBalanceUsage(string companyCode, int guestAccountLocalId)
        {
            return GetCurrentDecliningBalanceUsage(companyCode, guestAccountLocalId);
        }

        public static decimal GetCurrentDecliningBalanceUsage(string companyCode, int guestAccountLocalId)
        {
            // current balance is the sum of all charges
            // against the account since the account was opened or since the last full credit,
            // minus any partial credit made to the account.
            decimal ret = 0m;

            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;

                object val = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_GetCurrentDecliningBalance", prm);
                if (val != null && val != DBNull.Value)
                {
                    ret = Convert.ToDecimal(val);
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return ret;
        }

        public int CallGetCurrentTransactionCount(string companyCode, int guestAccountLocalId, DateTime? forDate)
        {
            return GetCurrentTransactionCount(companyCode, guestAccountLocalId, forDate);
        }

        /// <summary>
        /// returns the current running inclining balance for this chargeable local account. 
        /// The local account should be tied to a LocalType whose usage is "Inclining Balance"
        /// </summary>
        public static int GetCurrentTransactionCount(string companyCode, int guestAccountLocalId, DateTime? forDate)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;

                prm[1] = new SqlParameter("@ForDate", SqlDbType.DateTime);
                prm[1].Value = forDate.Value.Date;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_GetCurrentTransactionCount", prm);

                DataRow dr = ds.Tables[0].Rows[0];
                if (dr["TransactionCount"] != DBNull.Value)
                {
                    return (int)dr["TransactionCount"];
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return 0;
        }

        /// <summary>
        /// returns all chargeable local accounts for a given guest account
        /// </summary>
        public static DataTable SearchForChargeableLocalAccountsForGuest(string companyCode, int guestAccountId, bool includeArchived)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = guestAccountId;

                prm[1] = new SqlParameter("@IncludeArchived", SqlDbType.Bit);
                prm[1].Value = includeArchived;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_SearchByGuest", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// returns all chargeable local accounts for a given location in a format ready to be published
        /// </summary>
        public static DataTable SearchForChargeableLocalAccountsByLocation(string companyCode, string locationId)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_SearchByLocation", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }

        #region Account Xml publishing

        /// <summary>
        /// publishes down any change house account data 
        /// </summary>
        public static void PublishAccount(GuestAccount guestAccount, string locationId, string companyCode, bool publishAllVouchers = true)
        {
            try
            {
                string guestAccountString = (guestAccount == null) ? "NULL" : guestAccount.GuestAccountId.ToString();
                Logger.Publish(Log.LogLevel.Informational, $"publishing guestaccount data for guest: { guestAccountString }, Location: { locationId }, company: { companyCode }");

                StringBuilder sb = new StringBuilder();
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                XmlWriter writer = XmlWriter.Create(sb, settings);

                List<String> locationsToUpdate = new List<string>();

                writer.WriteStartElement("SAVEACCOUNTS");
                if (guestAccount == null)
                {
                    writer.WriteAttributeString("updateall", "true");
                }
                WriteAccountsXml(writer, companyCode, guestAccount, locationId, locationsToUpdate);
                writer.WriteEndElement();
                writer.Close();

                System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                doc.LoadXml(sb.ToString());

                Dictionary<string, GuestAccountLocalType> localTypeCache = new Dictionary<string, GuestAccountLocalType>();

                foreach (string locId in locationsToUpdate)
                {
                    bool sendVouchers = false;

                    //send to the TM for each location affected. 
                    //foreach account in the xml, check if the location has price levels for that account's type. if it does inject it for each location sending to else clear it
                    Locations loc = Locations.GetLocation(locId);
                    doc.DocumentElement.SetAttribute("locationid", loc.LocationIdentifier);

                    //find all of the unique CA elements to get the unique types to also add to the XML
                    XmlNodeList caList = doc.DocumentElement.SelectNodes("./ACCOUNTS/A/CA");
                    foreach (XmlElement caXml in caList)
                    {
                        string typeId = caXml.GetAttribute("type");
                        if (!localTypeCache.ContainsKey(typeId))
                        {
                            GuestAccountLocalType localType = GuestAccountLocalType.GetById(companyCode, int.Parse(typeId));
                            if (localType != null)
                            {
                                localTypeCache.Add(typeId, localType);
                            }
                        }
                    }

                    XmlElement accountsXml = (XmlElement)doc.DocumentElement.SelectSingleNode("./ACCOUNTS");
                    XmlElement typesXml = (XmlElement)accountsXml.SelectSingleNode("./TYPES");
                    if (typesXml != null)
                    {
                        typesXml.ParentNode.RemoveChild(typesXml);
                    }

                    typesXml = doc.CreateElement("TYPES");
                    accountsXml.AppendChild(typesXml);

                    //inject all of the local types at the top of this file
                    foreach (GuestAccountLocalType localType in localTypeCache.Values)
                    {
                        XmlElement typeXml = (XmlElement)typesXml.SelectSingleNode($"./TYPE[@id = '[{ localType.LocalTypeId.ToString() }']");
                        if (typeXml != null)
                        {
                            typeXml.ParentNode.RemoveChild(typeXml);
                        }

                        typeXml = doc.CreateElement("TYPE");
                        typeXml.SetAttribute("id", localType.LocalTypeId.ToString());
                        typeXml.SetAttribute("name", localType.Name);
                        typeXml.SetAttribute("usage", ((int)localType.UsageType).ToString());
                        typeXml.SetAttribute("signonbonus", localType.SignOnBonus.ToString());
                        typeXml.SetAttribute("nodefaultlimit", localType.NoDefaultLimit.ToString());

                        if (localType.DailyTransactionLimit != null)
                        {
                            typeXml.SetAttribute("tl", localType.DailyTransactionLimit.Value.ToString());
                        }

                        if (localType.UsageAmount != null)
                        {
                            typeXml.SetAttribute("amount", localType.UsageAmount.Value.ToString("0.00"));
                        }

                        if (localType.DailyUsageAmount != null)
                        {
                            typeXml.SetAttribute("dailyamount", localType.DailyUsageAmount.Value.ToString("0.00"));
                        }

                        if (localType.GuestAccountLocalTypeGroupId != null)
                        {
                            typeXml.SetAttribute("group", localType.GuestAccountLocalTypeGroupId.Value.ToString());
                        }

                        //Look and see if the locaion has a voucher type. 
                        if(localType.UsageType == GuestAccountLocalUsageType.Voucher)
                        {
                            sendVouchers = true;
                        }

                        Dictionary<string, string> locations = localType.GetLocationAndPriceLevels(companyCode);
                        if (locations.ContainsKey(locId.ToUpper()))
                        {
                            typeXml.SetAttribute("pricelevel", locations[(locId.ToUpper())]);
                        }

                        string discountId = localType.GetLocationAndDiscount(companyCode, loc.LocationIdentifier);
                        typeXml.SetAttribute("discountId", discountId);

                        // check if local type location has a daily balance override
                        if (localType.UsageType == GuestAccountLocalUsageType.IncliningBalance)
                        {
                            decimal? incliningDailyBalanceOverride = localType.GetLocationAndIncliningDailyBalanceOverride(companyCode, loc.LocationIdentifier);
                            if (incliningDailyBalanceOverride.HasValue)
                            {
                                typeXml.SetAttribute("dailyamount", incliningDailyBalanceOverride.Value.ToString("0.00"));
                            }
                        }

                        if (localType.RewardsProgramId != null)
                        {
                            typeXml.SetAttribute("rewardsprogramid", localType.RewardsProgramId.Value.ToString());
                            if (localType.RewardsProgramSettings != null)
                            {
                                typeXml.InnerXml = localType.RewardsProgramSettings.ToString();
                            }
                        }

                        typeXml.InnerXml += PublishReasonCodesFromGuestAccountLocal(companyCode, localType);

                        typesXml.AppendChild(typeXml);
                    }
                    NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(loc.CompanyIdentifier, loc.LocationIdentifier, doc.DocumentElement);

                    //Only publish vouchers if at least 1 type for that location was a voucher type. 
                    if (sendVouchers && publishAllVouchers)
                    {
                        GuestAccountLocalVoucher.PublishVouchers(null, loc.LocationId, loc.CompanyIdentifier);
                    }
                }

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private static string PublishReasonCodesFromGuestAccountLocal(string companyCode, GuestAccountLocalType localType)
        {
            StringBuilder reasonCodeSB = new StringBuilder();
            XmlWriterSettings reasonCodeSettings = new XmlWriterSettings();
            reasonCodeSettings.OmitXmlDeclaration = true;
            reasonCodeSettings.ConformanceLevel = ConformanceLevel.Fragment;
            XmlWriter reasonCodeWriter = XmlWriter.Create(reasonCodeSB, reasonCodeSettings);

            reasonCodeWriter = WriteLocalTypeReasonCodes(localType.GetLocalTypeReasonCodes(companyCode, localType.LocalTypeId), reasonCodeWriter);
            reasonCodeWriter.Close();

            return reasonCodeSB.ToString();
        }

        public bool ProcessAutoFund(GuestAccountLocalAutoFunding autoFundingSpecs, string companyCode, bool fromOrder, out decimal amountAttempted)
        {
            bool result = false;
            amountAttempted = 0.0m;
            try
            {
                StringBuilder sb = new StringBuilder();
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                XmlWriter writer = XmlWriter.Create(sb, settings);
                writer.WriteStartElement("PROCESSAUTOFUND");
                writer.WriteAttributeString("guestaccountlocalid", this.GuestAccountLocalId.ToString());
                writer.WriteAttributeString("amount", autoFundingSpecs.Amount.ToString());
                writer.WriteAttributeString("paymentid", autoFundingSpecs.PaymentId.ToString());
                writer.WriteAttributeString("fromorder", fromOrder.ToString());
                writer.WriteEndElement(); //PROCESSAUTOFUND
                writer.Close();

                string themeid = string.Empty;

                if (fromOrder)
                {
                    Company company = Company.GetCompanyFromCompanyIdentifier(companyCode);
                    Locations loc = Locations.GetLocation(company.CompanyId, autoFundingSpecs.LocationId);
                    themeid = loc.Theme.ThemeName;
                }
                else
                {
                    Locations loc = Locations.GetLocation(autoFundingSpecs.LocationId, companyCode, true);
                    themeid = loc.ThemeId;
                }

                Log.Logger.Publish(Log.LogLevel.Informational, $"Sending command to Licensing to perform Auto-Fund for Customer {companyCode}, guestaccountlocalid {this.GuestAccountLocalId}, paymentid {autoFundingSpecs.PaymentId}, amount {autoFundingSpecs.Amount}");
                string autoFundResult = string.Empty;
                Log.Logger.Publish(Log.LogLevel.Debug, $"Sending XML: {sb.ToString()} to Licensing");
                autoFundResult = Common.Utilities.LicensingUtility.SendCommand(companyCode, autoFundingSpecs.LocationId, themeid, sb.ToString(), returnString: true);

                Log.Logger.Publish(Log.LogLevel.Informational, $"Received Response from AutoFunding: for Customer {companyCode}, guestaccountlocalid {this.GuestAccountLocalId}, paymentid {autoFundingSpecs.PaymentId}, amount {autoFundingSpecs.Amount}, AutoFundResult: {autoFundResult}");
                if (!string.IsNullOrEmpty(autoFundResult))
                {
                    XmlDocument resultDoc = new XmlDocument();
                    resultDoc.LoadXml(autoFundResult);
                    XmlElement resultXml = resultDoc.DocumentElement.SelectSingleNode("IORDERFASTRESPONSE/PROCESSAUTOFUNDRESULT") as XmlElement;

                    bool success = false;
                    decimal amountcharged = 0.0m;
                    decimal surcharge = 0.0m;
                    decimal newBalance = 0.0m;

                    if (resultXml != null)
                    {
                        bool.TryParse(resultXml.GetAttribute("success"), out success);
                        decimal.TryParse(resultXml.GetAttribute("amountcharged"), out amountcharged);
                        decimal.TryParse(resultXml.GetAttribute("surcharge"), out surcharge);
                        decimal.TryParse(resultXml.GetAttribute("newbalance"), out newBalance);
                        decimal.TryParse(resultXml.GetAttribute("amountattempted"), out amountAttempted);
                    }
                    Log.Logger.Publish(Log.LogLevel.Informational, $"Parsed values from AutoFund for Customer {companyCode}, guestaccountlocalid {this.GuestAccountLocalId}, paymentid {autoFundingSpecs.PaymentId}, amount charged {amountcharged}, surcharge {surcharge}, newbalance {newBalance}, amountattempted {amountAttempted}");

                    if (success)
                    {
                        result = success;
                        try
                        {
                            GuestAccountLocalAutoFunding.SendSuccessEmail(this, GuestAccount.GetById(companyCode, this.GuestAccountId.ToString(), 0, false, false, false, null, null), newBalance, amountcharged, DateTime.Now, surcharge);
                        }
                        catch (Exception ex)
                        {
                            Log.Logger.Publish(ex); //Log the exception but, don't stop the process.
                        }
                    }
                    else
                    {
                        string reason = string.Empty;
                        if (resultXml != null)
                        {
                            reason = resultXml.GetAttribute("message");
                        }
                        else
                        {
                            reason = "Bad Response from Licensing";
                        }
                        Log.Logger.Publish(Log.LogLevel.Debug, $"Auto-Funding for Company: {companyCode}, GuestAccountLocalId: {GuestAccountLocalId} failed, Reason : {reason}");
                    }
                }
                else
                {
                    Log.Logger.Publish(Log.LogLevel.Debug, $"Response for Auto-Funding was empty or null.  Request: {sb.ToString()}");
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }

            return result;
        }

        private static void DoAutoFund(object data)
        {
            GuestAccountLocalAutoFunding autoFundingData = ((object[])data)[0] as GuestAccountLocalAutoFunding;
            GuestAccountLocal gal = ((object[])data)[1] as GuestAccountLocal;
            string companyCode = ((object[])data)[2] as string;
            bool? fromOrder = ((object[])data)[3] as bool?;

            int attempts = 0;
            bool success = false;
            decimal amountAttempted = 0.0m;

            while (attempts < 1 && !success) //Lets change to only looping 1 time for now.
            {
                Log.Logger.Publish(Log.LogLevel.Informational, $"Auto-Funding triggered for company {companyCode}, guestaccountlocalid {gal.GuestAccountLocalId}.  Attempt: {attempts + 1}");
                success = gal.ProcessAutoFund(autoFundingData, companyCode, fromOrder.HasValue ? fromOrder.Value : false, out amountAttempted); //A successful processing will send an email of success.
                attempts++;
            }

            if (!success)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, $"Auto-Funding failed after {attempts + 1} attempts for company {companyCode}, guestaccountlocalid {gal.GuestAccountLocalId}.  Sending Failure Notification.");

                NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocalActivity.AddActivity(companyCode, gal.GuestAccountLocalId,
                               Gateway.Common.API.GuestAccounts.GuestAccountLocalActivityType.DecliningBalance_ReloadFail,
                               autoFundingData.Amount, "Auto-Funding attempt failed", ActivitySourceType.LocationOrder, null, null, fromAutoFund: true);
                //Send an email to let them know that we tried...NO LUCK!
                GuestAccountLocalAutoFunding.SendFailureEmail(gal, GuestAccount.GetById(companyCode, gal.GuestAccountId.ToString(), 0, false, false, false, null, null), DateTime.Now, amountAttempted);
            }
        }

        public static bool EvaluateAutoFunding(int guestAccountLocalId, int activityId, string companyCode, bool fromOrder)
        {
            if (_activityTypesToCauseAutofunding.Contains((GuestAccountLocalActivityType)activityId))
            {
                GuestAccountLocal gal = GuestAccountLocal.GetById(companyCode, guestAccountLocalId);
                if (gal.UsageType == GuestAccountLocalUsageType.DecliningBalance)
                {
                    GuestAccountLocalAutoFunding autoFundingData = gal.GetAutoFundingData(companyCode);
                    if (autoFundingData.Enabled) //disabling of autofunding is handled when status is changed.  Pending auto-funding is cancelled.
                    {
                        Log.Logger.Publish(Log.LogLevel.Informational, $"Evaluating Auto-Funding for company {companyCode}, guestaccountlocalid {gal.GuestAccountLocalId}.");
                        decimal decliningBalance = GuestAccountLocal.GetCurrentDecliningBalanceUsage(companyCode, guestAccountLocalId);
                        GuestAccount ga = GuestAccount.GetById(companyCode, gal.GuestAccountId.ToString(), 0, false, false, false, string.Empty, string.Empty);
                        DataSet ds = GuestAccountLocal.PendingAutoFundingActivity(companyCode, guestAccountLocalId);
                        if (decliningBalance <= autoFundingData.Threshold)
                        {
                            if (fromOrder)
                            {
                                ThreadPool.QueueUserWorkItem(new WaitCallback(DoAutoFund), new object[4] { autoFundingData, gal, companyCode, fromOrder });
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                    }
                }
            }

            return true;
        }

        public static int? GetIdByChargeableAccountTypeAndId(string locationId, string chargeableAccountType, string accountNumber, GuestAccountLocalUsageType type = GuestAccountLocalUsageType.DecliningBalance)
        {
            string companyCode = Locations.GetLocation(locationId).CompanyIdentifier;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            using (SqlConnection connection = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                using (SqlCommand command = new SqlCommand("GuestAccountLocal_GetByAccountAndType", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@AccountNumber", SqlDbType.VarChar, 128) { Value = accountNumber });
                    command.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.VarChar, 128) { Value = chargeableAccountType });
                    command.Parameters.Add(new SqlParameter("@GuestAccountLocalUsageType", SqlDbType.Int) { Value = (int)type });
                    SqlParameter output = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(output);

                    try
                    {
                        if (connection.State == ConnectionState.Closed)
                        {
                            connection.Open();
                        }
                        SqlDataReader sdr = command.ExecuteReader();
                    }
                    finally
                    {
                        connection.Close();
                    }

                    if (command.Parameters["@GuestAccountLocalId"].Value != DBNull.Value)
                    {
                        return command.Parameters["@GuestAccountLocalId"].Value as int?;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        public static void WriteAccountsXml(XmlWriter writer, string companyCode, GuestAccount guestAccount, string locationId, List<string> locationsToUpdate)
        {
            try
            {
                writer.WriteStartElement("ACCOUNTS");

                if (guestAccount == null)
                {
                    #region Publish all guests for a location
                    //no account id, thus only one location, but including ALL accounts tied to the location. 
                    if (locationsToUpdate != null)
                    {
                        locationsToUpdate.Add(locationId);
                        writer.WriteAttributeString("updateall", "true");

                        //get all chargeable accounts tied to this location
                        DataTable dt = GuestAccountLocal.SearchForChargeableLocalAccountsByLocation(companyCode, locationId);
                        string lastAccountId = string.Empty;
                        string lastIdentifier = string.Empty;
                        string lastLocalId = string.Empty;
                        bool first = true;
                        foreach (DataRow accountRow in dt.Rows)
                        {
                            // if an account is deactivated do not add to returned values
                            if (accountRow["LocalStatus"].ToString().Equals("4"))
                            {
                                continue;
                            }

                            string accountId = accountRow["GuestAccountId"].ToString();
                            string identifier = (accountRow["Identifier"] == DBNull.Value ? string.Empty : accountRow["Identifier"].ToString());
                            string localId = (accountRow["GuestAccountLocalId"] == DBNull.Value ? string.Empty : accountRow["GuestAccountLocalId"].ToString());

                            if (lastAccountId != accountId)
                            {
                                if (!first)
                                {
                                    lastIdentifier = string.Empty;
                                    lastLocalId = string.Empty;
                                    writer.WriteEndElement();
                                }

                                first = false;
                                writer.WriteStartElement("A");

                                writer.WriteAttributeString("id", accountRow["GuestAccountId"].ToString());
                                writer.WriteAttributeString("status", accountRow["Status"].ToString());

                                string name = string.Empty;
                                if (accountRow["FirstName"] != DBNull.Value)
                                {
                                    name = accountRow["FirstName"].ToString();
                                }

                                if (accountRow["LastName"] != DBNull.Value)
                                {
                                    name += " " + accountRow["LastName"].ToString();
                                }

                                writer.WriteAttributeString("name", name);

                                if (accountRow["Company"] != DBNull.Value && accountRow["Company"].ToString().Length > 0)
                                {
                                    writer.WriteAttributeString("company", accountRow["Company"].ToString());
                                }

                                if (accountRow["Notes"] != DBNull.Value && accountRow["Notes"].ToString().Length > 0)
                                {
                                    writer.WriteAttributeString("notes", accountRow["Notes"].ToString());
                                }

                                if (accountRow["Email"] != DBNull.Value && accountRow["Email"].ToString().Length > 0)
                                {
                                    writer.WriteAttributeString("email", accountRow["Email"].ToString());
                                }
                                if (accountRow["Allergies"] != DBNull.Value && accountRow["Allergies"].ToString().Length > 0)
                                {
                                    string[] allergyArray = accountRow["Allergies"].ToString().Split(',');
                                    foreach(string allergy in allergyArray)
                                    {
                                        WriteAllergiesOrDietary(allergy, writer, "ALLERGY");
                                    }
                                }
                                if (accountRow["Dietary"] != DBNull.Value && accountRow["Dietary"].ToString().Length > 0)
                                {
                                    string[] dietaryArray = accountRow["Dietary"].ToString().Split(',');
                                    foreach (string dietary in dietaryArray)
                                    {
                                        WriteAllergiesOrDietary(dietary, writer, "DIETARY");
                                    }
                                }
                            }

                            if (!lastLocalId.Contains("," + localId) && !string.IsNullOrWhiteSpace(localId))
                            {
                                lastLocalId += "," + localId;

                                writer.WriteStartElement("CA");
                                writer.WriteAttributeString("id", accountRow["GuestAccountLocalId"].ToString());
                                writer.WriteAttributeString("num", accountRow["AccountNumber"].ToString());
                                writer.WriteAttributeString("type", accountRow["LocalTypeId"].ToString());

                                writer.WriteAttributeString("nodefaultlimit", accountRow["NoDefaultLimit"]?.ToString().ToLower() == "true" ? "true" : "false");

                                //can remove these two lines once all TMs are updated (namd and usage)
                                writer.WriteAttributeString("name", accountRow["TypeName"].ToString());
                                writer.WriteAttributeString("usage", accountRow["UsageType"].ToString());

                                if (accountRow["UsageAmount"] != DBNull.Value)
                                {
                                    writer.WriteAttributeString("amount", accountRow["UsageAmount"].ToString());
                                }
                                if (accountRow["Pin"] != DBNull.Value)
                                {
                                    writer.WriteAttributeString("pin", accountRow["Pin"].ToString());
                                }

                                writer.WriteAttributeString("status", accountRow["LocalStatus"].ToString());

                                writer.WriteEndElement();
                            }
                            if (!lastIdentifier.Contains("," + identifier) && !string.IsNullOrWhiteSpace(identifier))
                            {
                                lastIdentifier += "," + identifier;

                                writer.WriteStartElement("ALT");
                                writer.WriteAttributeString("id", accountRow["Identifier"].ToString());
                                writer.WriteEndElement();
                            }

                            lastAccountId = accountId;
                        }               

                        if (dt.Rows.Count > 0)
                        {
                            writer.WriteEndElement(); //close the last A element
                        }
                    }
                    #endregion
                }
                else
                {
                    #region single guest write
                    writer.WriteAttributeString("updateall", "false");

                    //write out the individual account's xml...
                    writer.WriteStartElement("A");
                    writer.WriteAttributeString("id", guestAccount.GuestAccountId.ToString());

                    writer.WriteAttributeString("status", ((int)guestAccount.Status).ToString());
                    writer.WriteAttributeString("name", (guestAccount.FirstName ?? string.Empty) + " " + (guestAccount.LastName ?? string.Empty));
                    writer.WriteAttributeString("company", (guestAccount.Company ?? string.Empty));

                    if (!string.IsNullOrEmpty(guestAccount.Notes))
                    {
                        writer.WriteAttributeString("notes", guestAccount.Notes);
                    }
                    if (!string.IsNullOrEmpty(guestAccount.Email))
                    {
                        writer.WriteAttributeString("email", guestAccount.Email);
                    }

                    foreach (GuestAccountLocal gl in guestAccount.ChargeableLocalAccounts)
                    {
                        if (gl.Status != StatusType.Archived && gl.Status != StatusType.Deactivated)
                        {
                            writer.WriteStartElement("CA");
                            writer.WriteAttributeString("num", gl.AccountNumber);
                            writer.WriteAttributeString("type", gl.LocalTypeId.ToString());
                            writer.WriteAttributeString("id", gl.GuestAccountLocalId.ToString());
                            writer.WriteAttributeString("nodefaultlimit", gl.NoDefaultLimit.ToString().ToLower() == "true" ? "true" : "false");
                            //can remove these two lines once all TMs are updated (name and usage)
                            writer.WriteAttributeString("name", (gl.TypeName ?? string.Empty));
                            writer.WriteAttributeString("usage", ((int)gl.UsageType).ToString());

                            writer.WriteAttributeString("status", ((int)gl.Status).ToString());

                            if (!string.IsNullOrEmpty(gl.Pin))
                            {
                                writer.WriteAttributeString("pin", gl.Pin);
                            }

                            if (gl.UsageAmount != null)
                            {
                                writer.WriteAttributeString("amount", gl.UsageAmount.Value.ToString("0.00"));
                            }

                            DataTable galaTable = GuestAccountLocalAttribute.Search(companyCode, gl.GuestAccountLocalId);
                            foreach (DataRow row in galaTable.Rows)
                            {
                                writer.WriteStartElement("ATTR");
                                writer.WriteAttributeString("n", (string)row["Name"]);
                                writer.WriteAttributeString("v", (string)row["Value"]);
                                writer.WriteEndElement();
                            }
                            writer.WriteEndElement();
                        }
                    }

                    DataTable dtAlt = GuestAccountAlternateIdentifier.SearchForGuest(companyCode, guestAccount.GuestAccountId);
                    foreach (DataRow dr in dtAlt.Rows)
                    {
                        GuestAccountAlternateIdentifier alt = new GuestAccountAlternateIdentifier(dr, guestAccount.GuestAccountId);
                        writer.WriteStartElement("ALT");
                        writer.WriteAttributeString("id", alt.Identifier);
                        writer.WriteAttributeString("type", alt.AlternateIdentifierType.GuestAccountAlternateIdentifierTypeId.ToString());
                        writer.WriteEndElement();
                    }
                    WriteAllergies(guestAccount, writer, companyCode);
                    WriteDietary(guestAccount, writer);
                    writer.WriteEndElement();

                    foreach (string locId in guestAccount.GetRelatedLocations()) //pull from guestaccountlocaltypelocation - GuestAccount_GetRelatedLocations
                    {
                        locationsToUpdate.Add(locId.ToUpper());
                    }

                    #endregion

                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                writer.WriteEndElement();
            }
        }

        private static void WriteAllergiesOrDietary(string data, XmlWriter writer, string fieldName)
        {
            if (!string.IsNullOrEmpty(data))
            {
                data = data.Remove(0, 1);
                data = data.Remove(data.Length - 1, 1);
                writer.WriteStartElement(fieldName);
                writer.WriteAttributeString("name", data);
                writer.WriteEndElement();
            }
        }

        private static void WriteAllergies(GuestAccount guestAccount, XmlWriter writer, string companyCode)
        {
            if (guestAccount != null)
            {
                List<string> list = GetAllergiesFromDatabase(guestAccount.GuestAccountId, guestAccount.CompanyCode);
                foreach (string allergy in list)
                {
                    writer.WriteStartElement("ALLERGY");
                    writer.WriteAttributeString("name", allergy);
                    writer.WriteEndElement();
                }
            }
        }

        private static void WriteDietary(GuestAccount guestAccount, XmlWriter writer)
        {
            if (guestAccount != null)
            {
                var dietaryDT = GetGuestAccountDietary(guestAccount.CompanyCode, guestAccount.GuestAccountId);
                if (dietaryDT != null && dietaryDT.Rows.Count > 0)
                {
                    var dietaryList = (from row in dietaryDT.AsEnumerable() select row["Dietary"].ToString()).ToList();
                    foreach (string dietary in dietaryList)
                    {
                        writer.WriteStartElement("DIETARY");
                        writer.WriteAttributeString("name", dietary);
                        writer.WriteEndElement();
                    }
                }
            }
        }

        private static List<string> GetAllergiesFromDatabase(int guestAccountId, string companyCode)
        {
            List<string> list = new List<string>();
            try
            {
                using (SqlConnection conn = new SqlConnection(Database.GetTransDBConnectionStringByIdentifier(companyCode)))
                using (SqlCommand cmd = new SqlCommand("GuestAccount_GetAllergies", conn) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.AddWithValue("@GuestAccountId", guestAccountId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            if (reader["Allergy"].ToString().Length > 0) { list.Add(reader["Allergy"].ToString()); }
                        }
                        reader.Close();
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "GetAllergiesFromDatabase(): Failed");
                Logger.Publish(ex);
            }
            return list;
        }

        /// <summary>
        /// publish down the proper TYPES element for each location tied (indirectly through the guest) to this guestaccountlocaltype record
        /// </summary>
        /// <param name="localTypeId"></param>
        public static void PublishTypeChanges(string companyCode, int localTypeId)
        {
            //fire off async
            System.Threading.Tasks.Task.Factory.StartNew(new Action(() =>
            {

                try
                {
                    GuestAccountLocalType localType = GuestAccountLocalType.GetById(companyCode, localTypeId);
                    if (localType != null)
                    {
                        List<string> locationIds = GuestAccountLocalType.GetRelatedLocations(companyCode, localTypeId);

                        StringBuilder sb = new StringBuilder();
                        XmlWriterSettings settings = new XmlWriterSettings();
                        settings.OmitXmlDeclaration = true;
                        XmlWriter writer = XmlWriter.Create(sb, settings);
                        writer.WriteStartElement("SAVEACCOUNTS");
                        writer.WriteAttributeString("updateall", "false"); //only TYPES xml will be updated on the TM so pass false here 
                        writer.WriteStartElement("ACCOUNTS");

                        writer.WriteStartElement("TYPES");
                        writer.WriteStartElement("TYPE");

                        writer.WriteAttributeString("id", localType.LocalTypeId.ToString());
                        writer.WriteAttributeString("name", localType.Name);
                        writer.WriteAttributeString("usage", ((int)localType.UsageType).ToString());
                        writer.WriteAttributeString("signonbonus", localType.SignOnBonus.ToString());

                        if (localType.DailyTransactionLimit != null)
                        {
                            writer.WriteAttributeString("tl", localType.DailyTransactionLimit.Value.ToString());
                        }

                        if (localType.UsageAmount != null)
                        {
                            writer.WriteAttributeString("amount", localType.UsageAmount.Value.ToString("0.00"));
                        }

                        if (localType.DailyUsageAmount != null)
                        {
                            writer.WriteAttributeString("dailyamount", localType.DailyUsageAmount.Value.ToString("0.00"));
                        }

                        if (localType.GuestAccountLocalTypeGroupId != null)
                        {
                            writer.WriteAttributeString("group", localType.GuestAccountLocalTypeGroupId.Value.ToString());
                        }

                        if (localType.RewardsProgramId != null)
                        {
                            writer.WriteAttributeString("rewardsprogramid", localType.RewardsProgramId.Value.ToString());
                            if (localType.RewardsProgramSettings != null)
                            {
                                //this must be the last thing written to before the WriteEndElement() is called
                                writer.WriteRaw(localType.RewardsProgramSettings.ToString());
                            }
                        }

                        writer = WriteLocalTypeReasonCodes(localType.GetLocalTypeReasonCodes(companyCode, localTypeId), writer);
                        writer = WriteLinkedSecondaryAccountTypes(localType.GetLinkedSecondaryLocalTypes(companyCode, localTypeId), writer);

                        writer.WriteEndElement();//end TYPE
                        writer.WriteEndElement();//end TYPES

                        writer.WriteEndElement();//end ACCOUNTS
                        writer.WriteEndElement();//end SAVEACCOUNTS
                        writer.Close();

                        //update the price levels by location and then do the publish
                        System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                        doc.LoadXml(sb.ToString());

                        foreach (string locationId in locationIds)
                        {
                            Locations loc = Locations.GetLocation(locationId);

                            doc.DocumentElement.SetAttribute("locationid", loc.LocationIdentifier);

                            XmlElement typeXml = (XmlElement)doc.DocumentElement.SelectSingleNode("./ACCOUNTS/TYPES/TYPE");
                            Dictionary<string, string> locations = localType.GetLocationAndPriceLevels(companyCode);
                            if (locations.ContainsKey(locationId))
                            {
                                typeXml.SetAttribute("pricelevel", locations[locationId]);
                            }
                            else
                            {
                                typeXml.SetAttribute("pricelevel", "");
                            }

                            string discountId = localType.GetLocationAndDiscount(companyCode, loc.LocationIdentifier);
                            typeXml.SetAttribute("discountId", discountId);

                            // check if local type location has a daily balance override
                            if (localType.UsageType == GuestAccountLocalUsageType.IncliningBalance)
                            {
                                decimal? incliningDailyBalanceOverride = localType.GetLocationAndIncliningDailyBalanceOverride(companyCode, loc.LocationIdentifier);
                                if (incliningDailyBalanceOverride.HasValue)
                                {
                                    typeXml.SetAttribute("dailyamount", incliningDailyBalanceOverride.Value.ToString("0.00"));
                                }
                            }

                            Logger.Publish(Log.LogLevel.Informational, $"publishing PublishTypeChanges data for localtypeid: { localTypeId }, Location: { loc.LocationIdentifier }, company: { companyCode }");
                            NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(loc.CompanyIdentifier, loc.LocationIdentifier, doc.DocumentElement);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }));


        }

        private static XmlWriter WriteLocalTypeReasonCodes(List<GuestAccountLocalTypeReasonCode> reasonCodes, XmlWriter writer)
        {
            foreach (GuestAccountLocalTypeReasonCode code in reasonCodes)
            {
                writer.WriteStartElement("RC");
                writer.WriteAttributeString("id", code.GuestAccountLocalTypeLocationReasonCodeId.ToString());
                writer.WriteAttributeString("code", code.Code);
                writer.WriteAttributeString("text", code.Text);
                writer.WriteEndElement();
            }

            return writer;
        }

        private static XmlWriter WriteLinkedSecondaryAccountTypes(List<LinkedSecondaryLocalType> secondaryLocalTypes, XmlWriter writer)
        {
            foreach (LinkedSecondaryLocalType type in secondaryLocalTypes)
            {
                writer.WriteStartElement("LT");
                writer.WriteAttributeString("id", type.LocalTypeId.ToString());
                writer.WriteAttributeString("name", type.Name);
                writer.WriteEndElement();
            }

            return writer;
        }

        #endregion

        public static List<string> GetAllAvailableAttributeNames(string companyCode, string prefixText, int localTypeID)
        {
            List<string> result = new List<string>();

            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocalTypeID", SqlDbType.Int);
                prm[0].Value = localTypeID;
                prm[1] = new SqlParameter("@prefixText", SqlDbType.VarChar, 50);
                prm[1].Value = prefixText;


                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalAttribute_GetNames", prm);
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    result.Add(row["Name"].ToString());
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public void AddAttributes(XmlElement accountXml)
        {
            for (int x = 1; x <= 10; x++)
            {
                if (!string.IsNullOrWhiteSpace(accountXml.GetAttribute("attr" + x.ToString())) &&
                    !string.IsNullOrWhiteSpace(accountXml.GetAttribute("attrvalue" + x.ToString())))
                {
                    if (Attributes == null) { Attributes = new List<GuestAccountLocalAttribute>(); } //instantiate the collection if it doesn't already exist.  check for nulls later
                    Attributes.Add(new Common.API.GuestAccounts.GuestAccountLocalAttribute()
                    {
                        Name = accountXml.GetAttribute("attr" + x.ToString()),
                        Value = accountXml.GetAttribute("attrvalue" + x.ToString())
                    });
                }
            }
        }

        public static List<string> GetAllAvailableAttributeValues(string companyCode, string contextKey, string prefixText, int localTypeID)
        {
            List<string> result = new List<string>();
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocalTypeID", SqlDbType.Int);
                prm[0].Value = localTypeID;
                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[1].Value = contextKey;
                prm[2] = new SqlParameter("@PrefixText", SqlDbType.VarChar, 256);
                prm[2].Value = prefixText;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalAttribute_GetValues", prm);
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    result.Add(row["Value"].ToString());
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        internal virtual bool CallLockAccount(string companyCode, int guestAccountLocalId, string locationId, string pcid)
        {
            return LockAccount(companyCode, guestAccountLocalId, locationId, pcid);
        }

        /// <summary>
        /// locks the account for payment. return true if lock was aquired, return false if already locked or failed
        /// </summary>
        internal static bool LockAccount(string companyCode, int guestAccountLocalId, string locationId, string pcid)
        {
            bool result = false;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;
                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(locationId);
                prm[2] = new SqlParameter("@PcId", SqlDbType.VarChar, 50);
                prm[2].Value = pcid;

                //returns true if already locked
                object val = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_LockAccount", prm);
                if (val != null && val != DBNull.Value)
                {
                    result = !Convert.ToBoolean(val);
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        internal virtual void CallUnlockAccount(string companyCode, int guestAccountLocalId)
        {
            UnLockAccount(companyCode, guestAccountLocalId);
        }

        /// <summary>
        /// unlock the account
        /// </summary>
        internal static void UnLockAccount(string companyCode, int guestAccountLocalId)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_UnLockAccount", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }
        /// <summary>
        /// Unlock All Accounts With a lock older then the unlockDatetime
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="unlockDateTime"></param>
        internal static int UnLockAllAccounts(string companyCode, DateTime unlockDateTime)
        {
            int count = 0;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@UnlockDate", SqlDbType.DateTime);
                prm[0].Value = unlockDateTime;
                count = (int)SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_UnLockAllAccounts", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return count;
        }


        public static bool TransferAccount(string companyCode, int guestAccountLocalId, int destGuestAccountId, string fromEmail, string toEmail, bool clearBalance)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                Logger.Publish(Log.LogLevel.Informational, $"Transfering GuestAccountLocal {guestAccountLocalId} to guest id {destGuestAccountId}");

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@GuestAccountIdLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;
                prm[1] = new SqlParameter("@DestGuestAccountId", SqlDbType.Int);
                prm[1].Value = destGuestAccountId;

                SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_Transfer", prm);

                if (clearBalance)
                {
                    GuestAccountLocal gal = GuestAccountLocal.GetById(companyCode, guestAccountLocalId);
                    if (gal.UsageType == GuestAccountLocalUsageType.DecliningBalance)
                    {
                        Common.API.GuestAccounts.GuestAccountLocalActivity.AddActivity(companyCode, guestAccountLocalId, GuestAccountLocalActivityType.DecliningBalance_Reset, 0m, "Reset Balance On Transfer", Common.API.GuestAccounts.ActivitySourceType.UserInterface, null, null);
                    }
                    else if (gal.UsageType == GuestAccountLocalUsageType.IncliningBalance)
                    {
                        decimal amount = GuestAccountLocal.GetCurrentIncliningBalanceUsage(companyCode, guestAccountLocalId, null).TotalUsage ?? 0m;
                        if (amount != 0m)
                        {
                            Common.API.GuestAccounts.GuestAccountLocalActivity.AddActivity(companyCode, guestAccountLocalId, GuestAccountLocalActivityType.IncliningBalance_Payoff, amount, "Reset Balance On Transfer", Common.API.GuestAccounts.ActivitySourceType.UserInterface, null, null);
                        }
                    }

                    GuestAccountLocalActivity.AddActivity(companyCode, guestAccountLocalId, GuestAccountLocalActivityType.AccountTransfered, null, $"Transfer from guest { fromEmail} to guest { toEmail}. Balance cleared.", ActivitySourceType.UserInterface, null, null);
                }
                else
                {
                    GuestAccountLocalActivity.AddActivity(companyCode, guestAccountLocalId, GuestAccountLocalActivityType.AccountTransfered, null, $"Transfer from guest { fromEmail} to guest { toEmail}", ActivitySourceType.UserInterface, null, null);
                }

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

            return true;
        }


        /// <summary>
        /// create a new pending guset and account for rewards
        /// this will return null of the phone number is already linked to an existing account
        /// </summary>
        /// <returns></returns>
        internal static GuestAccountLocal CreateNewActivationAccount(int guestAccountId, string companyCode, string locationId, int localTypeId, string deviceId, string phone,
            string email, string firstname, string lastname, string accountNumber)
        {
            GuestAccountLocal result = null;
            using (SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                DataSet ds = new DataSet();
                try
                {
                    SqlParameter[] prm = new SqlParameter[9];
                    prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                    prm[0].Value = new Guid(locationId);
                    prm[1] = new SqlParameter("@GuestAccountLocalTypeId", SqlDbType.Int);
                    prm[1].Value = localTypeId;
                    prm[2] = new SqlParameter("@DeviceId", SqlDbType.VarChar, 50);
                    prm[2].Value = deviceId;

                    prm[3] = new SqlParameter("@Phone", SqlDbType.VarChar, 12);
                    prm[3].Value = phone;
                    prm[4] = new SqlParameter("@Email", SqlDbType.VarChar, 256);
                    if (!string.IsNullOrWhiteSpace(email))
                    {
                        prm[4].Value = email;
                    }
                    prm[5] = new SqlParameter("@FirstName", SqlDbType.VarChar, 64);
                    if (!string.IsNullOrWhiteSpace(firstname))
                    {
                        prm[5].Value = firstname;
                    }
                    prm[6] = new SqlParameter("@LastName", SqlDbType.VarChar, 64);
                    if (!string.IsNullOrWhiteSpace(lastname))
                    {
                        prm[6].Value = lastname;
                    }

                    prm[7] = new SqlParameter("@AccountNumber", SqlDbType.VarChar, 64);
                    if (string.IsNullOrEmpty(accountNumber))
                    {
                        //account numbeer will be the phone number then
                        accountNumber = localTypeId.ToString() + "-" + phone;
                    }
                    if (!string.IsNullOrWhiteSpace(accountNumber))
                    {
                        prm[7].Value = accountNumber;
                    }

                    prm[8] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                    if (guestAccountId > 0)
                    {
                        prm[8].Value = guestAccountId;
                    }

                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_CreateActivatedAccount", prm);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        result = new GuestAccountLocal(ds.Tables[0].Rows[0]);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return result;
        }

        public static DataTable GetByTypeAndEmail(string companyCode, int localTypeID, string email)
        {
            List<string> result = new List<string>();
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocalTypeID", SqlDbType.Int);
                prm[0].Value = localTypeID;
                prm[1] = new SqlParameter("@Email", SqlDbType.VarChar, 512);
                prm[1].Value = email;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_GetByTypeAndEmail", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return ds.Tables[0];
        }

        /// <summary>
        /// Retrieves guest's allegies
        /// </summary>
        /// <param name="companyIdentifier">Company Id</param>
        /// <param name="guestAccountId">Guest account id</param>
        /// <returns>Data table or null if failed</returns>
        public static DataTable GetGuestAccountAllergies(string companyIdentifier, int guestAccountId)
        {
            try
            {
                using (SqlConnection conn = GuestAccount.GuestAccountController.GetDBConnection(companyIdentifier))
                {
                    DataTable table = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "dbo.GuestAccount_GetAllergies",
                        new SqlParameter("@GuestAccountId", guestAccountId)).Tables[0];
                    if (table.Rows.Count == 1)
                    {
                        string allergy = table.Rows[0].Field<string>("Allergy");
                        if (string.IsNullOrEmpty(allergy))
                        {
                            table.Rows.RemoveAt(0);
                        }
                    }
                    return table;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
            }
        }

        public static DataTable GetGuestAccountDietary(string companyIdentifier, int guestAccountId)
        {
            try
            {
                using (SqlConnection conn = GuestAccount.GuestAccountController.GetDBConnection(companyIdentifier))
                {
                    DataTable table = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "dbo.GuestAccount_GetDietary",
                        new SqlParameter("@GuestAccountId", guestAccountId)).Tables[0];
                    if (table.Rows.Count == 1)
                    {
                        string allergy = table.Rows[0].Field<string>("Dietary");
                        if (string.IsNullOrEmpty(allergy))
                        {
                            table.Rows.RemoveAt(0);
                        }
                    }
                    return table;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
            }
        }
    }

    public interface IGuestAccountLocal
    {
        decimal? TypeUsageAmount { get; set; }
        decimal? UsageAmount { get; set; }
        GuestAccountLocalUsageType UsageType { get; set; }
        int GuestAccountId { get; set; }
        int GuestAccountLocalId { get; set; }
        string AccountNumber { get; set; }
        string TypeName { get; set; }
        int LocalTypeId { get; set; }
        StatusType Status { get; set; }
        bool NoDefaultLimit { get; set; }
        bool RequireOptIn { get; set; }
        bool OptedIn { get; set; }
        decimal CallGetCurrentDecliningBalanceUsage(string customerId, int guestaccountlocalid);
    }

}
