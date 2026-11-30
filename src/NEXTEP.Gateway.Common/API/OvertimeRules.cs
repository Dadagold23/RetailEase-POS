using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API
{
	public class OvertimeRules
	{
		public int OvertimeRuleId { get; set; }
		public string LocationId { get; set; }
		public bool DailyOvertime { get; set; }
		public bool WeeklyOvertime { get; set; }
		public Int16 DailyThreshold { get; set; }
		public Int16 WeeklyThreshold { get; set; }
		public Int16 WeekStartDay { get; set; }
		public DateTime EffectiveDate { get; set; }
		public DateTime ThroughDate { get; set; }
		public DateTime UpdateDateTime { get; set; }


		public OvertimeRules()
		{
			
		}


		public static OvertimeRules GetCurrentLocationRules(string locationId)
		{
			OvertimeRules rules = new OvertimeRules();
			rules.LocationId = locationId;
			DataTable dt = GetLocationOvertimeRulesTable(locationId);
			return rules;
		}

		public static DataTable GetLocationOvertimeRulesTable(string locationId)
		{
			Locations loc = Locations.GetLocation(locationId);
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(loc.CompanyId);
			DataSet ds = null;
			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(locationId);

				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Overtime_GetRulesForLocation", prm);
				return ds.Tables[0];
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return null;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static void AddLocationOvertimeRule(string locationId, OvertimeRules rules)
		{
			Locations loc = Locations.GetLocation(locationId);
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(loc.CompanyId);
			try
			{
				SqlParameter[] prm = new SqlParameter[7];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(locationId);
				prm[1] = new SqlParameter("@DailyOvertime", SqlDbType.Bit);
				prm[1].Value = rules.DailyOvertime;
				prm[2] = new SqlParameter("@WeeklyOvertime", SqlDbType.Bit);
				prm[2].Value = rules.WeeklyOvertime;
				prm[3] = new SqlParameter("@DailyThreshold", SqlDbType.TinyInt);
				prm[3].Value = rules.DailyThreshold;
				prm[4] = new SqlParameter("@WeeklyThreshold", SqlDbType.TinyInt);
				prm[4].Value = rules.WeeklyThreshold;
				prm[5] = new SqlParameter("@WeekStartDay", SqlDbType.TinyInt);
				prm[5].Value = rules.WeekStartDay;
				prm[6] = new SqlParameter("@EffectiveDate", SqlDbType.Date);
				prm[6].Value = rules.EffectiveDate.Date;

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Overtime_AddRule", prm);
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				sqlConn.Close();
			}

		}

		public static void DeleteLocationRule(string locationId, string ruleId)
		{
			Locations loc = Locations.GetLocation(locationId);
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(loc.CompanyId);
			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@OvertimeRuleId", SqlDbType.Int);
				prm[0].Value = ruleId;

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Overtime_DeleteRule", prm);
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				sqlConn.Close();
			}
		}

	}
}
