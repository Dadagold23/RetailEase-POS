using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
	public class LocationLocalType : ILocationLocalType
    {
        public string LocalTypeId { get; set; }
        public string Name { get; set; }
        public decimal? UsageAmount { get; set; }
        public decimal? DailyUsageAmount { get; set; }
        public GuestAccountLocalUsageType UsageType { get; set; }

        public void BuildFromDataRow(DataRow dr)
        {
            if (!string.IsNullOrWhiteSpace(dr["LocalTypeId"].ToString()))
            {
                LocalTypeId = dr["LocalTypeId"].ToString();
            }
            if (!string.IsNullOrWhiteSpace(dr["Name"].ToString()))
            {
                Name = dr["Name"].ToString();
            }
            UsageAmount = null;
            DailyUsageAmount = null;

            if (!string.IsNullOrWhiteSpace(dr["UsageType"].ToString()))
            {
                GuestAccountLocalUsageType result;
                if (Enum.TryParse<GuestAccountLocalUsageType>(dr["UsageType"].ToString(), true, out result))
                {
                    UsageType = result;
                }
            }

            if (!string.IsNullOrWhiteSpace(dr["UsageAmount"].ToString()))
            {
                decimal result;
                if (decimal.TryParse(dr["UsageAmount"].ToString(), out result))
                {
                    UsageAmount = result;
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
            writer.WriteStartElement("LOCATIONLOCALTYPE");
            writer.WriteAttributeString("localtypeid", LocalTypeId.ToString());
            writer.WriteAttributeString("name", Name.ToString());
            writer.WriteAttributeString("usagetype", UsageType.ToString().ToLower());
            writer.WriteAttributeString("usageamount", UsageAmount.ToString());
            writer.WriteAttributeString("dailyusageamount", DailyUsageAmount.ToString());
            writer.WriteEndElement();

            return writer;
        }

        public static List<LocationLocalType> GetLocationLocalTypes(string companyCode, string locationNumber)
		{
			try
			{
                List<LocationLocalType> localTypeIds = new List<LocationLocalType>();

				using (SqlConnection conn = new SqlConnection(Database.GetTransDBConnectionStringByIdentifier(companyCode)))
				using (SqlCommand cmd = new SqlCommand("LocationLocalTypeAccount_Search", conn) { CommandType = CommandType.StoredProcedure })
				{
					cmd.Parameters.AddWithValue("@LocationNumber", locationNumber);
					conn.Open();
					SqlDataReader reader = cmd.ExecuteReader();

					if (reader.HasRows)
					{
						while (reader.Read())
						{
							LocationLocalType type = new LocationLocalType
							{
								LocalTypeId = Convert.ToString(reader["LocalTypeId"]),
								Name = Convert.ToString(reader["Name"])
							};

							localTypeIds.Add(type);
						}
					}
					reader.Close();
				}

                return localTypeIds;
			}
			catch (Exception ex)
			{
                Logger.Publish(Log.LogLevel.Informational, "LoactionLocalTypeSearch: Failed");
                Logger.Publish(ex);
            }

            return null;
		}
    }
    
}
