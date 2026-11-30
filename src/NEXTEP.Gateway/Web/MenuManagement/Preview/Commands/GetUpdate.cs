using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml;
using System.Text;
using System.IO;
using NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class GetUpdate : XmlRequestCommand
    {
        protected string _splashId = string.Empty;
        protected bool _dmdOnSplash = false;
        private string _frontEndFrameworkVersionAttributeName = "frontendframeworkversion";

        public GetUpdate(XmlDocument xml) : base(xml)
        {
        }

        public override string Name
        {
            get { return "GETUPDATE"; }
        }

        protected override string Parse()
        {
            StringBuilder response = new StringBuilder();
            XmlTextWriter writer = new XmlTextWriter(new StringWriter(response));

            NEXTEP.Gateway.Common.API.Configuration tmConfig = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, Utility.SelectedLocation);

            //Check the tmConfig to see if it has a configuration to get
            bool hasConfig = tmConfig.CheckIntegrity();

            string xenmenuimage = string.Empty;
            string xencategoryimage = string.Empty;
            string xenproductimage = string.Empty;

            if (hasConfig)
            {
                XmlDocument tmXml = new XmlDocument();
                tmXml.LoadXml(tmConfig.GetConfiguration());


                XmlElement xenialNode = (XmlElement)tmXml.SelectSingleNode("//xenial");
                if (xenialNode != null)
                {
                    xenmenuimage = xenialNode.GetAttribute("menuimage");
                    xencategoryimage = xenialNode.GetAttribute("categoryimage");
                    xenproductimage = xenialNode.GetAttribute("productimage");
                }
            }


            switch (Utility.CurrentlyPreviewing)
            {
                case Utility.CurrentPreviewTypes.Kiosk:
                    writer.WriteStartElement("UPDATEPC");
                    break;
                case Utility.CurrentPreviewTypes.KioskUX:
                    writer.WriteStartElement("UPDATEKIOSK");
                    writer.WriteAttributeString("xenmenuimage", xenmenuimage);
                    writer.WriteAttributeString("xencategoryimage", xencategoryimage);
                    writer.WriteAttributeString("xenproductimage", xenproductimage);
                    writer.WriteAttributeString("testmode", "true"); // UX looks for testmode on the root element
                    break;
                case Utility.CurrentPreviewTypes.MenuBoard:
                    writer.WriteStartElement("UPDATEMENUBOARD");
                    break;
                case Utility.CurrentPreviewTypes.DDMD:
                case Utility.CurrentPreviewTypes.DDMDUX:
                    writer.WriteStartElement("UPDATEDDMD");

                    if(Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.DDMDUX)
                    {
                        writer.WriteAttributeString("testmode", "true"); // Not currently used, but could come in handy
                    }

                    break;
                case Utility.CurrentPreviewTypes.EOS:
                    writer.WriteStartElement("UPDATEEOS");
                    break;
                default:
                    break;
            }

            writer.WriteStartElement("THEMES");
            
            writer.WriteStartElement("KIOSK");

            // Add all the attributes we want on the KIOSK element.
            _splashId = Utility.WriteKioskAttributes(writer, tmConfig);

            // Add context specific attributes.
            switch (Utility.CurrentlyPreviewing)
            {
                case Utility.CurrentPreviewTypes.Kiosk:
                    writer.WriteAttributeString("pctype", "Local");
                    break;
                case Utility.CurrentPreviewTypes.KioskUX:
                    if (!string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName))
                    {
                        writer.WriteAttributeString("producttheme", Utility.SelectedLocation.Theme.ProductThemeName);
                        PublishSoftwareUpdateWse ws = new PublishSoftwareUpdateWse();
                        string[] mediaFiles = ws.GetMediaFileList(CompanyIdentifier, ThemeName, "Html/images/allergies");
                        if (mediaFiles == null)
                        {
                            writer.WriteAttributeString("ctallergies", "false");
                        }
                    }
                    writer.WriteAttributeString("pctype", "Kiosk");
                    if (!string.IsNullOrEmpty(_splashId))
                    {
                        //see if kiosk has dmd on splash
                        XmlDocument doc = new XmlDocument();
                        doc.LoadXml(Utility.GetDDMDXml());
                        XmlElement ddmdXml = doc.DocumentElement;
                        XmlDocument doc2 = new XmlDocument();
                        doc2.LoadXml(Utility.GetDaypartXml());
                        XmlElement activeDayParts = doc2.DocumentElement;
                        foreach (XmlElement ddmdElement in ddmdXml.SelectNodes("./DISPLAY"))
                        {
                            bool isDayPartActive = false;
                            XmlNode ddmdDayPart = activeDayParts.SelectSingleNode("./DAYPART[@name='" + ddmdElement.GetAttribute("daypart") + "']");
                            if (ddmdDayPart != null)
                            {
                                isDayPartActive = true;
                            }
                            if (ddmdElement.GetAttribute("splashid") == _splashId && ddmdElement.GetAttribute("enabled").ToLower() != "false" && isDayPartActive)
                            {
                                _dmdOnSplash = true;
                                break;
                            }
                        }
                    }
                    writer.WriteAttributeString("dmdonsplash", _dmdOnSplash.ToString().ToLower());
                    break;
                case Utility.CurrentPreviewTypes.MenuBoard:
                    writer.WriteAttributeString("startmenu", Utility.CurrentPreviewId.ToString());
                    writer.WriteAttributeString("pctype", "menuboard");
                    break;
                case Utility.CurrentPreviewTypes.DDMD:
                    writer.WriteAttributeString("display", Utility.CurrentPreviewId.ToString());
                    writer.WriteAttributeString("pctype", "ddmd");
                    break;
                case Utility.CurrentPreviewTypes.DDMDUX:
                    writer.WriteAttributeString("display", Utility.CurrentPreviewId.ToString());
                    writer.WriteAttributeString("pctype", "dmd");
                    break;
                case Utility.CurrentPreviewTypes.EOS:
                    writer.WriteAttributeString("pctype", "EOS");
                    break;
                default:
                    break;
            }

            writer.WriteAttributeString("testmode", "true");

            //Need to add OSM settings tags here if device is a UX DMD
            if(Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.DDMDUX)
            {
                Utility.WriteOsmSettings(writer);
            }
            
            //needs a payment profile first
            writer.WriteRaw(Utility.GetPaymentProfile());

            writer.WriteEndElement(); //end kiosk.xml...

            switch (Utility.CurrentlyPreviewing)
            {
                case Utility.CurrentPreviewTypes.Kiosk:
                case Utility.CurrentPreviewTypes.MenuBoard:
                case Utility.CurrentPreviewTypes.DDMD:
                    WriteKiosk(writer);
                    break;
                case Utility.CurrentPreviewTypes.DDMDUX:
                case Utility.CurrentPreviewTypes.KioskUX:
                    WriteKiosk(writer, isUX: true);
                    if (Utility.AlternateLocations != null)
                    {
                        foreach(string locationId in Utility.AlternateLocations)
                        {
                            WriteKiosk(writer, true, true, locationId);
                        }
                    }
                    break;
                case Utility.CurrentPreviewTypes.EOS:
                    WriteEOS(writer);
                    break;
            }

            writer.WriteEndElement(); //end themes
            writer.WriteEndElement(); //end updatepc

            writer.Close();

            string responseString = response.ToString();

            return responseString;
        }

        private void WriteKiosk(XmlWriter writer, bool isUX = false, bool isAlternateLocation = false, string alternateLocationId = "")
        {
            string themeId = Utility.ThemeName;

            writer.WriteStartElement("THEME");
            if (isAlternateLocation)
            {
                writer.WriteAttributeString("locationid", alternateLocationId);
            }
            else
            {
                writer.WriteAttributeString("locationid", Utility.LocationIdentifier);
            }
            writer.WriteAttributeString("id", themeId);
            writer.WriteAttributeString("quantityfilename", string.Empty);

            string mediaPath = string.Empty;
            writer.WriteAttributeString("mediapath", mediaPath);

            if (!string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName))
            {
                writer.WriteAttributeString("productthemeid", Utility.SelectedLocation.Theme.ProductThemeName);
            }

            WriteFrameworkVersion(writer);

            if (isAlternateLocation)
            {
                writer.WriteEndElement();
                return;
            }

            //just take a subset of the theme.xml...
            XmlDocument themeDoc = new XmlDocument();
            if (!string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName))
            {
                themeDoc.LoadXml(Utility.GetThemeXml(isUX, true));
            }
            else
            {
                themeDoc.LoadXml(Utility.GetThemeXml(isUX));
            }
            XmlNodeList children = themeDoc.DocumentElement.ChildNodes;
            foreach (XmlNode child in children)
            {
                if (child is XmlElement)
                {

                    if (child.Name == "POPUPS")
                    {
                        writer.WriteStartElement("POPUPS");
                        writer.WriteAttributeString("mediafolder", child.Attributes["mediafolder"].Value);

                        if (!isUX)
                        {
                            writer.WriteAttributeString("hitshield", child.Attributes["hitshield"].Value);
                        }
                        else
                        {
                            writer.WriteAttributeString("id", child.Attributes["id"].Value);
                            writer.WriteAttributeString("filename", child.Attributes["filename"].Value);
                        }
                        
                        XmlNodeList popups = ((XmlElement)child).ChildNodes;
                        foreach (XmlNode popup in popups)
                        {
                            if (popup is XmlElement)
                            {
                                switch (((XmlElement)popup).GetAttribute("id"))
                                {
                                    case "cancelorder":
                                    case "quantity":
                                    case "weight":
                                    case "weightother":
                                    case "removeitem":
                                    case "error":
                                    case "nutrition":
                                    case "smsyesno":
                                    case "smsentry":
                                    case "background":
                                    case "numberpad":
                                    case "pinpad":
                                    case "keyboard":
                                    case "dineintakeout":
                                    case "popup-error":
                                    case "processing":
                                        writer.WriteRaw(popup.OuterXml);
                                        break;
                                    default:
                                        //skip all the other popups...
                                        continue;
                                }
                            }

                        }
                        writer.WriteEndElement();
                    }
                    else
                    {
                        writer.WriteRaw(child.OuterXml);
                    }
                }
            }

            string itemsXml = Utility.GetItemXml();

            
            string activeDayParts = Utility.GetDaypartXml();
            string menusXml = string.Empty;

            switch (Utility.CurrentlyPreviewing)
            {
                case Utility.CurrentPreviewTypes.Kiosk:
                case Utility.CurrentPreviewTypes.KioskUX:
                    menusXml = Utility.GetMenuXml();
                    writer.WriteRaw(menusXml);

                    if (menusXml.Contains("ddmd=") || _dmdOnSplash)
                    {
                        if (!_dmdOnSplash)
                        {
                            Log.Logger.Publish(Log.LogLevel.Informational, "This kiosk displays a DDMD. Loading up the DDMD xml required");
                        }
                        else
                        {
                            Log.Logger.Publish(Log.LogLevel.Informational, "This kiosk displays a DMD on splash. Loading up the DDMD xml required");
                        }
                        if (_dmdOnSplash)
                        {
                            writer.WriteRaw(Utility.GetTemplateXml());
                        }
                        writer.WriteRaw(Utility.GetDDMDTemplatesXml());
                        writer.WriteRaw(Utility.GetDDMDXml());
                        writer.WriteRaw(Utility.GetMenuBoardXml());
                        if (!_dmdOnSplash)
                        {
                            writer.WriteRaw(Utility.GetRSSFeeds());
                        }
                        writer.WriteRaw("<MENUBOARDTEMPLATES>" + Utility.GetMenuBoardTemplatesXml() + "</MENUBOARDTEMPLATES>");
                    }

                    break;
                case Utility.CurrentPreviewTypes.MenuBoard:
                    writer.WriteRaw(Utility.GetMenuBoardXml());
                    writer.WriteRaw(Utility.GetRSSFeeds());
                    break;
                case Utility.CurrentPreviewTypes.DDMD:
                case Utility.CurrentPreviewTypes.DDMDUX:
                    writer.WriteRaw(Utility.GetDDMDTemplatesXml());
                    writer.WriteRaw(Utility.GetDDMDXml());
                    writer.WriteRaw(Utility.GetMenuBoardXml());
                    writer.WriteRaw(Utility.GetRSSFeeds());
                    writer.WriteRaw(Utility.GetMenuBoardTemplatesXml());
                    break;
            }

            writer.WriteRaw(itemsXml);
            if (!_dmdOnSplash)
            {
                 if (!string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName) && isUX)
                {
                    Utility.GetOverrideXml(writer);
                }else
                {
                    writer.WriteRaw(Utility.GetTemplateXml());
                }
            }
            writer.WriteRaw(Utility.GetPriceLevelsXml());
            writer.WriteRaw(activeDayParts);

            writer.WriteRaw(Utility.GetUDFXml());

            writer.WriteRaw(Utility.GetSystemXml(Utility.CurrentlyPreviewing));
            if (!string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName) && isUX)
            {
                writer.WriteRaw(Utility.GetKioskTextXml(true));
            }
            else
            {
                writer.WriteRaw(Utility.GetKioskTextXml());
            }

            writer.WriteEndElement();

            switch (Utility.CurrentlyPreviewing)
            {
                case Utility.CurrentPreviewTypes.Kiosk:
                case Utility.CurrentPreviewTypes.KioskUX:
                    writer.WriteStartElement("offline");
                    string ismenuone = Utility.IsMenuOneAvailable(activeDayParts, menusXml, itemsXml, HttpContext.Current.Session["LoadedDayPartsXml"].ToString());
                    writer.WriteAttributeString("reason", ismenuone);
                    writer.WriteEndElement();
                    break;
                case Utility.CurrentPreviewTypes.MenuBoard:
                    break;
                case Utility.CurrentPreviewTypes.DDMD:
                case Utility.CurrentPreviewTypes.DDMDUX:
                    break;
            }
        }

        private void WriteFrameworkVersion(XmlWriter writer)
        {
            string filename = "themeconfig.xml";
            bool isProductTheme = !string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName);
            
            string themeConfigFile = Utility.LoadMediaFile(string.Empty, ref filename, false, isProductTheme);
            if (File.Exists(themeConfigFile))
            {
                XmlDocument themeConfig = new XmlDocument();
                themeConfig.Load(themeConfigFile);
                if (themeConfig.DocumentElement.HasAttribute(_frontEndFrameworkVersionAttributeName))
                {
                    writer.WriteAttributeString(_frontEndFrameworkVersionAttributeName, themeConfig.DocumentElement.GetAttribute(_frontEndFrameworkVersionAttributeName));
                }
            }
        }

        /// <summary>
        /// write out the stuff specific to the UpdateEOS message...
        /// </summary>
        /// <param name="writer"></param>
        private void WriteEOS(XmlWriter writer)
        {
            string themeId = Utility.ThemeName;

            writer.WriteStartElement("THEME");

            writer.WriteAttributeString("locationid", _locationId);
            writer.WriteAttributeString("id", themeId);
            writer.WriteAttributeString("mediapath", string.Empty);

            //just take a subset of the theme.xml...
            XmlDocument themeDoc = new XmlDocument();
            themeDoc.LoadXml(Utility.GetWPFThemeXml());
            XmlNodeList children = themeDoc.DocumentElement.ChildNodes;
            foreach (XmlNode child in children)
            {
                if (child is XmlElement)
                {
                    writer.WriteRaw(child.OuterXml);
                }
            }

            writer.WriteRaw(Utility.GetEOSMenuXml());
            writer.WriteRaw(Utility.GetTemplateXml());
            if (!string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName))
            {
                writer.WriteRaw(Utility.GetKioskTextXml(true));
            }
            else
            {
                writer.WriteRaw(Utility.GetKioskTextXml());
            }

            string itemsXml = Utility.GetItemXml();
            writer.WriteRaw(itemsXml);
            
            string activeDayParts = Utility.GetDaypartXml();
            writer.WriteRaw(activeDayParts);

            writer.WriteRaw(Utility.GetUDFXml());

            //TODO: get item class xml
            writer.WriteRaw("<ITEMCLASSES />");

            //TODO: get discount xml
            writer.WriteRaw("<DISCOUNTS />");

            writer.WriteRaw(Utility.GetSystemXml(Utility.CurrentlyPreviewing));
            writer.WriteRaw(Utility.GetPriceLevelsXml());
            writer.WriteRaw(Utility.GetPaymentButtonsXml());
            

            writer.WriteEndElement();
        }
    }
}
