using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public static class SplashMenu
    {
        public static string GetResolutionOfSplash(string selectedSplash, string loadedSystemXmlSession)
        {
            XDocument loadedSystemXml = XDocument.Parse(loadedSystemXmlSession);

            var resolution = loadedSystemXml?.Root?
                .Elements("USERINTERFACE")?
                .Elements("SPLASH")?
                .Where(x => x.Attribute("id").Value == selectedSplash)
                .Attributes("resolution")?
                .FirstOrDefault()?.Value;

            return resolution;
        }

        public static List<string> GetLayoutsUsingResolution(string resolution, string loadedDDMDTemplatesSession)
        {
            var layoutsUsingResolution = new List<string>();
            if (!string.IsNullOrEmpty(resolution) && !string.IsNullOrEmpty(loadedDDMDTemplatesSession))
            {
                XDocument loadedDDMDTemplatesXml = XDocument.Parse(loadedDDMDTemplatesSession);

                var layouts = loadedDDMDTemplatesXml?.Root?
                    .Elements("LAYOUT")?
                    .Where(x => x.Attribute("splash")?.Value?.ToLower() == "true").ToList();

                var viewportResolutionValue = new ViewportResolution();
                if (Enum.TryParse(resolution, out viewportResolutionValue))
                {
                    layoutsUsingResolution = GetLayouts(viewportResolutionValue, layouts);
                }
            }
            return layoutsUsingResolution;
        }

        public static DataTable GetSplashesThatHaveKioskAssigned(Common.API.Configuration config)
        {
            const string kioskElementName = "kiosk";
            const string splashIdElementName = "splashid";
            DataTable dt = new DataTable("PCIds");
            dt.Columns.Add(splashIdElementName, Type.GetType("System.String"));

            // the list of devices that have been configured are in the FILE element for kiosks.xml
            // <PROFILE><FILE name="kiosk.xml"><kiosks><kiosk></kiosk></kiosks></FILE></PROFILE>
            List<XAttribute> distinctSplashIds = config?.GetXDocument()?.Root?.Elements("FILE").Where(f => f.Attribute("name").Value == "kiosk.xml").FirstOrDefault()
                                        .Element("kiosks")
                                        .Elements(kioskElementName)
                                        .Where(k => k.Attribute("pctype").Value.ToLower() == kioskElementName)
                                        .Attributes(splashIdElementName).Distinct().ToList();

            distinctSplashIds?.ForEach(splashId =>
            {
                dt.Rows.Add(splashId.Value);
            });

            return dt;
        }

        private static List<string> GetLayouts(ViewportResolution resolution, List<XElement> splashLayouts)
        {
            var allowedLayouts = new List<string>();
            var resolutionValue = ViewportResolutionTranslator.Translate(resolution);

            foreach (var splashLayout in splashLayouts)
            {
                var layoutName = splashLayout.Attribute("name")?.Value;
                if (!string.IsNullOrEmpty(layoutName))
                {
                    // First, check if the supportedresolution attribute exists on the LAYOUT node
                    // If it does, then we parse the comma separated value to get a list of the valid resolution ids
                    var supportedResolution = splashLayout.Attribute("supportedresolution")?.Value;
                    if (!string.IsNullOrEmpty(supportedResolution))
                    {
                        if (supportedResolution.Split(',').Contains(resolution.ToString()))
                        {
                            allowedLayouts.Add(layoutName);
                        }
                    }
                    else
                    {
                        //The supportedresolution attribute does not exist. Look at the SECTION nodes. If any of the sections
                        //have width and height that matches the selected resolution, the splash is supported.
                        var sectionFoundMatchingResolution = splashLayout?.Elements("SECTION").Any(section =>
                            section?.Attribute("width")?.Value == resolutionValue.Item1.ToString()
                         && section?.Attribute("height")?.Value == resolutionValue.Item2.ToString());

                        if (sectionFoundMatchingResolution.HasValue && sectionFoundMatchingResolution.Value)
                        {
                            allowedLayouts.Add(layoutName);
                        }
                    }
                }
            }

            return allowedLayouts;
        }

        public static string GetAssignedKioskDescription(List<string> kiosksAssignedToSplash)
        {
            var kioskAssignmentDescription = string.Join(", ", kiosksAssignedToSplash);

            return kioskAssignmentDescription.Length < 200 ? kioskAssignmentDescription : kioskAssignmentDescription.Substring(0, 200) + "...";
        }

        public static List<string> GetKiosksAssignedToSplash(Common.API.Configuration config, string splashId)
        {
            var kiosks = new List<string>();

            const string kioskElementName = "kiosk";

            // the list of devices that have been configured are in the FILE element for kiosks.xml
            // <PROFILE><FILE name="kiosk.xml"><kiosks><kiosk></kiosk></kiosks></FILE></PROFILE>
            List<XAttribute> kiosksUsingSplashId = config?.GetXDocument()?
                .Root?
                .Elements("FILE").Where(f => f.Attribute("name").Value == "kiosk.xml").FirstOrDefault()
                .Element("kiosks")
                .Elements(kioskElementName)
                .Where(k => k.Attribute("pctype").Value.ToLower() == kioskElementName && k.Attribute("splashid").Value == splashId)
                .Attributes("pcid").ToList();

            kiosksUsingSplashId?.ForEach(kioskUsingSplashId =>
            {
                kiosks.Add(kioskUsingSplashId.Value);
            });

            kiosks.Sort();

            return kiosks;
        }

        public static bool ShouldAllowEditPlaylist(string displays, string name)
        {
            var displaysXml = XDocument.Parse(displays);
            var playlistCount = displaysXml
                .Elements("DISPLAYS")
                .Elements("DISPLAY").Where(x => x.Attribute("name").Value == name && x.Attribute("splashid") != null)
                .Elements("SECTION").Where(x => x.Attribute("type").Value.ToLower() == "playlist" || x.Attribute("type").Value == string.Empty).Count();
                
            return playlistCount == 1;
        }
    }
}