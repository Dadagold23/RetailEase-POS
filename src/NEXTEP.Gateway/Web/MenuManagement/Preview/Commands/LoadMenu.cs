using System;
using System.Xml;
using System.Xml.Linq;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.IO;
using System.Net;
using NEXTEP.Common.Ordering;
using NEXTEP.Common.Extensions;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API.TimeSlots;
using NEXTEP.Common.Cryptography;
using NEXTEP.Gateway.Common.API;
using Newtonsoft.Json.Linq;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class LoadMenu : XmlRequestCommand
    {
        public LoadMenu(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "LOADMENU"; }
        }

        protected override string Parse()
        {
            try
            {
                string result = "";
                XmlDocument sysSettingsDoc = new XmlDocument();
                sysSettingsDoc.LoadXml(Utility.GetSystemXml(Utility.CurrentPreviewTypes.MobileApp));
                XmlElement sysSettingsXml = sysSettingsDoc.DocumentElement;
                
                XmlElement thisXml = (XmlElement)_xml.DocumentElement;

                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                settings.ConformanceLevel = ConformanceLevel.Fragment;
                settings.CloseOutput = false;

                NEXTEP.Gateway.Common.API.Configuration tmConfig = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, Utility.SelectedLocation);

                XmlDocument tmXml = new XmlDocument();
                tmXml.LoadXml(tmConfig.GetConfiguration());

                string xenmenuimage = string.Empty;
                string xencategoryimage = string.Empty;
                string xenproductimage = string.Empty;
                XmlElement xenialNode = (XmlElement)tmXml.SelectSingleNode("//xenial");
                if (xenialNode != null)
                {
                    xenmenuimage = xenialNode.GetAttribute("menuimage");
                    xencategoryimage = xenialNode.GetAttribute("categoryimage");
                    xenproductimage = xenialNode.GetAttribute("productimage");
                }
                using (System.IO.StringWriter stringWriter = new System.IO.StringWriter())
                {
                    using (XmlWriter writer = XmlWriter.Create(stringWriter, settings))
                    {
                        writer.WriteStartElement("RESPONSE");
                        writer.WriteAttributeString("success", "true");

                        DateTime serverCurrentDate = GetStoreTime(sysSettingsXml);
                        DateTime serverTomorrowDate = serverCurrentDate.AddDays(1);

                        string context = string.Empty;
                        string mobileAppBaseThemeFolder = string.Empty;
                        if (thisXml.HasAttribute("context"))
                        {
                            context = thisXml.GetAttribute("context").ToString();
                        }

                        if (thisXml.HasAttribute("basethemefolder"))
                        {
                            mobileAppBaseThemeFolder = thisXml.GetAttribute("basethemefolder").ToString();
                        }

                        string baseThemeFolderPath = string.Empty;
                        string themeMediaPath = string.Empty;
                        JArray mobileLocations = Utility.MobileAppLocation;
                        string productThemeId = "";

                        if (!string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName))
                        {
                            if (mobileLocations != null && mobileLocations.Count > 0)
                            {
                                productThemeId = Utility.SelectedLocation.Theme.ProductThemeName;

                                string productThemeFolderPath = (string)mobileLocations[0]["ThemeMediaPath"];
                                if (!productThemeFolderPath.EndsWith("/"))
                                {
                                    productThemeFolderPath += "/";
                                }
                                productThemeFolderPath += "ProductThemes/" + productThemeId + "/";

                                writer.WriteAttributeString("productthemeid", productThemeId);
                                writer.WriteAttributeString("productthemepath", productThemeFolderPath);
                            }
                        }

                        if (context == "mobileApp")
                        {
                            if (mobileLocations != null && mobileLocations.Count > 0)
                            {
                                if (!string.IsNullOrEmpty(mobileAppBaseThemeFolder))
                                {
                                    baseThemeFolderPath = (string)mobileLocations[0]["ThemeMediaPath"];
                                    if (!baseThemeFolderPath.EndsWith("/"))
                                    {
                                        baseThemeFolderPath += "/";
                                    }
                                    baseThemeFolderPath += "MobileThemes/" + mobileAppBaseThemeFolder + "/Media/";
                                }
                                themeMediaPath = (string)mobileLocations[0]["ThemeMediaPath"];
                                if (!themeMediaPath.EndsWith("/"))
                                {
                                    themeMediaPath += "/";
                                }
                                themeMediaPath += "Customers/" + Utility.SelectedCompany.CompanyIdentifier + "/";
                            }
                        }
                        else
                        {
                            if (mobileLocations != null && mobileLocations.Count > 0)
                            {
                                themeMediaPath = (string)mobileLocations[0]["ThemeMediaPath"];
                                if (!themeMediaPath.EndsWith("/"))
                                {
                                    themeMediaPath += "/";
                                }
                                themeMediaPath += "Customers/" + Utility.SelectedCompany.CompanyIdentifier + "/";
                            }
                        }

                        if (!string.IsNullOrEmpty(mobileAppBaseThemeFolder))
                        {
                            writer.WriteAttributeString("basethemefolderpath", baseThemeFolderPath);
                        }
                        writer.WriteAttributeString("thememediapath", themeMediaPath);

                        if (context == "mobileApp")
                        {
                            writer.WriteAttributeString("isMobileApp", "true");
                        }
                        else
                        {
                            writer.WriteAttributeString("isMobileApp", "false");
                        }

                        writer.WriteAttributeString("xenmenuimage", xenmenuimage);
                        writer.WriteAttributeString("xencategoryimage", xencategoryimage);
                        writer.WriteAttributeString("xenproductimage", xenproductimage);

                        writer.WriteAttributeString("frontendframeworkversion", Utility.FrontEndFrameworkVersion());                        
                        writer.WriteRaw(Utility.GetSystemXml(Utility.CurrentPreviewTypes.MobileApp));
                        writer.WriteRaw(Utility.GetMediaFile(string.Empty, "location.config", true));
                        writer.WriteRaw(Utility.GetItemXml());
                        writer.WriteRaw(Utility.GetMenuXml());
                        writer.WriteRaw(LoadThemeFile(string.Empty, "htmltheme.xml", context, baseThemeFolderPath, mobileAppBaseThemeFolder, productThemeId));
                        writer.WriteRaw(Utility.GetTemplateXml());
                        writer.WriteRaw(Utility.GetPriceLevelsXml());
                        writer.WriteRaw(Utility.GetPaymentProfile());
                        writer.WriteRaw("<ITEMRANK />");

                        string kioskTextxml = "";

                        if (!string.IsNullOrEmpty(productThemeId))
                        {
                            kioskTextxml = Utility.GetMediaFile("Text", "kiosktext.xml", false, true);
                        }
                        else
                        {
                            kioskTextxml = Utility.GetMediaFile("Text", "kiosktext.xml");
                        }
                        XmlDocument kioskTextDoc = new XmlDocument();
                        kioskTextDoc.LoadXml(kioskTextxml);
                        writer.WriteRaw(kioskTextDoc.DocumentElement.OuterXml);

                        // write the time of the server which is adjusted to the locations time zone
                        writer.WriteStartElement("SERVERTIME");

                        writer.WriteAttributeString("currentdate", serverCurrentDate.ToString("MM/dd/yyyy hh:mm tt"));
                        writer.WriteAttributeString("currentmonth", serverCurrentDate.Month.ToString());
                        writer.WriteAttributeString("currentday", serverCurrentDate.Day.ToString());
                        writer.WriteAttributeString("currentweekday", Convert.ToInt32(serverCurrentDate.DayOfWeek).ToString());
                        writer.WriteAttributeString("currenthour", serverCurrentDate.Hour.ToString() + serverCurrentDate.Minute.ToString());
                        writer.WriteAttributeString("currentyear", serverCurrentDate.Year.ToString());
                        writer.WriteAttributeString("tomorrowmonth", serverTomorrowDate.Month.ToString());
                        writer.WriteAttributeString("tomorrowday", serverTomorrowDate.Day.ToString());
                        writer.WriteAttributeString("tomorrowweekday", Convert.ToInt32(serverTomorrowDate.DayOfWeek).ToString());
                        writer.WriteAttributeString("tomorrowyear", serverTomorrowDate.Year.ToString());
                        writer.WriteEndElement();

                        XmlDocument dayPartDoc = new XmlDocument();
                        dayPartDoc.LoadXml(Utility.GetDaypartXml());
                        GetActiveDayParts(writer, serverCurrentDate, dayPartDoc);

                        writer.WriteEndElement();

                    }
                    result = stringWriter.ToString();
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("LoadMenu Exception - {0} ", ex));
                return null;
            }
        }

        private void GetActiveDayParts(XmlWriter writer, DateTime date, XmlDocument dayPartsDoc)
        {
            writer.WriteStartElement("DAYPARTS");

            XmlNodeList dayParts = dayPartsDoc.SelectNodes("//DAYPART");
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
        }

        private DateTime GetStoreTime(XmlElement sysSettingsXml)
        {
            string timezoneName = sysSettingsXml.GetAttribute("timezone");
            DateTime serverCurrentDate = DateTime.Now;

            //if a timezone is setting the system.xml, pass that up to the movie and use that time for dayparts.
            if (timezoneName.Length > 0)
            {
                NEXTEP.Common.TimeZones.TimeZoneInfo tz = NEXTEP.Common.TimeZones.TimeZoneInfo.FromName(timezoneName);
                serverCurrentDate = tz.GetCurrentDateTime();
            }

            return serverCurrentDate;
        }

        private string LoadThemeFile(string mediaFolder, string fileName, string context = "", string baseThemeFolderPath = "", string baseThemeFolder = "", string productThemeId = "")
        {
            string data = string.Empty;
            if (context == "mobileApp" && fileName.ToLower() == "htmltheme.xml" && !string.IsNullOrEmpty(baseThemeFolderPath))
            {
                // try through a web request
                if (string.IsNullOrEmpty(data))
                {
                    try
                    {
                        WebRequest webRequest = WebRequest.Create(baseThemeFolderPath + fileName);

                        using (WebResponse response = webRequest.GetResponse())
                        using (Stream content = response.GetResponseStream())
                        using (StreamReader reader = new StreamReader(content))
                        {
                            data = reader.ReadToEnd();
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                        Logger.Publish(Log.LogLevel.Informational, "Load Menu - Load Theme File web error on htmltheme.xml for mobile app.");
                    }
                }

                // if all else fails then just try to load it the old way
                if (string.IsNullOrEmpty(data))
                {
                    if (!string.IsNullOrEmpty(productThemeId))
                    {
                        data = Utility.GetMediaFile("", "htmltheme.xml", false, true);
                    }
                    else
                    {
                        data = Utility.GetMediaFile("", "htmltheme.xml");
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(productThemeId))
                {
                    data = Utility.GetMediaFile("", "htmltheme.xml", false, true);
                }
                else
                {
                    data = Utility.GetMediaFile("", "htmltheme.xml");
                }
            }
            return data;
        }
    }
}