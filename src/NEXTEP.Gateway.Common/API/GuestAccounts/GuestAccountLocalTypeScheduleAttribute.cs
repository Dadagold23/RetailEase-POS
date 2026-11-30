
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    // References for GuestAccountLocalTypeScheduleSetting to have generic listing for specific setting values instead of being stuck in one table
    public class GuestAccountLocalTypeScheduleAttribute
    {
        public const string FileEncrypted = "FileEncrypted";
        public const string ArchiveExcluded = "ArchiveExcluded";

        public const string ResetInclining = "ResetInclining";
        public const string SummarizeResults = "SummarizeResults";

        public const string FrequencyStartsWith = "Frequency";
        public const string FrequencyWeekly = "FrequencyWeekly";
        public const string FrequencyBiWeekly = "FrequencyBiWeekly";
        public const string FrequencyMonthly = "FrequencyMonthly";

        public int GuestAccountLocalTypeScheduleAttributeId { get; set; }
        public int GuestAccountLocalTypeScheduleSettingId { get; set; }
        public string AttributeName { get; set; }
        public bool? AttributeBoolean { get; set; }
        public DateTime? AttributeDateTime { get; set; }
        public int? AttributeInt { get; set; }
        public string AttributeString { get; set; }

        public GuestAccountLocalTypeScheduleAttribute() { }

        public GuestAccountLocalTypeScheduleAttribute(
            int guestAccountLocalTypeScheduleAttributeId,
            int guestAccountLocalTypeScheduleSettingId,
            string attributeName,
            bool attributeBoolean,
            DateTime attributeDateTime,
            int attributeInt,
            string attributeString)
        {
            GuestAccountLocalTypeScheduleAttributeId = guestAccountLocalTypeScheduleAttributeId;
            GuestAccountLocalTypeScheduleSettingId = guestAccountLocalTypeScheduleSettingId;
            AttributeName = attributeName;
            AttributeBoolean = attributeBoolean;
            AttributeDateTime = attributeDateTime;
            AttributeInt = attributeInt;
            AttributeString = attributeString;

        }

        public void SetValues(
            bool? attributeBoolean,
            DateTime? attributeDate,
            int? attributeInt,
            string attributeString)
        {
            AttributeBoolean = attributeBoolean;
            AttributeDateTime = attributeDate;
            AttributeInt = attributeInt;
            AttributeString = attributeString;

        }

        public bool Save(string companyCode)
        {
            bool success = false;

            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                try
                {
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@GuestAccountLocalTypeScheduleAttributeId", GuestAccountLocalTypeScheduleAttributeId);
                    parameters.Add("@AttributeName", AttributeName);
                    parameters.Add("@AttributeBoolean", AttributeBoolean);
                    parameters.Add("@AttributeDateTime", AttributeDateTime);
                    parameters.Add("@AttributeInt", AttributeInt);
                    parameters.Add("@AttributeString", AttributeString);

                    myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeScheduleAttribute_Update", parameters, commandType: CommandType.StoredProcedure);

                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return success;
        }

        internal static DataTable ConvertStructuredTable(IEnumerable<GuestAccountLocalTypeScheduleAttribute> Attributes)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("GuestAccountLocalTypeScheduleAttributeId", typeof(int));
            dt.Columns.Add("GuestAccountLocalTypeScheduleSettingId", typeof(int));
            dt.Columns.Add("AttributeName", typeof(string));
            dt.Columns.Add("AttributeBoolean", typeof(bool));
            dt.Columns.Add("AttributeDate", typeof(DateTime));
            dt.Columns.Add("AttributeInt", typeof(int));
            dt.Columns.Add("AttributeString", typeof(string));

            foreach (GuestAccountLocalTypeScheduleAttribute attribute in Attributes)
            {
                DataRow dr = dt.NewRow();
                if (attribute.GuestAccountLocalTypeScheduleAttributeId != 0) {
                    dr["GuestAccountLocalTypeScheduleAttributeId"] = attribute.GuestAccountLocalTypeScheduleAttributeId;
                }
                if (attribute.GuestAccountLocalTypeScheduleSettingId != 0)
                {
                    dr["GuestAccountLocalTypeScheduleSettingId"] = attribute.GuestAccountLocalTypeScheduleSettingId;
                }

                dr["AttributeName"] = attribute.AttributeName;
                
                if (attribute.AttributeBoolean != null)
                {
                    dr["AttributeBoolean"] = attribute.AttributeBoolean;
                }
                if (attribute.AttributeDateTime != null)
                {
                    dr["AttributeDate"] = attribute.AttributeDateTime;
                }
                if (attribute.AttributeInt != null)
                {
                    dr["AttributeInt"] = attribute.AttributeInt;
                }

                dr["AttributeString"] = attribute.AttributeString;
                
                dt.Rows.InsertAt(dr, 0);
            }

            return dt;
        }
    }
}
