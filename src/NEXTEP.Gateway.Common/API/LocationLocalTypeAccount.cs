using NEXTEP.Gateway.Common.API.GuestAccounts;
using System;
using System.Data;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
    public class LocationLocalTypeAccount : ILocationLocalTypeAccount
    {
        public int GuestAccountLocalId { get; set; }
        public int GuestAccountId { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public decimal? PointsBalance { get; set; }
        public decimal GaLimit { get; set; }
        public StatusType Status { get; set; }
        public string LocalTypeId { get; set; }
        public string Name { get; set; }
        public GuestAccountLocalUsageType UsageType { get; set; }
        public decimal Limit { get; set; }
        public decimal DailyUsageAmount { get; set; }

        public void BuildFromDataRow(DataRow dr)
        {
            int val;
            if (dr["GuestAccountLocalId"] != null && !string.IsNullOrWhiteSpace(dr["GuestAccountLocalId"].ToString()) && int.TryParse(dr["GuestAccountLocalId"].ToString(), out val))
            {
                GuestAccountLocalId = val;
            }
            if (!string.IsNullOrWhiteSpace(dr["GuestAccountId"].ToString()) && int.TryParse(dr["GuestAccountId"].ToString(), out val))
            {
                GuestAccountId = val;
            }
            if (!string.IsNullOrWhiteSpace(dr["AccountNumber"].ToString()))
            {
                AccountNumber = dr["AccountNumber"].ToString();
            }
            if (!string.IsNullOrWhiteSpace(dr["LocalTypeId"].ToString()))
            {
                LocalTypeId = dr["LocalTypeId"].ToString();
            }
            if (!string.IsNullOrWhiteSpace(dr["Name"].ToString()))
            {
                Name = dr["Name"].ToString();
            }

            Balance = 0;
            PointsBalance = null;
            GaLimit = 0;
            Limit = 0;
            DailyUsageAmount = 0;

            if (!string.IsNullOrWhiteSpace(dr["Status"].ToString()))
            {
                StatusType result;
                if (Enum.TryParse<StatusType>(dr["Status"].ToString(), true, out result))
                {
                    Status = result;
                }
            }

            if (!string.IsNullOrWhiteSpace(dr["UsageType"].ToString()))
            {
                GuestAccountLocalUsageType result;
                if (Enum.TryParse<GuestAccountLocalUsageType>(dr["UsageType"].ToString(), true, out result))
                {
                    UsageType = result;
                }
            }

            if (!string.IsNullOrWhiteSpace(dr["Balance"].ToString()))
            {
                decimal result;
                if (decimal.TryParse(dr["Balance"].ToString(), out result))
                {
                    Balance = result;
                }
            }

            if (!string.IsNullOrWhiteSpace(dr["PointsBalance"].ToString()))
            {
                decimal result;
                if (decimal.TryParse(dr["PointsBalance"].ToString(), out result))
                {
                    PointsBalance = result;
                }
            }

            if (!string.IsNullOrWhiteSpace(dr["GaLimit"].ToString()))
            {
                decimal result;
                if (decimal.TryParse(dr["GaLimit"].ToString(), out result))
                {
                    GaLimit = result;
                }
            }

            if (!string.IsNullOrWhiteSpace(dr["Limit"].ToString()))
            {
                decimal result;
                if (decimal.TryParse(dr["Limit"].ToString(), out result))
                {
                    Limit = result;
                }
            }

            if (!string.IsNullOrWhiteSpace(dr["DailyUsageAmount"].ToString()))
            {
                decimal result;
                if (decimal.TryParse(dr["DailyUsageAmount"].ToString(), out result))
                {
                    DailyUsageAmount = result;
                }
            }
        }

        public XmlWriter WriteElement(ref XmlWriter writer)
        {
            writer.WriteStartElement("LOCATIONLOCALTYPEACCOUNT");
            writer.WriteAttributeString("guestaccountlocalid", GuestAccountLocalId.ToString());
            writer.WriteAttributeString("guestaccountid", GuestAccountId.ToString());
            writer.WriteAttributeString("accountnumber", AccountNumber.ToString());
            writer.WriteAttributeString("balance", Balance.ToString());
            writer.WriteAttributeString("pointsbalance", PointsBalance.ToString());
            writer.WriteAttributeString("galimit", GaLimit.ToString());
            writer.WriteAttributeString("status", Status.ToString());
            writer.WriteAttributeString("localtypeid", LocalTypeId.ToString());
            writer.WriteAttributeString("name", Name.ToString());
            writer.WriteAttributeString("usagetype", UsageType.ToString().ToLower());
            writer.WriteAttributeString("limit", Limit.ToString());
            writer.WriteAttributeString("dailyusageamount", DailyUsageAmount.ToString());
            writer.WriteEndElement();

            return writer;
        }

        public string FormatPointsBalance(decimal? pointsBalance)
        {
            if (pointsBalance != null)
            {
                decimal points;
                if (decimal.TryParse(pointsBalance.ToString(), out points))
                {
                    string formattedBalance = points.ToString("#,##0");
                    return formattedBalance;
                }
            }
            return string.Empty;
        }
    }
    
}
