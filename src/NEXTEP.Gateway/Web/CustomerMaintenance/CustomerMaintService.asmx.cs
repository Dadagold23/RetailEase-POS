using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using System.Data;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    /// <summary>
    /// Summary description for CustomerMaintService
    /// </summary>
    [WebService(Namespace = "https://mynextep.net")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [System.Web.Script.Services.ScriptService]
    public class CustomerMaintService : System.Web.Services.WebService
    {

        [WebMethod(true)]
        public string[] GetCompanyAttributeNames(string prefixText, int count, string contextKey)
        {

            if (!NEXTEP.Gateway.Common.Utilities.SecurityUtility.IsUserLoggedIn() 
                    || NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUser().GetRights(Permissions.CustomerMaintenance_Access) == PermissionRights.None)
            {
                return new string[0];
            }
            string compId = Session["CompanyId"].ToString();
            if (Session["CustomerMaintenance_CompanyId"] != null)
            {
                compId = Session["CustomerMaintenance_CompanyId"].ToString();
            }
            List<string> names = NEXTEP.Gateway.Common.API.Company.GetAllAvailableAttributeNames(new Guid(compId), prefixText);
           //names.Sort();
            return names.ToArray();
        }

        [WebMethod(true)]
        public string[] GetCompanyAttributeValues(string prefixText, int count, string contextKey)
        {
            if (!NEXTEP.Gateway.Common.Utilities.SecurityUtility.IsUserLoggedIn()
                    || NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUser().GetRights(Permissions.CustomerMaintenance_Access) == PermissionRights.None)
            {
                return new string[0];
            }

            string compId = Session["CompanyId"].ToString();
            if (Session["CustomerMaintenance_CompanyId"] != null)
            {
                compId = Session["CustomerMaintenance_CompanyId"].ToString();
            }
            List<string> values = NEXTEP.Gateway.Common.API.Company.GetAllAvailableAttributeValues(new Guid(compId), contextKey, prefixText);
            //values.Sort();
            return values.ToArray();
        }

        [WebMethod(true)]
        public string[] GetThemes(string prefixText, int count, string contextKey)
        {
            if (!NEXTEP.Gateway.Common.Utilities.SecurityUtility.IsUserLoggedIn()
                    || NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUser().GetRights(Permissions.CustomerMaintenance_Access) == PermissionRights.None)
            {
                return new string[0];
            }

            DataSet ds = Themes.GetThemes(null, prefixText);
            string[] result = new string[ds.Tables[0].Rows.Count];

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                result[i] = ds.Tables[0].Rows[i]["ThemeName"].ToString();
            }

            return result;
        }
    }
}
