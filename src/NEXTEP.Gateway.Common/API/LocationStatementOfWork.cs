using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API
{
    public class LocationStatementOfWork
    {
        public decimal? MynextepFee { get; set; }
        public decimal? SoftwareSubscriptionFee { get; set; }
        public decimal? SoftwareMaintenanceFee { get; set; }
        public decimal? HardwareMaintenanceFee { get; set; }
        public decimal? OnlineOrderingFee { get; set; }

        public DateTime? HardwareExpirationDate { get; set; }
        public DateTime? SoftwareExpirationDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? PaidDate { get; set; }


        public int MynextepTerm { get; set; }
        public int SoftwareSubscriptionTerm { get; set; }
        public int SoftwareMaintenanceTerm { get; set; }
        public int HardwareMaintenanceTerm { get; set; }
        public int OnlineOrderingTerm { get; set; }
        
        public string Notes{ get; set; }
        public bool IsSoftwareExempt { get; set; }


        public decimal Total
        {
            get
            {
                decimal total = 0;

                //zero out total if dates are expired
                DateTime softwareDate = SoftwareExpirationDate ?? DateTime.MinValue;
                DateTime hardwareDate = HardwareExpirationDate ?? DateTime.MinValue;
                if (softwareDate < DateTime.Now && hardwareDate < DateTime.Now)
                {
                    return total;
                }

                if (MynextepFee != null && MynextepTerm == 12)
                {
                    total += MynextepFee.Value;
                }
                if (SoftwareSubscriptionFee != null && SoftwareSubscriptionTerm == 12)
                {
                    total += SoftwareSubscriptionFee.Value;
                }
                if (SoftwareMaintenanceFee != null && SoftwareMaintenanceTerm == 12)
                {
                    total += SoftwareMaintenanceFee.Value;
                }
                if (HardwareMaintenanceFee != null && HardwareMaintenanceTerm == 12)
                {
                    total += HardwareMaintenanceFee.Value;
                }
                if (OnlineOrderingFee != null && OnlineOrderingTerm == 12)
                {
                    total += OnlineOrderingFee.Value;
                }

                return total;
            }
        }
        public string StatementOfWork { get; set; }

        public LocationStatementOfWork()
        {
            MynextepFee = 0m;
            SoftwareSubscriptionFee = 0m;
            SoftwareMaintenanceFee = 0m;
            HardwareMaintenanceFee = 0m;
            OnlineOrderingFee = 0m;

            MynextepTerm = 12;
            SoftwareSubscriptionTerm = 12;
            SoftwareMaintenanceTerm = 12;
            HardwareMaintenanceTerm = 12;
            OnlineOrderingTerm = 12;

            IsSoftwareExempt = false;

            Notes = string.Empty;
        }

        /// <summary>
        /// load up a SOW into the object structure from a row
        /// </summary>
        public LocationStatementOfWork(System.Data.DataRow dr)
        {
            if (dr["StatementOfWork"] != DBNull.Value && dr["StatementOfWork"] != null)
            {
                StatementOfWork = dr["StatementOfWork"].ToString();
            }

            if (dr["SoftwareExpirationDate"] != DBNull.Value && dr["SoftwareExpirationDate"] != null)
            {
                SoftwareExpirationDate = DateTime.Parse(dr["SoftwareExpirationDate"].ToString());
            }
            
            if (dr["HardwareExpirationDate"] != DBNull.Value && dr["HardwareExpirationDate"] != null)
            {
                HardwareExpirationDate = DateTime.Parse(dr["HardwareExpirationDate"].ToString());
            }
            
            if (dr["DeliveryDate"] != DBNull.Value && dr["DeliveryDate"] != null)
            {
                DeliveryDate = DateTime.Parse(dr["DeliveryDate"].ToString());
            }


            if (dr["PaidDate"] != DBNull.Value && dr["PaidDate"] != null)
            {
                PaidDate = DateTime.Parse(dr["PaidDate"].ToString());
            }

            if (dr["MynextepFee"] != DBNull.Value && dr["MynextepFee"] != null)
            {
                MynextepFee = Convert.ToDecimal(dr["MynextepFee"]);
            }
            else
            {
                MynextepFee = 0m;
            }

            if (dr["SoftwareSubscriptionFee"] != DBNull.Value && dr["SoftwareSubscriptionFee"] != null)
            {
                SoftwareSubscriptionFee = Convert.ToDecimal(dr["SoftwareSubscriptionFee"]);
            }
            else
            {
                SoftwareSubscriptionFee = 0m;
            }

            if (dr["SoftwareMaintenanceFee"] != DBNull.Value && dr["SoftwareMaintenanceFee"] != null)
            {
                SoftwareMaintenanceFee = Convert.ToDecimal(dr["SoftwareMaintenanceFee"]);
            }
            else
            {
                SoftwareMaintenanceFee = 0m;
            }

            if (dr["HardwareMaintenanceFee"] != DBNull.Value && dr["HardwareMaintenanceFee"] != null)
            {
                HardwareMaintenanceFee = Convert.ToDecimal(dr["HardwareMaintenanceFee"]);
            }
            else
            {
                HardwareMaintenanceFee = 0m;
            }

            if (dr["OnlineOrderingFee"] != DBNull.Value)
            {
                OnlineOrderingFee = Convert.ToDecimal(dr["OnlineOrderingFee"]);
            }
            else
            {
                OnlineOrderingFee = 0m;
            }

            MynextepTerm = Convert.ToInt32(dr["MynextepTerm"]);
            SoftwareMaintenanceTerm = Convert.ToInt32(dr["SoftwareMaintenanceTerm"]);
            SoftwareSubscriptionTerm = Convert.ToInt32(dr["SoftwareSubscriptionTerm"]);
            OnlineOrderingTerm = Convert.ToInt32(dr["OnlineOrderingTerm"]);
            HardwareMaintenanceTerm = Convert.ToInt32(dr["HardwareMaintenanceTerm"]);

            IsSoftwareExempt = Convert.ToBoolean(dr["IsSoftwareExempt"]);

            if (dr["Notes"] != DBNull.Value)
            {
                Notes = Convert.ToString(dr["Notes"]);
            }
            else
            {
                Notes =  string.Empty;
            }
        }


        public LocationStatementOfWork(System.Data.DataRowView dr)
        {
            if (dr["StatementOfWork"] != DBNull.Value && dr["StatementOfWork"] != null)
            {
                StatementOfWork = dr["StatementOfWork"].ToString();
            }

            if (dr["SoftwareExpirationDate"] != DBNull.Value && dr["SoftwareExpirationDate"] != null)
            {
                SoftwareExpirationDate = DateTime.Parse(dr["SoftwareExpirationDate"].ToString());
            }
            
            if (dr["HardwareExpirationDate"] != DBNull.Value && dr["HardwareExpirationDate"] != null)
            {
                HardwareExpirationDate = DateTime.Parse(dr["HardwareExpirationDate"].ToString());
            }

            if (dr["DeliveryDate"] != DBNull.Value && dr["DeliveryDate"] != null)
            {
                DeliveryDate = DateTime.Parse(dr["DeliveryDate"].ToString());
            }

            if (dr["PaidDate"] != DBNull.Value && dr["PaidDate"] != null)
            {
                PaidDate = DateTime.Parse(dr["PaidDate"].ToString());
            }

            if (dr["MynextepFee"] != DBNull.Value && dr["MynextepFee"] != null)
            {
                MynextepFee = Convert.ToDecimal(dr["MynextepFee"]);
            }
            else
            {
                MynextepFee = 0m;
            }


            if (dr["SoftwareSubscriptionFee"] != DBNull.Value)
            {
                SoftwareSubscriptionFee = Convert.ToDecimal(dr["SoftwareSubscriptionFee"]);
            }
            else
            {
                SoftwareSubscriptionFee = 0m;
            }

            if (dr["SoftwareMaintenanceFee"] != DBNull.Value)
            {
                SoftwareMaintenanceFee = Convert.ToDecimal(dr["SoftwareMaintenanceFee"]);
            }
            else
            {
                SoftwareMaintenanceFee = 0m;
            }

            if (dr["HardwareMaintenanceFee"] != DBNull.Value)
            {
                HardwareMaintenanceFee = Convert.ToDecimal(dr["HardwareMaintenanceFee"]);
            }
            else
            {
                HardwareMaintenanceFee = 0m;
            }

            if (dr["OnlineOrderingFee"] != DBNull.Value)
            {
                OnlineOrderingFee = Convert.ToDecimal(dr["OnlineOrderingFee"]);
            }
            else
            {
                OnlineOrderingFee = 0m;
            }

            MynextepTerm = Convert.ToInt32(dr["MynextepTerm"]);
            SoftwareMaintenanceTerm = Convert.ToInt32(dr["SoftwareMaintenanceTerm"]);
            SoftwareSubscriptionTerm = Convert.ToInt32(dr["SoftwareSubscriptionTerm"]);
            OnlineOrderingTerm = Convert.ToInt32(dr["OnlineOrderingTerm"]);
            HardwareMaintenanceTerm = Convert.ToInt32(dr["HardwareMaintenanceTerm"]);

            IsSoftwareExempt = Convert.ToBoolean(dr["IsSoftwareExempt"]);

            if (dr["Notes"] != DBNull.Value)
            {
                Notes = Convert.ToString(dr["Notes"]);
            }
        }
    }
}
