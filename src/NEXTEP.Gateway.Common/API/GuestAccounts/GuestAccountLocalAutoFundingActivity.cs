using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalAutoFundingActivity
    {
        private int? _guestAccountLocalAutoFundingActivityId;
        private int _guestAccountLocalId;
        private int _paymentId;
        private decimal _fundingAmount;
        private int _fundingAttempts;
        private DateTime _scheduledFundingDate;
        private string _locationId;
        private bool _isCancelled;
        public GuestAccountLocalAutoFundingActivity(DataRow dr)
        {
            _guestAccountLocalAutoFundingActivityId = int.Parse(dr["GuestAccountLocalAutoFundingActivityId"].ToString());
            _guestAccountLocalId = int.Parse(dr["GuestAccountLocalId"].ToString());
            _scheduledFundingDate = DateTime.Parse(dr["ScheduledFundingDate"].ToString());
            _paymentId = int.Parse(dr["PaymentId"].ToString());
            _fundingAmount = decimal.Parse(dr["FundingAmount"].ToString());
            _locationId = dr["LocationId"].ToString();
            _fundingAttempts = int.Parse(dr["FundingAttempts"].ToString());
            _isCancelled = bool.Parse(dr["IsCancelled"].ToString());
        }

        public GuestAccountLocalAutoFundingActivity(int guestAccountLocalId, DateTime scheduledFundingDate, int paymentId, decimal fundingAmount, string locationId)
        {
            _guestAccountLocalId = guestAccountLocalId;
            _scheduledFundingDate = scheduledFundingDate;
            _paymentId = paymentId;
            _fundingAmount = fundingAmount;
            _locationId = locationId;
            IsComplete = false;
            FundingDate = null;
            FundingAttempts = 0;
        }

        public GuestAccountLocalAutoFundingActivity(int guestAccountLocalAutoFundingActivityId, int guestAccountLocalId, bool isComplete, DateTime scheduledFundingDate, DateTime? fundingDate)
        {
            this.GuestAccountLocalAutoFundingActivityId = guestAccountLocalAutoFundingActivityId;
            this.GuestAccountLocalId = guestAccountLocalId;
            this.IsComplete = isComplete;
            this.ScheduledFundingDate = scheduledFundingDate;
            this.FundingDate = fundingDate;
        }

        public int? GuestAccountLocalAutoFundingActivityId
        {
            get
            {
                return _guestAccountLocalAutoFundingActivityId;
            }
            set
            {
                _guestAccountLocalAutoFundingActivityId = value;
            }
        }

        public int GuestAccountLocalId
        {
            get
            {
                return _guestAccountLocalId;
            }
            set
            {
                _guestAccountLocalId = value;
            }
        }

        public int PaymentID
        {
            get
            {
                return _paymentId;
            }
            set
            {
                _paymentId = value;
            }
        }

        public decimal FundingAmount
        {
            get
            {
                return _fundingAmount;
            }
            set
            {
                _fundingAmount = value;
            }
        }

        public string LocationId
        {
            get
            {
                return _locationId;
            }
            set
            {
                _locationId = value;
            }
        }

        public int FundingAttempts
        {
            get
            {
                return _fundingAttempts;
            }
            set
            {
                _fundingAttempts = value;
            }
        }

        public bool IsCancelled
        {
            get
            {
                return _isCancelled;
            }
            set
            {
                _isCancelled = false;
            }
        }

        public bool IsComplete { get; set; }
        public DateTime ScheduledFundingDate
        {
            get
            {
                return _scheduledFundingDate;
            }
            set
            {
                _scheduledFundingDate = value;
            }
        }
        public DateTime? FundingDate { get; set; }

        public bool Save(string companyCode)
        {
            bool result = false;
            //SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            using (SqlConnection connection = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                using (SqlCommand command = new SqlCommand("GuestAccountLocalAutoFundingActivity_Save", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@GuestAccountLocalAutoFundingActivityId", SqlDbType.Int) { Value = this.GuestAccountLocalAutoFundingActivityId });
                    command.Parameters.Add(new SqlParameter("@GuestAccountLocalId", SqlDbType.Int) { Value = this.GuestAccountLocalId });
                    command.Parameters.Add(new SqlParameter("@ScheduledFundingDate", SqlDbType.DateTime) { Value = this.ScheduledFundingDate });
                    command.Parameters.Add(new SqlParameter("@PaymentId", SqlDbType.Int) { Value = this.PaymentID });
                    command.Parameters.Add(new SqlParameter("@FundingAmount", SqlDbType.Money) { Value = this.FundingAmount });
                    command.Parameters.Add(new SqlParameter("@LocationId", SqlDbType.VarChar) { Value = this.LocationId });
                    command.Parameters.Add(new SqlParameter("@FundingDate", SqlDbType.DateTime) { Value = this.FundingDate });
                    command.Parameters.Add(new SqlParameter("@IsComplete", SqlDbType.Bit) { Value = this.IsComplete });
                    command.Parameters.Add(new SqlParameter("@FundingAttempts", SqlDbType.Int) { Value = this.FundingAttempts });
                    try
                    {
                        if (connection.State == ConnectionState.Closed)
                        {
                            connection.Open(); //this was commented out in production.
                        }

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0) result = true;
                        
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }

            return result;
        }

        public bool Cancel(string companyCode, int guestAccountLocalAutoFundingActivityId)
        {
            bool result = false;
            //SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            using (SqlConnection connection = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                using (SqlCommand command = new SqlCommand("GuestAccountLocalAutoFundingActivity_Cancel", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@GuestAccountLocalAutoFundingActivityId", SqlDbType.Int) { Value = guestAccountLocalAutoFundingActivityId });

                    try
                    {
                        if (connection.State == ConnectionState.Closed)
                        {
                            connection.Open();
                        }
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0) result = true;
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }

            return result;
        }
    }
}
