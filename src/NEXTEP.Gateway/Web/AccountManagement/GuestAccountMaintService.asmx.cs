using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace NEXTEP.Gateway.Web.AccountManagement
{
    /// <summary>
    /// Summary description for GuestAccountMaintService
    /// </summary>
    [WebService(Namespace = "https://mynextep.net")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [System.Web.Script.Services.ScriptService]
    public class GuestAccountMaintService : System.Web.Services.WebService
    {
        public Common.API.Company CurrentCompany
        {
            get
            {
                string compId = Session["CompanyId"].ToString();
                if (compId.Length > 0)
                {
                    return Common.API.Company.GetCompany(compId);
                }

                return null;
            }
        }

        [WebMethod(true)]
        [System.Web.Script.Services.ScriptMethod]
        public string[] GetCompanyAttributeNames(string prefixText, int count)
        {

            if (!NEXTEP.Gateway.Common.Utilities.SecurityUtility.IsUserLoggedIn()
                    || NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUser().GetRights(Permissions.CustomerMaintenance_Access) == PermissionRights.None)
            {
                return new string[0];
            }

            
            int localTypeID = 0;
            int.TryParse("3", out localTypeID);
            List<string> names = NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocal.GetAllAvailableAttributeNames(CurrentCompany.CompanyIdentifier, prefixText, localTypeID);
            //names.Sort();
            return names.ToArray();
        }

        [WebMethod(true)]
        [System.Web.Script.Services.ScriptMethod]
        public string[] GetCompanyAttributeNamesContext(string prefixText, int count, string contextKey)
        {

            if (!NEXTEP.Gateway.Common.Utilities.SecurityUtility.IsUserLoggedIn()
                    || NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUser().GetRights(Permissions.CustomerMaintenance_Access) == PermissionRights.None)
            {
                return new string[0];
            }


            int localTypeID = 0;
            int.TryParse(contextKey, out localTypeID);
            List<string> names = NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocal.GetAllAvailableAttributeNames(CurrentCompany.CompanyIdentifier, prefixText, localTypeID);
            //names.Sort();
            return names.ToArray();
        }

        [WebMethod(true)]
        public string[] GetCompanyAttributeValues(string prefixText, int count)
        {
            if (!NEXTEP.Gateway.Common.Utilities.SecurityUtility.IsUserLoggedIn()
                    || NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUser().GetRights(Permissions.CustomerMaintenance_Access) == PermissionRights.None)
            {
                return new string[0];
            }

            string compId = Session["CompanyId"].ToString();
            string contextKey = "";
            int localTypeID = 3;
            List<string> values = NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocal.GetAllAvailableAttributeValues(CurrentCompany.CompanyIdentifier, contextKey, prefixText, localTypeID);
            //values.Sort();
            return values.ToArray();
        }

        [WebMethod(true)]
        public string[] GetCompanyAttributeValuesContext(string prefixText, int count, string contextKey)
        {
            if (!NEXTEP.Gateway.Common.Utilities.SecurityUtility.IsUserLoggedIn()
                    || NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUser().GetRights(Permissions.CustomerMaintenance_Access) == PermissionRights.None)
            {
                return new string[0];
            }

            //can't pass two parameters through the AjaxAutoCompleteExtension so i concat the contextKey and the LocalTypeID with a delimiter of '::'.  Split the contextKey to get the two parts for processing.
            string[] contextParts = contextKey.Split(new string[] { "::" }, StringSplitOptions.None);

            string compId = Session["CompanyId"].ToString();
            int localTypeID = 0;
            int.TryParse(contextParts[1], out localTypeID);
            contextKey = contextParts[0].ToString();

            List<string> values = NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocal.GetAllAvailableAttributeValues(CurrentCompany.CompanyIdentifier, contextKey, prefixText, localTypeID);
            //values.Sort();
            return values.ToArray();
        }
    }
}
