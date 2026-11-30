using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API
{
	public class PublishItemTracking
	{
		public const int CONFIGURATION_FILE_TYPE_ENUMERATION_TO_PUBLISH_ITEM_TYPE_ENUMERATION_CONVERSION_RATIO_NUMBER = 201;

		public static void TrackPublishItemChange(string locationId, PublishItemCategory category, PublishItemType type, bool isWaiting, string userId = null, string auditId = null)
		{
			Locations loc = Locations.GetLocation(locationId);
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(loc.CompanyId);

			//Common.API.Audit audit = new Audit(Audit.AuditAction.Publish, "ConfigurationXML", new Guid(locationId), 
			//									String.Format("Publish Item Category: {0} Type: {1} IsWaiting: {2}", 
			//													Enum.GetName(typeof(PublishItemCategory), category),  
			//													Enum.GetName(typeof(PublishItemType), type),
			//													isWaiting));

			//audit.AddDetail(Audit.AuditAction.Update, type.ToString(), null);
			//audit.Save();

			try
			{
				SqlParameter[] prm = new SqlParameter[6];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(locationId);

				prm[1] = new SqlParameter("@Category", SqlDbType.Int);
				prm[1].Value = (int)category;

				prm[2] = new SqlParameter("@Type", SqlDbType.Int);
				prm[2].Value = (int)type;

				prm[3] = new SqlParameter("@isWaiting", SqlDbType.Bit);
				prm[3].Value = isWaiting;

				prm[4] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
				if (userId == null)
				{
					prm[4].Value = DBNull.Value;
				} else {
					prm[4].Value = new Guid(userId);
				}

				prm[5] = new SqlParameter("@AuditId", SqlDbType.UniqueIdentifier);
				if (auditId == null)
				{
					prm[5].Value = DBNull.Value;
				}
				else
				{
					prm[5].Value = new Guid(auditId);
				}

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "PublishTracking_TrackPublishItemChange", prm);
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

		public static bool GetCategoryIsWaitingStatus(string locationId, PublishItemCategory category)
		{
			Locations loc = Locations.GetLocation(locationId);
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(loc.CompanyId);
			try
			{
				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(locationId);

				prm[1] = new SqlParameter("@Category", SqlDbType.Int);
				prm[1].Value = (int)category;

				object tempStatus = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "PublishTracking_IsCategoryWaiting", prm);

				return tempStatus.ToString() == "1";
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
		}

		public static bool GetPublishItemStatus(string locationId, PublishItemCategory category, PublishItemType type)
		{
			Locations loc = Locations.GetLocation(locationId);
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(loc.CompanyId);
			bool returnVal = false;
			
			try
			{
				SqlParameter[] prm = new SqlParameter[3];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(locationId);

				prm[1] = new SqlParameter("@Category", SqlDbType.Int);
				prm[1].Value = (int)category;

				prm[2] = new SqlParameter("@Type", SqlDbType.Int);
				prm[2].Value = (int)type;

				object tempStatus = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "PublishTracking_GetStatus", prm);

				bool.TryParse(tempStatus.ToString(), out returnVal);

				return returnVal;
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
		}
	}
}
