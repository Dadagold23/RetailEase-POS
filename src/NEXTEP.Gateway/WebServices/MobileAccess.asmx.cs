using System;
using System.Data;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using System.Xml;
using NEXTEP.Gateway.Common.Provider;
using System.Configuration.Provider;
using System.Web.Security;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Common.Enumerations;
using Microsoft.Reporting.WebForms;
using NEXTEP.Gateway.Common.OnlineOrderingManagement;

namespace NEXTEP.Gateway.WebServices
{
    /// <summary>
    /// Summary description for MobileAccess.
    /// 
    /// Web services to be hit my mobile device applications (for example, an iPhone mynextep application)
    /// 
    /// </summary>
    [WebService(Namespace = "http://www.mynextep.net/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class MobileAccess : System.Web.Services.WebService
    {
        private const string NOT_AUTHORIZED = @"_NOT AUTHORIZED_";
        private const string ERROR = @"_ERROR_";
        private const string SUCCESS = @"_SUCCESS_";

        public class IsAuthorizedResult
        {
            public Users CurrentUser;
            public bool IsAuthorized = false;
        }

        private IsAuthorizedResult IsAuthorized()
        {
            IsAuthorizedResult result = new IsAuthorizedResult();
            try
            {
                
                if (!Context.User.Identity.IsAuthenticated)
                {
                    return result;
                }

                Users user = new Users(Context.User.Identity.Name);
                result.CurrentUser = user;
                
                FormsAuthenticationTicket authTicket = ((FormsIdentity)Context.User.Identity).Ticket;
                if (authTicket == null || authTicket.Expired)
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MobileAccess.IsAuthorized() - User: " + user.UserName + " forms auth ticket has expired.");
                    result.IsAuthorized = false;
                    return result;
                }

                if (!user.IsApproved || user.IsLockedOut)
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MobileAccess.IsAuthorized() - User: " + user.UserName + " is not approved or locked out. Removing login cookie and signing out user");
                    result.IsAuthorized = false;
                    return result;
                }
                else if (!user.AreLocationsActive)
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MobileAccess.IsAuthorized() - User: " + user.UserName + "  - All locations for this users are either not active or are on support hold. Removing login cookie and signing out user");
                    result.IsAuthorized = false;
                    return result;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                result.IsAuthorized = false;
                return result;
            }


            result.IsAuthorized = true;
            return result;
        }

      

        /// <summary>
        /// Login web service. Will allow the caller of the service to login just like they are logging into the website
        /// </summary>
        [WebMethod(false)]
        public string LogIn(string username, string password)
        {
            try
            {
                if (username.IndexOf("@") < 0)
                {
                    username = username + "@nextepsystems.com";
                }


                if (!System.Web.Security.Membership.Provider.ValidateUser(username, password))
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MobileAccess.LogIn() - login failed for User: " + username + ". Invalid username or password");
                    Users.LogUserFailedLogin(username, Context, Users.LoginSource.Mobile, Users.LoginFailureReason.InvalidUserNameOrPassword);
                    return NOT_AUTHORIZED;
                }

                Users user = new Users(username);
                bool bail = false;
                bool itemRole = false;
                bool reportingRole = false;
                bool dashboardRole = false;
                bool menuManRole = false;
                    
                if (!user.IsApproved)
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MobileAccess.LogIn() - login failed for User: " + user.UserName + " is not approved.");
                    Users.LogUserFailedLogin(username, Context, Users.LoginSource.Mobile, Users.LoginFailureReason.UserNotActive);
                    bail = true;
                }
                else if (user.IsLockedOut)
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MobileAccess.LogIn() - login failed for User: " + user.UserName + " is locked out.");
                    Users.LogUserFailedLogin(username, Context, Users.LoginSource.Mobile, Users.LoginFailureReason.UserLockedOut);
                    bail = true;
                }
                else if (user.Company.SupportState != SupportStateType.Active)
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MobileAccess.LogIn() - login failed for User: " + user.UserName + " - the company is not active or is locked out or on support hold.");
                    Users.LogUserFailedLogin(username, Context, Users.LoginSource.Mobile, Users.LoginFailureReason.CompanyNotActive);
                    bail = true;
                }
                else if (!user.AreLocationsActive)
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MobileAccess.LogIn() - login failed for User: " + user.UserName + "  - All locations for this users are either not active or are on support hold.");
                    Users.LogUserFailedLogin(username, Context, Users.LoginSource.Mobile, Users.LoginFailureReason.NoActiveLocations);
                    bail = true;
                }
                else if (NextepRoleProvider.Provider.GetRightsForPermission(user, Common.Enumerations.Permissions.Mobile_Access) == Common.Enumerations.PermissionRights.None)
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MobileAccess.LogIn() - login failed for User: " + user.UserName + "  - does not have iNEXTEP role.");
                    Users.LogUserFailedLogin(username, Context, Users.LoginSource.Mobile, Users.LoginFailureReason.RoleNotAllowed);
                    bail = true;
                }
                else
                {
                    //at least one of these roles is requried
                    itemRole = (NextepRoleProvider.Provider.GetRightsForPermission(user, Common.Enumerations.Permissions.MenuManagement_PriceManagement) != Common.Enumerations.PermissionRights.None || NextepRoleProvider.Provider.GetRightsForPermission(user, Common.Enumerations.Permissions.MenuManagement_Access) != Common.Enumerations.PermissionRights.None);
                    reportingRole = NextepRoleProvider.Provider.GetRightsForPermission(user, Permissions.Reporting_Access) != Common.Enumerations.PermissionRights.None;
                    menuManRole = NextepRoleProvider.Provider.GetRightsForPermission(user, Permissions.MenuManagement_Access) != Common.Enumerations.PermissionRights.None;
                    dashboardRole = NextepRoleProvider.Provider.GetRightsForPermission(user, Permissions.Dashboard_Access) != Common.Enumerations.PermissionRights.None;

                    if (!itemRole && !reportingRole && !dashboardRole && !menuManRole)
                    {
                        Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MobileAccess.LogIn() - login failed for User: " + user.UserName + "  - Does not have access to at least one role.");
                        Users.LogUserFailedLogin(username, Context, Users.LoginSource.Mobile, Users.LoginFailureReason.RoleNotAllowed);
                        bail = true;
                    }
                }

                if (bail)
                {
                    FormsAuthentication.SignOut();
                    user = null;
                    throw new System.Security.SecurityException("Unable to login. User Not Authorized");
                }

                string userAgent = Context.Request.UserAgent ?? String.Empty;
                Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MobileAccess.LogIn() - User: " + username + " has logged in with  useragent: " + userAgent);
                Users.LogUserLogin(user, Context, Users.LoginSource.Mobile);
                        
                //set the forms auth ticket that will be sent back on future requests...
                System.Web.Security.FormsAuthentication.SetAuthCookie(username, false);

                //made it this far so the user has rights to the system, build the list of companies that are availale... if only one company then grab all locations
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;

                XmlWriter writer = XmlTextWriter.Create(sb, settings);
                writer.WriteStartElement("USERLOGIN");

                writer.WriteAttributeString("username", user.UserName);
                writer.WriteAttributeString("name", (user.FirstName ?? String.Empty) + " " + (user.LastName ?? String.Empty));
                writer.WriteAttributeString("phone", user.Phone ?? String.Empty);

                writer.WriteAttributeString("roleitems", itemRole.ToString().ToLower());
                writer.WriteAttributeString("rolereporting", reportingRole.ToString().ToLower());
                writer.WriteAttributeString("roledashboard", dashboardRole.ToString().ToLower());
                writer.WriteAttributeString("rolemenuman", menuManRole.ToString().ToLower());


                writer.WriteStartElement("COMPANIES");
                Company comp;

                if ( NextepRoleProvider.Provider.GetRightsForPermission(user, Permissions.CustomerMaintenance_Access) != Common.Enumerations.PermissionRights.None)
                {
                    DataSet ds = Company.GetAllCompanies(false);
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        comp = Company.GetCompany(dr["CompanyId"].ToString());
                        writer.WriteStartElement("COMPANY");
                        writer.WriteAttributeString("identifier", comp.CompanyIdentifier);
                        writer.WriteAttributeString("address1", (comp.AddressLine1 ?? String.Empty));
                        writer.WriteAttributeString("city", comp.City ?? string.Empty);
                        writer.WriteAttributeString("state", comp.State ?? string.Empty);
                        writer.WriteAttributeString("zip", comp.PostalCode ?? string.Empty);
                        writer.WriteAttributeString("name", comp.Name);
                        writer.WriteAttributeString("dbtype",Common.API.Modules.GetDataBaseType(comp.CompanyId).ToString());
                        writer.WriteEndElement();
                    }
                }
                else
                {
                    //return just the one for now. TODO in the future if we allow users to be tied to more than one customer
                    comp = Company.GetCompany(user.CompanyId);
                    writer.WriteStartElement("COMPANY");
                    writer.WriteAttributeString("identifier", comp.CompanyIdentifier);
                    writer.WriteAttributeString("address1", (comp.AddressLine1 ?? String.Empty));
                    writer.WriteAttributeString("city", comp.City ?? string.Empty);
                    writer.WriteAttributeString("state", comp.State ?? string.Empty);
                    writer.WriteAttributeString("zip", comp.PostalCode ?? string.Empty);
                    writer.WriteAttributeString("name", comp.Name);
                    writer.WriteAttributeString("dbtype",Common.API.Modules.GetDataBaseType(comp.CompanyId).ToString());

                    //only 1 company so load the locations up right now.
                    writer.WriteRaw(GetLocationsForUser(comp.CompanyIdentifier, user));

                    writer.WriteEndElement();
                }

                writer.WriteEndElement();//end COMPANIES element

                writer.WriteEndElement(); //end USERLOGIN element
                writer.Close();


                return sb.ToString();

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            return NOT_AUTHORIZED;
        }


        /// <summary>
        /// returns all active locations for the passed in company
        /// </summary>
        /// <returns></returns>
        [WebMethod(false)]
        public string GetLocations(string companyIdentifier)
        {
            try
            {
                if (!IsAuthorized().IsAuthorized)
                {
                    return NOT_AUTHORIZED;
                }

                Users user = new Users(User.Identity.Name);
                return GetLocationsForUser(companyIdentifier, user);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return ERROR;
            }
        }


        private string GetLocationsForUser(string companyIdentifier, Users user)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            XmlWriter writer = XmlTextWriter.Create(sb, settings);
            writer.WriteStartElement("LOCATIONS");

            try
            {
               Common.API.Company comp =Common.API.Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
                DataSet ds;
                if (user.HasCustomerMaintenanceAccess())
                {
                    ds =Common.API.Locations.GetAllLocations(comp.CompanyId, false);
                }
                else
                {
                    ds =Common.API.UserLocations.GetAllActiveLocations(user.UserName);
                }

                Common.Licensing.SoftwareLicensing.Licensing license = new Common.Licensing.SoftwareLicensing.Licensing();
                Common.Licensing.SoftwareLicensing.ThemeApplicationType[] apps = license.CustomerApplicationTypes(NEXTEP.Gateway.Common.Utilities.LicensingUtility.LicenseKey, companyIdentifier);

                Locations location;
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    writer.WriteStartElement("LOCATION");
                    try
                    {
                        location = Locations.GetLocation(dr["LocationId"].ToString());
                        writer.WriteAttributeString("name", location.Name);
                        writer.WriteAttributeString("identifier", location.LocationIdentifier);
                        writer.WriteAttributeString("themename", location.Theme.ThemeName);
                        writer.WriteAttributeString("address1", location.AddressLine1 ?? string.Empty);

                        writer.WriteAttributeString("city", location.City ?? string.Empty);
                        writer.WriteAttributeString("state", location.State ?? string.Empty);
                        writer.WriteAttributeString("zip", location.PostalCode ?? string.Empty);

                        bool menuBoardFound = false;

                        //find the locations theme in the list
                        foreach (Common.Licensing.SoftwareLicensing.ThemeApplicationType themeType in apps)
                        {
                            if (themeType.ThemeId == location.Theme.ThemeName)
                            {
                                menuBoardFound = themeType.MenuBoardTemplateXmlExists;
                                break;
                            }
                        }
                       
                        writer.WriteAttributeString("menuboardsavailable", menuBoardFound.ToString().ToLower());
                    }
                    catch (Exception ex)
                    {
                        Common.API.Logger.Publish(ex);
                    }
                    writer.WriteEndElement();
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            writer.WriteEndElement();
            writer.Close();

            return sb.ToString();
        }


        [WebMethod(false)]
        public string GetLocationStatus(string companyIdentifier, string locationIdentifier)
        {
            if (!IsAuthorized().IsAuthorized)
            {
                return NOT_AUTHORIZED;
            }

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            XmlWriter writer = XmlTextWriter.Create(sb, settings);
            writer.WriteStartElement("STATUS");

            try
            {
               Common.API.Company comp =Common.API.Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
               Common.API.Locations loc =Common.API.Locations.GetLocation(comp.CompanyId, locationIdentifier);
               Common.API.Dashboard dash = new NEXTEP.Gateway.Common.API.Dashboard(loc.LocationId);

                DataSet ds = dash.GetLocationDataSet(loc.LocationId);

                if (ds != null)
                {
                    if (ds.Tables.Count > 1)
                    {
                        DataTable statsTable = ds.Tables[1];

                        if (statsTable.Rows.Count > 0)
                        {
                            DataRow perfMetrics = statsTable.Rows[0];
                            decimal totalSales;
                            decimal upsells;
                            decimal.TryParse(perfMetrics["dailyvolume"].ToString(), out totalSales);
                            decimal.TryParse(perfMetrics["upsell"].ToString(), out upsells);


                            writer.WriteAttributeString("transactions", perfMetrics["transactions"].ToString());
                            writer.WriteAttributeString("upsellpercent", dash.UpsellPerformance.ToString("#0") + "%");
                            writer.WriteAttributeString("upsellamount", upsells.ToString("C", System.Globalization.CultureInfo.CreateSpecificCulture("en-US")));
                            writer.WriteAttributeString("totalsales", totalSales.ToString("C", System.Globalization.CultureInfo.CreateSpecificCulture("en-US")));
                            writer.WriteAttributeString("avetranstime", perfMetrics["averagetransactiontime"].ToString() + " sec");
                            writer.WriteAttributeString("upsellimage", GetUpsellImageName(dash.UpsellPerformance));
                            if (perfMetrics["lastactivitydate"] != DBNull.Value)
                            {
                                DateTime date = DateTime.Parse(perfMetrics["lastactivitydate"].ToString());
                                writer.WriteAttributeString("lastactivity", date.ToLongDateString() + " " + date.ToShortTimeString());
                            }
                        }
                    }

                    if (ds.Tables.Count > 0)
                    {
                        DataTable devicesTable = ds.Tables[0];

                        Dashboard.DeviceStatusDisplay statusDisplay;
                        string preferredStatus;
                        foreach (DataRow dr in devicesTable.Rows)
                        {
                            try
                            {
                                preferredStatus = dr["preferredstatus"].ToString();
                            }
                            catch
                            {
                                preferredStatus = string.Empty;
                            }

                            statusDisplay = dash.GetDeviceStatus(loc.LocationId, dr["device"].ToString(), dr["statustype"].ToString(), dr["status"].ToString(), preferredStatus, dr["azuremynextepstatus"].ToString(), dr["azurelicensingstatus"].ToString(), dr["azurepublic1status"].ToString(), dr["azurepublic2status"].ToString());

                            //not showing child devices for now.
                            if (!statusDisplay.IsChild)
                            {
                                writer.WriteStartElement("DEVICE");

                                writer.WriteAttributeString("device", dr["device"].ToString().ToUpper());
                                writer.WriteAttributeString("statustext", statusDisplay.StatusText);
                                writer.WriteAttributeString("statuscolor", statusDisplay.StatusColor);

                                if (Dashboard.IsDeviceEnablable(dr["statustype"].ToString()))
                                {
                                    writer.WriteAttributeString("canenable", "true");
                                }
                                else
                                {
                                    writer.WriteAttributeString("canenable", "false");
                                }

                                writer.WriteAttributeString("statustype", dr["statustype"].ToString());

                                //isenabled is if the switch is on or off. This is a combination of looking at the status and the preferred status
                                writer.WriteAttributeString("isenabled", statusDisplay.IsEnabled.ToString().ToLower());
                                writer.WriteEndElement();
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            writer.WriteEndElement();
            writer.Close();

            return sb.ToString();
        }


     


        /// <summary>
        /// sets the status for a device. will send a message to the kiosk server to turn the device on or off
        /// This works just like hitting the enable/disable button on the mynextep dashboard
        /// </summary>
        [WebMethod(false)]
        public string SetDeviceStatus(string companyIdentifier, string locationIdentifier, string pcid, string statusType, string enabled)
        {
            IsAuthorizedResult result = IsAuthorized();

            if (!result.IsAuthorized)
            {
                return NOT_AUTHORIZED;
            }
            else
            {
                string userName = Context.User.Identity.Name;
                if (!IsPermissionAuthorized(result.CurrentUser, Permissions.Dashboard_Access, companyIdentifier))
                {
                    return NOT_AUTHORIZED;
                }
            }

            try
            {
                if (statusType == "onlineordering")
                {
                    //only update OO in this case...
                    Locations loc = Locations.GetLocation(Company.GetCompanyFromCompanyIdentifier(companyIdentifier).CompanyId, locationIdentifier);
                    loc.IsOrderDeliveryEnabled = bool.Parse(enabled);
                    loc.Update();
                }
                else if (statusType == "mobileapp")
                {
                    /*
                    Locations loc = Locations.GetLocation(Company.GetCompanyFromCompanyIdentifier(companyIdentifier).CompanyId, locationIdentifier);
                    if (Modules.GetDataBaseType(loc.CompanyId) != Modules.DataBaseType.Deli)
                    {
                        string serviceUrl = Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;

                        Management mgt = new Management();
                        mgt.Url = serviceUrl;
                        mgt.UpdateMobileLocation(loc.CompanyIdentifier, loc.LocationIdentifier, bool.Parse(enabled), true);
                    }
                    */
                }
                else
                {
                    bool enabledFlag = false;
                    bool.TryParse(enabled, out enabledFlag);

                    string status = enabledFlag ? "Idle" : "Offline";

                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml("<REQUESTSTATUSCHANGE reqpcid='" + pcid + "' pcid='" + pcid + "' pcstatus='" + status + "' />");

                    NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(companyIdentifier, locationIdentifier, doc.DocumentElement);
            
                    Logger.Publish(NEXTEP.Log.LogLevel.Debug, "MobileAccess.SetDeviceStatus() - " + doc.OuterXml);

                    Dashboard.UpdateLocationStatusXML(companyIdentifier, locationIdentifier, pcid, statusType, status);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return ERROR;
            }

            return SUCCESS;
        }


        private string GetUpsellImageName(decimal upsellPerformance)
        {
            try
            {
                if (upsellPerformance > 30)
                {
                    return "31.png";
                }
                else
                {
                    return Convert.ToInt32(upsellPerformance + 1).ToString() + ".png";
                }
            }
            catch
            {
                return "1.png";
            }
        }

        /// <summary>
        /// Returns a subset of the items.xml for display on the mobile device. the XML has been heavily stripped for fastest download.
        /// For now just returning all items. could filter and add params for paging (e.g. int numRows, int page)
        /// </summary>
        [WebMethod(false)]
        public string GetItems(string companyIdentifier, string locationIdentifier)
        {
            if (!IsAuthorized().IsAuthorized)
            {
                return NOT_AUTHORIZED;
            }

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            XmlWriter writer = XmlTextWriter.Create(sb, settings);
            writer.WriteStartElement("ITEMS");

            try
            {
                //this is what the returned xml will look like. chopped off the attributes to save space
                //<ITEMS><I p="123" a="1.00" b="button text" e="true" /></ITEMS>
                           
                Company comp = Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
                Locations loc = Locations.GetLocation(comp.CompanyId, locationIdentifier);

                //TODO: getting the entire order process will NOT be efficient at all. look at way to clean/speed this up 
                //should just get the xml from the locationmenus  table directly and loop through that. that would be only 1 query vs all that logic to create the order process objects

                //get the orderprocess for this location and loop through all the items to generate the returned xml...
                string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(loc.Company, loc.LocationId);
                OrderProcess.OrderProcess op = new NEXTEP.Gateway.OrderProcess.OrderProcess(loc.Company, new Guid(loc.LocationId), locationMenuId, false, true);

                DataTable dt = op.GetItemsDataTable();
                DataView dv = dt.DefaultView;
                dv.Sort = "ButtonText ASC";
                
                string btext;
                
                foreach(DataRowView dr in dv)
                {
                    btext = dr["ButtonText"].ToString() ?? string.Empty;

                    //only send down items with button text
                    if (btext.Trim().Length > 0)
                    {
                        decimal priceValue = 0; ;
                        decimal.TryParse(dr["Price"].ToString(), out priceValue);

                        writer.WriteStartElement("I");
                        writer.WriteAttributeString("p", dr["POSId"].ToString());
                        writer.WriteAttributeString("e", Convert.ToBoolean(dr["Enabled"]) ? "t" : "f");
                        writer.WriteAttributeString("a", priceValue.ToString("0.00"));
                        writer.WriteAttributeString("b", dr["ButtonText"].ToString());
                        writer.WriteEndElement();
                    }
                }

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            writer.WriteEndElement();
            writer.Close();

            return sb.ToString();

        }


        /// <summary>
        /// returns true if the user has full rights to the passed in role
        /// </summary>
        private bool IsPermissionAuthorized(Users user, Permissions permission, string companyIdentifier)
        {
            NEXTEP.Gateway.Common.Provider.NextepRoleProvider provider = (NEXTEP.Gateway.Common.Provider.NextepRoleProvider)Roles.Provider;
            NEXTEP.Gateway.Common.Enumerations.PermissionRights rights = provider.GetRightsForPermission(user, permission);

            if (rights == Common.Enumerations.PermissionRights.ReadOnly && "NQA,NEX,NDE,NHT".Contains(companyIdentifier))
            {
                rights = Common.Enumerations.PermissionRights.Full;
            }

            return (rights == Common.Enumerations.PermissionRights.Full);
        }

        /// <summary>
        /// update the data for a single item. will do a single item publish of an item 
        /// </summary>
        [WebMethod(false)]
        public string UpdateItem(string companyIdentifier, string locationIdentifier, string posid, string price, string enabled)
        {

            IsAuthorizedResult result = IsAuthorized();

            if (!result.IsAuthorized)
            {
                return NOT_AUTHORIZED;
            }
            else
            {
                string userName = Context.User.Identity.Name;
                if (!IsPermissionAuthorized(result.CurrentUser, Permissions.MenuManagement_PriceManagement, companyIdentifier) &&
                    !IsPermissionAuthorized(result.CurrentUser, Permissions.MenuManagement_Access, companyIdentifier))
                {
                    return NOT_AUTHORIZED;
                }
            }

            try
            {
                bool enabledValue = false;
                bool.TryParse(enabled, out enabledValue);

                decimal priceValue = 0m;
                if (decimal.TryParse(price, out priceValue))
                {
                    //update the price in the database and the stored xml file. Need to do pain in the butt logic
                    //for ensuring if item is overriding a order process that it inserts properly into the db.
                    Company comp = Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
                    Locations loc = Locations.GetLocation(comp.CompanyId, locationIdentifier);

                    string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(loc.Company, loc.LocationId);

                    //update the database's version of the item
                    OrderProcess.OrderProcess op = new NEXTEP.Gateway.OrderProcess.OrderProcess(loc.Company, new Guid(loc.LocationId), locationMenuId, false, false);
                    op.Items.UpdateItemByPOSID(posid, priceValue, enabledValue);

                    //call a command to update the item in the local server's items.xml
                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml("<UPDATEITEM posid='" + posid + "' price='" + priceValue.ToString("0.00") + "' enabled='" + enabledValue.ToString().ToLower() + "' locationid='" + locationIdentifier + "' />");

                    NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(companyIdentifier, locationIdentifier, doc.DocumentElement);
            
                }
                else
                {
                    //bad price! 
                    return ERROR;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return ERROR;
            }

            return SUCCESS;
        }


        /// <summary>
        /// returns all the reports available to be run for this company
        /// Will only return single location reports for now
        /// </summary>
        [WebMethod(false)]
        public string GetAvailableReports(string companyIdentifier)
        {
            IsAuthorizedResult result = IsAuthorized();
            if (!result.IsAuthorized)
            {
                return NOT_AUTHORIZED;
            }
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            XmlWriter writer = XmlTextWriter.Create(sb, settings);
            writer.WriteStartElement("REPORTS");

            try
            {

               Common.API.Company comp =Common.API.Company.GetCompanyFromCompanyIdentifier(companyIdentifier);

                DataSet ds =Common.API.Reports.GetReportsByCompany(comp.CompanyId, result.CurrentUser.SecurityProfileId.Value);

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    if (dr["IsCompanyAllowed"].ToString() == "1")
                    {
                       Common.API.Reports currentReport = new Reports(dr);
                        if (currentReport.IsMobileAccessible)
                        {
                            writer.WriteStartElement("REPORT");
                            writer.WriteAttributeString("name", currentReport.Name);
                            writer.WriteAttributeString("cat", currentReport.Category);
                            writer.WriteAttributeString("usedate", currentReport.HasSetting(ReportSettingType.Date).ToString().ToLower());
                            writer.WriteAttributeString("uselocation", currentReport.HasSetting(ReportSettingType.Location).ToString().ToLower());
                            writer.WriteAttributeString("formats", ((int)currentReport.Formats).ToString());
                            writer.WriteEndElement();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            writer.WriteEndElement();
            writer.Close();

            return sb.ToString();

        }

        /// <summary>
        /// update the data for a single item. will do a single item publish of an item 
        /// </summary>
        [WebMethod(false)]
        public string RunReport(string companyIdentifier, string locationIdentifier, string reportName, string startDate, string endDate, string format)
        {
            if (!IsAuthorized().IsAuthorized)
            {
                return NOT_AUTHORIZED;
            }

            try
            {
                Company comp = Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
                Locations loc = Locations.GetLocation(comp.CompanyId, locationIdentifier);

                Common.API.ReportSettings settings = new NEXTEP.Gateway.Common.API.ReportSettings();
                settings.CompanyIdentifier = companyIdentifier;
                settings.ReportName = reportName;
                Reports.ReportFormats newFormat;

                if (settings.Report.Formats == Reports.ReportFormats.TextAndGraph)
                {
                    //only allow setting of format for reports that can be either text or graph
                    switch (format)
                    {
                        case "2":
                            newFormat = Reports.ReportFormats.Graph;
                            break;
                        case "1":
                        default:
                            newFormat = Reports.ReportFormats.Text;
                            break;
                    } 
                }
                else
                {
                    newFormat = settings.Report.Formats;
                }

                settings.Format = newFormat.ToString();
                settings.ReportName = reportName;

                
                settings.ReportParamLocation = loc.Name;
                if (settings.Report.HasSetting(ReportSettingType.Details))
                {
                    settings.Details = "False";
                }

                if (settings.Report.HasSetting(ReportSettingType.Location))
                {
                    settings.Location = locationIdentifier;
                }

                if (settings.Report.HasSetting(ReportSettingType.Date))
                {
                    settings.StartDate = startDate;
                    settings.EndDate = endDate;
                }

                if (settings.Report.HasSetting(ReportSettingType.DataLabels))
                {
                    settings.ReportParamDataLabels = bool.FalseString;
                }

                //TODO, once iNEXTEP starts sending plu data use it!
                if (settings.Report.HasSetting(ReportSettingType.PLUInfo))
                {
                    settings.PLUStart = " ";
                    settings.PLUEnd= " ";
                }


                LocalReport lr = new LocalReport();
                //string report = System.IO.File.ReadAllText(System.IO.Path.Combine(Context.Request.MapPath(Context.Request.ApplicationPath), settings.GetFullFilePath()));
                //report = report.Replace("<InteractiveWidth>8.5in</InteractiveWidth>", "<InteractiveWidth>6.5in</InteractiveWidth>");
                //report = report.Replace("<Width>6in</Width>", "<Width>4in</Width>");
                //System.IO.StringReader sr = new System.IO.StringReader(report);
                //lr.LoadReportDefinition(sr);
                lr.ReportPath = settings.GetFullFilePath();
                
                //for optimal performance return TIF for single page charts reports and PDFS for all other 
                byte[] reportBytes;
                string fileName;
                string contentType;
                if (newFormat == Reports.ReportFormats.Graph)
                {
                    if (settings.IsServerReport)
                    {
                        ServerReport sr = new ServerReport();
                        reportBytes = ReportUtility.ProcessAndRenderReport(sr, settings, ReportSettings.ReportRenderFormat.Image);
                    }
                    else
                    {
                        reportBytes = ReportUtility.ProcessAndRenderReport(lr, settings, ReportSettings.ReportRenderFormat.Image);
                    }
                    fileName = "Report.tiff";
                    contentType = "impage/tiff";
                }
                else
                {
                    if (settings.IsServerReport)
                    {
                        ServerReport sr = new ServerReport();
                        reportBytes = ReportUtility.ProcessAndRenderReport(sr, settings, ReportSettings.ReportRenderFormat.Image);
                    }
                    else
                    {
                        reportBytes = ReportUtility.ProcessAndRenderReport(lr, settings, ReportSettings.ReportRenderFormat.Image);
                    }
                    fileName = "Report.pdf";
                    contentType = "application/pdf";
                }
                

                if (reportBytes != null && reportBytes.Length > 0)
                {
                    string attachment = "attachment; filename=" + fileName;
                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.ClearHeaders();
                    HttpContext.Current.Response.ClearContent();
                    HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                    HttpContext.Current.Response.ContentType = contentType;
                    HttpContext.Current.Response.AddHeader("Pragma", "public");
                    Context.Response.BinaryWrite(reportBytes);
                    Context.Response.Flush();
                    Context.Response.End();
                }
                else
                {
                    throw new Exception("MobileAccess.RunReport() - The executed report returned no data! Settings: " + settings.ToXml());
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
                return SUCCESS; //this is ok, will happen since the response was terminated
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            
            return ERROR;
        }


        /// <summary>
        /// Retuns the menuboards.xml and a list of all avaiable ads that can be used on playlistss
        /// </summary>
        /// <param name="companyIdentifier"></param>
        /// <param name="locationIdentifier"></param>
        /// <returns></returns>
        [WebMethod(false)]
        public string GetMenuBoardsAndMedia(string companyIdentifier, string locationIdentifier)
        {
            if (!IsAuthorized().IsAuthorized)
            {
                return NOT_AUTHORIZED;
            }

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            XmlWriter writer = XmlTextWriter.Create(sb, settings);
            writer.WriteStartElement("MENUBOARDRESP");

            try
            {
                Company comp = Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
                Locations loc = Locations.GetLocation(comp.CompanyId, locationIdentifier);
                string theme = loc.Theme.ThemeName;


               Common.API.MenuManagement menu = new MenuManagement(loc.Company,loc.LocationId, MenuManagement.MenuManagementSource.LastPublished);
                string menuBoards = menu.MenuBoardsXml.Replace("<?xml version=\"1.0\" encoding=\"utf-8\"?>", string.Empty);
                string dayparts = menu.DayPartsXml.Replace("<?xml version=\"1.0\" encoding=\"utf-8\"?>", string.Empty);



                //reorder the xml to be the same as the index...
                XmlDocument menuBoardsDoc = new XmlDocument();
                menuBoardsDoc.LoadXml(menuBoards);
                writer.WriteStartElement("MENUBOARDS");
                int mbId = 1;
                XmlElement menuBoardXml = (XmlElement)menuBoardsDoc.DocumentElement.SelectSingleNode("./MENUBOARD[@id = '" + mbId + "']");
                while (menuBoardXml != null)
                {
                    writer.WriteRaw(menuBoardXml.OuterXml);
                    mbId++;
                    menuBoardXml = (XmlElement)menuBoardsDoc.DocumentElement.SelectSingleNode("./MENUBOARD[@id = '" + mbId + "']");
                }
                writer.WriteEndElement();


                writer.WriteRaw(dayparts);

                
                //get the available ads
                writer.WriteStartElement("ADS");
                DataView dv =Common.API.MediaManagement.GetMedia(comp.CompanyId, theme, "Banners");
                foreach (DataRow dr in dv.Table.Rows)
                {
                    writer.WriteStartElement("AD");
                    writer.WriteValue(dr["FileName"].ToString());
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();

                //get the available back grounds
                writer.WriteStartElement("BGS");
                dv =Common.API.MediaManagement.GetMedia(comp.CompanyId, theme, "Other");
                foreach (DataRow dr in dv.Table.Rows)
                {
                    writer.WriteStartElement("BG");
                    writer.WriteValue(dr["FileName"].ToString());
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
                
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            writer.WriteEndElement();
            writer.Close();

            return sb.ToString();
        }




        /// <summary>
        /// Saves changes to a single menuboard
        /// </summary>
        [WebMethod(false)]
        public string SaveMenuBoard(string companyIdentifier, string locationIdentifier, string menuBoardSaveXml)
        {
          
            IsAuthorizedResult result = IsAuthorized();

            if (!result.IsAuthorized)
            {
                return NOT_AUTHORIZED;
            }
            else
            {
                //must have menu management to save DDMD changes
                string userName = Context.User.Identity.Name;
                if (!IsPermissionAuthorized(result.CurrentUser, Permissions.MenuManagement_Access, companyIdentifier))
                {
                    return NOT_AUTHORIZED;
                }
            }

            string menuBoardXml = string.Empty;
            try
            {
               // menuBoardSaveXml = menuBoardSaveXml.Replace("&amp;", "&");

                /* example xml when resequencing
                 <MENUBOARDS>
                    <MENUBOARD id="1" newid="1"/>
                    <MENUBOARD id="3" newid="2"/>
                    <MENUBOARD id="2" newid="3"/>
                    <MENUBOARD id="4" newid="4"/>
                    <MENUBOARD id="5" newid="5"/>
                </MENUBOARDS> 
                
                 *example xml when saving a single board...
                <MENUBOARDS>
                    <MENUBOARD id="1" newdaypart="Thursdays" newbackground="Empty.swf">
                    <NEWPLAYLIST id="0" imageduration="58" ad="Video.swf" ad2="Chalk-Ad02.swf" trackimpressions="true">
                        <AD>Video.swf</AD><AD>Chalk-Ad02.swf</AD>
                    </NEWPLAYLIST>
                    <NEWPLAYLIST id="1" imageduration="5" ad="" ad2="" trackimpressions="true"/>
                    </MENUBOARD>
                </MENUBOARDS>
                */

                //first get the existing menuboard xml
                Company comp = Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
                Locations loc = Locations.GetLocation(comp.CompanyId, locationIdentifier);
               Common.API.MenuManagement menu = new MenuManagement(loc.Company, loc.LocationId, MenuManagement.MenuManagementSource.LastPublished);
                XmlDocument liveMenuBoardDoc = new XmlDocument();
                liveMenuBoardDoc.LoadXml(menu.MenuBoardsXml);

                XmlDocument updateMenuBoardDoc = new XmlDocument();
                updateMenuBoardDoc.LoadXml(menuBoardSaveXml);
                int mbId;
                       
                //loop through the update xml and make needed changes to the actual xml...
                XmlElement updateMenuBoardXml;
                XmlElement liveMenuBoardXml;
                XmlNodeList uodateMenuBoardList = updateMenuBoardDoc.DocumentElement.SelectNodes("./MENUBOARD");
                for (int i = 0; i < uodateMenuBoardList.Count; i++)
                {
                    //get the update xml and the matching live xml that the update will be applied too
                    updateMenuBoardXml = (XmlElement)uodateMenuBoardList[i];
                    string id = updateMenuBoardXml.GetAttribute("id");
                    liveMenuBoardXml = (XmlElement)liveMenuBoardDoc.DocumentElement.SelectSingleNode("./MENUBOARD[@id = '" + id + "']");

                    //make the changes based on whathte update xml has
                    string newid = updateMenuBoardXml.GetAttribute("newid");
                    if (newid.Length > 0)
                    {
                        if (int.TryParse(newid, out mbId))
                        {
                            liveMenuBoardXml.SetAttribute("id", newid);
                        }
                    }

                    string newdaypart = updateMenuBoardXml.GetAttribute("newdaypart");
                    if (newdaypart.Length > 0)
                    {
                        liveMenuBoardXml.SetAttribute("daypart", newdaypart);
                    }

                    string newbackground = updateMenuBoardXml.GetAttribute("newbackground");
                    if (newbackground.Length > 0)
                    {
                        liveMenuBoardXml.SetAttribute("menubg", newbackground);
                    }

                    if (updateMenuBoardXml.Attributes["ad"] != null)
                    {
                        liveMenuBoardXml.SetAttribute("ad", updateMenuBoardXml.GetAttribute("ad"));
                        liveMenuBoardXml.SetAttribute("ad2", updateMenuBoardXml.GetAttribute("ad2"));
                    }

                    XmlNodeList playLists = updateMenuBoardXml.SelectNodes("NEWPLAYLIST");
                    
                    XmlElement updatePlayListXml;
                    XmlElement livePlayListXml;
                    for (int j = 0; j < playLists.Count; j++)
                    {
                        updatePlayListXml = (XmlElement)playLists[j];

                        string plId = updatePlayListXml.GetAttribute("id");
                        
                        livePlayListXml = (XmlElement)liveMenuBoardXml.SelectSingleNode("./PLAYLIST[@id = '" + plId + "']");
                        
                        if (livePlayListXml == null)
                        {
                            livePlayListXml = liveMenuBoardDoc.CreateElement("PLAYLIST");
                            liveMenuBoardXml.AppendChild(livePlayListXml);
                        }
                        livePlayListXml.SetAttribute("id", plId);
                        livePlayListXml.SetAttribute("imageduration", updatePlayListXml.GetAttribute("imageduration"));
                       
                        livePlayListXml.SetAttribute("trackimpressions", updatePlayListXml.GetAttribute("trackimpressions"));

                        //copy the inner ads over
                        livePlayListXml.InnerXml = updatePlayListXml.InnerXml;
                    }
                }


                //menuBoardXml = liveMenuBoardDoc.OuterXml;

                //reorder everthing to make sure the sequence matches the id....
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                XmlWriter writer = XmlTextWriter.Create(sb, settings);
                writer.WriteStartElement("MENUBOARDS");

                //copy the attributes...
                foreach (XmlAttribute attr in liveMenuBoardDoc.DocumentElement.Attributes)
                {
                    writer.WriteAttributeString(attr.Name, attr.Value);
                }

                mbId = 1;
                liveMenuBoardXml = (XmlElement)liveMenuBoardDoc.DocumentElement.SelectSingleNode("./MENUBOARD[@id = '" + mbId + "']");
                while (liveMenuBoardXml != null)
                {
                    writer.WriteRaw(liveMenuBoardXml.OuterXml);
                    mbId++;
                    liveMenuBoardXml = (XmlElement)liveMenuBoardDoc.DocumentElement.SelectSingleNode("./MENUBOARD[@id = '" + mbId + "']");
                }
                writer.WriteEndElement();
                writer.Close();

                menuBoardXml = sb.ToString();

                Common.API.MenuManagement.SaveMenuBoardsToLive(companyIdentifier, locationIdentifier, menuBoardXml);

                //create the saveadmin command to send to the kiosk
                sb = new System.Text.StringBuilder();
                writer = System.Xml.XmlTextWriter.Create(sb);
                writer.WriteStartElement("SAVEADMIN");
                writer.WriteAttributeString("locationid", locationIdentifier);
                writer.WriteAttributeString("source", "0"); //0 source is for mynextep
                writer.WriteAttributeString("sourcetext", "MobileAccess Publish by user: " + result.CurrentUser.UserName);
                       
                writer.WriteRaw(menuBoardXml);
                writer.WriteEndElement();
                writer.Close();
                System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                doc.LoadXml(sb.ToString());
                
                NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(companyIdentifier, locationIdentifier, doc.DocumentElement);
            }
            catch(Exception ex)
            {
               Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational,"Error saving menuboard. SaveXml:\n" + menuBoardSaveXml + "\n\n\nMenuBoardXml:\n" + menuBoardXml );
                Logger.Publish(ex);
                return ERROR;
            }



         

            return SUCCESS;
        }
    }
}
