using System;
using System.Data;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using NEXTEP.Gateway.Common.API;
using System.Web.Script.Services;
using System.Collections.Generic;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.WebServices
{
	/// <summary>
	/// Summary description for Utilities
	/// </summary>
	//[WebService(Namespace = "http://tempuri.org/")]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[ToolboxItem(false)]
	public class Utilities : System.Web.Services.WebService
	{

		[WebMethod]
		public string GetSystemTime()
		{
			PublicWSLogger.LogWebService(string.Empty, string.Empty, "Utilities", "GetSystemTime", true);
			return DateTime.Now.ToShortDateString();
		}


		[WebMethod(true)]
		[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
		public DataSet GetToastNotifications()
		{
			List<string> returnList = new List<string>();
			try
			{
                if (HttpContext.Current.Session != null && 
                    HttpContext.Current.Session["CompanyId"] != null)
                {
                    return Notifications.GetToastNotifications(HttpContext.Current.Session["CompanyId"].ToString());
                }
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}

            return null;
        }

		[WebMethod(true)]
		[ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
		public DataTable UpdateUserPageActivity(string folder, string page)
		{
			return Common.API.UserPageActivity.UpdateUserPageActivity(folder != null ? folder:"", page != null ? page:"");
		}

    }

}
