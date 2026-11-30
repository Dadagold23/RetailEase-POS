using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using NEXTEP.Gateway.Common;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using System.Data.SqlClient;
using System.Data;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.WebServices
{
	/// <summary>
	/// Summary description for PublishStatus
	/// </summary>
	[WebService(Namespace = "http://tempuri.org/")]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[System.ComponentModel.ToolboxItem(false)]
	// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
	[System.Web.Script.Services.ScriptService]
	public class PublishStatus : System.Web.Services.WebService
	{

		[WebMethod(true)]
		public PublishItemSerializable IsPublishItemWaitingStatus(PublishItemSerializable publishItemRequest)
		{
			try
			{
				if (publishItemRequest.type == PublishItemType.NullType)
				{
					Logger.Publish(Log.LogLevel.Informational, "Checking Config Category status");
					publishItemRequest.isWaiting = PublishItemTracking.GetCategoryIsWaitingStatus(publishItemRequest.location, publishItemRequest.cat);
				}
				else
				{
					Logger.Publish(Log.LogLevel.Informational, "Checking Config Type status");
					publishItemRequest.isWaiting = PublishItemTracking.GetPublishItemStatus(publishItemRequest.location, PublishItemCategory.CongifurationData, publishItemRequest.type);
				}

				return publishItemRequest;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}

			Logger.Publish(Log.LogLevel.Informational, "Try..Catch Publish Item Request returned");
			publishItemRequest.isWaiting = false;
			return publishItemRequest;
		}
	}

	[Serializable]
	public class PublishItemSerializable
	{
		public string location { get; set; }
		public PublishItemCategory cat { get; set; }
		public PublishItemType type { get; set; }
		public bool isWaiting { get; set; }
	}

}
