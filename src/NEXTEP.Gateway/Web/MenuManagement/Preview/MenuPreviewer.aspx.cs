using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using NEXTEP.Gateway.Common.API;
using System.Xml;
using Telerik.Web.UI;
using NEXTEP.Common.Enumerations;
using System.Linq;
using System.Web.Services;
using System.Xml.Linq;
using System.Drawing;
using System.IO;
using System.Drawing.Imaging;
using NEXTEP.Common.Extensions;
using Newtonsoft.Json.Linq;
using NEXTEP.Gateway.Common.OnlineOrderingManagement;
using Newtonsoft.Json;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview
{
    public partial class MenuPreviewer : BasePage
	{
		#region Constants

		private const string _messageBody = @"
<table style='font-family:Calibri'>
	<tr>
		<td colspan='2' style='padding-bottom:10px'><b>A user has provided menu feedback.</b></td>
	</tr>
	<tr>
		<td>Customer:</td>
		<td>{0}</td>
	</tr>    
	<tr>
		<td>Revenue Center:</td>
		<td>{1}</td>
	</tr>    
	<tr>
		<td style='padding-bottom:20px' >User:</td>
		<td>{2}</td>
	</tr>    
</table>
<table style='font-family:Calibri;'>
	<tr>
		<td style='align:left; width:100px'><b>Menu</b></td>
		<td style='align:left'><b>Notes</b></td>
	</tr>
	{3}        
</table>
";

		private const string _notesRow = @"<tr><td>{0}</td><td>{1}</td></tr>";

        #endregion

        Dictionary<string, string> _availablePopUps = new Dictionary<string, string>
        {
            { "Need More Time Popup", "needMoreTimePopup" },
            { "Error Popup", "errorPopup" },
            { "Processing Popup", "processingPopup" },
            { "Future Popup", "futurePopup" },
            { "Yes No Popup", "yesNoPopup" },
            { "Dico Popup", "dicoPopup" },
            { "Dismissable Message Popup", "dismissibleMessagePopup" },
            { "Age Verification Popup", "ageVerificationPopup" },
            { "Nutrition Popup", "nutritionPopup" },
            { "Keyboard Popup", "keyboardPopup" },
            { "Email Popup", "emailPopup" },
            { "Number Pad Popup", "numpadPopup" },
            { "UPC Pad Popup", "upcpadPopup" },
            { "Pin Pad Popup", "pinpadPopup" },
            { "Phone Pad Popup", "phonepadPopup" },
            { "Pager Popup", "PagerPopup" },
            { "Name Popup", "NamePopup" },
            { "Order Options Popup", "orderOptionsPopup" },
            { "Lookup Popup Video", "lookupPopupVideo" },
            { "Lookup Popup", "lookupPopup" },
            { "Offers Popup", "offersPopup" },
            { "NEXTEP Rewards Popup", "nexRewardsPopup" },
            { "Lookup Rewards Popup", "lookupRewardsPopup" },
            { "Available Tenders Popups", "availableTendersPopup" },
            { "Tip Popup Amount", "tipPopupAmount" },
            { "Tip Popup Other", "tipPopupOther" }
        };

        Dictionary<string, string> _phases = new Dictionary<string, string>
        {
            { "Green Receipt Phase", "greenreceipt" },
            { "Splash Phase", "splash" },
            { "Complete Phase", "complete" },
            { "Previous Orders Phase", "previousorders" },
            { "Ordering", "ordering" },
            { "Payment Phase", "payment" },
            { "Post Ordering Phase", "postordering" },
            { "Location Phase", "location" }
        };

        Dictionary<string, string> _customerDisplays = new Dictionary<string, string>
        {
            { "Playlist", "PLAYLIST" },
            { "Customer Receipt", "CUSTOMERRECEIPT" },
            { "Customer Payment", "CUSTOMERPAYMENT" },
            { "Customer Prompt", "CUSTOMERPROMPT" },
            { "Customer Code", "CUSTOMERCODE" },
            { "Closed", "POSCLOSED" }
        };

        public override bool AllowLocationChange => true;
        public override bool AllowCompanyChange => true;

        protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				//don't allow caching of the flash movie, etc
				Response.Cache.SetCacheability(HttpCacheability.NoCache);


                if (!IsPostBack)
				{
					ViewState["forceoffline"] = "false";
					ViewState["kioskexists"] = "false";
                    ViewState["disablescaling"] = "false";

					Session["MM_PreviewNotes"] = null;
                    Utility.CurrentPreviewDeviceId = "";
                    Utility.CurrentSelectedResolutionId = "";
                    UsageRow.Visible = false;

                    Locations currentLocation = Locations.GetLocation(Session["LocationId"].ToString());
                    Common.API.Configuration configuration = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, currentLocation);

                    XmlDocument configXml = new XmlDocument();
                    string savedConfigXml = configuration.GetConfiguration();

                    if (!string.IsNullOrWhiteSpace(savedConfigXml))
                    {
                        configXml.LoadXml(configuration.GetConfiguration());

                        XmlElement kiosksXmlElement = (XmlElement)configXml.DocumentElement.SelectSingleNode($"./FILE[@name='kiosk.xml']/kiosks");
                        XElement kiosks;
                        using (XmlNodeReader reader = new XmlNodeReader(kiosksXmlElement))
                        {
                            reader.MoveToContent();
                            kiosks = XElement.Load(reader);
                        }

                        //load the hours up...
                        GetDDLTimeHours();
                        LoadDayPart();
                        AddPreviewItemIfEOSTemplateExists();
                        AddPreviewItemIfKioskMenuTemplateExists(currentLocation);

                        //We only want to display the menu board options if the customer is not using any DMD devices.
                        //It's either all DDMDs or DMDs. We are not accounting for a mix of those device types.
                        AddDMDPreviewIfConfigXmlExists(kiosks);
                    }
                    else
                    {
                        //load the hours up...
                        GetDDLTimeHours();
                        LoadDayPart();
                        AddPreviewItemIfEOSTemplateExists();
                        AddPreviewItemIfKioskMenuTemplateExists(currentLocation);
                        AddDMDPreviewItemsIfNoXmlExists();
                    }
                }
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
				pnlNotes.Visible = false;
				trNotes.Visible = false;
			}
		}

        private void AddDMDPreviewIfConfigXmlExists(XElement kiosks)
        {
            string ddmd = Utility.GetDDMDXml();
            XmlDocument ddmdXml = new XmlDocument();
            ddmdXml.LoadXml(ddmd);
            XmlNodeList ddmds = ddmdXml.DocumentElement.SelectNodes("/DISPLAYS/DISPLAY");
            bool ddmdFound = false;

            SortedList<string, string> sl = new SortedList<string, string>();
            foreach (XmlNode board in ddmds)
            {
                string pcid = ((XmlElement)board).GetAttribute("pcid");

                if (!sl.ContainsKey(pcid))
                {
                    sl.Add(pcid, pcid);
                }
            }

            foreach (string pcid in sl.Values)
            {
                string currentType = "";

                if (pcid.Length == 0 || pcid.ToLower() == "unassigned")
                {
                    ddlPreview.Items.Add(new ListItem("UX DMD Screen: Unassigned", "DMD_" + pcid));
                }
                else
                {
                    currentType = kiosks?.Elements("kiosk").Where(k => k.Attribute("pcid").Value == pcid).FirstOrDefault()?.Attribute("pctype")?.Value;

                    //DMD is pctype for the UX DMDs
                    if (currentType != null && currentType == "DMD")
                    {
                        ddlPreview.Items.Add(new ListItem("UX DMD Screen: " + pcid, "DMD_" + pcid));
                    }
                    else
                    {
                        ddlPreview.Items.Add(new ListItem("DMD Screen: " + pcid, "DD_" + pcid));
                    }
                }

                if (Utility.CurrentPreviewId.ToString() == pcid && Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.DDMD)
                {
                    ddlPreview.SelectedValue = "DD_" + Utility.CurrentPreviewId.ToString();
                    ddmdFound = true;
                }
                else if (Utility.CurrentPreviewId.ToString() == pcid && Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.DDMDUX)
                {
                    ddlPreview.SelectedValue = "DMD_" + Utility.CurrentPreviewId.ToString();
                    ddmdFound = true;
                }
            }

            if (Utility.DoesDDMDTemplatesXmlExist())
            {
                //clear out the selected id if it was not found...
                if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.DDMD && !ddmdFound)
                {
                    Utility.CurrentPreviewId = string.Empty;
                }
            }

            if (CurrentUser.HasAdvancedUXPreviewerAccess())
            {
                PrepareAdvancedPreviewerDrawer();
                uxPreviewerDrawer.Visible = true;
            }
            else
            {
                uxPreviewerDrawer.Visible = false;
            }

            Modules.DataBaseType dbType = Modules.GetDataBaseType(Utility.CompanyIdentifier);


            if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.KioskUX && dbType != Modules.DataBaseType.Deli)
            {
                UsageRow.Visible = true;
            }


            ShowPreview();

            if (CurrentMenuValues.IsPreviewMode)
            {
                pnlNotes.Visible = true;
                trNotes.Visible = true;
                BindNotes();
            }
            else
            {
                pnlNotes.Visible = false;
                trNotes.Visible = false;
            }

            LoadDevices();
        }

        private void AddDMDPreviewItemsIfNoXmlExists()
        {
            string ddmd = Utility.GetDDMDXml();
            XmlDocument ddmdXml = new XmlDocument();
            ddmdXml.LoadXml(ddmd);
            XmlNodeList ddmds = ddmdXml.DocumentElement.SelectNodes("/DISPLAYS/DISPLAY");
            bool ddmdFound = false;

            SortedList<string, string> sl = new SortedList<string, string>();
            foreach (XmlNode board in ddmds)
            {
                string pcid = ((XmlElement)board).GetAttribute("pcid");

                if (!sl.ContainsKey(pcid))
                {
                    sl.Add(pcid, pcid);
                }
            }

            foreach (string pcid in sl.Values)
            {
                ddlPreview.Items.Add(new ListItem("UX DMD Screen: Unassigned", "DMD_" + pcid));

                ddlPreview.SelectedValue = "DMD_" + Utility.CurrentPreviewId.ToString();
                ddmdFound = true;
            }

            if (Utility.DoesDDMDTemplatesXmlExist())
            {
                //clear out the selected id if it was not found...
                if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.DDMD && !ddmdFound)
                {
                    Utility.CurrentPreviewId = string.Empty;
                }
            }

            if (CurrentUser.HasAdvancedUXPreviewerAccess())
            {
                PrepareAdvancedPreviewerDrawer();
                uxPreviewerDrawer.Visible = true;
            }
            else
            {
                uxPreviewerDrawer.Visible = false;
            }

            Modules.DataBaseType dbType = Modules.GetDataBaseType(Utility.CompanyIdentifier);


            if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.KioskUX && dbType != Modules.DataBaseType.Deli)
            {
                UsageRow.Visible = true;
            }


            ShowPreview();

            if (CurrentMenuValues.IsPreviewMode)
            {
                pnlNotes.Visible = true;
                trNotes.Visible = true;
                BindNotes();
            }
            else
            {
                pnlNotes.Visible = false;
                trNotes.Visible = false;
            }

            LoadDevices();
        }
        private void AddPreviewItemIfKioskMenuTemplateExists(Locations currentLocation)
        {
            if (Utility.DoesTemplatesXmlExist())
            {
                string menuXml = Utility.GetMenuXml();
                if (menuXml != null && menuXml.Length > 0)
                {
                    if (!string.IsNullOrEmpty(Utility.GetMediaFile(string.Empty, "theme.xml")))
                    {
                        ddlPreview.Items.Add(new ListItem("Kiosk Menu", "KIOSK"));
                    }

                    if (!string.IsNullOrEmpty(Utility.GetMediaFile(string.Empty, "htmltheme.xml", false, !string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName))))
                    {
                        ddlPreview.Items.Add(new ListItem("UX - Kiosk", "KIOSKUX"));

                        bool mobileLocationEnabled = false;
                        JArray mobileLocations = Utility.MobileAppLocation;
                        if (mobileLocations != null && mobileLocations.Count > 0)
                        {
                            mobileLocationEnabled = (bool)mobileLocations[0]["Active"];
                        }
                        if (mobileLocationEnabled)
                        {
                            ddlPreview.Items.Add(new ListItem("Mobile App", "MOBILEAPP"));
                        }
                    }

                    if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.KioskUX)
                    {
                        ddlPreview.SelectedValue = "KIOSKUX";
                    }

                    if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.Kiosk)
                    {
                        ddlPreview.SelectedValue = "KIOSK";
                    }

                    if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.MobileApp)
                    {
                        ddlPreview.SelectedValue = "MOBILEAPP";
                    }
                }
            }
        }
        private void AddPreviewItemIfEOSTemplateExists()
        {
            if (Utility.DoesEOSTemplatesXmlExist())
            {
                ddlPreview.Items.Add(new ListItem("POS Menu", "EOS"));
                if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.EOS)
                {
                    ddlPreview.SelectedValue = "EOS";
                }
            }
        }
        private void GetDDLTimeHours()
        {
            for (int i = 0; i < 24; i++)
            {
                string postFix = " PM";
                if (i < 12)
                {
                    postFix = " AM";
                }

                string hour;
                if (i == 0)
                {
                    hour = "12";
                }
                else if (i <= 12)
                {
                    hour = i.ToString();
                }
                else
                {
                    hour = (i - 12).ToString();
                }

                ddlTime.Items.Add(new ListItem(hour + postFix, i.ToString()));
            }
        }

        private int GetResolutionHeight(ViewportResolution resolution)
        {
            switch (resolution)
            {
                case ViewportResolution.Res1080x1920:
                    return 1920;
                case ViewportResolution.Res1024x1820:
                    return 1820;
                case ViewportResolution.Res768x1280:
                    return 1280;
                case ViewportResolution.Res1920x1080:
                    return 1080;
                case ViewportResolution.Res1680x1050:
                    return 1050;
                case ViewportResolution.Res1280x800:
                    return 800;
                case ViewportResolution.Res1280x768:
                case ViewportResolution.Res1024x768:
                case ViewportResolution.Res1366x768:
                    return 768;
                case ViewportResolution.Res1280x720:
                    return 720;
                case ViewportResolution.Res800x600:
                    return 600;
            }

            return -1;
        }

        private int GetResolutionWidth(ViewportResolution resolution)
        {
            switch (resolution)
            {
                case ViewportResolution.Res1920x1080:
                    return 1920;
                case ViewportResolution.Res1680x1050:
                    return 1680;
                case ViewportResolution.Res1366x768:
                    return 1366;
                case ViewportResolution.Res1280x800:
                case ViewportResolution.Res1280x768:
                case ViewportResolution.Res1280x720:
                    return 1280;
                case ViewportResolution.Res1080x1920:
                    return 1080;
                case ViewportResolution.Res1024x1820:
                case ViewportResolution.Res1024x768:
                    return 1024;
                case ViewportResolution.Res768x1280:
                    return 768;
                case ViewportResolution.Res800x600:
                    return 800;
            }

            return -1;
        }

        public int GetViewportResolution()
        {
            //1.If UX DMD, Use Selected Resolution
            //2.If UX DMD, set the resolution with the vlaue set in DMD menu section, default value as 1280x720
            //3.Splash Resolution of Selected Device
            //4.Resolution of default Splash
            //5.Use Selected Resolution

            string systemXml = Utility.GetSystemXml(Utility.CurrentlyPreviewing);

            if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.DDMDUX)
            {
                if (!string.IsNullOrEmpty(Utility.CurrentSelectedResolutionId))
                {
                    return int.Parse(Utility.CurrentSelectedResolutionId);
                }
                var res = GetViewportResolutionForDDMDUX();
                Session["currentResolution"] = res.ToString();
                return res;
            }

            if (!string.IsNullOrEmpty(systemXml) && !(Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.MobileApp))
            {
                XmlDocument systemXmldoc = new XmlDocument();
                systemXmldoc.LoadXml(systemXml);

                NEXTEP.Gateway.Common.API.Configuration c = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, Utility.SelectedLocation);

                XmlDocument configXml = new XmlDocument();
                string config = c.GetConfiguration();
                if (!string.IsNullOrEmpty(config))
                {
                    configXml.LoadXml(config);
                    XmlElement deviceXml = (XmlElement)configXml.DocumentElement.SelectSingleNode($"./FILE[@name='kiosk.xml']/kiosks/kiosk[@pcid='{ Utility.CurrentPreviewDeviceId }']");

                    if (deviceXml != null)
                    {
                        if (!string.IsNullOrEmpty(Utility.CurrentPreviewDeviceId))
                        {
                            string pcType = deviceXml.GetAttribute("pctype");
                            XmlElement deviceSplash = (XmlElement)systemXmldoc.DocumentElement.SelectSingleNode($"./USERINTERFACE/SPLASH[@id='{pcType}']");
                            if (deviceSplash != null)
                            {
                                if (deviceSplash.HasAttribute("resolution"))
                                {
                                    int resolution = 0;
                                    if (int.TryParse(deviceSplash.Attributes["resolution"].Value, out resolution))
                                    {
                                        return resolution;
                                    }
                                }
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(Utility.CurrentSelectedResolutionId))
                    {
                        return int.Parse(Utility.CurrentSelectedResolutionId);
                    }
                    else
                    {
                        //use default splash
                        XmlElement defaultSplash = (XmlElement)systemXmldoc.DocumentElement.SelectSingleNode("./USERINTERFACE/SPLASH[@id='default']");
                        if (defaultSplash != null)
                        {
                            if (defaultSplash.HasAttribute("resolution"))
                            {
                                int resolution = 0;
                                if (int.TryParse(defaultSplash.Attributes["resolution"].Value, out resolution))
                                {
                                    return resolution;
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(Utility.CurrentSelectedResolutionId))
                    {
                        return int.Parse(Utility.CurrentSelectedResolutionId);
                    }
                }
            }
            if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.MobileApp)
            {
                if (!string.IsNullOrEmpty(Utility.CurrentSelectedResolutionId))
                {
                    return int.Parse(Utility.CurrentSelectedResolutionId);
                }
            }
            return (int)ViewportResolution.Res1366x768; //Default resolution when no SystemXML and no Device and No Overrides
        }

        private int GetViewportResolutionForDDMDUX()
        {
            //get layout name from display xml
            string currentDevicePcId = $"{HttpContext.Current.Session["CurrentPreviewDeviceId"]}";
            XmlDocument displayXml = new XmlDocument();
            displayXml.LoadXml($"{HttpContext.Current.Session["LoadedDDMDXml"]}");
            XmlNode currentDisplay = displayXml.DocumentElement.SelectSingleNode($"./DISPLAY[@pcid='{currentDevicePcId}']");

            string currentLayoutName = string.Empty;

            if (currentDisplay != null)
            {
                currentLayoutName = $"{currentDisplay.Attributes["layout"].Value}";
            }

            Common.API.Logger.Publish(Log.LogLevel.Informational, $"MenuPreviewer.ShowPreview() - Loading UX DMD Device: {currentDevicePcId} & Layout: {currentLayoutName}");

            //get layout resolution value from layout xml
            XmlDocument layoutXml = new XmlDocument();
            layoutXml.LoadXml($"{HttpContext.Current.Session["LoadedDDMDTemplatesXml"]}");
            XmlNode currentLayout = layoutXml.DocumentElement.SelectSingleNode($"./LAYOUT[@name='{currentLayoutName}']");
            XmlNode section = currentLayout?.FirstChild;

            Common.API.Logger.Publish(Log.LogLevel.Informational, $"MenuPreviewer.ShowPreview() - Loading UX DMD Device: {currentDevicePcId} & Section: {section?.OuterXml.ToString()}");

            string width = section?.Attributes["width"] != null ? section.Attributes["width"].Value : "";
            string height = section?.Attributes["height"] != null ? section.Attributes["height"].Value : "";
            if (width.Length > 0 && height.Length > 0)
            {
                string resolutionDescription = $"{width} x {height}";
                Common.API.Logger.Publish(Log.LogLevel.Informational, $"MenuPreviewer.ShowPreview() - Using Custom Resolution For UX DMD H{height} & W{width}");
                try
                {
                    ViewportResolution res = Enum.GetValues(typeof(ViewportResolution))
                        .Cast<ViewportResolution>()
                        .First(n => n.GetDescription() == resolutionDescription);

                    return (int)res;
                }
                catch (Exception ex)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "ResetPreviewerResolution", "SetPreviewerResolution(" + width + "," + height + ")", true);
                    //If exception, set 1280x720 as DMD layout default value
                    txtCustomWidth.Value = "1280";
                    txtCustomHeight.Value = "720";
                    return (int)ViewportResolution.Res1280x720;
                }
            }
            else
            {
                Common.API.Logger.Publish(Log.LogLevel.Informational, "MenuPreviewer.ShowPreview() - Using Default Resolution For UX DMD");
                //If not get DMD layout, set 1280x720 as default value
                return (int)ViewportResolution.Res1280x720;
            }
        }

        public bool ForceOffline
        {
            get
            {
                return (ViewState["forceoffline"] != null && ViewState["forceoffline"].ToString().ToLower() == "true");
            }
        }

		private void ShowPreview()
		{
  			currentMenu.Value = string.Empty;
			Common.API.Logger.Publish( Log.LogLevel.Informational, "MenuPreviewer.ShowPreview() - show preview for: " + ddlPreview.SelectedValue);
			switch (Utility.CurrentlyPreviewing)
			{
				case Utility.CurrentPreviewTypes.Kiosk:
					lblTitle.Text = string.Format("Previewing Kiosk Menu for {2}: {0}, Theme: {1}", Utility.LocationIdentifier, Utility.ThemeName, RevenueCenterLabeltext);
					break;
                case Utility.CurrentPreviewTypes.KioskUX:
                    if (!string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName))
                    {
                        lblTitle.Text = string.Format("Previewing Kiosk UX Menu for {2}: {0}, Theme: {1}, Product Theme: {3}", Utility.LocationIdentifier, Utility.ThemeName, RevenueCenterLabeltext, Utility.SelectedLocation.Theme.ProductThemeName);
                    }
                    else
                    {
                        lblTitle.Text = string.Format("Previewing Kiosk UX Menu for {2}: {0}, Theme: {1}", Utility.LocationIdentifier, Utility.ThemeName, RevenueCenterLabeltext);
                    }
                    break;
                case Utility.CurrentPreviewTypes.MenuBoard:
					lblTitle.Text = string.Format("Previewing Menu Board {2} for {3}: {0}, Theme: {1}", Utility.LocationIdentifier, Utility.ThemeName, Utility.CurrentPreviewId, RevenueCenterLabeltext);
					break;
				case Utility.CurrentPreviewTypes.DDMD:
					lblTitle.Text = string.Format("Previewing DMD {2} for {3}: {0}, Theme: {1}", Utility.LocationIdentifier, Utility.ThemeName, Utility.CurrentPreviewId, RevenueCenterLabeltext);
					break;
                case Utility.CurrentPreviewTypes.DDMDUX:
                    if (!string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName))
                    {
                        lblTitle.Text = string.Format("Previewing UX DMD {2} for {3}: {0}, Theme: {1}, Product Theme: {3}", Utility.LocationIdentifier, Utility.ThemeName, RevenueCenterLabeltext, Utility.SelectedLocation.Theme.ProductThemeName);
                    }
                    else
                    {
                        lblTitle.Text = string.Format("Previewing UX DMD {2} for {3}: {0}, Theme: {1}", Utility.LocationIdentifier, Utility.ThemeName, Utility.CurrentPreviewId, RevenueCenterLabeltext);
                    }
                    break;
                case Utility.CurrentPreviewTypes.EOS:
					lblTitle.Text = string.Format("Previewing POS Menu for {2}: {0}, Theme: {1}", Utility.LocationIdentifier, Utility.ThemeName, RevenueCenterLabeltext);
					break;
                case Utility.CurrentPreviewTypes.MobileApp:
                    if (!string.IsNullOrEmpty(Utility.SelectedLocation.Theme.ProductThemeName))
                    {
                        lblTitle.Text = string.Format("Previewing Mobile App Menu for {2}: {0}, Theme: {1}, Product Theme: {3}", Utility.LocationIdentifier, Utility.ThemeName, RevenueCenterLabeltext, Utility.SelectedLocation.Theme.ProductThemeName);
                    }
                    else
                    {
                        lblTitle.Text = string.Format("Previewing Mobile App Menu for {2}: {0}, Theme: {1}", Utility.LocationIdentifier, Utility.ThemeName, RevenueCenterLabeltext);
                    }
                    break;
                default:
					break;
			}

            // There are multiple panels on this page. Default all of them to not visible.
            pnlPreviewUX.Visible = false;
            pnlPreviewDMDUX.Visible = false;
            pnlPreview.Visible = false;
            pnlWPFPreview.Visible = false;

            if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.EOS)
			{
				pnlWPFPreview.Visible = true;
			}
            else
			{
                if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.KioskUX)
                {
                    pnlPreviewUX.Visible = true;
                }
                else if(Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.DDMDUX)
                {
                    pnlPreviewDMDUX.Visible = true;
                }
                else if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.MobileApp)
                {
                    pnlPreviewUX.Visible = true;
                }
                else
                {
                    pnlPreview.Visible = true;
                }
            }

		}

		protected void ddlPreview_Changed(object sender, EventArgs e)
		{
            System.Web.UI.WebControls.DropDownList list = (System.Web.UI.WebControls.DropDownList)sender;

            //For UX DMD Screen, currently  lots of cases, the seletedValue will be DMD_<pcid>,
            //so we need format the seletedValue as DMD here
            string currentValue = list.SelectedValue;
            if (!string.IsNullOrEmpty(currentValue) && currentValue.StartsWith("DMD"))
            {
                currentValue = "DMD";
            }

            // Whenever they change from one preview type to another, be sure to update the device dropdown
            // to only show for that type of device (e.g. switching from Kiosk to KioskUX).
            switch (currentValue)
            {
                case "DDMD":
                    Utility.CurrentlyPreviewing = Utility.CurrentPreviewTypes.DDMD;
                    break;
                case "DMD":
                    Utility.CurrentlyPreviewing = Utility.CurrentPreviewTypes.DDMDUX;
                    break;
                case "EOS":
                    Utility.CurrentlyPreviewing = Utility.CurrentPreviewTypes.EOS;
                    break;
                case "KIOSK":
                    Utility.CurrentlyPreviewing = Utility.CurrentPreviewTypes.Kiosk;
                    break;
                case "KIOSKUX":
                    Utility.CurrentlyPreviewing = Utility.CurrentPreviewTypes.KioskUX;
                    break;
                case "MENUBOARD":
                    Utility.CurrentlyPreviewing = Utility.CurrentPreviewTypes.MenuBoard;
                    break;
                case "MOBILEAPP":
                    Utility.CurrentlyPreviewing = Utility.CurrentPreviewTypes.MobileApp;
                    break;
                default:
                    break;

            }
            LoadDevices();
            Reload();

        }

        protected void ddlResolution_Changed(object sender, EventArgs e)
        {
            DropDownList list = (System.Web.UI.WebControls.DropDownList)sender;

            //skip set CurrentSelectedResolutionId trigger by other action.
            if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.DDMDUX)
            {
                var res = GetViewportResolutionForDDMDUX();
                var currentRes = Session["currentResolution"];
                if (string.IsNullOrEmpty(Utility.CurrentSelectedResolutionId))
                {
                    if (!res.ToString().Equals(list.SelectedValue) && currentRes.ToString() == res.ToString())
                    {
                        Utility.CurrentSelectedResolutionId = list.SelectedValue;
                    }
                }
                else
                {
                    Utility.CurrentSelectedResolutionId = list.SelectedValue;
                }
            }
            else
            {
                Utility.CurrentSelectedResolutionId = list.SelectedValue;
            }
        }

        protected void btnReload_Click(object sender, EventArgs e)
		{
            Common.Process.TempFileCleanUp.GetProcess().DeleteTempFilesForSession(Session.SessionID);
            Reload();
        }
        public void btnGenerateBarcode_Click(object sender, EventArgs e)
        {
            string barcodeData;
            if (ddlBarcodeType.SelectedValue == "39")
                barcodeData = $"*{barcodeDataHidden.Value}*";
            else
                barcodeData = barcodeDataHidden.Value;
            string barcodePrice = barcodePriceHidden.Value;
            string barcodeCalories = barcodeCaloriesHidden.Value;
            string barcodeItemList = barcodeItemsHidden.Value;

            Bitmap barcodeResult = GenerateBarcodeFromOrderData(ddlBarcodeType.SelectedValue, barcodeData);
            barcodeResult = AppendBarCodeInfo(barcodeResult, barcodePrice, barcodeCalories, barcodeItemList);

            byte[] barcodeBytes = { };
            using (MemoryStream ms = new MemoryStream())
            {
                barcodeResult.Save(ms, ImageFormat.Png);
                barcodeBytes = ms.ToArray();
            }

            string barcodeName = barcodeItemList;
            if (barcodeName.IndexOf("[]") > 0)
            {
                barcodeName = barcodeName.Substring(0, barcodeName.IndexOf("[]"));
            }

            if (barcodeName.IndexOf(" - ") > 0)
            {
                barcodeName = barcodeName.Substring(0, barcodeName.IndexOf(" - "));
            }

            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ContentType = "application/octet-stream"; //"text/html"; //"image/png";
            HttpContext.Current.Response.AddHeader("Content-Disposition", $"attachment;filename={barcodeName}.png");
            HttpContext.Current.Response.AddHeader("Content-Length", barcodeBytes.Length.ToString("F0"));
            HttpContext.Current.Response.BinaryWrite(barcodeBytes);
            HttpContext.Current.Response.End();
            barcodeDataHidden.Value = "";
        }

        private Bitmap GenerateBarcodeFromOrderData(string barcodeType, string barcodeData)
        {
            barcodeData = barcodeData.Replace(',', '/');
            switch (barcodeType)
            {
                case "39":
                    return GenerateCode39Barcode(barcodeData);
                default:
                    return GenerateQRCode(barcodeData, Color.White, Color.Black);
            }
        }

        private static Bitmap GenerateQRCode(string barcodeData, Color backColor, Color textColor)
        {

            MW6QRCode.Font QRCodeFontObj = new MW6QRCode.Font();
            int version = 2;
            int level = 3;
            int mask = 0;

            QRCodeFontObj.Encode(barcodeData, version, level, mask);
            var t = QRCodeFontObj.ToString();
            int RowCount = QRCodeFontObj.GetRows();

            // how many characters in one row?
            int ColCount = QRCodeFontObj.GetCols();

            //first, create a dummy bitmap just to get a graphics object
            using (Bitmap img = new Bitmap(1024, 1024))
            {
                img.SetResolution(180, 180);
                int finalheight = 0;
                int widest = 0;
                using (System.Drawing.Graphics targetGraphics = System.Drawing.Graphics.FromImage(img))
                {
                    targetGraphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                    targetGraphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

                    //paint the background
                    targetGraphics.Clear(backColor);

                    //create a brush for the text
                    using (Brush qrBrush = new SolidBrush(textColor))
                    {
                        using (Font qrFont = new Font("MW6 Matrix", System.Convert.ToInt16("24"), GraphicsUnit.Pixel))
                        {
                            for (int i = 0; i <= (RowCount - 1); i++)
                            {
                                string texttoDraw = QRCodeFontObj.GetRowStringAt(i);
                                SizeF textSize = targetGraphics.MeasureString(texttoDraw, qrFont);
                                if (textSize.Width > widest || widest == 0)
                                {
                                    widest = (int)textSize.Width;
                                }
                                // print one line using QRCode font
                                float xPosition = 10;
                                float yPosition = 10 + i * qrFont.GetHeight();
                                finalheight = (int)yPosition;
                                targetGraphics.DrawString(texttoDraw, qrFont, qrBrush, xPosition, yPosition);
                            }
                            targetGraphics.Save();
                        }
                    }
                }
                int targetsize = 350;
                //region on original bitmap that the barcode is found
                Rectangle qrRect = new Rectangle(10, 10, widest + 10, finalheight + 10);

                //create a white(default) bitmap that we will draw a centered barcode upon
                Bitmap Final = new Bitmap(512, 512);
                Final.SetResolution(180, 180);
                using (System.Drawing.Graphics finalGraphics = System.Drawing.Graphics.FromImage(Final))
                {
                    finalGraphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                    finalGraphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                    finalGraphics.Clear(backColor);
                    using (Bitmap clipImage = img.Clone(qrRect, System.Drawing.Imaging.PixelFormat.Format1bppIndexed))
                    {
                        //center and scale the barcode
                        int centerX = (Final.Width / 2) - (targetsize / 2);
                        int centerY = (Final.Height / 2) - (targetsize / 2);
                        finalGraphics.DrawImage(clipImage, new Rectangle(centerX, centerY, targetsize, targetsize));
                        finalGraphics.Save();
                    }
                }
                return Final;
            }
        }

        private static Bitmap GenerateCode39Barcode(string barcodeData)
        {
            string barcodeBase64 = string.Empty;
            Bitmap b = new Bitmap(1, 1);
            Graphics g = Graphics.FromImage(b);
            Font font = new Font("C39_70HN", 80);

            int width = (int)g.MeasureString(barcodeData, font).Width;
            int height = (int)g.MeasureString(barcodeData, font).Height;

            b = new Bitmap(width, height);
            g = Graphics.FromImage(b);

            g.Clear(Color.White);
            g.DrawString(barcodeData, font, Brushes.Black, new PointF(2, 2));

            return b;
        }

        private static Bitmap AppendBarCodeInfo(Bitmap barcodeImage, string barcodePrice, string barcodeCalories, string barcodeItemList)
        {
            Bitmap b = new Bitmap(1, 1);
            Graphics g = Graphics.FromImage(b);
            Font bFont = new Font("Arial", 12, FontStyle.Bold);
            Font nFont = new Font("Arial", 12, FontStyle.Regular);
            

            int priceHeight = 0;
            int caloriesHeight = 0;
            string[] itemListItems = new string[] { };
            int finalHeight = barcodeImage.Height;
            int finalWidth = barcodeImage.Width;

            string systemXml = Utility.GetSystemXml(Utility.CurrentlyPreviewing);
            if (!string.IsNullOrEmpty(systemXml))
            {
                XmlDocument systemXmldoc = new XmlDocument();
                systemXmldoc.LoadXml(systemXml);
                if (systemXmldoc.DocumentElement.GetAttribute("enhancedbarcodeorderprice") == "true" || systemXmldoc.DocumentElement.GetAttribute("enhancedbarcodeordercalories") == "true")
                {
                    // Check for itemsstats for above barcode
                    if (systemXmldoc.DocumentElement.GetAttribute("enhancedbarcodeorderprice") == "true")
                    {
                        // calulate price required height
                        priceHeight = (int)g.MeasureString(barcodePrice, bFont, barcodeImage.Width).Height;
                    }

                    if (systemXmldoc.DocumentElement.GetAttribute("enhancedbarcodeordercalories") == "true")
                    {
                        // calculate calories required height
                        caloriesHeight = (int)g.MeasureString(barcodeCalories, bFont, barcodeImage.Width).Height;
                    }

                    finalHeight += Math.Max(priceHeight, caloriesHeight);
                    
                }
                if (systemXmldoc.DocumentElement.GetAttribute("enhancedbarcodeorderitems") == "true")
                {
                    // Check for item list for bellow barcode
                    // go through each item line and write, calculating the height required
                    itemListItems = barcodeItemList.Split(new[] { "[]" }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string item in itemListItems)
                    {
                        finalHeight += (int)g.MeasureString(item, nFont, barcodeImage.Width).Height;
                    }
                }
            }

            // if no additional height calcluated, use original image
            if (finalHeight == barcodeImage.Height)
            {
                return barcodeImage;
            }

            // refresh and resize graphics for final output
            b = new Bitmap(finalWidth, finalHeight);
            g = Graphics.FromImage(b);
            PointF drawPoint = new PointF(0, 0);

            g.Clear(Color.White);
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            // draw price/calories
            if (priceHeight > 0)
            {
                // calulate price required height
                g.DrawString(barcodePrice, bFont, Brushes.Black, drawPoint);
            }

            if (caloriesHeight > 0)
            {
                var stringAlignment = new StringFormat();
                stringAlignment.Alignment = StringAlignment.Far;
                // calculate calories required height
                g.DrawString(barcodeCalories, bFont, Brushes.Black, new PointF(finalWidth, drawPoint.Y), stringAlignment);
            }

            drawPoint.Y += Math.Max(priceHeight, caloriesHeight);

            // draw barcode
            g.DrawImage(barcodeImage, new RectangleF(drawPoint, barcodeImage.Size));
            drawPoint.Y += barcodeImage.Height;

            // draw item list
            foreach (string item in itemListItems)
            {
                // look for bold modifier, if not found just print
                if (item.IndexOf("`!") == -1)
                {
                    g.DrawString(item, nFont, Brushes.Black, drawPoint);
                    SizeF stringSize = g.MeasureString(item, nFont, finalWidth);
                    drawPoint.Y += stringSize.Height;
                }
                else
                {
                    float drawnHeight = 0;
                    int stringStart = 0;
                    int stringEnd = 0;
                    while (stringStart < item.Length && stringEnd != -1)
                    {
                        Font usedFont;
                        if (item.Substring(stringStart, 2) == "`!")
                        {
                            usedFont = bFont;
                            stringStart += 2;
                            stringEnd = item.IndexOf(",", stringStart);
                            // offset by 1 to include the comma, writing comma separately causes space to appear between comma and last word from redrawing
                            if (stringEnd > -1)
                            {
                                stringEnd++;
                            }
                        }
                        else
                        {
                            usedFont = nFont;
                            stringEnd = item.IndexOf("`!", stringStart);
                        }

                        if (stringEnd == -1)
                            stringEnd = item.Length;

                        while (stringStart < stringEnd)
                        {
                            string writtenString = item.Substring(stringStart, stringEnd - stringStart);
                            SizeF writtenSize = g.MeasureString(writtenString, usedFont);

                            // while writing over the limit, try reducing it to fit
                            while (drawPoint.X + writtenSize.Width > finalWidth && writtenString.Length > 0)
                            {
                                int endIndex = writtenString.LastIndexOf(" ");

                                // if croppable, try to slim down the required text needed to write
                                if (endIndex > 0)
                                {
                                    writtenString = writtenString.Substring(0, endIndex);
                                    writtenSize = g.MeasureString(writtenString, usedFont);
                                }
                                // if last character is not splittable or no more text available, move to the next line
                                else
                                {
                                    writtenString = item.Substring(stringStart, stringEnd - stringStart);
                                    writtenSize = g.MeasureString(writtenString, usedFont);
                                    drawnHeight = writtenSize.Height;
                                    drawPoint.Y += writtenSize.Height;
                                    drawPoint.X = 0;
                                }
                            }

                            // write chunk
                            g.DrawString(writtenString, usedFont, Brushes.Black, drawPoint);
                            stringStart += writtenString.Length;
                            drawPoint.X += writtenSize.Width;
                        }
                    }
                    drawPoint.Y += drawnHeight;
                    drawPoint.X = 0;
                }
            }

            return b;
        }

        private void PopulatePopUps()
        {
            ddlAvailablePopups.Items.Clear();
            foreach (KeyValuePair<string, string> kvp in _availablePopUps.OrderBy(x => x.Value))
            {
                ddlAvailablePopups.Items.Add(new ListItem(kvp.Key, kvp.Value));
            }
        }

        private void PopulatePhases()
        {
            ddlPhases.Items.Clear();
            foreach (KeyValuePair<string, string> kvp in _phases.OrderBy(x => x.Value))
            {
                ddlPhases.Items.Add(new ListItem(kvp.Key, kvp.Value));
            }
        }

        /// <summary>
        /// Populate dropdownlist with the available customer displays
        /// </summary>
        private void PopulateCustomerDisplays()
        {
            ddlCustomerDisplays.Items.Clear();
            foreach (KeyValuePair<string, string> kvp in _customerDisplays.OrderBy(x => x.Value))
            {
                ddlCustomerDisplays.Items.Add(new ListItem(kvp.Key, kvp.Value));
            }
        }

        /// <summary>
        /// Populate the dropdownlist for the available splash videos or css files
        /// .webm or .css are allowed
        /// </summary>
        private void PopulateSplashWebms()
        {
            ddlSplashBg.Items.Clear();
            DataView dvImageList = Common.API.MediaManagement.GetMedia(Utility.SelectedCompany.CompanyId, Utility.SelectedLocation.Theme.ThemeName, "Other", "empty.swf");
            if (dvImageList != null)
            {
                foreach (DataRow dr in dvImageList.Table.Rows)
                {
                    string fileName = dr[0].ToString();
                    if (fileName == null)
                    {
                        continue;//next! 
                    }

                    if(fileName.ToLower().EndsWith("webm"))
                    { 
                        ddlSplashBg.Items.Add(fileName);
                    }
                    else if (fileName.ToLower().EndsWith(".css")) //css will also tell the splash to load a .js file if it exists
                    {
                        ddlSplashBg.Items.Add(fileName);
                    }
                }
            }
            if (ddlSplashBg.Items.Count == 0)
            {
                splashMovies.Visible = false;
            }
        }
        private void PrepareAdvancedPreviewerDrawer()
        {
            PopulatePopUps();
            PopulatePhases();
            PopulateCustomerDisplays();
            PopulateSplashWebms();
        }

		private void Reload()
		{
            UsageRow.Visible = false;
            try
			{
                Utility.SetDayAndTime(DateTime.Parse(dpDate.Value), ddlTime.SelectedIndex);
                Utility.CurrentPreviewId = string.Empty;

                bool showDevice = true;

				if (ddlPreview.SelectedValue == "KIOSK")
				{
					Utility.CurrentPreviewId = string.Empty;
					Utility.CurrentlyPreviewing = Utility.CurrentPreviewTypes.Kiosk;
				}
                else if (ddlPreview.SelectedValue == "KIOSKUX")
                {
                    UsageRow.Visible = true;
                    Utility.CurrentPreviewId = string.Empty;
                    Utility.CurrentlyPreviewing = Utility.CurrentPreviewTypes.KioskUX;
                }
                else if (ddlPreview.SelectedValue == "MOBILEAPP")
                {
                    Utility.CurrentPreviewId = string.Empty;
                    Utility.CurrentlyPreviewing = Utility.CurrentPreviewTypes.MobileApp;
                }
                else if (ddlPreview.SelectedValue == "EOS")
				{
					Utility.CurrentPreviewId = string.Empty;
					Utility.CurrentlyPreviewing = Utility.CurrentPreviewTypes.EOS;
				}
                else if(ddlPreview.SelectedValue.StartsWith("DMD_"))
                {
                    Utility.CurrentPreviewId = ddlPreview.SelectedValue.Substring(4);
                    Utility.CurrentlyPreviewing = Utility.CurrentPreviewTypes.DDMDUX;
                    showDevice = false;
                }
				else if (ddlPreview.SelectedValue.StartsWith("DD_"))
				{
					Utility.CurrentPreviewId = ddlPreview.SelectedValue.Substring(3);
					Utility.CurrentlyPreviewing = Utility.CurrentPreviewTypes.DDMD;
                    showDevice = false;
                }
				else
				{
					Utility.CurrentPreviewId = ddlPreview.SelectedValue.Substring(3);
					Utility.CurrentlyPreviewing = Utility.CurrentPreviewTypes.MenuBoard;
                    showDevice = false;
                }


                if (showDevice)
                {
                    Utility.CurrentPreviewDeviceId = ddlDevice.SelectedValue;
                    if (ddlDevice.Items.Count > 1)
                    {
                        ddlDevice.Visible = true;
                        lblDevice.Visible = true;
                    }
                }
                else
                {
                    ddlDevice.Visible = false;
                    lblDevice.Visible = false;
                    Utility.CurrentPreviewDeviceId = Utility.CurrentPreviewId;
                }

				ShowPreview();
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

		private void LoadDayPart()
		{
			try
			{
                dpDate.Value = Utility.Date.ToString("MM/dd/yyyy");
                ddlTime.SelectedIndex = (int)Utility.TimeOfDay;
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
            get
            {
                return Common.Enumerations.Permissions.MenuManagement_Access;
            }
        }

        protected override Common.Enumerations.Permissions[] AllPermissionForView
        {
            get
            {
                Common.Enumerations.Permissions[] perms = new Common.Enumerations.Permissions[3];
                perms[0] = Common.Enumerations.Permissions.MenuManagement_Access;
                perms[1] = Common.Enumerations.Permissions.MenuManagement_PriceManagement;
                perms[2] = Common.Enumerations.Permissions.Previews_Access;
                return perms;
            }
        }

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{

		}

		protected void lnkEnable_Click(object sender, ImageClickEventArgs e)
		{
			if ( ViewState["forceoffline"].ToString() == "true")
			{
				 ViewState["forceoffline"] = "false";
				 lnkEnable.ImageUrl = "~/Images/enable.png";
				 lnkEnable.ToolTip = "Click to take offline";
			}
			else
			{
				ViewState["forceoffline"] = "true";
				lnkEnable.ImageUrl = "~/Images/Disable.png";
				lnkEnable.ToolTip = "Click to take online";
			}

			Reload();
		}

        protected void scalePreviewerToggle_Click(object sender, ImageClickEventArgs e)
        {
            if (ViewState["disablescaling"].ToString() == "true")
            {
                ViewState["disablescaling"] = "false";
                scalePreviewerToggle.ImageUrl = "~/Images/enable.png";
                scalePreviewerToggle.ToolTip = "Click to disable scaling";
            }
            else
            {
                ViewState["disablescaling"] = "true";
                scalePreviewerToggle.ImageUrl = "~/Images/Disable.png";
                scalePreviewerToggle.ToolTip = "Click to enable scaling";
            }
        }

        protected void dgNotes_PreRender(object sender, EventArgs e)
		{

		}

		public void dgNoteMenu_TextChanged(Object sender, EventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			GridDataItem item = (GridDataItem)textBox.NamingContainer;

            XmlElement noteXml = GetNote(item.GetDataKeyValue("id").ToString());
			noteXml.SetAttribute("menuid", textBox.Text);
		}

		public void dgNoteText_TextChanged(Object sender, EventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			GridDataItem item = (GridDataItem)textBox.NamingContainer;
            XmlElement noteXml = GetNote(item.GetDataKeyValue("id").ToString());
			noteXml.SetAttribute("note", textBox.Text);
		}

		protected int NextID
		{
			get
			{
				if (ViewState["NextID"] == null)
				{
					ViewState["NextID"] = 0;
				}

				int next = int.Parse(ViewState["NextID"].ToString());
				next++;
				ViewState["NextID"] = next;
				return next;
			}
		}

		protected void btnAddNote_Click(object sender, EventArgs e)
		{
			try
			{
				string currentMenuId = string.Empty;
				if (currentMenu.Value.Length > 0)
				{
					currentMenuId = currentMenu.Value.Split('-')[0];
					currentMenuId = currentMenuId.Replace("Current Menu: ", string.Empty);
					currentMenuId = currentMenuId.Replace(" ", string.Empty);
				}
				
				//add a row to the the xml notes
				XmlDocument notesDoc = XMLNotes;
				XmlElement noteXml = notesDoc.CreateElement("NOTE");
				notesDoc.DocumentElement.AppendChild(noteXml);

				noteXml.SetAttribute("id", "N" + NextID.ToString());//get a random id value
				noteXml.SetAttribute("menuid", currentMenuId);
				noteXml.SetAttribute("note", string.Empty);

				//rebind to the notes
				BindNotes();
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}

		protected void btnSubmitNote_Click(object sender, EventArgs e)
		{
			try
			{
				Locations loc = Utility.SelectedLocation;
				
				//collect the notes and send as an email...
				XmlElement notesXml  = XMLNotes.DocumentElement;

				string subject = string.Format("Customer Review Notes For: {0}, {2}: {1}", Utility.CompanyIdentifier, Utility.LocationIdentifier, RevenueCenterLabeltext);

				XmlNodeList noteslist = notesXml.SelectNodes("./NOTE");
				System.Text.StringBuilder sb = new System.Text.StringBuilder();
				XmlElement noteXml;
				foreach (XmlNode note in noteslist)
				{
					noteXml = (XmlElement)note;
					sb.Append(string.Format(_notesRow, noteXml.GetAttribute("menuid"), noteXml.GetAttribute("note")));
				}

				string body = string.Format(_messageBody, loc.Company.Name,
														   loc.Name,
														   base.UserFullName + " (" + base.CurrentUser.UserName + ")",
														   sb.ToString());

				NEXTEP.Gateway.Common.Utilities.Email.SendEmail(Common.Utilities.Email.DefaultFromEmail, "services@nextepsystems.com", subject, body, CurrentUser.Email );

				pnlPreview.Visible = false;

                ClientScript.RegisterStartupScript(this.GetType(), "ClosePreview", "ClosePreview();", true);


                //clear out the notes...
                Session["MM_PreviewNotes"] = null;
				
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}

		private void BindNotes()
		{
			try
			{
				//bind notes xml to the grid...
				DataSet ds = new DataSet();
				System.IO.StringReader sr = new System.IO.StringReader(XMLNotes.OuterXml);
				ds.ReadXml(sr, XmlReadMode.Auto);
				dgNotes2.DataSource = ds;
				dgNotes2.DataBind();
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}

		private XmlElement GetNote(string id)
		{
			return (XmlElement)XMLNotes.DocumentElement.SelectSingleNode("./NOTE[@id = '" + id + "']");
		}

		private XmlDocument XMLNotes
		{
			get
			{
				XmlDocument notesDoc;

				if (Session["MM_PreviewNotes"] == null)
				{
					notesDoc = new XmlDocument();
					notesDoc.LoadXml("<NOTES><NOTE id='" + NextID + "' note='' menuid='' /></NOTES>");
					Session["MM_PreviewNotes"] = notesDoc;
				}
				else
				{
					notesDoc = (XmlDocument)Session["MM_PreviewNotes"];
				}

				return notesDoc;
			}
		}

		protected void dgNotes_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "RemoveNote")
			{
				XmlElement noteXml = GetNote(e.CommandArgument.ToString());
				if (noteXml != null)
				{
					noteXml.ParentNode.RemoveChild(noteXml);
				}
			}

			BindNotes();
		}

		protected void dgNotes2_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
		{
			if (e.CommandName == "RemoveNote")
			{
				XmlElement noteXml = GetNote(e.CommandArgument.ToString());
				if (noteXml != null)
				{
					noteXml.ParentNode.RemoveChild(noteXml);
				}
			}

			BindNotes();
		}

        private void LoadDevices()
        {
            NEXTEP.Common.Enumerations.KioskType kioskType = NEXTEP.Common.Enumerations.KioskType.Kiosk;
            switch(Utility.CurrentlyPreviewing)
            {
                case Utility.CurrentPreviewTypes.DDMD:
                    kioskType = NEXTEP.Common.Enumerations.KioskType.DDMD;
                    break;
                case Utility.CurrentPreviewTypes.DDMDUX:
                    kioskType = NEXTEP.Common.Enumerations.KioskType.DMD;
                    break;
                case Utility.CurrentPreviewTypes.EOS:
                    kioskType = NEXTEP.Common.Enumerations.KioskType.EOS;
                    break;
                case Utility.CurrentPreviewTypes.Kiosk:
                    kioskType = NEXTEP.Common.Enumerations.KioskType.Local;
                    break;
                case Utility.CurrentPreviewTypes.KioskUX:
                    kioskType = NEXTEP.Common.Enumerations.KioskType.Kiosk;
                    break;
                case Utility.CurrentPreviewTypes.MenuBoard:
                    kioskType = NEXTEP.Common.Enumerations.KioskType.MenuBoard;
                    break;
                case Utility.CurrentPreviewTypes.MobileApp:
                    kioskType = NEXTEP.Common.Enumerations.KioskType.MobileApp;
                    break;
            }
            ddlDevice.Items.Clear();
            ddlDevice.Items.Add(string.Empty);

            ddlResolution.Items.Clear();
            ddlResolution.Items.Add(new ListItem(string.Empty, string.Empty));

            //add actual devices to the list based on the preview mode
            Common.API.Configuration.PopulateDeviceListForLocation(ddlDevice, CurrentLocation, kioskType);
            ddlDevice.SelectedIndex = 0;

            if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.MobileApp)
            {
                ddlResolution.Items.Clear();
                ddlResolutionMobileApp.Items.Clear();
                Common.API.Configuration.PopulateAvailableResolutions(ddlResolution, true);
                Common.API.Configuration.PopulateAvailableResolutions(ddlResolutionMobileApp, true);
                Utility.CurrentSelectedResolutionId = "0";
                ddlResolution.SelectedIndex = 0;
                ddlResolutionMobileApp.SelectedIndex = 0;
            }
            else if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.DDMDUX) 
            {
                Common.API.Configuration.PopulateAvailableResolutions(ddlResolution);
                Utility.CurrentSelectedResolutionId = "";
            }
            else
            {
                Common.API.Configuration.PopulateAvailableResolutions(ddlResolution);
                Utility.CurrentSelectedResolutionId = "";
                ddlResolution.SelectedIndex = 0;
            }

            if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.MobileApp)
            {
                ddlResolution.Visible = false;
                ddlDevice.Visible = false;
                lblDevice.Visible = true;
                lblDevice.Text = "Mobile Device";
                ddlResolutionMobileApp.Visible = true;
            }
            else
            {
                if (ddlDevice.Items.Count == 1)
                {
                    ddlResolution.Visible = true;
                    ddlDevice.Visible = false;
                    lblDevice.Visible = true;
                    lblDevice.Text = "Use a Screen Resolution: ";
                }
                else
                {
                    ddlResolution.Visible = false;
                    ddlDevice.Visible = true;
                    lblDevice.Text = "Use as Device: ";
                }
            }
        }

        protected void btnResetTheme_Click(object sender, EventArgs e)
        {
            Common.Process.TempFileCleanUp.GetProcess().DeleteAllTempFiles();
            Reload();
        }

        [WebMethod(true)]
        public static string GetOrderUsageTimeData()
        {
            return Utility.OrderUsageTimeData;
        }

        [WebMethod(true)]
        public static string GetOrderUsageContext()
        {
            return Utility.OrderUsageContext;
        }

        [WebMethod(true)]
        public static string GetOrderUsageButtonUsage()
        {
            return Utility.OrderUsageButtonUsage;
        }

        [WebMethod(true)]
        public static string GetProductTheme()
        {
            return Utility.SelectedLocation.Theme.ProductThemeName;
        }
    }
}
