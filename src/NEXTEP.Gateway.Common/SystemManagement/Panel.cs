/// Copyright © 2006 NEXTEP SYSTEMS.  All rights reserved.
using System;
using System.Xml;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Linq;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Common.SystemManagement
{
    /// <summary>
    /// The main purpose of this class is to be the owner of all the default value instances within any of the BasePanel-derived classes (not sure!)
    /// </summary>
    public class Panel
    {
        private string _id;
        private XmlNode _configurationFile;
        private string _elementPath;
        private List<BaseSetting> _values;
        private JObject _jsonSetValues;
        private JObject _jsonDefaultValues;
        private XmlNode _panelSettingNode;

        public Panel(XmlNode panelNode, XmlNode settingsFile)
        {
            _jsonDefaultValues = new JObject();
            _jsonSetValues = new JObject();
            _configurationFile = settingsFile;
            _values = new List<BaseSetting>();

            this.Id = panelNode.Attributes["id"].InnerText;
            this.ElementPath = panelNode.Attributes["elementpath"].InnerText;

            string fileId = panelNode.Attributes["fileid"].InnerText;

            bool searchforService = false;

            if (panelNode.Attributes["elementpath2"] != null)
            {
                string epath2 = panelNode.Attributes["elementpath2"].InnerText;

                if (settingsFile.SelectSingleNode(this.ElementPath) == null)
                {
                    if (settingsFile.SelectSingleNode(epath2) != null)
                    {
                        this.ElementPath = epath2;
                    }
                }
            }

            if (panelNode.Attributes["elementpath3"] != null)
            {
                string epath3 = panelNode.Attributes["elementpath3"].InnerText;

                if (settingsFile.SelectSingleNode(this.ElementPath) == null)
                {
                    if (settingsFile.SelectSingleNode(epath3) == null)
                    {
                        searchforService = true;
                    }
                    else
                    {
                        this.ElementPath = epath3;
                    }
                }
            }

            if (panelNode.Attributes["elementpath4"] != null && searchforService)
            {
                string epath4 = panelNode.Attributes["elementpath4"].Value;

                if (settingsFile.SelectSingleNode(this.ElementPath) == null)
                {
                    if (settingsFile.SelectSingleNode(epath4) == null)
                    {
                        throw new Exception("The Panel path cannot be found! " + epath4);
                    }
                    else
                    {
                        this.ElementPath = epath4;
                    }
                }
            }


            _panelSettingNode = panelNode;

            AddBlankElements();

            //_jsonSetValues.Add(new JProperty("noDefualts", true));

            foreach (XmlNode elem in panelNode.SelectNodes("setting"))
            {
                switch (elem.Attributes["type"].Value)
                {
                    case "num":
                    case "txt":
                        try
                        {
                            _values.Add(new TxtSetting(elem, this, ref _jsonSetValues, ref _jsonDefaultValues));
                        }
                        catch (Exception ex)
                        {
                            Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error in Setting: {0}\n Target Site: {1}", elem.Attributes["id"].Value, ex.TargetSite.Name));
                            Log.Logger.Publish(ex);
                            throw;
                        }
                        break;
                    case "bool":
                        try
                        {
                            _values.Add(new BoolSetting(elem, this, ref _jsonSetValues, ref _jsonDefaultValues));
                        }
                        catch (Exception ex)
                        {
                            Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error in Setting: {0}\n Target Site: {1}", elem.Attributes["id"].Value, ex.TargetSite.Name));
                            Log.Logger.Publish(ex);
                            throw;
                        }
                        break;
                    case "multivalue":
                        try
                        {
                            _values.Add(new MultiValueSetting(elem, this, ref _jsonSetValues, ref _jsonDefaultValues));
                        }
                        catch (Exception ex)
                        {
                            Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error processing Xml Element [{0}]: Error with Setting: {1}\n Target Site: {2}", elem.OuterXml, elem.Attributes["id"].Value, ex.TargetSite.Name));
                            Log.Logger.Publish(ex);
                            throw;
                        }
                        break;
                }
            }
        }

        /// <summary>
        /// Save the non-nextep hardware flags.
        /// </summary>
        public void SaveJsonValues_HasNonNextepHardware(string companyId, JObject jvalues, string username)
        {
            try
            {
                NEXTEP.Gateway.Common.API.LocationDevicesEdit devices = new NEXTEP.Gateway.Common.API.LocationDevicesEdit(username);

                // Foreach of the clients at that location...
                for (var index = 0; index < jvalues["clients"].Count(); index++)
                {
                    // Get the location id for the device from the default location.
                    string defaultLocationIdentifier = ((string)jvalues["clients"][index]["data"]["clientdefaultlocation"]).ToLower();

                    // Get the PCID for the device.
                    string pcid = ((string)jvalues["clients"][index]["data"]["pcid"]).ToLower();

                    // Get whether or not it has non-nextep hardware.
                    string jsval = "false";
                    if (jvalues["clients"][index]["data"]["hasnonnextephardware"] != null)
                    {
                        jsval = ((string)jvalues["clients"][index]["data"]["hasnonnextephardware"]).ToLower();
                    }
                    Guid locationGuid;
                    string locationId = Locations.GetLocation(companyId, defaultLocationIdentifier).LocationId;
                    if (Guid.TryParse(locationId, out locationGuid))
                    {
                        bool jsvalBool;
                        if (bool.TryParse(jsval, out jsvalBool))
                        {
                            NEXTEP.Gateway.Common.API.LocationDevice locationDevice = new NEXTEP.Gateway.Common.API.LocationDevice(locationGuid, pcid);
                            if (jsvalBool)
                            {
                                locationDevice.HasNonNextepHardware = true;
                            }
                            else
                            {
                                locationDevice.HasNonNextepHardware = false;
                            }

                            devices.Add(locationDevice);
                        }
                    }
                }

                // Actually perform the save.
                bool result = devices.Save();
                if (!result)
                {
                    throw new Exception("Database error saving whether devices have non-nextep hardware or not.");
                }
            }
            catch (Exception ex)
            {
                // Re-throw the exception with more info.
                throw new Exception("ERROR saving bit flags for non-nextep hardware or not on the clients panel.", ex);
            }
        }

        /// <summary>
        /// Save specific notes for location devices.
        /// </summary>
        /// <param name="jvalues"></param>
        public void SaveJsonValues_LocationDeviceNotes(string companyId, JObject jvalues, string username)
        {
            try
            {
                NEXTEP.Gateway.Common.API.LocationDeviceNotesEdit notes = new NEXTEP.Gateway.Common.API.LocationDeviceNotesEdit(username);

                // Foreach of the clients at that location...
                for (var index = 0; index < jvalues["clients"].Count(); index++)
                {
                    // Get the location id for the device from the default location.
                    string defaultLocationIdentifier = ((string)jvalues["clients"][index]["data"]["clientdefaultlocation"]).ToLower();

                    // Get the PCID for the device.
                    string pcid = ((string)jvalues["clients"][index]["data"]["pcid"]).ToLower();

                    // Get the note text.
                    string jsval = ((string)jvalues["clients"][index]["data"]["newnote"]); //(string)jvalues["hasnonnextephardware"];

                    if (!String.IsNullOrWhiteSpace(jsval))
                    {
                        // Get the location.
                        string locationId = Locations.GetLocation(companyId, defaultLocationIdentifier).LocationId;
                        Guid locationGuid;
                        if (Guid.TryParse(locationId, out locationGuid))
                        {
                            NEXTEP.Gateway.Common.API.LocationDeviceNote note = new NEXTEP.Gateway.Common.API.LocationDeviceNote();
                            note.LocationId = locationGuid;
                            note.PcId = pcid;
                            note.NoteText = jsval;
                            notes.Add(note);
                        }
                    }
                }
                bool result = notes.Save();
                if (!result)
                {
                    throw new Exception("Database error saving notes for location devices.");
                }

            }
            catch (Exception ex)
            {
                // Re-throw the exception with more info.
                throw new Exception("ERROR saving notes for location devices on the clients panel.", ex);
            }
        }


        public void SaveJsonValues(JObject jvalues)
        {
            AddBlankElements();

            foreach (BaseSetting bsetting in _values)
            {
                switch (bsetting.Type)
                {
                    case "num":
                    case "txt":
                    case "bool":
                        string jsval = (string)jvalues[bsetting.ID];
                        if (jsval != null)
                        {
                            bsetting.SaveJValues(jsval);
                        }
                        break;
                    case "multivalue":
                        JArray javal = (JArray)jvalues[bsetting.ID];
                        if (javal != null)
                        {
                            bsetting.SaveJValues(javal);
                        }
                        break;
                }
            }
        }


        private void AddBlankElements()
        {
            foreach (XmlElement elem in _panelSettingNode.SelectNodes("blankelement"))
            {
                XmlElement panelRoot = (XmlElement)ConfigurationFile.SelectSingleNode(ElementPath);

                string blankpath = string.Empty;
                if (string.IsNullOrEmpty(elem.GetAttribute("elementpath")))
                {
                    blankpath = string.Concat(elem.GetAttribute("elementname"));
                }
                else
                {
                    blankpath = string.Concat(elem.GetAttribute("elementpath"), "/", elem.GetAttribute("elementname"));
                }

                XmlNode blanknode = panelRoot.SelectSingleNode(blankpath);

                if (blanknode == null)
                {
                    XmlElement newNode = ConfigurationFile.OwnerDocument.CreateElement(elem.GetAttribute("elementname"));

                    if (string.IsNullOrEmpty(elem.GetAttribute("elementpath")))
                    {
                        panelRoot.AppendChild(newNode);
                    }
                    else
                    {
                        if (panelRoot.SelectSingleNode(elem.GetAttribute("elementpath")) == null)
                        {
                            XmlElement currentElement = panelRoot;
                            foreach (string pelem in elem.GetAttribute("elementpath").Split('/'))
                            {
                                if (currentElement.SelectSingleNode(pelem) == null)
                                {
                                    XmlElement tempElement = currentElement.OwnerDocument.CreateElement(pelem);
                                    currentElement.AppendChild(tempElement);
                                    currentElement = tempElement;
                                }
                                else
                                {
                                    currentElement = (XmlElement)currentElement.SelectSingleNode(pelem);
                                }
                            }

                            currentElement.AppendChild(newNode);
                        }
                        else
                        {
                            panelRoot.SelectSingleNode(elem.GetAttribute("elementpath")).AppendChild(newNode);
                        }
                    }
                }

            }
        }

        /// <summary>
        /// Gets or sets the panel id.
        /// </summary>
        public string Id
        {
            get { return _id; }
            set { _id = value; }
        }


        /// <summary>
        /// Gets or sets the configuration file to persisit the data with.
        /// </summary>
		public XmlNode ConfigurationFile
        {
            get { return _configurationFile; }
            set { _configurationFile = value; }
        }

        /// <summary>
        /// Gets or sest the path of the root element for the data that this panel handles.
        /// </summary>
        public string ElementPath
        {
            get { return _elementPath; }
            set { _elementPath = value; }
        }

        /// <summary>
        /// Gets or sets the reference to the collection of base values handled by this panel.
        /// </summary>
        public List<BaseSetting> Settings
        {
            get { return _values; }
            set { _values = value; }
        }

        public JObject getDefaultJson()
        {
            return _jsonDefaultValues;
        }

        public JObject getSetJson()
        {
            return _jsonSetValues;
        }

    }
}
