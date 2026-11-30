using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Xml;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using NEXTEP.Gateway.Web.PromotionManagement;
using System.Xml.Linq;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Utilities;
using System.Data.SqlClient;
using System.Web.Script.Serialization;
using NEXTEP.Gateway.Common.API;
using System.Linq;
using Newtonsoft.Json.Linq;
using NEXTEP.Gateway.Common.OnlineOrderingManagement;
using Newtonsoft.Json;
using NEXTEP.Common.Extensions;
using NEXTEP.JsonParser;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview
{
    public class Utility
    {
        public enum CurrentPreviewTypes
        {
            Kiosk, 
            MenuBoard,
            DDMD, 
            EOS, //this one doesn't use flash and uses WPF client
            KioskUX, 
            DDMDUX,
            MobileApp
        }

        public static void SetCurrentPreviewSettings(string companyIdentifier, string themeName, string locationIdentifier)
        {
            //rest but leave currently values the same.
            SetCurrentPreviewSettings(companyIdentifier, themeName, locationIdentifier, CurrentlyPreviewing, CurrentPreviewId);
        }

        public static void SetCurrentPreviewSettings(string companyIdentifier, string themeName, string locationIdentifier,
                          CurrentPreviewTypes previewType, string previewId)
        {
            MediaTempPath = null;
            CompanyIdentifier = companyIdentifier;
            ThemeName = themeName;
            LocationIdentifier = locationIdentifier;
            CurrentlyPreviewing = previewType;
            CurrentPreviewId = previewId;
            SetDayAndTime(DateTime.Now.Date, DateTime.Now.Hour);
        }

        public static void SetDayAndTime(DateTime date, int hour)
        {
            Date = date;
            TimeOfDay = hour;
        }

        public static DateTime Date
        {
            get
            {
                if (HttpContext.Current.Session["PreviewDate"] == null)
                {
                    HttpContext.Current.Session["PreviewDate"] = DateTime.Now.Date;
                }

                return (DateTime)HttpContext.Current.Session["PreviewDate"];
            }
            set
            {
                HttpContext.Current.Session["PreviewDate"] = value;
            }
        }

        public static int TimeOfDay
        {
            get
            {
                if (HttpContext.Current.Session["PreviewTimeOfDay"] == null)
                {
                    HttpContext.Current.Session["PreviewTimeOfDay"] = DateTime.Now.Hour;
                }
                
                return (int)HttpContext.Current.Session["PreviewTimeOfDay"];
            }
            set
            {
                HttpContext.Current.Session["PreviewTimeOfDay"] = value;
            }
        }

        public static string ThemeName
        {
            get
            {
                if (HttpContext.Current.Session["PreviewThemeName"] == null)
                {
                    HttpContext.Current.Session["PreviewThemeName"] = SelectedLocation.Theme.ThemeName;
                }

                return HttpContext.Current.Session["PreviewThemeName"].ToString();
            }
            set
            {
                HttpContext.Current.Session["PreviewThemeName"] = value;
            }
        }

        public static string CompanyIdentifier
        {
            get
            {
                if (HttpContext.Current.Session["PreviewCompanyIdentifier"] == null)
                {
                    HttpContext.Current.Session["PreviewCompanyIdentifier"] = Common.API.Company.GetCompany(HttpContext.Current.Session["CompanyId"].ToString()).CompanyIdentifier;
                }
                return HttpContext.Current.Session["PreviewCompanyIdentifier"].ToString();
            }
            set
            {
                HttpContext.Current.Session["PreviewCompanyIdentifier"] = value;
            }
        }

        public static string LocationIdentifier
        {
            get
            {
                if (HttpContext.Current.Session["PreviewLocationIdentifier"] == null)
                {
                    HttpContext.Current.Session["PreviewLocationIdentifier"] = Common.API.Locations.GetLocation(HttpContext.Current.Session["LocationId"].ToString()).LocationIdentifier;
                }

                return HttpContext.Current.Session["PreviewLocationIdentifier"].ToString();
            }
            set
            {
                HttpContext.Current.Session["PreviewLocationIdentifier"] = value;
            }
        }

        public static List<string> AlternateLocations { get; set; }

        public static string OrderUsageButtonUsage
        {
            get
            {  
                return OrderUsage.GetOrderUsageButtonUsage(SelectedLocation.LocationId, SelectedCompany.CompanyId);
            }
        }

        public static string OrderUsageContext
        {
            get
            {
                return OrderUsage.GetOrderUsageContext(SelectedLocation.LocationId, SelectedCompany.CompanyId);
            }
        }

        public static string OrderUsageTimeData
        {
            get
            {
                return OrderUsage.GetOrderUsageTime(SelectedLocation.LocationId, SelectedCompany.CompanyId);
            }
        }

        public static string CurrentPreviewId
        {
            get
            {
                if (HttpContext.Current.Session["PreviewCurrentPreviewId"] == null)
                {
                    HttpContext.Current.Session["PreviewCurrentPreviewId"] = string.Empty;
                }
                return HttpContext.Current.Session["PreviewCurrentPreviewId"].ToString();
            }
            set
            {
                HttpContext.Current.Session["PreviewCurrentPreviewId"] = value;
            }
        }

        public static string CurrentPreviewDeviceId
        {
            get
            {
                if (HttpContext.Current.Session["CurrentPreviewDeviceId"] == null)
                {
                    HttpContext.Current.Session["CurrentPreviewDeviceId"] = string.Empty;
                }
                return HttpContext.Current.Session["CurrentPreviewDeviceId"].ToString();
            }
            set
            {
                HttpContext.Current.Session["CurrentPreviewDeviceId"] = value;
            }
        }

        public static string CurrentSelectedResolutionId
        {
            get
            {
                if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.MobileApp)
                {
                    if (HttpContext.Current.Session["CurrentSelectedResolutionId"] == null)
                    {
                        HttpContext.Current.Session["CurrentSelectedResolutionId"] = ((int)MobileAppViewportResolution.Res390x844).ToString();
                    }
                }
                else
                {
                    if (HttpContext.Current.Session["CurrentSelectedResolutionId"] == null)
                    {
                        HttpContext.Current.Session["CurrentSelectedResolutionId"] = ((int)ViewportResolution.Res1366x768).ToString();
                    }
                }
                return HttpContext.Current.Session["CurrentSelectedResolutionId"].ToString();
            }
            set
            {
                HttpContext.Current.Session["CurrentSelectedResolutionId"] = value;
            }
        }

        public static CurrentPreviewTypes CurrentlyPreviewing
        {
            get
            {
                if (HttpContext.Current.Session["PreviewCurrentlyPreviewing"] == null)
                {
                    // Default to the Flash Kiosk
                    HttpContext.Current.Session["PreviewCurrentlyPreviewing"] = (int)CurrentPreviewTypes.KioskUX;
                }
                return (CurrentPreviewTypes)int.Parse(HttpContext.Current.Session["PreviewCurrentlyPreviewing"].ToString());
            }
            set
            {
                HttpContext.Current.Session["PreviewCurrentlyPreviewing"] = (int)value;
            }
        }

        public static JArray MobileAppLocation
        {
            get
            {
                try
                {
                    if (Modules.GetDataBaseType(SelectedLocation.CompanyId) != Modules.DataBaseType.Deli)
                    {
                        string serviceUrl = Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;

                        Management mgt = new Management();
                        mgt.Url = serviceUrl;
                        string ml = mgt.GetMobileLocations(SelectedLocation.CompanyIdentifier, SelectedLocation.LocationIdentifier);
                        JArray mobileLocations = (JArray)JsonConvert.DeserializeObject(ml);

                        return mobileLocations;
                    }

                    return null;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                    return null;
                }
            }
        }

        public static NEXTEP.Common.Ordering.Order CurrentOrder
        {
            get
            {
                NEXTEP.Common.Ordering.Order result = HttpContext.Current.Session["CurrentOrder"] as NEXTEP.Common.Ordering.Order;
                if (result == null)
                {
                    XDocument itemsXml = XDocument.Parse(Utility.GetItemXml());
                    XDocument systemXml = XDocument.Parse(Utility.GetSystemXml(Utility.CurrentlyPreviewing));
                    XDocument paymentProfileXml = XDocument.Parse(Utility.GetPaymentProfile());
                    NEXTEP.Common.Enumerations.KioskType clientType = NEXTEP.Common.Enumerations.KioskType.Kiosk;
                    result = new NEXTEP.Common.Ordering.Order(itemsXml, systemXml, paymentProfileXml, clientType, "mynextep");
                    HttpContext.Current.Session["CurrentOrder"] = result;
                }
                return result;
            }
            set
            {
                HttpContext.Current.Session["CurrentOrder"] = value;
            }
        }

        public static Common.API.Company SelectedCompany
        {
            get
            {
                return Common.API.Company.GetCompanyFromCompanyIdentifier(CompanyIdentifier);
            }
        }

        public static Common.API.Locations SelectedLocation
        {
            get
            {
                return Common.API.Locations.GetLocation(SelectedCompany.CompanyId, LocationIdentifier);
            }
        }

        public static string MediaTempPath
        {
            get
            {
                if (HttpContext.Current.Session["Previewmediatemppath"] == null)
                {
                    string mediaGuid = HttpContext.Current.Session.SessionID;
                    
                    string path = Path.Combine(Common.Utilities.WebFilePathUtility.MediaTempPath, (mediaGuid + "_" + "_" + CompanyIdentifier + "_" + ThemeName + "_media_"));
                    HttpContext.Current.Session["Previewmediatemppath"] = path;
                }


                return HttpContext.Current.Session["Previewmediatemppath"].ToString();
            }
            set
            {
                HttpContext.Current.Session["Previewmediatemppath"] = value;
            }
        }

        public static string ProductThemePath
        {
            get
            {
                return Path.Combine(HttpContext.Current.Server.MapPath("~\\ProductThemes"), SelectedLocation.Theme.ProductThemeName, "Media");
            }
        }

        public static bool LoadLowVisionTheme
        {
            get
            {
                if (HttpContext.Current.Session["LoadLowVisionTheme"] == null)
                {
                    HttpContext.Current.Session["LoadLowVisionTheme"] = false;
                }

                return Convert.ToBoolean(HttpContext.Current.Session["LoadLowVisionTheme"]);
            }
            set
            {
                HttpContext.Current.Session["LoadLowVisionTheme"] = value;
            }
        }

        public static string FrontEndFrameworkVersion()
        {
            string filename = "themeconfig.xml";
            string frontEndFrameworkVersionAttributeName = "frontendframeworkversion";
            string frontEndFrameworkVersion = "3.4.1";

            bool isProductTheme = !string.IsNullOrEmpty(SelectedLocation.Theme.ProductThemeName);
            string themeConfigFile = LoadMediaFile(string.Empty, ref filename, false, isProductTheme);

            Logger.Publish(Log.LogLevel.Informational, $"isProductTheme {isProductTheme} themeConfigFile {themeConfigFile}");

            if (File.Exists(themeConfigFile))
            {
                XmlDocument themeConfig = new XmlDocument();
                themeConfig.Load(themeConfigFile);
                if (themeConfig.DocumentElement.HasAttribute(frontEndFrameworkVersionAttributeName))
                {
                    frontEndFrameworkVersion = themeConfig.DocumentElement.GetAttribute(frontEndFrameworkVersionAttributeName);
                    Logger.Publish(Log.LogLevel.Informational, $"front end framework version {frontEndFrameworkVersion}.");
                }
            }

            return frontEndFrameworkVersion;
        }

        public static string LoadMediaFile(string mediaFolder, ref string mediaFile, bool old, bool isProductTheme = false)
        {
            
            bool isShared = (mediaFolder.IndexOf("\\shared") > -1);

            mediaFolder = mediaFolder.Replace("\\shared", string.Empty);

            // For UX previewer, sometimes there is a query string at the end of the parameter.
            // Strip this out.
            if (mediaFile.Contains("?"))
            {
                mediaFile = mediaFile.Split('?')[0];
            }
            if (mediaFile.Contains("&"))
            {
                mediaFile = mediaFile.Split('&')[0];
            }
            if (mediaFolder.Contains("page"))
            {
                mediaFolder = mediaFolder.Replace("page", "");
            }

            string fullPath = "";
            if (isProductTheme && !Directory.Exists(mediaFolder))
            {
                return Path.Combine(Utility.ProductThemePath, mediaFolder, mediaFile);
            }
            else
            {
                fullPath = Utility.MediaTempPath + "_" + mediaFolder.Replace("\\", "_") + "_" + mediaFile;
            }

            if (LoadLowVisionTheme)
            {
                LoadLowVisionTheme = false;
                return Path.Combine(NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.AppPath, "Web", "MenuManagement", "Preview", "UX", "LowVision", "Media", mediaFolder, mediaFile);
            }
            else {
                if (!File.Exists(fullPath))
                {
                    Common.Licensing.PublishSoftwareUpdate.FileTransferStream fts = null;
                    Common.Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse update = new Common.Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse();

                    if (!old)
                    {
                        if (isShared)
                        {
                            fts = update.DownloadSharedFile(CompanyIdentifier, ThemeName, Common.Licensing.PublishSoftwareUpdate.FileType.Media, mediaFolder, mediaFile);
                        }
                        else
                        {
                            //file doesn't exist. need to pull from licensing.
                            fts = update.DownloadFile(CompanyIdentifier, ThemeName, Common.Licensing.PublishSoftwareUpdate.FileType.Media, mediaFolder, mediaFile);
                        }
                    }
                    else
                    {
                        fts = update.DownloadBackup(CompanyIdentifier, ThemeName, Utility.LocationIdentifier, mediaFile);
                        fullPath = fullPath + "_bak";
                    }

                    if (fts == null)
                    {
                        if (mediaFolder.ToLower().Contains("image") || mediaFolder.ToLower().Contains("banner"))
                        {
                            // This snippet returns empty.swf instead...
                            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Utility.LoadMediaFile() - unable to load file. Sending Empty.Swf instead. Licensing returned null for Company: " + CompanyIdentifier + ", Theme: " + ThemeName + ", MediaFolder: " + mediaFolder + ", MediaFile: " + mediaFile);
                            mediaFile = "Empty.swf";
                            fullPath = Utility.MediaTempPath + "_" + mediaFolder.Replace("\\", "_") + "_" + mediaFile;
                            if (!File.Exists(fullPath))
                            {
                                //try to send empty.swf if the file didn't exist
                                fts = update.DownloadSharedFile(CompanyIdentifier, ThemeName, Common.Licensing.PublishSoftwareUpdate.FileType.Media, mediaFolder, "Empty.swf");
                                if (fts == null)
                                {
                                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Utility.LoadMediaFile() - unable to load empty.swf. Company: " + CompanyIdentifier + ", Theme: " + ThemeName + ", MediaFolder: " + mediaFolder);
                                }
                            }

                        }
                        else
                        {
                            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Utility.LoadMediaFile() - unable to load file. Licensing returned null for Company: " + CompanyIdentifier + ", Theme: " + ThemeName + ", MediaFolder: " + mediaFolder + ", MediaFile: " + mediaFile);
                        }
                    }

                    if (fts != null)
                    {
                        File.WriteAllBytes(fullPath, fts.fileData);
                    }

                }
            }

            return fullPath;
        }

        public static string GetMediaFile(string mediaFolder, string mediaFile, bool isOverride = false)
        {
            if (!string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName) && !isOverride)
            {
                return GetMediaFile(mediaFolder, mediaFile, false, true);
            }
            else
            {
                return GetMediaFile(mediaFolder, mediaFile, false, false);
            }
        }

        public static string GetMediaFile(string mediaFolder, string mediaFile, bool old, bool isProductTheme = false)
        {
            string fullPath = LoadMediaFile(mediaFolder, ref mediaFile, old, isProductTheme);
            if (File.Exists(fullPath))
            {
                return File.ReadAllText(fullPath);
            }
            else
            {
                return string.Empty;
            }
        }

        public static string GetThemeXml(bool forUX = false, bool isProductTheme = false)
        {
            string ret;
            string filename;
            if (forUX)
            {
                filename = "htmltheme.xml";
                ret = GetMediaFile(string.Empty, filename, false, isProductTheme);
            }
            else
            {
                filename = "Theme.xml";
                ret = GetMediaFile(string.Empty, filename);
            }
            if (ret.Length < 20)
            {
                //no theme.xml found in the ftp, just return the default one.
                Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"Utility.GetThemeXml() - no {filename} found for current customer: " + CompanyIdentifier + ", and theme: " + ThemeName + ". Pulling default");
                
                //pull the system.xml for the given db type
                string path = HttpContext.Current.Server.MapPath("~/Web/MenuManagement/Preview/" + Common.API.Modules.GetDataBaseTypeByCompanyIdentifier(CompanyIdentifier).ToString());
                string fullPath = Path.Combine(path, filename);
                ret = File.ReadAllText(fullPath);
            }

            return ret;
        }

        public static string GetWPFThemeXml()
        {
            //always use default wpf theme.xml in previewer
            string path = HttpContext.Current.Server.MapPath("~/Web/MenuManagement/Preview/" + Common.API.Modules.GetDataBaseTypeByCompanyIdentifier(CompanyIdentifier).ToString());
            string fullPath = Path.Combine(path, "WPFTheme.xml");
            string ret = File.ReadAllText(fullPath);

            if (!Common.API.Users.GetCurrentLoggedInUser().IsNEXTEPUser)
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(ret);
                //rip out the checkout button if the user is not a nextep employee....
                XmlElement buttonXml = (XmlElement)doc.DocumentElement.SelectSingleNode("//BUTTON[@id='CheckOut']");
                if (buttonXml != null)
                {
                    buttonXml.ParentNode.RemoveChild(buttonXml);
                }

                return doc.DocumentElement.OuterXml;
            }

            return ret;
        }

        public static string GetTemplateXml()
        {
            switch (CurrentlyPreviewing)
            {
                case CurrentPreviewTypes.Kiosk:
                case CurrentPreviewTypes.KioskUX:
                case CurrentPreviewTypes.MobileApp:
                    string templateXml = "";
                    if (!string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName) && CurrentlyPreviewing != CurrentPreviewTypes.Kiosk)
                    {
                        templateXml = GetMediaFile("Templates", "templates.xml", false, true);
                    }
                    else
                    {
                        templateXml = GetMediaFile("Templates", "templates.xml");
                    }

                    if (!Common.API.Users.GetCurrentLoggedInUser().IsNEXTEPUser)
                    {
                        XmlDocument templateDoc = new XmlDocument();
                        templateDoc.LoadXml(templateXml);

                        XmlElement orderReview = (XmlElement)templateDoc.DocumentElement.SelectSingleNode("./TEMPLATE[@classname='OrderReview']");
                        if (orderReview != null)
                        {
                            orderReview.SetAttribute("donebutton", "false");
                        }

                        return templateDoc.DocumentElement.OuterXml;
                    }
                    else
                    {
                        return templateXml;
                    }

                case CurrentPreviewTypes.MenuBoard:
                    return GetMediaFile("Menuboards", "menuboard-templates.xml");
                case CurrentPreviewTypes.DDMD:
                    return GetMediaFile("DDMD", "ddmd-templates.xml");
                case CurrentPreviewTypes.DDMDUX:
                    if (!string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName))
                    {
                        //return GetMediaFile("DDMD", "ddmd-templates.xml", false, true);
                        return GetMediaFile("HTML", "offline-dmd.html", false, true);
                    }
                    else
                    {
                        return GetMediaFile("HTML", "offline-dmd.html", false);
                    }
                case CurrentPreviewTypes.EOS:
                    if (!string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName))
                    {
                        return GetMediaFile("EOS", "eos-templates.xml", false, true);
                    }
                    else
                    {
                        return GetMediaFile("EOS", "eos-templates.xml");
                    }
            }

            return string.Empty;
        }

        public static string GetKioskTextXml(bool isProductTheme = false)
        {
            string kioskxml = GetMediaFile("Text", "kiosktext.xml", false, isProductTheme);

            if (kioskxml.Length > 0)
            {
                //STEP 1 : Load the BASE theme kiosktext.xml
                XmlDocument kioskDoc = new XmlDocument();
                kioskDoc.LoadXml(kioskxml);

                XmlElement fileText;
                XmlNodeList fileList = kioskDoc.DocumentElement.SelectNodes("./FILE");
                foreach (XmlNode fileNode in fileList)
                {
                    string fileName = ((XmlElement)fileNode).GetAttribute("filename");
                    string fileContents = GetMediaFile("Text", fileName);

                    fileText = kioskDoc.CreateElement("FILETEXT");
                    fileText.InnerText = fileContents;
                    fileNode.AppendChild(fileText);
                }

                XmlDocument tempXMLDoc = new XmlDocument();
                Common.API.Configuration kioskTextXmlConfig = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.KioskTextXML, SelectedLocation);
                if (kioskTextXmlConfig.CheckIntegrity())
                {
                    Logger.Publish(Log.LogLevel.Informational, "Kiosk Text configuration found.");
                    tempXMLDoc.LoadXml(kioskTextXmlConfig.GetConfiguration());
                }
                
                //STEP 2 : If exists MERGE Location kiosktext.xml
                if (tempXMLDoc != null && !string.IsNullOrEmpty(tempXMLDoc.OuterXml))
                {
                    Logger.Publish(Log.LogLevel.Informational, "KioskXml ready for merging.");
                    kioskDoc = MergeXml(kioskDoc, tempXMLDoc);
                }

                kioskxml = kioskDoc.DocumentElement.OuterXml;
                Logger.Publish(Log.LogLevel.Informational, "Updated Kiosk Xml for Previewer: " + kioskxml);
            }

            return kioskxml;
        }

        public static string GetEOSMenuXml()
        {
            LoadMenus();
            string ret = HttpContext.Current.Session["LoadedEOSMenusXml"].ToString();
            string tempMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(SelectedLocation.LocationId, ret, GetItemXml(), Common.API.MenuManagement.GetCurrentLocationMenuId());
            if (tempMenus != string.Empty)
            {
                ret = tempMenus;
            }
            return ret;
        }

        public static string GetMenuXml()
        {
            LoadMenus();
            string ret = HttpContext.Current.Session["LoadedMenusXml"].ToString();

            string tempMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(SelectedLocation.LocationId, ret, GetItemXml(), Common.API.MenuManagement.GetCurrentLocationMenuId());
            if (tempMenus != string.Empty)
            {
                ret = tempMenus;
            }

            return ret;
        }

        public static string GetMenuBoardXml()
        {
            LoadMenus();
            string ret = HttpContext.Current.Session["LoadedMenuBoardsXml"].ToString();
            if (ret == null || ret.Length == 0)
            {
                return "<MENUBOARDS />";
            }

            string tempMenuBoards = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenuBoardXML(SelectedLocation.LocationId, ret, GetItemXml(), Common.API.MenuManagement.GetCurrentLocationMenuId());
            if (tempMenuBoards != string.Empty)
            {
                ret = tempMenuBoards;
            }

            // remove any pricelevel values for combos. The combo price will not show otherwise
            XmlDocument menuBoardDoc = new XmlDocument();
            menuBoardDoc.LoadXml(ret);
            XmlNodeList comboItems = menuBoardDoc.DocumentElement.SelectNodes("//MENUBOARD/MENUBOARDITEM[@iscombo = 'true']");
            if (comboItems.Count > 0)
            {
                foreach (XmlNode combo in comboItems)
                {
                    combo.Attributes["pricelevel"].Value = string.Empty;
                }
                ret = menuBoardDoc.OuterXml;
            }

            return ret;
        }

        /// <summary>
        /// Create a new ITEM for the itemXML document using the values from combosxml
        /// </summary>
        /// <param name="comboNodeList"></param>
        /// <returns></returns>
        public static XmlNode AddComboAsItem(XmlNode mbComboNode, string dayPart)
        {
            try
        {
            XmlNode rootNode = null;
            XmlAttribute itemAttr;
            string ret = HttpContext.Current.Session["LoadedCombosXml"].ToString();

            XmlDocument comboXmlDoc = new XmlDocument();
            comboXmlDoc.LoadXml(ret);

            XmlDocument itemXmlDoc = new XmlDocument();
                XmlNode comboItem = comboXmlDoc.DocumentElement.SelectSingleNode("//COMBO[@id = '" + mbComboNode.Attributes["posid"].Value + "']");

                // ITEM Element
                rootNode = itemXmlDoc.CreateElement("ITEM");
                itemAttr = itemXmlDoc.CreateAttribute("enabled");
                itemAttr.Value = "TRUE";
                rootNode.Attributes.Append(itemAttr);
                itemAttr = itemXmlDoc.CreateAttribute("posid");
                itemAttr.Value = comboItem.Attributes["id"].Value;
                rootNode.Attributes.Append(itemAttr);
                itemAttr = itemXmlDoc.CreateAttribute("name");
                itemAttr.Value = comboItem.Attributes["name"].Value;
                rootNode.Attributes.Append(itemAttr);
                itemAttr = itemXmlDoc.CreateAttribute("price");
                itemAttr.Value = comboItem.Attributes["price"].Value;
                rootNode.Attributes.Append(itemAttr);

                // TEXT and DETAILS
                XmlNode comboItemNode = rootNode.OwnerDocument.ImportNode(comboItem, true);
                XmlNode detailNode = comboItemNode.SelectSingleNode("//DETAIL");
                itemAttr = itemXmlDoc.CreateAttribute("daypart");
                itemAttr.Value = dayPart;
                detailNode.Attributes.Append(itemAttr);
                rootNode.AppendChild(detailNode);
                rootNode.AppendChild(comboItemNode.SelectSingleNode("//TEXT"));

            return rootNode;
        }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return null;
            }
        }

        public static string GetMenuBoardTemplatesXml()
        {
            LoadMenus();
            if (HttpContext.Current.Session["LoadedMenuBoardTemplatesXml"] != null)
            {
                string ret = HttpContext.Current.Session["LoadedMenuBoardTemplatesXml"].ToString();
                if (ret == null || ret.Length == 0)
                {
                    return "<TEMPLATES />";
                }
                return ret;
            }
            else
            {
                return "<TEMPLATES />";
            }
        }

        public static string GetDDMDXml()
        {
            LoadMenus();
            string ret = HttpContext.Current.Session["LoadedDDMDXml"].ToString();
            if (ret == null || ret.Length == 0)
            {
                return "<DISPLAYS><DISPLAY></DISPLAY></DISPLAYS>";
            }
            return ret;
        }

        public static string GetDDMDTemplatesXml()
        {
            LoadMenus();
            string ret = HttpContext.Current.Session["LoadedDDMDTemplatesXml"].ToString();
            if (ret == null || ret.Length == 0)
            {
                return "<LAYOUTS />";
            }
            return ret;
        }

        public static bool DoesTemplatesXmlExist()
        {
            LoadMenus();
            if (HttpContext.Current.Session["LoadedTemplatesXml"] == null)
            {
                return false;
            }
            string ret = HttpContext.Current.Session["LoadedTemplatesXml"].ToString();
            if (ret == null || ret.Length == 0)
            {
                return false;
            }

            return true;
        }

        public static bool DoesMBTemplatesXmlExist()
        {
            LoadMenus();
            if (HttpContext.Current.Session["LoadedMenuBoardTemplatesXml"] == null)
            {
                return false;
            }
            string ret = HttpContext.Current.Session["LoadedMenuBoardTemplatesXml"].ToString();
            if (ret == null || ret.Length == 0)
            {
                return false;
            }

            return true;
        }

        public static bool DoesDDMDTemplatesXmlExist()
        {
            LoadMenus();
            if (HttpContext.Current.Session["LoadedDDMDTemplatesXml"] == null)
            {
                return false;
            }
            string ret = HttpContext.Current.Session["LoadedDDMDTemplatesXml"].ToString();
            if (ret == null || ret.Length == 0)
            {
                return false;
            }

            return true;
        }

        public static bool DoesEOSTemplatesXmlExist()
        {
            LoadMenus();
            if (HttpContext.Current.Session["LoadedEOSTemplatesXml"] == null)
            {
                return false;
            }
            string ret = HttpContext.Current.Session["LoadedEOSTemplatesXml"].ToString();
            if (ret == null || ret.Length == 0)
            {
                return false;
            }

            return true;
        }

        public static string GetRSSFeeds()
        {
            return Common.API.RssFeeds.GetRssFeed(SelectedLocation) ?? string.Empty;
        }

        public static XmlDocument ApplyDiscountsToItems(XmlDocument itemsXml)
        {

            XmlNodeList itemList = itemsXml.SelectNodes("./ITEM");
            DateTime menuTime = Date;
            menuTime = new DateTime(menuTime.Year, menuTime.Month, menuTime.Day, TimeOfDay, 0, 0);
            Common.API.Configuration config = new NEXTEP.Gateway.Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.PromotionXML, SelectedLocation);

            var promotionsDoc = config.Get();

            Promotion promotoparse = new Promotion(promotionsDoc);
            Dictionary<string, Promotion.PromotionStruct> promotionDict = promotoparse.GetPromotions(menuTime);
            if (promotionDict.Count > 0)
            {
                //set up document to replace current items list with any promotions
                XmlDocument newDoc = new XmlDocument();
                newDoc.LoadXml(itemsXml.OuterXml);

                foreach (Promotion.PromotionStruct promo in promotionDict.Values)
                {
                    foreach (XmlElement promoItem in promo.Items)
                    {
                        XmlElement item = (XmlElement)newDoc.DocumentElement.SelectSingleNode("./ITEM[@posid='" + promoItem.GetAttribute("posid") + "']");
                        if (!String.IsNullOrEmpty(promoItem.GetAttribute("pricelevel")))
                        {
                            try
                            {
                                item = (XmlElement)item.SelectSingleNode("./PRICELEVEL[@name='" + promoItem.GetAttribute("pricelevel") + "']");
                            }
                            catch
                            { }
                        }
                        if (item != null)
                        {

                            if (String.IsNullOrEmpty(item.GetAttribute("baseprice")))
                            {
                                item.SetAttribute("baseprice", item.GetAttribute("price"));
                            }
                            float newPrice = float.Parse(item.GetAttribute("baseprice"));
                            if (promo.Pricing == "fixed")
                            {
                                newPrice = float.Parse(promo.Amount);
                            }
                            else if (promo.Pricing == "amount")
                            {
                                newPrice -= float.Parse(promo.Amount);
                            }
                            else if (promo.Pricing == "percent")
                            {
                                newPrice = newPrice * (1.0f - (float.Parse(promo.Amount) / 100f));
                            }
                            if (newPrice < 0.00f)
                            {
                                newPrice = 0;
                            }
                            item.SetAttribute("baseprice", newPrice.ToString("F"));
                            item.SetAttribute("price", newPrice.ToString("F"));

                        } //end item modificaton
                    } //end promo item loop
                } //end promotion loop

                //return newly priced xml
                return newDoc;
            }
            return itemsXml;
        }

        public static string GetItemXml()
        {
            try
            {
                XmlDocument itemsXml = new XmlDocument();
                string ret = HttpContext.Current.Session["LoadedItemsXml"].ToString();
                string menuBoardXml = HttpContext.Current.Session["LoadedMenuBoardsXml"].ToString();
                itemsXml.LoadXml(ret);
                itemsXml = ApplyDiscountsToItems(itemsXml);
                //find and remove all children that are lookup only.
                XmlNodeList itemList = itemsXml.DocumentElement.SelectNodes("./ITEM[@lookuponly = 'true']");

                for (int i = itemList.Count - 1; i >= 0; i--)
                {
                    XmlElement itemXml = (XmlElement)itemList[i];
                    if (itemXml != null && itemXml.Name == "ITEM")
                    {
                        itemXml.ParentNode.RemoveChild(itemXml);
                    }
                }

                // check for menuboard combos and create item for display
                XmlDocument menuBoardDoc = new XmlDocument();
                menuBoardDoc.LoadXml(menuBoardXml);

                string dayPart = string.Empty;
                XmlNodeList menuBoardNodes = menuBoardDoc.DocumentElement.SelectNodes("//MENUBOARD");

                foreach (XmlNode menuBoardNode in menuBoardNodes)
                {
                    if (menuBoardNode.Attributes["daypart"].Value != null)
                    {
                        dayPart = menuBoardNode.Attributes["daypart"].Value;
                    }

                    XmlNodeList mbComboItems = menuBoardNode.SelectNodes("MENUITEM/MENUBOARDITEM[@iscombo = 'true']");
                if (mbComboItems != null && mbComboItems.Count > 0)
                {
                        foreach (XmlNode node in mbComboItems)
                        {
                            XmlNode comboItemNode = itemsXml.ImportNode(AddComboAsItem(node, dayPart), true);
                    if (comboItemNode != null)
                    {
                        itemsXml.DocumentElement.AppendChild(comboItemNode);
                    }
                }
                    }
                }

                return itemsXml.DocumentElement.OuterXml;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            return "<ITEMS />";
        }

        public static string GetDaypartXml()
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(HttpContext.Current.Session["LoadedDayPartsXml"].ToString());

            StringBuilder dayPartsString = new StringBuilder();
            XmlWriterSettings settigs = new XmlWriterSettings();
            settigs.OmitXmlDeclaration = true;
            XmlWriter writer = XmlTextWriter.Create(dayPartsString, settigs);


            writer.WriteStartElement("DAYPARTS");

            XmlNodeList dayParts = xmlDoc.SelectNodes("//DAYPART");
            string dow = Utility.Date.DayOfWeek.ToString().ToLower();
            int currentTime = (Utility.TimeOfDay * 100);
            DateTime currentDateTime = new DateTime(Utility.Date.Year, Utility.Date.Month, Utility.Date.Day, Utility.TimeOfDay, 0, 0);

            foreach (XmlNode dayPart in dayParts)
            {
                // if daypart start is configured and if selected date is before, skip part 
                if (dayPart.Attributes["start"]?.Value.Length > 0)
                {
                    DateTime startDate;
                    DateTime.TryParse(dayPart.Attributes["start"].Value, out startDate);
                    if (currentDateTime < startDate)
                    {
                        continue;
                    }
                }
                // if daypart end is configured and if selected date is after, skip part
                if (dayPart.Attributes["end"]?.Value.Length > 0)
                {
                    DateTime endDate;
                    DateTime.TryParse(dayPart.Attributes["end"].Value, out endDate);
                    if (currentDateTime > endDate)
                    {
                        continue;
                    }
                }

                if ((dayPart.Attributes[dow + "start"].Value.Length > 0) && (dayPart.Attributes[dow + "stop"].Value.Length > 0))
                {
                    // day part is in use when the start/stop time are not null and the current
                    //	 time is between the start/stop
                    int startTime = int.Parse(dayPart.Attributes[dow + "start"].Value);
                    int stopTime = int.Parse(dayPart.Attributes[dow + "stop"].Value);

                    if ((currentTime >= startTime) && (currentTime <= stopTime))
                    {
                        writer.WriteRaw(dayPart.OuterXml);
                    }
                }
            }

            writer.WriteEndElement();
            writer.Close();
            return dayPartsString.ToString();
        }

        private static object ParseJsonValue(JsonObject jsonObj, string attributeName)
        {
            object returnValue = null;

            switch (jsonObj[attributeName].JsonTypeCode)
            {
                case JsonTypeCode.Number:
                    returnValue = ((JsonNumber)jsonObj[attributeName]).Value;
                    break;
                case JsonTypeCode.String:
                    returnValue = ((JsonString)jsonObj[attributeName]).Value;
                    break;
                case JsonTypeCode.Boolean:
                    returnValue = ((JsonBoolean)jsonObj[attributeName]).Value;
                    break;
                default:
                    returnValue = null;
                    break;
            }

            return returnValue;
        }

        public static string IsMenuOneAvailable(string activeDayPartsString, string menusXmlString, string itemsXmlString, string allDayPartsString)
        {
            string reason = null;

            try
            {
                bool isThirdPartyMenu = false;
                XmlElement thirdPartyMenuNode = null;
                JsonObject jsonObj = null;

                XmlDocument activeDayParts = new XmlDocument();
                activeDayParts.LoadXml(activeDayPartsString);
                XmlDocument menusXml = new XmlDocument();
                menusXml.LoadXml(menusXmlString);
                XmlDocument itemsXml = new XmlDocument();
                itemsXml.LoadXml(itemsXmlString);
                XmlDocument allDayParts = new XmlDocument();
                allDayParts.LoadXml(allDayPartsString);

                bool isAvailable = false;

                thirdPartyMenuNode = (XmlElement)menusXml.SelectSingleNode("/MENUS/MENUDATA");

                if (thirdPartyMenuNode != null)
                {
                    isThirdPartyMenu = true;
                    string base64 = thirdPartyMenuNode.SelectSingleNode("DATA").InnerXml;
                    byte[] byteString = Convert.FromBase64String(base64);
                    string jsonString = Encoding.UTF8.GetString(byteString);

                    JsonParser.JsonParser parser = new JsonParser.JsonParser(new StringReader(jsonString), true);
                    jsonObj = parser.ParseObject();
                }

                XmlNodeList dayPartList = activeDayParts.SelectNodes("//DAYPART");

                // check if menu 1 uses any of the available day parts; if none of the available days 
                //	 are used then return false
                // only check menu 1 when a menu exists; it is possible a menu does not exist if a customer only has menuboards
                if (menusXml.DocumentElement.ChildNodes.Count == 0) isAvailable = true;

                if (!isAvailable)
                {
                    if (isThirdPartyMenu)
                    {
                        try
                        {
                            // right now only works for xenial xme but maybe other types in the future?
                            if (thirdPartyMenuNode.GetAttribute("type") == "xenialxme")
                            {
                                JsonArray jsonMenus = (JsonArray)jsonObj["menus"];
                                foreach (JsonObject jsonMenu in jsonMenus)
                                {
                                    JsonArray jsonTimes = (JsonArray)jsonMenu["availability_hours"];
                                    foreach (JsonObject jsonTime in jsonTimes)
                                    {
                                        string day = ParseJsonValue(jsonTime, "day").ToString();
                                        string start_time = ParseJsonValue(jsonTime, "start_time").ToString();
                                        string end_time = ParseJsonValue(jsonTime, "end_time").ToString();

                                        DateTime date = DateTime.Now;
                                        TimeSpan currentTime = date.TimeOfDay;
                                        TimeSpan startTime = new TimeSpan();
                                        TimeSpan endTime = new TimeSpan();

                                        CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
                                        string[] names = culture.DateTimeFormat.AbbreviatedDayNames;
                                        string currentDayOfWeek = names[(int)date.DayOfWeek];

                                        if (day.ToUpper() != currentDayOfWeek.ToUpper())
                                        {
                                            // current day is not the right day for this day part
                                            continue;
                                        }

                                        if (start_time.Length > 0)
                                        {
                                            TimeSpan.TryParse(start_time, out startTime);
                                            if (currentTime < startTime)
                                            {
                                                // current time is before start time
                                                continue;
                                            }
                                        }

                                        if (end_time.Length > 0)
                                        {
                                            TimeSpan.TryParse(end_time, out endTime);
                                            if (currentTime > endTime)
                                            {
                                                // current time is after end time
                                                continue;
                                            }
                                        }

                                        // if you got here then the day part is available so mark this menu available and break out
                                        isAvailable = true;
                                        break;
                                    }
                                    if (isAvailable == true)
                                    {
                                        break;
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            isAvailable = false;
                            Logger.Publish(Log.LogLevel.Informational, "Unable to parse third party menu day part availability");
                            Logger.Publish(e);
                        }
                    }
                    else
                    {
                        foreach (XmlNode daypart in dayPartList)
                        {
                            // find all menubuttons that use the daypart
                            XmlNodeList menuList = menusXml.SelectNodes(string.Format("/MENUS/MENU[@id='1']/MENUITEM/MENUBUTTON[@daypart='{0}']", daypart.Attributes["name"].Value));
                            if (menuList.Count > 0) isAvailable = true;

                            // find all menus items on menu 1 that use one of that available day parts
                            string[] buttons = new string[] { "SELECTONE", "SELECTONEQUANTITY" };
                            for (int i = 0; i < buttons.Length && !isAvailable; i++)
                            {
                                XmlNodeList menuItems = menusXml.SelectNodes(string.Format("/MENUS/MENU[@id='1']/MENUITEM/{0}", buttons[i]));
                                foreach (XmlNode menuItem in menuItems)
                                {
                                    XmlNode item = itemsXml.SelectSingleNode(string.Format("/ITEMS/ITEM[@posid='{0}']/DETAIL[@daypart='{1}']", menuItem.Attributes["posid"].Value, daypart.Attributes["name"].Value));
                                    if (item != null)
                                    {
                                        isAvailable = true;
                                        break;
                                    }
                                }
                            }

                            if (isAvailable) break;
                        }
                    }
                }

                // determine the next time the food concept will be open
                if (!isAvailable)
                {
                    DateTime nextTime = DateTime.MinValue;
                    if (isThirdPartyMenu)
                    {
                        nextTime = GetReopenTimeThirdPartyMenu(thirdPartyMenuNode, jsonObj);
                    }
                    else
                    {
                        nextTime = GetReopenTime(menusXml.SelectSingleNode("/MENUS/MENU[@id='1']"), allDayParts, itemsXml);
                    }
                    if (nextTime != DateTime.MinValue)
                    {
                        reason = nextTime.ToShortTimeString().ToLower(); // reopen time							
                    }
                    else
                    {
                        reason = string.Empty;
                    }
                }

            }
            catch (Exception e)
            {
               Common.API.Logger.Publish(e);
            }

            return reason;
        }

        private static DateTime GetReopenTimeThirdPartyMenu(XmlElement thirdPartyMenuNode, JsonObject jsonObj)
        {
            DateTime returnTime = DateTime.MinValue;

            try
            {
                // look for first menu availability in the future and then send it back
                if (thirdPartyMenuNode.GetAttribute("type") == "xenialxme")
                {
                    JsonArray jsonMenus = (JsonArray)jsonObj["menus"];
                    foreach (JsonObject jsonMenu in jsonMenus)
                    {
                        JsonArray jsonTimes = (JsonArray)jsonMenu["availability_hours"];
                        foreach (JsonObject jsonTime in jsonTimes)
                        {
                            string day = ParseJsonValue(jsonTime, "day").ToString();
                            string start_time = ParseJsonValue(jsonTime, "start_time").ToString();
                            string end_time = ParseJsonValue(jsonTime, "end_time").ToString();

                            DateTime date = DateTime.Now;
                            TimeSpan currentTime = date.TimeOfDay;
                            TimeSpan startTime = new TimeSpan();

                            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
                            string[] names = culture.DateTimeFormat.AbbreviatedDayNames;
                            string currentDayOfWeek = names[(int)date.DayOfWeek];

                            if (day.Length > 0 && start_time.Length > 0)
                            {
                                TimeSpan.TryParse(start_time, out startTime);
                                if ((day.ToUpper() == currentDayOfWeek.ToUpper()) && (currentTime < startTime))
                                {
                                    if (returnTime == DateTime.MinValue)
                                    {
                                        returnTime = date.Date + startTime;
                                    }
                                    else
                                    {
                                        DateTime tempReturnTime = date.Date + startTime;
                                        if (tempReturnTime < returnTime)
                                        {
                                            returnTime = tempReturnTime;
                                        }
                                    }
                                }
                                else if (day.ToUpper() != currentDayOfWeek.ToUpper())
                                {
                                    int daysToAdd = ((int)DayParse(day.ToUpper()) - (int)date.DayOfWeek + 7) % 7;
                                    if (returnTime == DateTime.MinValue)
                                    {
                                        returnTime = date.Date.AddDays(daysToAdd) + startTime;
                                    }
                                    else
                                    {
                                        DateTime tempReturnTime = date.Date.AddDays(daysToAdd) + startTime;
                                        if (tempReturnTime < returnTime)
                                        {
                                            returnTime = tempReturnTime;
                                        }
                                    }
                                }
                                else if ((day.ToUpper() == currentDayOfWeek.ToUpper()) && (currentTime >= startTime))
                                {
                                    if (returnTime == DateTime.MinValue)
                                    {
                                        returnTime = date.Date.AddDays(7) + startTime;
                                    }
                                    else
                                    {
                                        DateTime tempReturnTime = date.Date.AddDays(7) + startTime;
                                        if (tempReturnTime < returnTime)
                                        {
                                            returnTime = tempReturnTime;
                                        }
                                    }
                                }
                                else
                                {
                                    continue;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                returnTime = DateTime.MinValue;
                Logger.Publish(Log.LogLevel.Informational, "Unable to parse third party menu day part availability for reopen time");
                Logger.Publish(e);
            }

            return returnTime;
        }

        private static DayOfWeek DayParse(string value)
        {
            switch (value)
            {
                case "SUN": return DayOfWeek.Sunday;
                case "MON": return DayOfWeek.Monday;
                case "TUE": return DayOfWeek.Tuesday;
                case "WED": return DayOfWeek.Wednesday;
                case "THU": return DayOfWeek.Thursday;
                case "FRI": return DayOfWeek.Friday;
                case "SAT": return DayOfWeek.Saturday;
                default:
                    throw new Exception("Not a valid day of the week");
            }
        }

        public static XmlNodeList GetSpecificDayParts(ArrayList dayparts, XmlDocument allDayParts)
        {
            StringBuilder xpath = new StringBuilder();

            // build an xpath query to get all the dayparts
            xpath.Append("//DAYPART[");
            for (int i = 0; i < dayparts.Count; i++)
            {
                if (i > 0) xpath.Append(" or ");
                xpath.Append(string.Format("(@name='{0}')", (string)dayparts[i]));
            }
            xpath.Append("]");

            return allDayParts.DocumentElement.SelectNodes(xpath.ToString());
        }

        private static DateTime GetReopenTime(XmlNode menu, XmlDocument allDayParts, XmlDocument itemsXml)
        {
            ArrayList dayparts;

            dayparts = GetDayParts(menu, itemsXml);

            if (dayparts.Count > 0)
            {
                // of the dayparts on MENU 1 find which daypart is to going to be active next
                // relative to the current time; it is possible the next time may not be until the next day
                int nextTime = -1;
                DateTime today = DateTime.Now;
                int currentTime = (today.Hour * 100) + today.Minute;
                int count = 0;

                XmlNodeList daypartNodes = GetSpecificDayParts(dayparts, allDayParts);


                while ((count < 7) && (nextTime == -1)) // try all seven days
                {
                    string dow = today.AddDays(count).DayOfWeek.ToString().ToLower();
                    foreach (XmlNode daypartNode in daypartNodes)
                    {
                        if (daypartNode.Attributes[dow + "start"].Value.Length > 0)
                        {
                            int startTime = int.Parse(daypartNode.Attributes[dow + "start"].Value);
                            if (count != 0) // times from the next day
                            {
                                if ((startTime < nextTime) || (nextTime == -1))
                                {
                                    nextTime = startTime;
                                }
                            }
                            else
                            {
                                if ((startTime > currentTime) && ((startTime < nextTime) || (nextTime == -1)))
                                {
                                    nextTime = startTime;
                                }
                            }
                        }
                    }
                    count++;
                }

                return DateTime.Parse((today.AddDays(count).ToShortDateString() + nextTime.ToString(" 00:0#")), new System.Globalization.CultureInfo("en-US", true).DateTimeFormat, DateTimeStyles.NoCurrentDateDefault);
            }
            else
            {
                return DateTime.MinValue;
            }
        }

        private static ArrayList GetDayParts(XmlNode menu, XmlDocument itemsXml)
        {
            ArrayList dayparts = new ArrayList();

            // get all the dayparts used on the menu
            XmlNodeList menuButtons = menu.SelectNodes("./MENUITEM/MENUBUTTON");
            foreach (XmlNode menuButton in menuButtons)
            {
                string daypart = ((XmlElement)menuButton).GetAttribute("daypart");
                if (!dayparts.Contains(daypart))
                {
                    dayparts.Add(daypart);
                }
            }

            // look at the day parts associated to items on MENU 1; typically SELECTONE and SELECTONEQUANTITY button types
            string[] buttons = new string[] { "SELECTONE", "SELECTONEQUANTITY" };
            for (int i = 0; i < buttons.Length; i++)
            {
                menuButtons = menu.SelectNodes(string.Format("./MENUITEM/{0}", buttons[i]));
                foreach (XmlNode menubutton in menuButtons)
                {
                    XmlElement item = (XmlElement)itemsXml.SelectSingleNode(string.Format("//ITEM[@posid='{0}']", menubutton.Attributes["posid"].Value));
                    string daypart = ((XmlElement)item.SelectSingleNode("./DETAIL")).GetAttribute("daypart");
                    if (!dayparts.Contains(daypart))
                    {
                        dayparts.Add(daypart);
                    }
                }
            }

            return dayparts;

        }

        public static string GetPriceLevelsXml()
        {
            return HttpContext.Current.Session["LoadedPriceLevelsXml"].ToString();
        }

        public static string GetUDFXml()
        {
            return HttpContext.Current.Session["LoadedUDFXml"].ToString();
        }

        private static void LoadMenus()
        {
            if (HttpContext.Current.Session["LoadedMenusXml"] != null)
            {
                return;
            }

            Common.API.Company comp = Common.API.Company.GetCompanyFromCompanyIdentifier(Utility.CompanyIdentifier);
            Common.API.MenuManagement menu = new Common.API.MenuManagement(SelectedLocation.Company, SelectedLocation.LocationId, Common.API.MenuManagement.MenuManagementSource.LastPublished);
            HttpContext.Current.Session["LoadedUDFXml"] = menu.UDFXml;
            HttpContext.Current.Session["LoadedSystemXml"] = Common.API.MenuManagement.GetSystemXml(Utility.LocationIdentifier);
            HttpContext.Current.Session["LoadedTemplatesXml"] = menu.TemplatesXml;
            HttpContext.Current.Session["LoadedDayPartsXml"] = menu.DayPartsXml;
            HttpContext.Current.Session["LoadedItemsXml"] = menu.ItemsXml;
            HttpContext.Current.Session["LoadedItemsXml_Doc"] = null;
            HttpContext.Current.Session["LoadedMenusXml"] = menu.MenusXml;
            HttpContext.Current.Session["LoadedMenusXml_Doc"] = null;
            HttpContext.Current.Session["LoadedMenuBoardsXml"] = menu.MenuBoardsXml;
            HttpContext.Current.Session["LoadedMenuBoardsXml_Doc"] = null;
            HttpContext.Current.Session["LoadedMenuBoardTemplatesXml"] = menu.MenuBoardTemplatesXml;
            HttpContext.Current.Session["LoadedPriceLevelsXml"] = menu.PriceLevelsXml;
            HttpContext.Current.Session["LoadedEOSMenusXml"] = menu.EOSMenusXml;
            HttpContext.Current.Session["LoadedEOSMenusXml_Doc"] = null;
            HttpContext.Current.Session["LoadedEOSTemplatesXml"] = menu.EOSTemplatesXml;

            HttpContext.Current.Session["LoadedDDMDTemplatesXml"] = menu.DDMDTemplates;
            
        }

        public static string GetSystemXml(Utility.CurrentPreviewTypes previewType)
        {
            NEXTEP.Gateway.Common.API.Configuration c = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.SystemXml, SelectedLocation);
            string systemXmlString = c.GetConfiguration();
          
            if (string.IsNullOrWhiteSpace(systemXmlString))
            {
                systemXmlString = Utility.GetMediaFile(string.Empty, "system.xml", true);                
            }

            if (string.IsNullOrWhiteSpace(systemXmlString))
            {
                NEXTEP.Gateway.Common.API.Logger.Publish(Log.LogLevel.Informational, "The system.xml backup was not pulled for location " + Utility.SelectedLocation.CompanyIdentifier + "/" + Utility.LocationIdentifier + ", using the default system.xml for the previewer");

                //pull the system.xml for the given db type
                string path = HttpContext.Current.Server.MapPath("~/Web/MenuManagement/Preview/" + Common.API.Modules.GetDataBaseTypeByCompanyIdentifier(CompanyIdentifier).ToString());
                string fullPath = Path.Combine(path, "System.xml");

                systemXmlString = File.ReadAllText(fullPath);
                return systemXmlString;
            }


            //load up the xml and replace values as needed
            XmlDocument systemDoc = new XmlDocument();
            if (string.IsNullOrEmpty(systemXmlString))
            {
                systemXmlString = "<SYSTEM />";
            }

            systemDoc.LoadXml(systemXmlString);

            //set some defaults, turn off previous orders, etc
            XmlElement previousOrdersNode = systemDoc.DocumentElement.SelectSingleNode("./PREVIOUSORDERS") as XmlElement;
            XmlNodeList splashActionsNodes = systemDoc.DocumentElement.SelectNodes("./USERINTERFACE/SPLASH/ACTION");
            XmlElement systemNode = systemDoc.DocumentElement;
            

            systemNode.SetAttribute("ordertimeout", "99999");
            //XmlElement element = (XmlElement)systemNode.SelectSingleNode("USERINTERFACE").SelectSingleNode("POSITION");


            systemNode.SetAttribute("cursor", "On");
            systemNode.SetAttribute("paymentdevice", "false");
            systemNode.SetAttribute("advancedorder", "false");
            systemNode.SetAttribute("splashmotionradius", "5");
            
            if (previousOrdersNode == null)
            {
                previousOrdersNode = systemDoc.CreateElement("PREVIOUSORDERS");
                systemDoc.DocumentElement.AppendChild(previousOrdersNode);
            }

            previousOrdersNode.SetAttribute("enabled", "false");
            foreach (XmlElement node in splashActionsNodes)
            {
                if (node.GetAttribute("actionid") == "startorder")
                {
                    node.SetAttribute("enabled", "true");
                }
                else
                {
                    node.SetAttribute("enabled", "false");
                }
            }


            return systemDoc.DocumentElement.OuterXml;
        }

        public static string GetPaymentButtonsXml()
        {
            NEXTEP.Gateway.Common.API.Configuration c = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.POSPaymentButtons, SelectedLocation);
            string xmlString = c.GetConfiguration();

           
            if (string.IsNullOrWhiteSpace(xmlString) || xmlString.Length < 20)
            {
                NEXTEP.Gateway.Common.API.Logger.Publish(Log.LogLevel.Informational, "The paymentbuttons.xml backup was not pulled for location " + Utility.SelectedLocation.CompanyIdentifier + "/" + Utility.LocationIdentifier + ", using the default system.xml for the previewer");

                //pull the system.xml for the given db type
                string path = HttpContext.Current.Server.MapPath("~/Web/MenuManagement/Preview/" + Common.API.Modules.GetDataBaseTypeByCompanyIdentifier(CompanyIdentifier).ToString());
                string fullPath = Path.Combine(path, "PaymentButtons.xml");

                xmlString = File.ReadAllText(fullPath);
            }


            return xmlString;
        }

        public static void WriteOsmSettings(XmlWriter writer)
        {
            NEXTEP.Gateway.Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, SelectedLocation);
            XDocument tmProfile = config.GetXDocument();
            XElement osmTag;
            //Accounting for the unassigned content device. Since there is no kiosk XML element, we need to dummy one up for the content
            if(CurrentPreviewDeviceId != "")
            {
                osmTag = tmProfile
                                .Element("PROFILE")
                                .Elements("FILE").FirstOrDefault(f => f.Attribute("name").Value == "kiosk.xml")
                                .Element("kiosks")
                                .Elements("kiosk").FirstOrDefault(k => k.Attribute("pcid").Value == CurrentPreviewDeviceId)
                                .Element("osm");
            }
            else
            {
                osmTag = new XElement("osm", new XAttribute("template", ""), new XAttribute("ordercount", ""), new XAttribute("closedordersonly", "false"));
            }

            writer.WriteRaw(osmTag.ToString());
        }

        public static string GetPaymentProfile(XmlDocument tmProfile = null)
        {
            string xmlString = "<PAYMENTPROFLE />";
            Modules.DataBaseType dbType = Modules.GetDataBaseType(Utility.CompanyIdentifier);
            if (dbType != Modules.DataBaseType.Deli)
            {

                try
                {
                    bool isEos = (Utility.CurrentlyPreviewing == CurrentPreviewTypes.EOS);

                    NEXTEP.Gateway.Common.API.Configuration c = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, SelectedLocation);
                    xmlString = c.GetConfiguration();
                    string paymentProfileName = isEos ? "pos" : "kiosk";

                    XmlDocument configXml = new XmlDocument();

                    if (string.IsNullOrWhiteSpace(xmlString))
                    {
                        configXml.LoadXml("<EMPTY />"); // no tm profile
                    }
                    else
                    {
                        configXml.LoadXml(xmlString);

                        if (CurrentPreviewDeviceId.Length > 0 && Utility.CurrentlyPreviewing != CurrentPreviewTypes.MobileApp)
                        {
                            XmlElement deviceXml = (XmlElement)configXml.DocumentElement.SelectSingleNode($"./FILE[@name='kiosk.xml']/kiosks/kiosk[@pcid='{ CurrentPreviewDeviceId }']");
                            paymentProfileName = deviceXml.GetAttribute("payment-profile");
                        }
                    }

                    if (Utility.CurrentlyPreviewing == CurrentPreviewTypes.MobileApp)
                    {
                        paymentProfileName = "Mobile App";
                    }

                    //now try to find the right payment profile element based on the name
                    XmlElement paymentProfileXml = (XmlElement)configXml.DocumentElement.SelectSingleNode($"./FILE[@name='payment-profiles.xml']/PAYMENTPROFILES/PAYMENTPROFILE[@name='{ paymentProfileName }']");
                    if (paymentProfileXml == null)
                    {
                        NEXTEP.Gateway.Common.API.Logger.Publish(Log.LogLevel.Informational, "The tmprofile.xml backup was not pulled for location " + Utility.SelectedLocation.CompanyIdentifier + "/" + Utility.LocationIdentifier + ", using the default paymentprofile.xml for the previewer");

                        //pull the system.xml for the given db type
                        string path = HttpContext.Current.Server.MapPath("~/Web/MenuManagement/Preview/" + Common.API.Modules.GetDataBaseTypeByCompanyIdentifier(CompanyIdentifier).ToString());
                        string fullPath = Path.Combine(path, "PaymentProfile.xml");

                        xmlString = File.ReadAllText(fullPath);

                        paymentProfileName = isEos ? "pos" : "kiosk";
                        XmlDocument paymentDoc = new XmlDocument();
                        paymentDoc.LoadXml(xmlString);
                        paymentProfileXml = (XmlElement)paymentDoc.DocumentElement.SelectSingleNode($"./PAYMENTPROFILE[@name = '{ paymentProfileName }']");
                    }

                    if (paymentProfileXml != null)
                    {
                        xmlString = paymentProfileXml.OuterXml;
                    }
                }
                catch (Exception ex)
                {
                    Common.API.Logger.Publish(ex);
                }

            }
            return xmlString;
        }

        public static string WriteKioskAttributes(XmlWriter writer, Common.API.Configuration tmConfig)
        {
            //try to pull the orderbg from the backup file
            KioskBackgrounds kbs = GetKioskBackGround(tmConfig);

            writer.WriteAttributeString("pcid", "Web");
            writer.WriteAttributeString("splashid", kbs.SplashId);
            writer.WriteAttributeString("orderbg", kbs.OrderBg);
            writer.WriteAttributeString("offlinebg", kbs.OfflineBg);
            writer.WriteAttributeString("splashbg", kbs.SplashBg);
            writer.WriteAttributeString("pcprefstatus", "Idle");

            writer.WriteAttributeString("hasvideo", "false"); // added for UX

            return kbs.SplashId;
        }

        /// <summary>
        /// Sets the ordering background, splash background, and offline background for the previewer.
        /// </summary>
        /// <returns></returns>
        public static KioskBackgrounds GetKioskBackGround(Common.API.Configuration tmConfig)
        {
            KioskBackgrounds ret = new KioskBackgrounds();

            string kioskXml = tmConfig.GetConfiguration();
            bool foundInDatabase = true;
            string pcid = CurrentPreviewDeviceId;

            // If we weren't able to find it in the database, use the old method.
            if (string.IsNullOrEmpty(kioskXml))
            {
                foundInDatabase = false;
                kioskXml = Utility.GetMediaFile(string.Empty, "kiosk.xml", true);
            }
            
            if (kioskXml.Length > 0)
            {
                XmlDocument kioskDoc = new XmlDocument();
                kioskDoc.LoadXml(kioskXml);

                // Load up a list of the kiosks from the document.
                XmlNodeList kioskList;
                if (foundInDatabase)
                {
                    // If we found it in the database, narrow down the content to just what we need.
                    string xpath = "";
                    if (string.IsNullOrEmpty(pcid))
                    {
                        // If we don't have a pcid specified, get all the kiosk nodes... the loop that follows will find a close match.
                        xpath = $"/PROFILE/FILE[@name='kiosk.xml']/kiosks/kiosk";
                    }
                    else
                    {
                        // If we know the pcid, just get that one specified.
                        xpath = $"/PROFILE/FILE[@name='kiosk.xml']/kiosks/kiosk[@pcid='{pcid}']";
                    }
                    
                    // At this point the list will be all the kiosk elements or the one specific kiosk element.
                    kioskList = kioskDoc.DocumentElement.SelectNodes(xpath);
                }
                else
                {
                    // If we did not find it in the database, then we can just select the KIOSK nodes.
                    kioskList = kioskDoc.DocumentElement.SelectNodes("kiosk");
                } 

                bool found = false;
                int curentStartDiff = int.MaxValue;

                for (int i = 0; i < kioskList.Count && !found; i++)
                {
                    try
                    {
                        XmlElement kioskElement = (XmlElement)kioskList[i];
                        AlternateLocations = new List<string>();

                        XmlElement altLocXml = (XmlElement)kioskElement.SelectSingleNode("./alternatelocations");
                        XmlNodeList altLocs = kioskElement.SelectNodes("./alternatelocations/location");

                        if (altLocXml != null && altLocs != null && altLocXml.GetAttribute("multilocation").ToLower() == "true")
                        {
                            foreach (XmlElement altLoc in altLocs)
                            {
                                AlternateLocations.Add(altLoc.GetAttribute("id"));
                            }
                        }

                        XmlNode loc = kioskElement.SelectSingleNode("./location");
                        if (loc != null && loc.Attributes["id"] != null && loc.Attributes["id"].Value == Utility.LocationIdentifier)
                        {

                            NEXTEP.Common.Enumerations.KioskType kioskType = (NEXTEP.Common.Enumerations.KioskType)Enum.Parse(typeof(NEXTEP.Common.Enumerations.KioskType), kioskElement.GetAttribute("pctype"));
                            switch (kioskType)
                            {
                                case NEXTEP.Common.Enumerations.KioskType.EOS:
                                    if (Utility.CurrentlyPreviewing == CurrentPreviewTypes.EOS)
                                    {
                                        //don't really support backgrounds per device on the EOS
                                    }
                                    break;
                                case NEXTEP.Common.Enumerations.KioskType.Local:
                                case NEXTEP.Common.Enumerations.KioskType.LocalPay:
                                case NEXTEP.Common.Enumerations.KioskType.LocalTakeOut:
                                case NEXTEP.Common.Enumerations.KioskType.LocalTax:
                                case NEXTEP.Common.Enumerations.KioskType.LocalTaxTakeOut:
                                case NEXTEP.Common.Enumerations.KioskType.Kiosk:
                                    //found one! use it. 
                                    ret.OrderBg = kioskElement.GetAttribute("orderbackground");
                                    ret.SplashBg = kioskElement.GetAttribute("splashbackground");
                                    ret.OfflineBg = kioskElement.GetAttribute("offlinebackground");
                                    ret.SplashId = kioskElement.GetAttribute("splashid");
                                    found = true;
                                   
                                    break;
                                case NEXTEP.Common.Enumerations.KioskType.DDMD:
                                case NEXTEP.Common.Enumerations.KioskType.DMD:
                                    if (Utility.CurrentlyPreviewing == CurrentPreviewTypes.DDMD || Utility.CurrentlyPreviewing == CurrentPreviewTypes.DDMDUX)
                                    {
                                        if (ret.OfflineBg.Length == 0 || kioskElement.GetAttribute("pcid") == Utility.CurrentPreviewId)
                                        {
                                            ret.OrderBg = kioskElement.GetAttribute("orderbackground");
                                            ret.SplashBg = kioskElement.GetAttribute("splashbackground");
                                            ret.OfflineBg = kioskElement.GetAttribute("offlinebackground");
                                            ret.SplashId = kioskElement.GetAttribute("splashid");

                                            if (kioskElement.GetAttribute("pcid") == Utility.CurrentPreviewId)
                                            {
                                                found = true;
                                            }
                                        }
                                    }
                                    break;
                                case NEXTEP.Common.Enumerations.KioskType.MenuBoard:
                                    if (Utility.CurrentlyPreviewing == CurrentPreviewTypes.MenuBoard) //if (Utility.ShowingMenuBoard)
                                    {
                                        if (Utility.CurrentPreviewId.Length == 0)
                                        {
                                            Utility.CurrentPreviewId = "1";
                                        }

                                        //find the best fit for the bg
                                        int startMenu = int.MaxValue;
                                        int currentPreviewId = 0;
                                        int.TryParse(Utility.CurrentPreviewId, out currentPreviewId);
                                        int.TryParse(kioskElement.GetAttribute("startmenu"), out startMenu);

                                        if (startMenu == currentPreviewId)
                                        {
                                            //bail out only if the start menu matches... else keep looking. 
                                            //if the start menu is never matched then the last board found is used.
                                            found = true;
                                            ret.OrderBg = kioskElement.GetAttribute("orderbackground");
                                            ret.SplashBg = kioskElement.GetAttribute("splashbackground");
                                            ret.OfflineBg = kioskElement.GetAttribute("offlinebackground");
                                            ret.SplashId = kioskElement.GetAttribute("splashid");
                                        } 
                                        else if (startMenu < currentPreviewId && currentPreviewId - startMenu < curentStartDiff)
                                                   
                                        {
                                            //doesn't match, but is closer or hasn't been set yet.
                                            curentStartDiff = currentPreviewId - startMenu;
                                            ret.OrderBg = kioskElement.GetAttribute("orderbackground");
                                            ret.SplashBg = kioskElement.GetAttribute("splashbackground");
                                            ret.OfflineBg = kioskElement.GetAttribute("offlinebackground");
                                            ret.SplashId = kioskElement.GetAttribute("splashid");
                                        }
                                        else if (ret.OrderBg.Length == 0)
                                        {
                                            ret.OrderBg = kioskElement.GetAttribute("orderbackground");
                                            ret.SplashBg = kioskElement.GetAttribute("splashbackground");
                                            ret.OfflineBg = kioskElement.GetAttribute("offlinebackground");
                                            ret.SplashId = kioskElement.GetAttribute("splashid");
                                        }
                                    }
                                    break;
                            }
                        }
                    }
                    catch
                    {
                    }
                }
            }

            if (ret.SplashBg.ToLower() == "splashbg.swf")
            {
                ret.SplashBg = string.Empty;
            }

            if (ret.OfflineBg.Length == 0)
            {
                switch (Utility.CurrentlyPreviewing)    
                {
                    case CurrentPreviewTypes.MenuBoard:
                        ret.OfflineBg = "MenuBoard-Offlinebg.swf";
                        break;
                    case CurrentPreviewTypes.DDMD:
                        ret.OfflineBg = "DDMD-Offlinebg.swf";
                        break;
                    case CurrentPreviewTypes.KioskUX:
                        ret.OfflineBg = "Offlinebg.png"; // png is the swf equivalent for UX
                        break;
                    case CurrentPreviewTypes.Kiosk:
                    default:
                        ret.OfflineBg = "Offlinebg.swf";
                        break;
                    case CurrentPreviewTypes.EOS:
                        //doesn't matter
                        break;
                }                
            }

            //if no bg set or if a menuboard
            if (ret.OrderBg.Length == 0 || Utility.CurrentlyPreviewing == CurrentPreviewTypes.MenuBoard)
            {
                switch (Utility.CurrentlyPreviewing)
                {
                    case CurrentPreviewTypes.MenuBoard:
                        //pull from the menuboard if it is set there...
                        XmlElement mbXml = GetMenuBoardXml(Utility.CurrentPreviewId.ToString());

                        //if there isa menubg set and it is not empty.swf then use that, else use the default.
                        if (mbXml != null && mbXml.GetAttribute("menubg").Length > 0
                            && !(mbXml.GetAttribute("menubg").ToLower().Contains("empty.swf")))
                        {
                            ret.OrderBg = mbXml.GetAttribute("menubg");
                        }
                        else if (ret.OrderBg.Length == 0)
                        {
                            ret.OrderBg = "MenuBoard-Standardbg.swf";
                        }
                        break;
                    case CurrentPreviewTypes.DDMD:
                        ret.OrderBg = "DDMD-Standardbg.swf";
                        break;
                    case CurrentPreviewTypes.KioskUX:
                        ret.OrderBg = "Standardbg.png"; // png is the swf equivalent for UX
                        break;
                    case CurrentPreviewTypes.Kiosk:
                    default:
                        ret.OrderBg = "Standardbg.swf";
                        break;
                    case CurrentPreviewTypes.EOS:
                        //doesn't matter
                        break;
                }           
            }

            return ret;
        }

        private static XmlDocument MergeXml(XmlDocument baseXMLDoc, XmlDocument overlayXMLDoc, string language = "English")
        {

            XmlElement themeElement = null;
            XmlNodeList kioskTextNodes = overlayXMLDoc.SelectNodes("//KIOSKTEXT[@language='" + language.ToLower() + "']/*");

            foreach (XmlNode overlayNode in kioskTextNodes)
            {

                if (!((XmlElement)overlayNode.ParentNode).HasAttribute("pcid"))
                {
                    if (overlayNode is XmlElement)
                    {
                        themeElement = (XmlElement)baseXMLDoc.DocumentElement.SelectSingleNode($"./{overlayNode.Name}");

                        if (themeElement == null)
                        {
                            //add new element to the theme's kiosktext
                            themeElement = baseXMLDoc.CreateElement(overlayNode.Name);
                            themeElement.InnerXml = overlayNode.InnerXml;
                            baseXMLDoc.DocumentElement.AppendChild(themeElement);
                        }

                        foreach (XmlAttribute overlayAttribute in overlayNode.Attributes)
                        {
                            if (overlayAttribute.Value != null && overlayAttribute.Value.Length > 0)
                            {
                                themeElement.SetAttribute(overlayAttribute.Name, overlayAttribute.Value);
                            }
                        }
                    }
                }
            }

            return baseXMLDoc;
        }


        public static XmlElement GetMenuBoardXml(string menuBoardId)
        {
            XmlElement mbXml = null;
            XmlDocument mbDoc = new XmlDocument();
            mbDoc.LoadXml(GetMenuBoardXml());
            mbXml = (XmlElement)mbDoc.DocumentElement.SelectSingleNode("./MENUBOARD[@id = '" + menuBoardId + "']");
            return mbXml;
        }

        public class KioskBackgrounds
        {
            public string OrderBg = string.Empty;
            public string OfflineBg = string.Empty;
            public string SplashBg = string.Empty;
            public string SplashId = string.Empty;
        }

        public static void GetOverrideXml(XmlWriter writer)
        {
            try
            {
                string originalTemplateXml = Path.Combine(HttpContext.Current.Server.MapPath("~\\ProductThemes"), SelectedLocation.Theme.ProductThemeName, "Media", "Templates", "templates.xml"); ;
                XDocument templateOriginal = XDocument.Load(originalTemplateXml);

                string overrideXmlFile = GetMediaFile("Templates", "override-templates.xml", true);
                string overrideTemplate = Path.Combine(MediaTempPath + "_Templates_override-templates.xml");

                if (File.Exists(overrideTemplate))
                {
                    var overrideFile = XDocument.Load(overrideTemplate);
                    var templateElement = "TEMPLATE";
                    var nameElement = "name";
                    foreach (XElement template in overrideFile.Root.Elements(templateElement))
                    {
                        var templateName = template.GetAttribute(nameElement);

                        if (templateName.Length > 0)
                        {
                            XElement originalTemplate = templateOriginal.Root.Elements(templateElement)
                                                        .Where(x => x.GetAttribute(nameElement) == templateName).FirstOrDefault();

                            if (originalTemplate != null)
                            {
                                foreach (XAttribute attr in template.Attributes())
                                {
                                    originalTemplate.SetAttribute(attr.Name.LocalName, attr.Value);
                                }
                            }
                        }
                    }
                }
                writer.WriteRaw(templateOriginal.Root.ToString());
            }
            catch (Exception e)
            {
                Logger.Publish(e);
            }
        }
    }
}
