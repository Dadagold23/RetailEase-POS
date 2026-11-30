using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Configuration;
using System.Xml;
using System.Web;
using System.Linq;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Utilities;
using System.IO;
using NEXTEP.Gateway.OrderProcess;
using NEXTEP.Log;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Common.API
{
    public class MenuManagement
    {
        #region PROPERTIES

        public enum MenuManagementSource
        {
            /// <summary>
            /// the version of the XML last published to a location
            /// </summary>
            LastPublished = 0,
            /// <summary>
            /// the version of the XMl last saved to mynextep, but not yet published
            /// </summary>
            Saved = 1,
        }


        private string _MenuName = null;
        public string MenuName
        {
            get { return _MenuName; }
        }


        private string _LocationMenuId = null;
        public string LocationMenuId
        {
            get { return _LocationMenuId; }
            set { _LocationMenuId = value; }
        }

        private string _OrderProcessId = string.Empty;
        public string OrderProcessId
        {
            get { return _OrderProcessId; }
        }


        public bool HasData { get; set; }

        private bool _waitingOnConfirmation;

        public bool WaitingOnPublishConfirmation
        {
            get { return _waitingOnConfirmation; }
            set { _waitingOnConfirmation = value; }
        }


        private string _MenusXml = string.Empty;
        public string MenusXml
        {
            get { return _MenusXml; }
        }

        private string _EOSMenusXml = string.Empty;
        public string EOSMenusXml
        {
            get { return _EOSMenusXml; }
        }

        private string _ItemsXml = string.Empty;
        public string ItemsXml
        {
            get { return _ItemsXml; }
        }

        private string _DayPartsXml = string.Empty;
        public string DayPartsXml
        {
            get { return _DayPartsXml; }
        }

        private string _UDFXml = string.Empty;
        public string UDFXml
        {
            get { return _UDFXml; }
        }

        private string _TemplatesXml;
        public string TemplatesXml
        {
            get
            {
                if (_TemplatesXml == null)
                {
                    Common.API.Locations loc = Locations.GetLocation(_locationId);
                    Common.API.Company comp = Company.GetCompany(loc.CompanyId);
                    Common.API.Themes theme = new Themes(loc.ThemeId);
                    _TemplatesXml = Templates.GetKioskTemplateXml(comp, loc, theme.ThemeName);
                }
                return _TemplatesXml;
            }
        }

        /// <summary>
        /// Helper method to get the system XML from the database using the location id.
        /// </summary>
        /// <param name="location"></param>
        /// <returns></returns>
        public static string GetSystemXml(string locationId)
        {
            Common.API.Locations location = Common.API.Locations.GetLocation(locationId);
            return GetSystemXml(location);
        }

        /// <summary>
        /// Helper method to get the system XML from the database using the location object.
        /// </summary>
        /// <param name="location"></param>
        /// <returns></returns>
        public static string GetSystemXml(Common.API.Locations location)
        {
            string result = new NEXTEP.Gateway.Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.SystemXml, location).GetConfiguration();
            if (string.IsNullOrEmpty(result))
            {
                result = "<SYSTEM />";
            }
            return result;
        }

        private string _MenuBoardsXml = string.Empty;
        public string MenuBoardsXml
        {
            get { return _MenuBoardsXml; }
        }

        private string _MenuBoardTemplatesXml;
        public string MenuBoardTemplatesXml
        {
            get
            {
                if (_MenuBoardTemplatesXml == null)
                {
                    Common.API.Locations loc = Locations.GetLocation(_locationId);
                    Common.API.Company comp = Company.GetCompany(loc.CompanyId);
                    Common.API.Themes theme = new Themes(loc.ThemeId);
                    _MenuBoardTemplatesXml = Templates.GetMenuBoardTemplateXml(comp, theme.ThemeName);
                }
                return _MenuBoardTemplatesXml;
            }
        }

        private string _eosTemplatesXml;
        public string EOSTemplatesXml
        {
            get
            {
                if (_eosTemplatesXml == null)
                {
                    Common.API.Locations loc = Locations.GetLocation(_locationId);
                    Common.API.Company comp = Company.GetCompany(loc.CompanyId);
                    Common.API.Themes theme = new Themes(loc.ThemeId);
                    _eosTemplatesXml = Templates.GetEOSTemplateXml(comp, loc, theme.ThemeName);
                }
                return _eosTemplatesXml;
            }
        }

        private string _ddmdTemplatesXml;
        public string DDMDTemplates
        {
            get
            {
                if (_ddmdTemplatesXml == null)
                {
                    Common.API.Locations loc = Locations.GetLocation(_locationId);
                    Common.API.Company comp = Company.GetCompany(loc.CompanyId);
                    Common.API.Themes theme = new Themes(loc.ThemeId);
                    _ddmdTemplatesXml = Templates.GetDDMDTemplateXml(comp, loc, theme.ThemeName);
                }
                return _ddmdTemplatesXml;
            }
        }

        private string _ddmdXml = string.Empty;
        public string DDMDXml
        {
            get
            {
                return _ddmdXml;
            }
        }

        private string _priceLevelsXml = string.Empty;
        public string PriceLevelsXml
        {
            get
            {
                return _priceLevelsXml;
            }
        }

        private string _locationId = null;

        #endregion


        public MenuManagement(Company company, string locationId, MenuManagementSource source)
        {
            Constructor(company, locationId, null, source);
        }

        public MenuManagement(Company company, string locationId, string locationMenuId, MenuManagementSource source)
        {
            Constructor(company, locationId, locationMenuId, source);
        }
        /// <summary>
        /// Retrieves XML from either saved data or last loaded (LocatioMenuSaves or LocationMenus tables)
        /// </summary>

        public void Constructor(Company company, string locationId, string locationMenuId, MenuManagementSource source)
        {

            HasData = false;
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);

            _locationId = locationId;
            DataSet ds = null;
            DataRow dr;
            bool IsLoaded = false;
            try
            {
                if (locationMenuId == null)
                {
                    locationMenuId = FindActiveLocationMenuId(company, locationId);
                }

                // When locationId is not passed through SavedMenus page, this runs everytime menu page is loaded.
                if (source == MenuManagementSource.Saved) //double check it has a saved coyp before trying to load it
                {
                    // Determines if the menu with the Lasstlocation menuid is either saved or loaded , returens true if menu is looaded and there is no saved copy
                    IsLoaded = Common.API.MenuManagement.IsMenuLoaded(company, locationMenuId, locationId);
                    if (!IsLoaded)
                    {
                        source = MenuManagementSource.Saved;
                    }
                    else
                    {
                        source = MenuManagementSource.LastPublished;
                    }

                }

                ds = GetLocationMenusForUser(company, locationId, locationMenuId, source);// Get the row for menu
                
                if (ds.Tables[0].Rows.Count == 0)
                {
                    throw new Exception("no data exists");
                }

                dr = ds.Tables[0].Rows[0];
                LoadFromDataRow(dr, source);
            }
            finally
            {
                sqlConn.Close();
            }
        }


        /// <summary>
        /// will try to load up saved xml using the passed in audit header. this can be used later for restoring a menu
        /// </summary>
        /// <param name="auditHeaderId"></param>
        public MenuManagement(Company company, Guid locationId, Guid auditHeaderId)
        {
            HasData = false;
            SqlConnection con = null;
            DataRow dr = null;
            try
            {
                con = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);

                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                param[0].Value = locationId;
                param[1] = new SqlParameter("@AuditHeaderId", SqlDbType.UniqueIdentifier);
                param[1].Value = auditHeaderId;

                DataSet ds = SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "LocationMenus_SearchByAudit", param);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    dr = ds.Tables[0].Rows[0];

                    LoadFromDataRow(dr, MenuManagementSource.Saved);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }


        /// <summary>
        /// Loads locationMenus when user logsin
        /// </summary>
        /// <param name="locationId"></param>
        /// <param name="locationMenuId"></param>
        /// <returns></returns>
        public static DataSet GetLocationMenusForUser(Company company, string locationId, string locationMenuId, MenuManagementSource source)
        {


            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
            DataSet ds = new DataSet();
            try
            {

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@LocationMenuId", SqlDbType.Int);
                prm[0].Value = int.Parse(locationMenuId);

                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid (locationId);


                switch (source)
                {
                    case MenuManagementSource.Saved:

                        //load from LocationMenuSaves
                        ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenuSaves_GetLocationMenus", prm);
                        break;

                    case MenuManagementSource.LastPublished:
                    default:
                        //load from LocationMenus
                        ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenus_GetLocationMenus", prm);
                        break;
                }

                return ds;
            }


            finally
            {
                sqlConn.Close();
            }
        }




        // Gets the locationmenuId for the current Session
        public static string GetCurrentLocationMenuId()
        {
            if (HttpContext.Current != null && HttpContext.Current.Session != null
                 && System.Web.HttpContext.Current.Session["LocationMenuId"] != null)
            {
                return System.Web.HttpContext.Current.Session["LocationMenuId"].ToString();
            }

            return null;
        }

        public static void SetCurrentLocationMenuId(string locationMenuId)
        {
            if (HttpContext.Current != null && HttpContext.Current.Session != null)
            {
                System.Web.HttpContext.Current.Session["LocationMenuId"] = locationMenuId;
            }
        }


        /// <summary>
        /// Finds the Active/last published  menuId for the  location to load for the user, if user table doesn't have any working menuId
        /// </summary>
        /// <param name="locationId"></param>
        /// <returns></returns>

        public static string FindActiveLocationMenuId(Company company, string locationId)
        {
            string locationMenuId = string.Empty;
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);

            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 128);
                prm[0].Value = locationId;

                ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenus_FindActiveLocationMenuId", prm);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    Logger.Publish(LogLevel.Informational, "MenuManagement.FindActiveLocationMenuId: Unable to find active LocationMenuId for user ");
                }
                //return ds.Tables[0];
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    locationMenuId = ds.Tables[0].Rows[0][0].ToString();
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return locationMenuId;
        }


        private void LoadFromDataRow(DataRow dr, MenuManagementSource source)
        {
            //load properties
            this._LocationMenuId = dr["LocationMenuId"].ToString();
            this._MenusXml = dr["menusXml"].ToString();
            this._MenuName = dr["name"].ToString();
            this._ItemsXml = dr["itemsXml"].ToString();
            this._DayPartsXml = dr["daypartsXml"].ToString();
            if (dr["udfXml"] != DBNull.Value)
            {
                this._UDFXml = dr["udfXml"].ToString();
            }

            if (dr["menuboardsXml"] != DBNull.Value)
            {
                this._MenuBoardsXml = dr["menuboardsXml"].ToString();

                XmlDocument menuBoardDoc = new XmlDocument();
                menuBoardDoc.LoadXml(this._MenuBoardsXml);
                XmlNodeList generatedItems = menuBoardDoc.DocumentElement.SelectNodes("//MENUITEM[@generated = 'true']");

                for (int nodeCount = generatedItems.Count - 1; nodeCount >= 0; nodeCount--)
                {
                    generatedItems[nodeCount].ParentNode.RemoveChild(generatedItems[nodeCount]);
                }

                this._MenuBoardsXml = menuBoardDoc.OuterXml;
            }
            if (dr["priceLevelsXml"] != DBNull.Value)
            {
                this._priceLevelsXml = dr["priceLevelsXml"].ToString();
            }
            else
            {
                this._priceLevelsXml = "<pricelevels/>";
            }
            if (dr["ddmdXml"] != DBNull.Value)
            {
                this._ddmdXml = dr["ddmdXml"].ToString();
            }
            if (dr["eosmenusXml"] != DBNull.Value)
            {
                this._EOSMenusXml = dr["eosmenusXml"].ToString();
            }

            if (source == MenuManagementSource.LastPublished)
            {
                if (dr["IsWaiting"] != DBNull.Value)
                {
                    WaitingOnPublishConfirmation = Convert.ToBoolean(dr["IsWaiting"]);
                }
                else
                {
                    WaitingOnPublishConfirmation = false;
                }
            }

            HasData = true;
        }

        /// <summary>
        /// Checks for saved data and returns true or false
        /// </summary>

        public static bool SavedDataExists(Company company, string locationId, string locationMenuId)
        {
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
            try
            {
                DataSet ds;
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 128);
                prm[0].Value = locationId;
                prm[1] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar);
                prm[1].Value = locationMenuId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenuSaves_SaveExistsForLocation", prm);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void SaveLocationItemXmlToLive(Company company, string locationId, string itemsXml, Guid auditHeaderId, string locationMenuId)
        {
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
            try
            {
                string newItems;
                newItems = itemsXml;
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                prm[1] = new SqlParameter("@itemsXml", SqlDbType.Xml);
                prm[1].Value = newItems;
                prm[2] = new SqlParameter("@AuditHeaderId", SqlDbType.UniqueIdentifier);
                prm[2].Value = auditHeaderId;
                prm[3] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar);
                prm[3].Value = locationMenuId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenus_SaveLocationItemXml", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void SaveLocationMenuDataToLive(string companyId, string locationId, string menusXml, Guid auditHeaderId, string locationMenuId, string userId)
        {
            SqlConnection sqlConn = Database.GetConnectionForMyMenus(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier)
                {
                    Value = new Guid(locationId)
                };
                prm[1] = new SqlParameter("@menusXml", SqlDbType.Xml)
                {
                    Value = menusXml
                };
                prm[2] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier)
                {
                    Value = new Guid(userId)
                };
                prm[3] = new SqlParameter("@AuditHeaderId", SqlDbType.UniqueIdentifier)
                {
                    Value = auditHeaderId
                };
                
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenus_SaveLocationMenuData", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="locationId"></param>
        /// <returns></returns>

        public static void SaveToSavedCopy(Company company, string locationMenuId, string locationId, string menusXml, string itemsXml, string daypartsXml,
        string udfXml, string systemXml, string pricelevelsXml, string menuBoardsXml, string eosMenusXml, string ddmdXml,
        Guid? auditHeaderId)
        {
            //Locations loc = Locations.GetLocation(locationId);
            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"MenuManagement.SaveLocationMenus has been called for location: {locationId} | LocationMenuId: {locationMenuId}");

            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
            try
            {
                string newItems;
                newItems = itemsXml;

                SqlParameter[] prm = new SqlParameter[15];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 128);
                prm[0].Value = locationId;

                prm[1] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar, 128);
                prm[1].Value = locationMenuId;

                prm[2] = new SqlParameter("@menusXml", SqlDbType.Xml);
                prm[2].Value = menusXml;
                prm[3] = new SqlParameter("@itemsXml", SqlDbType.Xml);
                prm[3].Value = newItems;

                prm[4] = new SqlParameter("@daypartsXml", SqlDbType.Xml);
                prm[4].Value = daypartsXml;

                prm[5] = new SqlParameter("@udfXml", SqlDbType.Xml);
                prm[5].Value = udfXml;

                prm[6] = new SqlParameter("@mediaXml", SqlDbType.Xml);
                prm[6].Value = "<MEDIA />";

                prm[7] = new SqlParameter("@systemXml", SqlDbType.Xml);
                prm[7].Value = systemXml;

                prm[8] = new SqlParameter("@pricelevelsXml", SqlDbType.Xml);
                prm[8].Value = pricelevelsXml;

                prm[9] = new SqlParameter("@eosMenusXml", SqlDbType.Xml);
                prm[9].Value = eosMenusXml;

                prm[10] = new SqlParameter("@ddmdXml", SqlDbType.Xml);
                prm[10].Value = ddmdXml;

                prm[11] = new SqlParameter("@menuboardsXml", SqlDbType.Xml);
                prm[11].Value = menuBoardsXml;

                prm[12] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                if (Users.GetCurrentLoggedInUserId() != Guid.Empty)
                {
                    prm[12].Value = Users.GetCurrentLoggedInUserId();
                }

                prm[13] = new SqlParameter("@AuditHeaderId", SqlDbType.UniqueIdentifier);
                if (auditHeaderId != null)
                {
                    prm[13].Value = auditHeaderId.Value;
                }
                prm[14] = new SqlParameter("@UsesPopularity", SqlDbType.Bit) {Value = UsesPopularity(menusXml)};

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenuSaves_SaveLocationMenus",
                    prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(LogLevel.Informational, "LocationMenuSaves_SaveLocationMenus failed:");
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void BackupCorporateItems(Company company, string itemsXml, Guid OrderProcessId, string Userid)
        {
            //Locations loc = Locations.GetLocation(locationId);
            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"MenuManagement.BackupCorporateItems has been called for Company: {company.CompanyId} | OrderProcess: {OrderProcessId}");

            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
            try
            {
                string newItems;
                newItems = itemsXml;

                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@OrderProcessId", SqlDbType.UniqueIdentifier);
                prm[0].Value = OrderProcessId;

                prm[1] = new SqlParameter("@ItemsXml", SqlDbType.Xml);
                prm[1].Value = itemsXml;

                prm[2] = new SqlParameter("@Userid", SqlDbType.UniqueIdentifier);
                prm[2].Value = Guid.Parse(Userid);

                prm[3] = new SqlParameter("@SaveType", SqlDbType.Int);
                prm[3].Value = 2;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "CorporateItems_BackupCorporateItemsList",
                    prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(LogLevel.Informational, "MenuManagement.BackupCorporateItems failed:");
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private static bool UsesPopularity(string menusXml)
        {
            if (!string.IsNullOrWhiteSpace(menusXml))
            {
                XElement xele = XElement.Parse(menusXml);
                return xele.Elements("MENU")
                        .Attributes("sortby")
                        .Any(x => x.Value == "POPULARITY")
                       ||
                       xele.Elements("MENU")
                           .Elements("MENUITEM")
                           .Elements()
                           .Attributes("sortby")
                           .Any(x => x.Value == "POPULARITY");
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        /// Saves the new menu in database with new name.
        /// </summary>

        public static string  SaveAsToSavedCopy(Company company, string locationMenuId, string name, string locationId, string menusXml, string itemsXml, string daypartsXml,
         string udfXml, string systemXml, string pricelevelsXml, string menuBoardsXml, string eosMenusXml, string ddmdXml,
         Guid? auditHeaderId)
        {

            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"MenuManagement.SaveAsToSavedCopy has been called for location: {locationId} | LocationMenuId: {locationMenuId}");
            string newLocationMenuId = String.Empty;

            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
            try
            {
                string newItems;
                newItems = itemsXml;

                SqlParameter[] prm = new SqlParameter[16];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 128);
                prm[0].Value = locationId;

                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 128);
                prm[1].Value = name;

                prm[2] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar, 128);
                prm[2].Value = locationMenuId;

                prm[3] = new SqlParameter("@menusXml", SqlDbType.Xml);
                prm[3].Value = menusXml;

                prm[4] = new SqlParameter("@itemsXml", SqlDbType.Xml);
                prm[4].Value = newItems;

                prm[5] = new SqlParameter("@daypartsXml", SqlDbType.Xml);
                prm[5].Value = daypartsXml;

                prm[6] = new SqlParameter("@udfXml", SqlDbType.Xml);
                prm[6].Value = udfXml;

                prm[7] = new SqlParameter("@mediaXml", SqlDbType.Xml);
                prm[7].Value = "<MEDIA />";

                prm[8] = new SqlParameter("@systemXml", SqlDbType.Xml);
                prm[8].Value = systemXml;

                prm[9] = new SqlParameter("@pricelevelsXml", SqlDbType.Xml);
                prm[9].Value = pricelevelsXml;

                prm[10] = new SqlParameter("@eosMenusXml", SqlDbType.Xml);
                prm[10].Value = eosMenusXml;

                prm[11] = new SqlParameter("@ddmdXml", SqlDbType.Xml);
                prm[11].Value = ddmdXml;

                prm[12] = new SqlParameter("@menuboardsXml", SqlDbType.Xml);
                prm[12].Value = menuBoardsXml;

                prm[13] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                if (Users.GetCurrentLoggedInUserId() != Guid.Empty)
                {
                    prm[13].Value = Users.GetCurrentLoggedInUserId();
                }

                prm[14] = new SqlParameter("@AuditHeaderId", SqlDbType.UniqueIdentifier);
                if (auditHeaderId != null)
                {
                    prm[14].Value = auditHeaderId.Value;
                }
                prm[15] = new SqlParameter("@NewLocationMenuId", SqlDbType.VarChar, 10);
                prm[15].Direction = ParameterDirection.Output;
                prm[15].Value = newLocationMenuId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenuSaves_SaveNewLocationMenus", prm);

                return prm[15].Value.ToString();
            }
            finally
            {
                sqlConn.Close();
            }

        }


        public static void DeleteLocationMenuSaves(Company company, string locationId, Users user, string locationMenuId)
        {
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
            try
            {
                Locations loc = Locations.GetLocation(locationId);

                Audit audit = new Audit(company.CompanyId, Audit.AuditAction.Delete,
                                            "LocationMenus",
                                            new Guid(loc.LocationId),
                                            user.UserName + " reverted the pending changes for this location: " + loc.LocationIdentifier);

                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 128);
                prm[0].Value = locationId;
                prm[1] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[1].Value = Users.GetCurrentLoggedInUserId();
                prm[2] = new SqlParameter("@AuditHeaderId", SqlDbType.UniqueIdentifier);
                prm[2].Value = audit.AuditId;
                prm[3] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar, 10);
                prm[3].Value = locationMenuId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenuSaves_DeleteLocationMenus", prm);

                audit.Save();

                Logger.Publish(Log.LogLevel.Informational, $"MenuManagement.DeleteLocationMenuSaves() - The pending changes for this location have been reverted: {loc.LocationId} | LocationMenuId: {locationMenuId}");
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Gets all the locations with menus for the specified company id (as GUID).
        /// </summary>
        /// <param name="companyId">The company id as a GUID.</param>
        public static DataTable GetAllLocationsWithMenus(Company company, bool isPreview)
        {
            if (company == null)
            {
                return null;
            }

            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
            try
            {
                DataSet ds;
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 128);
                prm[0].Value = company.CompanyId;
                prm[1] = new SqlParameter("@IsPreview", SqlDbType.Bit);
                prm[1].Value = isPreview;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Locations_GetAllLocationsWithMenus", prm);

                DataTable dt = ds.Tables[0];
                dt.DefaultView.Sort = "name ASC";
                return dt;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataTable GetAllLocationsWithMenusByUserId(string userId, Company company, bool isPreview)
        {
            if (company == null)
            {
                return null;
            }
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
            try
            {
                DataSet ds;
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@UserId", SqlDbType.VarChar, 128);
                prm[0].Value = userId;
                prm[1] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 128);
                prm[1].Value = company.CompanyId;
                prm[2] = new SqlParameter("@IsPreview", SqlDbType.Bit);
                prm[2].Value = isPreview;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Locations_GetAllLocationsWithMenusByUserId", prm);

                DataTable dt = ds.Tables[0];
                dt.DefaultView.Sort = "name ASC";
                return dt;
            }
            //TODO: BFM we even need this?
            catch
            {
                throw;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public enum WaitingFlagSetReasons
        {
            Publish,
            WebServiceReturn,
            Manual,
            Synchronization
        }


        /// <summary>
        /// This method is called for currentlocationMenuId to update the waiting flag.
        /// </summary>
        /// <param name="location"></param>
        /// <param name="waiting"></param>
        /// <param name="setReason"></param>
        /// <param name="publishDate"></param>

        public static void UpdateWaitingFlag(Locations location, bool waiting, WaitingFlagSetReasons setReason, DateTime publishDate)
        {
            UpdateWaitingFlag(location,null,waiting, setReason, publishDate);
        }

        /// <summary>
        /// This method is called by webservice SaveAdminResponse with the passed in locationMenuId to update the waiting flad and publish date
        /// </summary>
        /// <param name="location"></param>
        /// <param name="locationMenuId"></param>
        /// <param name="waiting"></param>
        /// <param name="setReason"></param>
        /// <param name="publishDate"></param>
        public static void UpdateWaitingFlag(Locations location, string locationMenuId, bool waiting, WaitingFlagSetReasons setReason, DateTime publishDate)
        {
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(location.CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(location.LocationId);
                prm[1] = new SqlParameter("@IsWaiting", SqlDbType.Bit);
                prm[1].Value = waiting;
                prm[2] = new SqlParameter("@PublishDate", SqlDbType.DateTime);

                if (publishDate > DateTime.MinValue)
                {
                    prm[2].Value = publishDate;
                }

                prm[3] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar);
                if (String.IsNullOrEmpty(locationMenuId))
                {
                    prm[3].Value = GetCurrentLocationMenuId();

                }
                else
                {
                    prm[3].Value = locationMenuId;
                }

                API.Logger.Publish(Log.LogLevel.Informational, string.Format("Calling Menumanagement.LocationMenus.UpdateWaitingFlag() for Location {0}, locationMenuId: {1}",location.LocationId, locationMenuId));
                //  Logger.Publish(LogLevel.Debug, "Calling LocationMenus_UpdateWaitingFlag with:{0} , locatioonMenuId:{1} " ,location.LocationId, locationMenuId );

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenus_UpdateWaitingFlag", prm);

                Common.API.Audit audit;
                //add audit record if this is an override
                switch (setReason)
                {
                    case WaitingFlagSetReasons.Manual:
                        //audit a manual override of the flag...
                        Users user = (Users)HttpContext.Current.Session["User"];
                        audit = new Audit(location.CompanyId, Audit.AuditAction.Informational,
                                                   "LocationMenus",
                                                   new Guid(location.LocationId),
                                                   user.UserName + " overrode the publish lock for location: " + location.LocationIdentifier);
                        audit.Save();
                        break;

                    case WaitingFlagSetReasons.Publish:
                        //audit had already been created by the publish page
                        break;
                    case WaitingFlagSetReasons.WebServiceReturn:
                        audit = new Audit(location.CompanyId, Audit.AuditAction.Informational,
                                                   "LocationMenus",
                                                   new Guid(location.LocationId),
                                                   "Local server uploaded xml for location: " + location.LocationIdentifier + ". Publish lock cleared.");
                        // Add call to proc to set active flag for locationMenus.

                        audit.Save();
                        break;

                }
            }

            finally
            {
                sqlConn.Close();
            }
        }

        public static void UpdateWaitingFlag(string locationId, string companyId, bool waiting, WaitingFlagSetReasons setReason, DateTime publishDate)
        {
            try
            {
                Locations location = new Locations(locationId);
                Company company = new Company(companyId);
                string locationMenuId = FindActiveLocationMenuId(company, locationId);

                UpdateWaitingFlag(location, locationMenuId, waiting, setReason, publishDate);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                Logger.Publish(LogLevel.Informational, $"Error occurred attempting to update waiting flag to {waiting} for LocationId {locationId} CompanyId {companyId}");
            }
        }

        /// <summary>
        /// Toggles the alcohol attributes at top of the live menuboards, menus, and eos menus xml files.
        /// </summary>
        public static void SetAlcoholFlag(Company company, Guid locationId, bool alcohol, string locationMenuId)
        {
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationId;
                prm[1] = new SqlParameter("@Alcohol", SqlDbType.Bit);
                prm[1].Value = alcohol;
                prm[2] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar, 10);
                prm[2].Value = locationMenuId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenus_SetAlcoholFlag", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// returns the status of the alcohol attribute that exists at the root node of the live menuboards, menus, and eos menus xml files.
        /// </summary>
        public static bool GetAlcoholFlag(Company company, Guid locationId, string locationMenuId)
        {
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationId;
                prm[1] = new SqlParameter("@Alcohol", SqlDbType.Bit);
                prm[1].Direction = ParameterDirection.Output;
                prm[2] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar, 10);
                prm[2].Value = locationMenuId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenus_GetAlcoholFlag", prm);

                return Convert.ToBoolean(prm[1].Value);
            }
            finally
            {
                sqlConn.Close();
            }
        }
        // need to change this to pass locationmenuid as a parameter
        public static void SaveMenuBoardsToLive(string companyIdentifier, string locationIdentifier, string menuBoardsXml)
        {
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(Company.GetCompanyFromCompanyIdentifier(companyIdentifier).CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 10);
                prm[0].Value = companyIdentifier;
                prm[1] = new SqlParameter("@locationIdentifier", SqlDbType.VarChar, 10);
                prm[1].Value = locationIdentifier;
                prm[2] = new SqlParameter("@menuboardsXml", SqlDbType.Xml);
                prm[2].Value = menuBoardsXml;
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenus_SaveLocationMenuBoards", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }



        #region Copied from the webservice

        public static ChangedXmlFiles SaveToLive(string locationMenuId, bool fromDevice, DateTime publishDate, string companyIdentifier, string locationIdentifier, string menusXml,
            string itemsXml, string daypartsXml, string udfXml, string systemXml, string menuboardsXml,
            string priceLevelsXml, string eosMenusXml, string ddmdXml, Guid? userId, Guid auditHeaderId, bool isCrossPublish)
        {
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(Company.GetCompanyFromCompanyIdentifier(companyIdentifier).CompanyId);
            ChangedXmlFiles changedXml = new ChangedXmlFiles();
            try
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"MenuManangement.SaveToLive has been called for Company: {companyIdentifier}, Location: {locationIdentifier}, LocationMenuId: {locationMenuId}");

                // Deletes saved copy from locationmenusaves table.
                changedXml = DeleteSavedCopy(locationMenuId, companyIdentifier, locationIdentifier, menusXml, itemsXml, daypartsXml, menuboardsXml, isCrossPublish);
                SqlParameter[] param = new SqlParameter[16];
                param[0] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 10);
                param[0].Value = companyIdentifier;
                param[1] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                param[1].Value = locationIdentifier;
                param[2] = new SqlParameter("@menusXml", SqlDbType.Xml);
                param[2].Value = menusXml;

                param[3] = new SqlParameter("@itemsXml", SqlDbType.Xml);
                param[3].Value = itemsXml;

                param[4] = new SqlParameter("@daypartsXml", SqlDbType.Xml);
                param[4].Value = daypartsXml;
                param[5] = new SqlParameter("@udfXml", SqlDbType.Xml);
                param[5].Value = udfXml;

                param[6] = new SqlParameter("@mediaXml", SqlDbType.Xml);
                param[6].Value = "<MEDIA />";
                param[7] = new SqlParameter("@systemXml", SqlDbType.Xml);
                param[7].Value = systemXml;
                param[8] = new SqlParameter("@priceLevelsXml", SqlDbType.Xml);
                param[8].Value = priceLevelsXml;

                param[9] = new SqlParameter("@eosMenusXml", SqlDbType.Xml);
                param[9].Value = eosMenusXml;

                param[10] = new SqlParameter("@ddmdXml", SqlDbType.Xml);
                param[10].Value = ddmdXml;

                param[11] = new SqlParameter("@menuboardsXml", SqlDbType.Xml);
                param[11].Value = menuboardsXml;

                param[12] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                param[12].Value = userId;

                param[13] = new SqlParameter("@AuditHeaderId", SqlDbType.UniqueIdentifier);
                param[13].Value = auditHeaderId;

                param[14] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar, 128);
                param[14].Value = locationMenuId;
                param[14].Direction = ParameterDirection.InputOutput;

                param[15] = new SqlParameter("@UsesPopularity", SqlDbType.Bit) { Value = UsesPopularity(menusXml) };


                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenus_SaveLocationMenus", param);

                Common.API.Company company = Common.API.Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
                Common.API.Locations loc = Locations.GetLocation(company.CompanyId, locationIdentifier);
                if (locationMenuId == null)
                {
                    locationMenuId = param[14].Value.ToString();
                    SetCurrentLocationMenuId(locationMenuId);
                }

                if (!changedXml.ItemsXml)
                {
                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Saved Copy was deleted. Move saved copy items to live. No deserialize needed");
                    // deletes orderprocess record for the saved copy and updates savedates for love copy.
                    OrderProcess.OrderProcess.CopySavedToLive(loc.Company, locationMenuId, new Guid(loc.LocationId), changedXml.NoDifferences);

                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(itemsXml))
                    {
                        //load up the order process for the saved copy (this will create a new one if the saved copy doesn't exist
                        OrderProcess.OrderProcess op = OrderProcess.OrderProcess.DeserializeAndMerge(loc.Company, new Guid(loc.LocationId), itemsXml, locationMenuId);
                        //save the objects to the db!
                        op.SaveTrackedItems();
                    }
                }

                //only do these ext checks if the web service called this.
                if (fromDevice)
                {
                    //there is no saved copy so no longer waiting. clear the wait flag
                    Common.API.MenuManagement.UpdateWaitingFlag(loc, false, Common.API.MenuManagement.WaitingFlagSetReasons.WebServiceReturn, publishDate);
                }
                else
                {
                    //only set to true if there is a location status record for this location
                    bool dataExists = true;
                    try
                    {
                        Dashboard dash = new Dashboard(loc.LocationId);
                        dataExists = dash.DataExists;
                    }
                    catch (Exception ex)
                    {
                        Log.Logger.Publish(ex);
                    }

                    Common.API.MenuManagement.UpdateWaitingFlag(loc, dataExists, Common.API.MenuManagement.WaitingFlagSetReasons.Publish, publishDate);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(LogLevel.Informational, "LocationMenus_SaveLocationMenus failed:");
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return changedXml;
        }


        /// <summary>
        /// returns all the saved and published menus for passed in location
        /// </summary>
        public static DataSet GetSavedMenusForLocation(Company company, string locationId)
        {
            {
                SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MenuManagement.GetSavedMenusForLocations has been called for location " + locationId);
                DataSet ds = null;

                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@locationId", SqlDbType.VarChar);
                prm[0].Value = locationId;
                try
                {
                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenus_GetSavedMenus", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    sqlConn.Close();
                }

                return ds;
            }

        }

        /// <summary>
        /// Returns true if the menu is active(last published), otherwise returns false
        /// </summary>
        /// <param name="locationId"></param>
        /// <param name="locationMenuId"></param>
        /// <returns></returns>
        public static bool CheckIfMenuIsActive(Company company, string locationId, string locationMenuId)
        {
            {

                SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);

                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"MenuManagement.CheckIfMenuIsActive has been called for location {locationId} | LocationMenuId: {locationMenuId}");
                DataSet ds = null;
                bool isActive = false;

                SqlParameter[] prm = new SqlParameter[3];


                prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar);
                prm[0].Value = locationId;
                prm[1] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar);
                prm[1].Value = locationMenuId;
                prm[2] = new SqlParameter("@IsActive", SqlDbType.Bit);
                prm[2].Direction = ParameterDirection.Output;
                prm[2].Value = isActive;

                try
                {
                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenus_CheckIfMenuIsActive", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    sqlConn.Close();
                }

                return Convert.ToBoolean(prm[2].Value);
            }
        }

        /// <summary>
        /// deletes the selected menu for passed in location.
        /// </summary>
        public static bool DeleteSavedMenusForLocation(Company company, string locationId, string locationMenuId)
        {
            {

                SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
                DataSet ds = null;
                bool IsDeleted = false;
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"MenuManagement.DeleteSavedMenusForLocation has been called for location {locationId} | LocationMenuId: {locationMenuId}");
                Audit audit = new Audit(company.CompanyId, Audit.AuditAction.Delete,
                                         "LocationMenus",
                                         new Guid(locationId),
                                         " User reverted the pending changes for this location: " + locationId);

                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@locationMenuId", SqlDbType.VarChar);
                prm[0].Value = locationMenuId;
                prm[1] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[1].Value = Users.GetCurrentLoggedInUserId();
                prm[2] = new SqlParameter("@LocationId", SqlDbType.VarChar);
                prm[2].Value = locationId;
                prm[3] = new SqlParameter("@AuditHeaderId", SqlDbType.UniqueIdentifier);
                prm[3].Value = audit.AuditId;
                prm[4] = new SqlParameter("@IsDeleted", SqlDbType.Bit);
                prm[4].Direction = ParameterDirection.Output;
                prm[4].Value = IsDeleted;
                try
                {
                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenus_DeleteSavedMenusByLocationMenuId", prm);
                    audit.Save();
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    sqlConn.Close();
                }

                return Convert.ToBoolean(prm[4].Value);
            }

        }
        /// <summary>
        /// Loads the righ locationMenuId for the menu and determines wheather it is a saved or loaded copy
        /// </summary>

        public static bool IsMenuLoaded(Company company, string locationMenuId,string locationId)
        {
            {

                SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"MenuManagement.LoadMenuByLocationMenuId has been called for location {locationId} | LocationMenuId: {locationMenuId}");
                DataSet ds = null;
                bool loaded = false;
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@locationMenuId", SqlDbType.VarChar);
                prm[0].Value = locationMenuId;
                prm[1] = new SqlParameter("@LocationId", SqlDbType.VarChar);
                prm[1].Value = locationId;
                prm[2] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[2].Value = Users.GetCurrentLoggedInUserId();
                prm[3] = new SqlParameter("@loaded", SqlDbType.Bit);
                prm[3].Direction = ParameterDirection.Output;
                prm[3].Value = loaded;

                try
                {
                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenus_LoadMenuByLocationMenuId", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    sqlConn.Close();
                }

                return (bool)prm[3].Value;
            }
        }

        /// <summary>
        /// Checks in loactionMenus, if the menu name already exist.
        /// </summary>
        /// <param name="locationId"></param>
        /// <param name="locationMenuId"></param>
        /// <param name="name"></param>
        /// <returns></returns>

        public static bool CheckIfNameAlreadyExist(Company company, string locationId, string name)
        {
            {

                SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
                DataSet ds = null;
                bool doesExist = false;

                SqlParameter[] prm = new SqlParameter[3];

                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MenuManagement.CheckIfNameAlreadyExist has been called for location " + locationId);
                prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar);
                prm[0].Value = locationId;
                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar);
                prm[1].Value = name;
                prm[2] = new SqlParameter("@DoesExist", SqlDbType.Bit);
                prm[2].Direction = ParameterDirection.Output;
                prm[2].Value = doesExist;

                try
                {
                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenus_CheckIfNameAlreadyExist", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    sqlConn.Close();
                }

                return (bool)prm[2].Value;
            }
        }

        /// <summary>
        /// Rename existing menu.
        /// </summary>
        /// <param name="locationId"></param>
        /// <param name="locationMenuId"></param>
        /// <param name="auditId"></param>
        /// <returns></returns>
        public static bool RenameExistingMenu(Company company, string locationId, string locationMenuId, string name)
        {
            {

                SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"MenuManagement.RenameExistingMenu has been called for location {locationId} | LocationMenuId: {locationMenuId}");
                DataSet ds = null;


                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@locationMenuId", SqlDbType.VarChar);
                prm[0].Value = locationMenuId;
                prm[1] = new SqlParameter("@LocationId", SqlDbType.VarChar);
                prm[1].Value = locationId;
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar);
                prm[2].Value = name;

                try
                {
                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenus_RenameMenu", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    sqlConn.Close();
                }

                return true;
            }
        }

        /// <summary>
        ///  Gets all the locationmenuids for the passed in location , called in for publishing items for price mmanagement.
        /// </summary>
        /// <param name="connectionString"></param>
        /// <param name="locationId"></param>
        /// <returns></returns>

        public static DataTable GetLocationMenuIdsForLocation(Company company, string locationId)
        {
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
            DataSet ds = null;


            SqlParameter[] prm = new SqlParameter[1];

            prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 128);
            prm[0].Value = locationId;

            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenus_GetLocationMenuIdsForLocation", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return ds.Tables[0];
        }


        /// <summary>
        ///  Updates IsActive flag to true in locationMenus table when it returns from the tm .
        /// </summary>
        /// <param name="locationId"></param>
        /// <returns></returns>
        public static void UpdateIsActiveFlag(Company company, string locationId, string locationMenuId)
        {
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"MenuManagement.UpdateIsActiveFlag has been called for location {locationId} | LocationMenuId: {locationMenuId}");
            DataSet ds = null;
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar);
            prm[0].Value = locationId;
            prm[1] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar);
            prm[1].Value = locationMenuId;

            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenus_UpdateIsActiveFlag", prm);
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
        /// <summary>
        /// return true if the xml files matched and the saved copy was deleted
        /// </summary>


        private static ChangedXmlFiles DeleteSavedCopy(string locationMenuId, string companyIdentifier, string locationIdentifier, string menusXml, string itemsXml, string daypartsXml, string menuboardsXml, bool isCrossPublish)
        {
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(Company.GetCompanyFromCompanyIdentifier(companyIdentifier).CompanyId);
            ChangedXmlFiles ret = new ChangedXmlFiles();
            try
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, $"MenuManagement.DeleteSave2 has been called for Company: {companyIdentifier}, Location: {locationIdentifier}, LocationMenuId: {locationMenuId}");

                ret = GetSaveExistsWithXml(locationMenuId, companyIdentifier, locationIdentifier, menusXml, itemsXml, daypartsXml, menuboardsXml);

                if (ret.NoDifferences || isCrossPublish)
                {
                    SqlParameter[] oSqlParameter = new SqlParameter[3];
                    oSqlParameter[0] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 10);
                    oSqlParameter[0].Value = companyIdentifier;
                    oSqlParameter[1] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar, 10);
                    oSqlParameter[1].Value = locationMenuId;

                    oSqlParameter[2] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                    oSqlParameter[2].Value = locationIdentifier;

                    //this will also delete the saved copy order process
                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenuSaves_DeleteLocationMenusByIdentifier", oSqlParameter);

                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, $"MenuManagement.DeleteSave2 has deleted files correctly for Company: {companyIdentifier}, Location: {locationIdentifier}, LocationMenuId: {locationMenuId}");
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return ret;
        }

        /// <summary>
        /// Returns true if the passed in xml strings match the saved copy exactly. False if there is no saved copy or if at least one xml doesn't match.
        /// </summary>
        private static ChangedXmlFiles GetSaveExistsWithXml(string locationMenuId, string companyIdentifier, string locationIdentifier, string menusXml, string itemsXml, string daypartsXml, string menuboardsXml)
        {
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(Company.GetCompanyFromCompanyIdentifier(companyIdentifier).CompanyId);
            ChangedXmlFiles ret = new ChangedXmlFiles();
            ret.NoDifferences = false;
            ret.ItemsXml = true;

            try
            {
                SqlParameter[] oSqlParameter = new SqlParameter[3];
                oSqlParameter[0] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar, 10);
                oSqlParameter[0].Value = locationMenuId;
                oSqlParameter[1] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 10);
                oSqlParameter[1].Value = companyIdentifier;
                oSqlParameter[2] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                oSqlParameter[2].Value = locationIdentifier;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenuSaves_GetLocationMenusByIdentifier", oSqlParameter);
                sqlConn.Close();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    ret.NoSavedCopy = false;
                    DataRow dr = ds.Tables[0].Rows[0];
                    string savedMenus = dr["menusXml"].ToString();
                    string savedItems = dr["itemsXml"].ToString();
                    string savedDayParts = dr["daypartsXml"].ToString();
                    string savedMenuBoards = dr["menuboardsXml"].ToString();

                    if (menuboardsXml == null)
                    {
                        menuboardsXml = String.Empty;
                    }
                    if (savedMenuBoards == null)
                    {
                        savedMenuBoards = String.Empty;
                    }


                    if (savedMenuBoards != menuboardsXml)
                    {
                        if (menuboardsXml.Length < 28 || (menuboardsXml.IndexOf("<MENUBOARD ") < 0 && menuboardsXml.IndexOf("<menuboard ") < 0))
                        {
                            menuboardsXml = string.Empty;
                        }

                        //don't compare menu boards if the mynextep copy is not there or empty
                        if (savedMenuBoards == string.Empty)
                        {
                            savedMenuBoards = menuboardsXml;
                        }
                    }


                    if ((menusXml == savedMenus) && (itemsXml == savedItems) && (daypartsXml == savedDayParts) && (menuboardsXml == savedMenuBoards))
                    {
                        Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, $"MenuManagement.SaveExistsWithXml2 retuning true for Company: {companyIdentifier}, Location: {locationIdentifier}, LocationMenuId: {locationMenuId}");
                        ret.NoDifferences = true;
                        ret.ItemsXml = false;

                        return ret;
                    }
                    else
                    {
                        ret.NoDifferences = false;

                        if (menusXml != savedMenus)
                        {
                            ret.MenusXml = true;
                            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, $"MenuManagement.SaveExistsWithXml2 Menus are different for Company: {companyIdentifier}, Location: {locationIdentifier}, LocationMenuId: {locationMenuId}");
                        }
                        if (itemsXml != savedItems)
                        {
                            ret.ItemsXml = true;
                            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, $"MenuManagement.SaveExistsWithXml2 Items are different for Company: {companyIdentifier}, Location: {locationIdentifier}, LocationMenuId: {locationMenuId}");
                        }
                        else
                        {
                            ret.ItemsXml = false;
                        }
                        if (daypartsXml != savedDayParts)
                        {
                            ret.DayPartsXml = true;
                            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, $"MenuManagement.SaveExistsWithXml2 Dayparts are different for Company: {companyIdentifier}, Location: {locationIdentifier}, LocationMenuId: {locationMenuId}");
                        }

                        if (menuboardsXml != savedMenuBoards)
                        {
                            ret.MenuBoardsXml = true;
                            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, $"MenuManagement.SaveExistsWithXml2 Menuboards are different for Company: {companyIdentifier}, Location: {locationIdentifier}, LocationMenuId: {locationMenuId}");
                        }

                        return ret;
                    }
                }
                else
                {
                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, $"MenuManagement.SaveExistsWithXml2 retuning false for Company: {companyIdentifier}, Location: {locationIdentifier}, LocationMenuId: {locationMenuId}");
                    return ret;
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, $"MenuManagement.SaveExistsWithXml2 retuning false and eror for Company: {companyIdentifier}, Location: {locationIdentifier}, LocationMenuId: {locationMenuId}");
                Common.API.Logger.Publish(ex);
                return ret;
            }
            finally
            {
                sqlConn.Close();
            }
        }


        #endregion


        #region ChangedXmlFiles definition
        public class ChangedXmlFiles
        {
            public bool NoSavedCopy = true;
            public bool NoDifferences;

            /// <summary>True if the saved copy doesn't match the actual data</summary>
            public bool MenusXml = false;
            /// <summary>True if the saved copy doesn't match the actual data</summary>
            public bool ItemsXml = false;
            /// <summary>True if the saved copy doesn't match the actual data</summary>
            public bool DayPartsXml = false;
            public bool MenuBoardsXml = false;
            public bool DDMDXml = false;
            public bool EOSMenusXml = false; //TODO: track when the EOS menus change
        }
        #endregion


        /// <summary>
        /// Compares the Saved Copy and the actual xml files. For each file, the ChagnedXMLFiles object will report true if the Saved Copy does NOT match the Actual
        /// </summary>
        /// <param name="locationId">LocationId of the location to compare</param>
        public static ChangedXmlFiles GetChangedXml(Company company, Guid locationId, string locationMenuId)
        {
            ChangedXmlFiles changedFiles = new ChangedXmlFiles();
            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);



            try
            {

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar, 10);
                prm[0].Value = locationMenuId;
                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = locationId;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenuSaves_GetSavedCopyChanges", prm);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    changedFiles.MenusXml = Convert.ToBoolean(dr["menusXml"]);
                    changedFiles.ItemsXml = Convert.ToBoolean(dr["itemsXml"]);
                    changedFiles.DayPartsXml = Convert.ToBoolean(dr["daypartsXml"]);
                    changedFiles.MenuBoardsXml = Convert.ToBoolean(dr["menuboardsXml"]);
                    changedFiles.DDMDXml = Convert.ToBoolean(dr["DDMDXml"]);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return changedFiles;
        }


        /// <summary>
        /// applies any in-cloud formatting of the XML (auto applying certain menu genies) before sendign the xml to a TM
        /// </summary>
        public static string FormatMenusXml(string locationID, string menusXml, string itemsXML, string locationMenuId, bool removeDeviceNameFilters = false)
        {
            string returnString = string.Empty;

            if (String.IsNullOrEmpty(itemsXML) || String.IsNullOrEmpty(locationID) || String.IsNullOrEmpty(locationMenuId) || String.IsNullOrWhiteSpace(menusXml))
            {
                return returnString;
            }

            XmlDocument itemsDoc = new XmlDocument();
            itemsDoc.LoadXml(itemsXML);

            XmlDocument menuDoc = new XmlDocument();
            menuDoc.LoadXml(menusXml);

            if (menuDoc.DocumentElement.ChildNodes.Count == 0)
            {
                return returnString;
            }

            //remove all previously generated items from the list and get new list of xml to filter
            XmlNodeList generatedItems = RemoveGeneratedXml(menuDoc);
            XmlNodeList filteredItems = menuDoc.DocumentElement.SelectNodes("//MENUITEM/child::*[@filter = 'true']");
            if (filteredItems.Count == 0 && generatedItems.Count == 0)
            {
                return returnString;
            }

            int count = 0;

            List<XmlElement> menuItemsToRemove = new List<XmlElement>();

            if (removeDeviceNameFilters)
            {
                XmlNodeList visNodes = menuDoc.DocumentElement.SelectNodes("//VISIBILITY[@devicenamefilter]");
                foreach (XmlElement visXml in visNodes)
                {
                    count++;
                    visXml.SetAttribute("devicenamefilter", string.Empty);
                }
            }


            foreach (XmlElement menuButtonXml in filteredItems)
            {
                if (menuButtonXml.Name != "LESSMORE" && menuButtonXml.Name != "SELECTNE")
                {
                    continue; //skip anything that isn't LESSMORE or SELECTNE
                }
                //only apply the filter if the button is enabled
                if (((XmlElement)menuButtonXml.ParentNode).GetAttribute("enabled").ToLower() == "true")
                {
                    XmlNodeList attributeList = menuButtonXml.SelectNodes("./ATTRIBUTE");
                    string priceLevel = menuButtonXml.Attributes["pricelevel"].Value;
                    string sortAttribute = "";
                    if (menuButtonXml.Attributes["sortby"].Value.ToLower() == "attribute")
                    {
                        sortAttribute = menuButtonXml.Attributes["sortattribute"].Value;
                    }
                    string itemClassId = "";
                    if (menuButtonXml.Attributes["itemclassid"] != null)
                    {
                        itemClassId = menuButtonXml.Attributes["itemclassid"].Value.ToLower();
                    }
                    DataView tempDV = GetItemsForAttributes(attributeList, priceLevel, string.Empty, itemsDoc, sortAttribute, itemClassId);

                    XmlElement itemXml;

                    //we have to modify the xml
                    XmlElement tempPreviousNode = null;
                    foreach (DataRowView row in tempDV)
                    {
                        string posid = row["POSID"].ToString();
                        itemXml = (XmlElement)itemsDoc.DocumentElement.SelectSingleNode($"./ITEM[@posid = '{posid}']");

                        if (itemXml == null)
                        {
                            continue;
                        }

                        XmlElement newMenuItem = menuDoc.CreateElement("MENUITEM");
                        XmlElement newButtonXml = null;
                        bool addItem = false;
                        newMenuItem.SetAttribute("generated", "true");


                        string buttonType = ((XmlElement)menuButtonXml.ParentNode).GetAttribute("buttontype");

                        switch(buttonType)
                        {
                            case "LESSMORE":
                                newButtonXml = menuDoc.CreateElement("LESSMORE");
                                //for LESSMORE, only add the item if the default less and more items can be found
                                XmlElement lessItem = GetItemFromAttribute(itemsDoc, itemXml, "Less Item");
                                if (lessItem != null)
                                {
                                    XmlElement moreItem = GetItemFromAttribute(itemsDoc, itemXml, "More Item");
                                    if (moreItem != null)
                                    {
                                        newButtonXml.SetAttribute("posid1", lessItem.GetAttribute("posid"));
                                        newButtonXml.SetAttribute("posid2", itemXml.GetAttribute("posid"));
                                        newButtonXml.SetAttribute("posid3", moreItem.GetAttribute("posid"));

                                        newButtonXml.SetAttribute("pricelevel1", menuButtonXml.GetAttribute("pricelevel"));
                                        newButtonXml.SetAttribute("pricelevel2", menuButtonXml.GetAttribute("pricelevel"));
                                        newButtonXml.SetAttribute("pricelevel3", menuButtonXml.GetAttribute("pricelevel"));

                                        addItem = true; //all criteria met
                                    }
                                }
                                break;
                            case "SELECTNE":
                                newButtonXml = menuDoc.CreateElement("SELECTNE");
                                //for SELECTNE, only add the item if the default none and extra more items can be found
                                XmlElement noneItem = GetItemFromAttribute(itemsDoc, itemXml, "None Item");
                                if (noneItem != null)
                                {
                                    XmlElement extraItem = GetItemFromAttribute(itemsDoc, itemXml, "Extra Item");
                                    if (extraItem != null)
                                    {
                                        newButtonXml.SetAttribute("posid1", noneItem.GetAttribute("posid"));
                                        newButtonXml.SetAttribute("posid2", itemXml.GetAttribute("posid"));
                                        newButtonXml.SetAttribute("posid3", extraItem.GetAttribute("posid"));

                                        newButtonXml.SetAttribute("pricelevel1", menuButtonXml.GetAttribute("pricelevel"));
                                        newButtonXml.SetAttribute("pricelevel2", menuButtonXml.GetAttribute("pricelevel"));
                                        newButtonXml.SetAttribute("pricelevel3", menuButtonXml.GetAttribute("pricelevel"));

                                        addItem = true; //all criteria met
                                    }
                                }
                                break;
                        }

                        if (addItem)
                        {

                            newMenuItem.SetAttribute("buttontype", buttonType);
                            newMenuItem.SetAttribute("enabled", "true");

                            newMenuItem.AppendChild(newButtonXml);
                            newButtonXml.SetAttribute("showpriceflag", menuButtonXml.GetAttribute("showpriceflag"));
                            newButtonXml.SetAttribute("pricelevel", priceLevel);

                            //because of the use of InsertAfter, we need to use a temp node to hold the place of the last inserted node (parent if no inserted node) so that the order isn't reversed
                            if (tempPreviousNode == null)
                            {
                                menuButtonXml.ParentNode.ParentNode.InsertAfter(newMenuItem, menuButtonXml.ParentNode);
                            }
                            else
                            {
                                menuButtonXml.ParentNode.ParentNode.InsertAfter(newMenuItem, tempPreviousNode);
                            }

                            tempPreviousNode = newMenuItem;
                            count++;

                            if (!menuItemsToRemove.Contains((XmlElement)menuButtonXml.ParentNode))
                            {
                                menuItemsToRemove.Add((XmlElement)menuButtonXml.ParentNode);
                            }
                        }
                    }


                }
            }

            if (count > 0)
            {
                foreach(XmlElement menuItemXml in menuItemsToRemove)
                {
                    menuItemXml.ParentNode.RemoveChild(menuItemXml);
                }

                Common.API.Logger.Publish(Log.LogLevel.Informational, $"FormatMenusXml generated {count.ToString()} menu items for location: {locationID} | LocationMenuId: {locationMenuId}");
                returnString = menuDoc.OuterXml;
            }

            return returnString;
        }

        private static XmlElement GetItemFromAttribute(XmlDocument itemsDoc, XmlElement mainItemXml, string attributeNameWithPosid)
        {
            XmlElement attributeXml = (XmlElement)mainItemXml.SelectSingleNode($"./ATTRIBUTE[@name = '{ attributeNameWithPosid }']");
            if (attributeXml != null)
            {
                string posid = attributeXml.GetAttribute("value");
                return (XmlElement)itemsDoc.DocumentElement.SelectSingleNode($"./ITEM[@posid = '{ posid }']");
            }

            return null;
        }

        public static string FormatMenuBoardXML(string locationID, string menuBoardXML, string itemsXML, string locationMenuId)
        {
            string returnString = string.Empty;
            if (String.IsNullOrEmpty(itemsXML) || String.IsNullOrEmpty(locationID) || String.IsNullOrEmpty(locationMenuId) || String.IsNullOrEmpty(menuBoardXML))
            {
                return returnString;
            }

            XmlDocument itemsDoc = new XmlDocument();
            itemsDoc.LoadXml(itemsXML);

            XmlDocument menuBoardDoc = new XmlDocument();
            menuBoardDoc.LoadXml(menuBoardXML);

            if (menuBoardDoc.DocumentElement.ChildNodes.Count == 0)
            {
                return returnString;
            }

            //remove all previously generated items from the list and get new list of xml to filter
            XmlNodeList generatedItems = RemoveGeneratedXml(menuBoardDoc);
            XmlNodeList filteredItems = menuBoardDoc.DocumentElement.SelectNodes("//MENUBOARDITEM[@filter = 'true']");

            if (filteredItems.Count == 0 && generatedItems.Count == 0)
            {
                return returnString;
            }

            int count = 0;
            foreach (XmlElement menuBoardItemXml in filteredItems)
            {
                //only apply the filter if the button is enabled
                if (((XmlElement)menuBoardItemXml.ParentNode).GetAttribute("enabled").ToLower() == "true")
                {
                    XmlNodeList attributeList = menuBoardItemXml.SelectNodes("./ATTRIBUTE");
                    string priceLevel = menuBoardItemXml.Attributes["pricelevel"].Value;
                    string sortAttribute = "";
                    if (menuBoardItemXml.Attributes["sortby"].Value.ToLower() == "attribute")
                    {
                        sortAttribute = menuBoardItemXml.Attributes["sortattribute"].Value;
                    }
                    string itemClassId = "";
                    if (menuBoardItemXml.Attributes["itemclassid"] != null)
                    {
                        itemClassId = menuBoardItemXml.Attributes["itemclassid"].Value.ToLower();
                    }
                    DataView tempDV = GetItemsForAttributes(attributeList, priceLevel, string.Empty, itemsDoc, sortAttribute, itemClassId);

                    //we have to modify the xml
                    XmlElement tempPreviousNode = null;
                    foreach (DataRowView row in tempDV)
                    {
                        XmlElement newMenuItem = menuBoardDoc.CreateElement("MENUITEM");
                        XmlElement newMenuBoardItem = menuBoardDoc.CreateElement("MENUBOARDITEM");
                        newMenuItem.AppendChild(newMenuBoardItem);

                        newMenuBoardItem.SetAttribute("posid", row["POSID"].ToString());

                        newMenuItem.SetAttribute("generated", "true");
                        newMenuItem.SetAttribute("buttontype", "MENUBOARDITEM");
                        newMenuItem.SetAttribute("enabled", "true");
                        newMenuBoardItem.SetAttribute("showpriceflag", menuBoardItemXml.Attributes["showpriceflag"].Value);
                        newMenuBoardItem.SetAttribute("pricelevel", priceLevel);

                        //because of the use of InsertAfter, we need to use a temp node to hold the place of the last inserted node (parent if no inserted node) so that the order isn't reversed
                        if (tempPreviousNode == null)
                        {
                            menuBoardItemXml.ParentNode.ParentNode.InsertAfter(newMenuItem, menuBoardItemXml.ParentNode);
                        }
                        else
                        {
                            menuBoardItemXml.ParentNode.ParentNode.InsertAfter(newMenuItem, tempPreviousNode);
                        }

                        tempPreviousNode = newMenuItem;
                        count++;
                    }

                    ((XmlElement)menuBoardItemXml.ParentNode).SetAttribute("enabled", "false");//turn off the filtered item so it doesn't show on the menu board
                }
            }

            if (count > 0)
            {
                Common.API.Logger.Publish(Log.LogLevel.Informational, $"FormatMenuBoardXML generated {count.ToString()} menu board items for location: {locationID} | LocationMenuId: {locationMenuId}");
                returnString = menuBoardDoc.OuterXml;
            }

            return returnString;
        }

        private static XmlNodeList RemoveGeneratedXml(XmlDocument menuDoc)
        {
            XmlNodeList generatedItems = menuDoc.DocumentElement.SelectNodes("//MENUITEM[@generated = 'true']");
            for (int nodeCount = generatedItems.Count - 1; nodeCount >= 0; nodeCount--)
            {
                generatedItems[nodeCount].ParentNode.RemoveChild(generatedItems[nodeCount]);
            }
            return generatedItems;
        }

        private static DataView GetItemsForAttributes(XmlNodeList attributesList, string priceLevel, string itemtype, XmlDocument items, string sortAttribute = "", string itemClassId = "")
        {
            try
            {
                DataTable dt = new DataTable("Items");
                dt.Columns.Add("Enabled", Type.GetType("System.String"));
                dt.Columns.Add("POSID", Type.GetType("System.String"));
                dt.Columns.Add("ButtonText", Type.GetType("System.String"));
                dt.Columns.Add("Price", Type.GetType("System.String"));
                if (sortAttribute != "")
                {
                    dt.Columns.Add("SortAttribute", Type.GetType("System.String"));
                }
                if (attributesList.Count > 0)
                {
                    XmlElement attNode = (XmlElement)attributesList[0];
                    //filter on the first attribute...
                    // MM Added the functionality of Not Equal operator for Test in MenuGenie for MenuBoards
                    string name = attNode.GetAttribute("name");
                    string value = attNode.GetAttribute("value");
                    string operand = (attNode.GetAttribute("operator") != null) ? (attNode.GetAttribute("operator")) : "Equals";

                    XmlNodeList itemList = null;

                    if (operand == "Not Equal")
                    {
                        itemList = items.DocumentElement.SelectNodes(string.Format("./ITEM/ATTRIBUTE[@name = '{0}' and @value != '{1}']", name, value));
                    }
                    else
                    {
                        itemList = items.DocumentElement.SelectNodes(string.Format("./ITEM/ATTRIBUTE[@name = '{0}' and @value = '{1}']", name, value));
                    }


                    XmlNode item = null;
                    XmlNode priceLevelNode = null;
                    string price = null;
                    string sortAttributeValue = null;

                    //for each item found, filter on the rest of the attributes
                    foreach (XmlNode foundAttribute in itemList)
                    {
                        bool containsAllFilters = true;
                        item = foundAttribute.ParentNode;

                        if (sortAttribute != "")
                        {
                            XmlElement tempSortNode = (XmlElement)item.SelectSingleNode(string.Format("./ATTRIBUTE[@name = '{0}']", sortAttribute));
                            if (tempSortNode != null)
                            {
                                sortAttributeValue = tempSortNode.GetAttribute("value").ToLower();
                            }
                            else
                            {
                                sortAttributeValue = "zzzzzzzzzz"; //If it doesn't have the attribute we want to sort by, we want it to go to the bottom... sadly "" comes before anything else, so we insert 10 z's here to push this result to the bottom.
                            }
                        }

                        //jah - 12/11/12 - Joe said this can be removed to fix a bug.
                        ////make sure the itemtype matches the itemtype of the button
                        //if (item.SelectSingleNode("./DETAIL").Attributes["itemtype"].Value.ToLower() != itemtype.ToLower())
                        //{
                        //    containsAllFilters = false;
                        //}

                        //loop through all filters or until a filter is not found for this item.
                        for (int i = 1; i < attributesList.Count && containsAllFilters; i++)
                        {
                            name = attributesList[i].Attributes["name"].Value;
                            value = attributesList[i].Attributes["value"].Value;
                            operand = (attributesList[i].Attributes["operator"].Value != null) ? (attributesList[i].Attributes["operator"].Value) : "Equals";
                            if (operand == "Not Equal")
                            {
                                if (item.SelectNodes(string.Format("./ATTRIBUTE[@name = '{0}' and @value != '{1}']", name, value)).Count < 1)
                                {
                                    containsAllFilters = false;
                                }

                            }
                            else
                            {
                                if (item.SelectNodes(string.Format("./ATTRIBUTE[@name = '{0}' and @value = '{1}']", name, value)).Count < 1)
                                {
                                    containsAllFilters = false;
                                }

                            }
                        }

                        if (containsAllFilters && priceLevel != null && priceLevel != string.Empty)
                        {
                            priceLevelNode = item.SelectSingleNode(string.Format("./PRICELEVEL[@name = '{0}']", priceLevel));
                            if (priceLevelNode == null)
                            {
                                containsAllFilters = false;
                            }
                            else
                            {
                                price = priceLevelNode.Attributes["price"].Value;
                            }
                        }
                        else
                        {
                            price = item.Attributes["price"].Value;
                        }
                        XmlElement itemElement = (XmlElement)item;
                        if (!string.IsNullOrWhiteSpace(itemClassId))
                        {
                            if (itemElement.GetAttribute("itemclassid").ToLower() != itemClassId && itemElement.GetAttribute("parentitemclassid").ToLower() != itemClassId)
                            {
                                containsAllFilters = false;
                            }
                        }


                        if (containsAllFilters)
                        {
                            string enabled = item.Attributes["enabled"].Value;
                            string posId = item.Attributes["posid"].Value;
                            string buttonText = item.SelectSingleNode("./TEXT/BUTTONTEXT").Attributes["buttontext"].Value;

                            //add item the the datatable.
                            if (sortAttribute == "")
                            {
                                dt.Rows.Add(enabled, posId, buttonText, price);
                            }
                            else
                            {
                                dt.Rows.Add(enabled, posId, buttonText, price, sortAttributeValue);
                            }
                        }

                    }
                }
                else if (!String.IsNullOrEmpty(itemClassId))
                {
                    XmlNodeList filteredItemsItemClass = items.DocumentElement.SelectNodes("./ITEM[@itemclassid='" + itemClassId + "']");
                    XmlNodeList filteredItemsParentItemClass = items.DocumentElement.SelectNodes("./ITEM[@parentitemclassid='" + itemClassId + "']");
                    List<XmlElement> filteredItems = filteredItemsItemClass.Cast<XmlElement>().Concat(filteredItemsParentItemClass.Cast<XmlElement>()).ToList();

                    foreach (XmlElement item in filteredItems)
                    {
                        string price = string.Empty;
                        string sortAttributeValue = string.Empty;
                        XmlElement priceLevelNode;
                        if (!String.IsNullOrEmpty(priceLevel))
                        {
                            priceLevelNode = (XmlElement)item.SelectSingleNode(string.Format("./PRICELEVEL[@name = '{0}']", priceLevel));
                            if (priceLevelNode == null)
                            {
                                continue;
                            }
                            else
                            {
                                price = priceLevelNode.GetAttribute("price");
                            }
                        }
                        else
                        {
                            price = item.Attributes["price"].Value;
                        }
                        if (sortAttribute != "")
                        {
                            XmlElement tempSortNode = (XmlElement)item.SelectSingleNode(string.Format("./ATTRIBUTE[@name = '{0}']", sortAttribute));
                            if (tempSortNode != null)
                            {
                                sortAttributeValue = tempSortNode.GetAttribute("value").ToLower();
                            }
                            else
                            {
                                sortAttributeValue = "zzzzzzzzzz"; //If it doesn't have the attribute we want to sort by, we want it to go to the bottom... sadly "" comes before anything else, so we insert 10 z's here to push this result to the bottom.
                            }
                        }

                        string enabled = item.Attributes["enabled"].Value;
                        string posId = item.Attributes["posid"].Value;
                        string buttonText = item.SelectSingleNode("./TEXT/BUTTONTEXT").Attributes["buttontext"].Value;

                        //add item the the datatable.
                        if (sortAttribute == "")
                        {
                            dt.Rows.Add(enabled, posId, buttonText, price);
                        }
                        else
                        {
                            dt.Rows.Add(enabled, posId, buttonText, price, sortAttributeValue);
                        }
                    }
                }

                DataView dv = dt.DefaultView;
                if (sortAttribute == "")
                {
                    dv.Sort = "ButtonText ASC";
                }
                else
                {
                    dv.Sort = "SortAttribute ASC";
                }


                return dv;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return null;
            }
        }


        public static string GetDaypartsForLocation(Company company, string locationId, string locationMenuId)
        {

            SqlConnection sqlConn = Utilities.Database.GetConnectionForMyMenus(company.CompanyId);
            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MenuManagement.LocationMenus_GetDayPartXml has been called for location "
                + locationId +"and locationMenuId:" + locationMenuId);
                string getValue = null;
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@locationId", SqlDbType.VarChar);
                prm[0].Value = locationId;
                prm[1] = new SqlParameter("@locationMenuId", SqlDbType.VarChar);
                prm[1].Value = locationMenuId;
                getValue = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "LocationMenus_GetDayPartXml", prm).ToString();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return getValue;
        }
    }
}
