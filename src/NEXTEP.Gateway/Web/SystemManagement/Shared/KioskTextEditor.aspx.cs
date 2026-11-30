using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using System.Xml;
using Telerik.Web.UI;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Web.SystemManagement.Shared
{
    public partial class KioskTextEditor : BasePage
    {
        private XmlDocument _metaDataXML; //the meta control file
        private Dictionary<string, Common.Licensing.PublishSoftwareUpdate.FileTransferStream> _languageList; //Dictionary of languages to files for each language
        private Dictionary<string, string> _languageDisclaimerList;
        private XmlNodeList _sectionList; //list of section nodes from meta control file
        private static string basetextforpcid = "BASE";
        private Dictionary<string, XmlDocument> _kioskTextXML; //map of languages to theme level files
        private DataTable _sectionsTable;   //local copy of 1st level parent table
        private Dictionary<string, DataTable> _detailTables; //local copy of 2nd level detail table mapped to the "section" key used in the heirarchy
        private Dictionary<string, DataTable> _detailInitial; //copy of initial detail tables used to generate a delta
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!CurrentUser.IsNEXTEPUser)
                {
                    if (CurrentUser.GetRights(Common.Enumerations.Permissions.MySystem_SystemTextEditor) == Common.Enumerations.PermissionRights.ReadOnly)
                    {
                        btnSave.Visible = false;
                        btnRevert.Visible = false;
                    }
                }

                bool needsrefresh = false;
                if (Session["lastusedtext"] != null)
                {
                    if (raddropdownlist_pcid.Text.ToLower().Trim() != Session["lastusedtext"].ToString().ToLower().Trim() && !(raddropdownlist_pcid.Text.ToLower().Trim() == basetextforpcid.ToLower() && Session["lastusedtext"].ToString().ToLower().Trim().Length == 0))
                    {
                        needsrefresh = true;
                    }
                }
                //We don't want to just keep re-loading everything
                if (!IsPostBack || needsrefresh)
                {
                    if (IsPostBack)
                    {
                        loadsessiondata();
                        SaveChanges();
                    }
                    Session["lastusedtext"] = raddropdownlist_pcid.Text.ToLower().Trim();

                    if (raddropdownlist_pcid.Items.Count == 0)//first time in, load the pcid's
                    {
                        try
                        {
                            Common.API.Configuration configKiosk = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, CurrentLocation);
                            XmlDocument tmProfile = configKiosk.Get();

                            raddropdownlist_pcid.Items.Add(basetextforpcid);

                            foreach (XmlElement kioskelem in tmProfile.DocumentElement.SelectNodes($"./FILE[@name='kiosk.xml']/kiosks/kiosk[./location[@id='{CurrentLocation.LocationIdentifier}']]"))
                            {
                                string id = kioskelem.GetAttribute("pcid").ToUpper();
                                if (raddropdownlist_pcid.Items.FindItemByText(id) == null)
                                {
                                    raddropdownlist_pcid.Items.Add(id);
                                }
                            }
                            raddropdownlist_pcid.SelectedIndex = 0;
                            Session["lastusedtext"] = basetextforpcid.ToLower();
                        }
                        catch (Exception ex)
                        {
                            Logger.Publish(ex);
                        }
                    }



                    //pull the doc from any previous edits
                    NEXTEP.Gateway.Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.KioskTextXML, CurrentLocation);
                    XmlDocument configsDoc = config.Get();
                    string pcidtofind = raddropdownlist_pcid.Text.ToLower().Trim();
                    if (pcidtofind == basetextforpcid.ToLower()) pcidtofind = "";
                    //do we have a metadata file? We need one
                    _metaDataXML = new XmlDocument();
                    _metaDataXML.Load(Server.MapPath("~/Web/SystemManagement/Shared/kiosktext-metadata.xml"));
                    if (_metaDataXML != null)
                    {
                        System.Text.Encoding encoding = System.Text.Encoding.UTF8;
                        AppendOriginPrefixFields();
                        Common.Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse update = new Common.Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse();
                        _languageList = new Dictionary<string, Common.Licensing.PublishSoftwareUpdate.FileTransferStream>();
                        _languageDisclaimerList = new Dictionary<string, string>();
                        XmlNodeList languageNodes = _metaDataXML.GetElementsByTagName("language");// get the languages
                        foreach (XmlElement languageNode in languageNodes) 
                        {
                            //for each language try to download the theme level text, add it to the dictionary
                            _languageList.Add(languageNode.GetAttribute("name"), update.DownloadFile(this.CurrentCompany.CompanyIdentifier, this.CurrentLocation.Theme.ThemeName, Common.Licensing.PublishSoftwareUpdate.FileType.Media, languageNode.GetAttribute("name").ToLower() == "english" ? "Text" : ("Text/" + languageNode.GetAttribute("name")), "KioskText.xml"));

                            //Get the disclaimer file contents

                            string alcohol = String.Empty;
                            FileTransferStream alcoholFile = update.DownloadFile(this.CurrentCompany.CompanyIdentifier, this.CurrentLocation.Theme.ThemeName, Common.Licensing.PublishSoftwareUpdate.FileType.Media, languageNode.GetAttribute("name").ToLower() == "english" ? "Text" : ("Text/" + languageNode.GetAttribute("name")), "alcohol disclaimer.txt");
                            if(alcoholFile == null)
                            {
                                alcohol = String.Empty;
                            }
                            else
                            {
                                if (encoding != null)
                                {
                                    alcohol = encoding?.GetString(alcoholFile.fileData)?.Replace("~", "\n");
                                }
                            }

                            string employee = String.Empty;
                            FileTransferStream employeeFile = update.DownloadFile(this.CurrentCompany.CompanyIdentifier, this.CurrentLocation.Theme.ThemeName, Common.Licensing.PublishSoftwareUpdate.FileType.Media, languageNode.GetAttribute("name").ToLower() == "english" ? "Text" : ("Text/" + languageNode.GetAttribute("name")), "employee disclaimer.txt");
                            if(employeeFile == null)
                            {
                                employee = String.Empty;
                            }
                            else
                            {
                                if (encoding != null)
                                {
                                    employee = encoding?.GetString(employeeFile.fileData)?.Replace("~", "\n");
                                }
                            }


                            _languageDisclaimerList.Add(languageNode.GetAttribute("name") + "alcohol", alcohol);
                            _languageDisclaimerList.Add(languageNode.GetAttribute("name") + "employee", employee);
                            
                        }

                        //what sections do we have?
                        _sectionList = _metaDataXML.GetElementsByTagName("section");

                        //We're actually doing this for at least one language right?
                        if (_languageList.Values.Count != 0)
                        {
                            //let's actually parse the files we downloaded into an XMLDoc
                            _kioskTextXML = new Dictionary<string, XmlDocument>();
                        
                            foreach (string languageName in _languageList.Keys)
                            {
                                if (_languageList[languageName] != null)
                                {
                                    
                                    string tempKioskText = encoding.GetString(_languageList[languageName].fileData);
                                    int index = tempKioskText.IndexOf('<');
                                    if (index != 0)
                                    {
                                        tempKioskText = tempKioskText.Substring(index);
                                    }
                                    XmlDocument tempDoc = new XmlDocument();
                                    tempDoc.LoadXml(tempKioskText);

                                    //shoved the disclaimer raw data into the xml doc...
                                    XmlElement disXml = tempDoc.CreateElement("DISCLAIMER");
                                    tempDoc.DocumentElement.AppendChild(disXml);

                                    string alcohol = _languageDisclaimerList[languageName + "alcohol"];
                                    if (String.IsNullOrWhiteSpace(alcohol))
                                    {
                                        alcohol = String.Empty;
                                    }

                                    string employee = _languageDisclaimerList[languageName + "employee"];

                                    if (String.IsNullOrWhiteSpace(employee))
                                    {
                                        employee = String.Empty;
                                    }

                                    disXml.SetAttribute("alcohol", alcohol);
                                    disXml.SetAttribute("employee", employee);

                                    _kioskTextXML.Add(languageName, tempDoc);
                                }
                            }

                            //time to build out the Data table for the first level, create it's structure
                            _sectionsTable = new DataTable();
                            _sectionsTable.Columns.Add("section", typeof(string));
                            _sectionsTable.Columns.Add("path", typeof(string));

                            //initialize the dictionary of 2nd level tables
                            _detailTables = new Dictionary<string, DataTable>();
                            _detailInitial = new Dictionary<string, DataTable>();

                            //parse the location level XML out into a node list
                            XmlNodeList configList = configsDoc.GetElementsByTagName("KIOSKTEXT");
                            Dictionary<string, XmlElement> configValues = new Dictionary<string, XmlElement>();

                            //if we're not resetting the location level changes, load them into a dictionary
                            if (Session["_ignoreThemeChanges"] == null || (bool)Session["_ignoreThemeChanges"] == false)
                            {
                                foreach (XmlElement node in configList)
                                {
                                    string language = node.GetAttribute("language").ToLower();
                                    string pcid = node.GetAttribute("pcid").ToLower();
                                    if (pcid != null && pcid.Length > 0)
                                    {
                                        language += "_" + pcid;
                                    }
                                    foreach (XmlElement childNode in node)
                                    {
                                        //key format example is english_backbutton
                                        configValues.Add(language + "_" + childNode.Name.ToLower(), childNode);
                                    }
                                }
                            }

                            //building the rows for the first level table
                            foreach (XmlElement sectionName in _sectionList)
                            {
                                //create the row
                                DataRow tempRow = _sectionsTable.NewRow();
                                tempRow.SetField("section", sectionName.GetAttribute("name"));
                                tempRow.SetField("path", sectionName.GetAttribute("path"));
                                _sectionsTable.Rows.Add(tempRow);
                                //create it's child table
                                _detailTables.Add(sectionName.GetAttribute("name"), new DataTable());
                                _detailInitial.Add(sectionName.GetAttribute("name"), new DataTable());

                                //access it's child table
                                DataTable tempTable = _detailTables[sectionName.GetAttribute("name")];
                                DataTable deltaTempTable = _detailInitial[sectionName.GetAttribute("name")];
                                //build the child table's columns
                                tempTable.Columns.Add("name", typeof(string));
                                deltaTempTable.Columns.Add("name", typeof(string));
                                Dictionary<string, XmlNodeList> detailNodeList = new Dictionary<string, XmlNodeList>();

                                foreach (String languageName in _languageList.Keys)
                                {
                                    tempTable.Columns.Add(languageName.ToLower(), typeof(string));
                                    deltaTempTable.Columns.Add(languageName.ToLower(), typeof(string));
                                    if (_languageList[languageName] != null)
                                    {
                                        detailNodeList.Add(languageName, _kioskTextXML[languageName].GetElementsByTagName(sectionName.GetAttribute("path")));
                                    }
                                }
                                tempTable.Columns.Add("attribute", typeof(string));
                                tempTable.Columns.Add("descriptionText", typeof(string));
                                deltaTempTable.Columns.Add("attribute", typeof(string));
                                deltaTempTable.Columns.Add("descriptionText", typeof(string));
                                //we need primary keys and this was the only way to add them for reasons I didn't really understand
                                DataColumn[] keys = new DataColumn[1];
                                keys[0] = tempTable.Columns["name"];
                                tempTable.PrimaryKey = keys;

                                DataColumn[] dkeys = new DataColumn[1];
                                dkeys[0] = deltaTempTable.Columns["name"];
                                deltaTempTable.PrimaryKey = dkeys;

                                //time to add the rows to the child table
                                foreach (XmlElement value in sectionName.ChildNodes)
                                {
                                    if (value.Name == "value")
                                    {
                                        DataRow valueTempRow = tempTable.NewRow();
                                        DataRow valueDeltaTempRow = deltaTempTable.NewRow();
                                        valueTempRow.SetField("name", value.GetAttribute("name"));
                                        valueDeltaTempRow.SetField("name", value.GetAttribute("name"));
                                        //start with an empty string, load the theme level text, if location level text exists, override it, do this once per language
                                        foreach (string languageName in _languageList.Keys)
                                        {
                                            string text = string.Empty;
                                            string deltaText = string.Empty;
                                            //it exists in the theme
                                            if (_languageList[languageName] != null)
                                            {
                                                //get the theme level text
                                                foreach (XmlElement node in detailNodeList[languageName])
                                                {
                                                    text = node.GetAttribute(value.GetAttribute("attribute"));
                                                    deltaText = node.GetAttribute(value.GetAttribute("attribute"));
                                                }
                                                //check to see if there is a pcid override
                                                if (configValues.ContainsKey(languageName.ToLower() + "_" + pcidtofind + "_" + sectionName.GetAttribute("path").ToLower()))
                                                {
                                                    //found a pcid override!!
                                                    string locationText = configValues[languageName.ToLower() + "_" + pcidtofind + "_" + sectionName.GetAttribute("path").ToLower()].GetAttribute(value.GetAttribute("attribute"));
                                                    if (locationText.Length != 0)
                                                    {
                                                        text = locationText;
                                                    }
                                                }
                                                else
                                                {
                                                    //location level text
                                                    if (configValues.ContainsKey(languageName.ToLower() + "_" + sectionName.GetAttribute("path").ToLower()))
                                                    {
                                                        string locationText = configValues[languageName.ToLower() + "_" + sectionName.GetAttribute("path").ToLower()].GetAttribute(value.GetAttribute("attribute"));
                                                        if (locationText.Length != 0)
                                                        {
                                                            text = locationText;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        Logger.Publish(Log.LogLevel.Informational, "ConfigValues does not contain key: " + languageName.ToLower() + "_" + sectionName.GetAttribute("path").ToLower());
                                                    }
                                                }
                                            }
                                            //we got nothing, go wtih a default value
                                            if (text.Length == 0)
                                            {
                                                text = value.GetAttribute("default");
                                            }
                                            if (deltaText.Length == 0)
                                            {
                                                deltaText = value.GetAttribute("default");
                                            }
                                            //set it
                                            valueTempRow.SetField(languageName.ToLower(), text);
                                            valueDeltaTempRow.SetField(languageName.ToLower(), deltaText);
                                        }
                                        //get the attribute so it's easier to build the xml on publish
                                        valueTempRow.SetField("attribute", value.GetAttribute("attribute"));
                                        valueDeltaTempRow.SetField("attribute", value.GetAttribute("attribute"));
                                        //description text
                                        valueTempRow.SetField("descriptionText", value.GetAttribute("description"));
                                        valueDeltaTempRow.SetField("descriptionText", value.GetAttribute("description"));
                                        //add this row to the table
                                        tempTable.Rows.Add(valueTempRow);
                                        deltaTempTable.Rows.Add(valueDeltaTempRow);
                                    }
                                    //update the table in the dictionary to reflect the changes
                                    _detailTables[sectionName.GetAttribute("name")] = tempTable;
                                    _detailInitial[sectionName.GetAttribute("name")] = deltaTempTable;
                                }
                            }

                            Session["_detailInitial"] = _detailInitial;

                            //set the session variables
                            Session["_metaDataXML"] = _metaDataXML;
                            Session["_languageList"] = _languageList;
                            Session["_sectionList"] = _sectionList;
                            Session["_kioskTextXML"] = _kioskTextXML;
                            Session["_sectionsTable"] = _sectionsTable;
                            Session["_detailTables"] = _detailTables;
                            //session variable manipulation for resetting to theme level text
                            if (Session["_ignoreThemeChanges"] != null && (bool)Session["_ignoreThemeChanges"] == true)
                            {
                                //force a save to purge the table of our previous changes
                                btnSave_Click(null, null);
                                Session["_ignoreThemeChanges"] = false;
                            }
                        }
                    }
                    grdLayout.Rebind();
                }
                loadsessiondata();


            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }
        private void loadsessiondata()
        {
            _metaDataXML = (XmlDocument)Session["_metaDataXML"];
            _languageList = (Dictionary<string, Common.Licensing.PublishSoftwareUpdate.FileTransferStream>)Session["_languageList"];
            _sectionList = (XmlNodeList)Session["_sectionList"];
            _kioskTextXML = (Dictionary<string, XmlDocument>)Session["_kioskTextXML"];
            _sectionsTable = (DataTable)Session["_sectionsTable"];
            _detailTables = (Dictionary<string, DataTable>)Session["_detailTables"];
            _detailInitial = (Dictionary<string, DataTable>)Session["_detailInitial"];

        }
        private void AppendOriginPrefixFields()
        {
            try
            {
                XmlElement metaDataXmlOMSElement = (XmlElement)_metaDataXML.DocumentElement.SelectSingleNode("//section[@name='OMS']");

                //Add Web element, because online ordering doesn't have a PCID
                XmlElement webValueElement = _metaDataXML.CreateElement("value");
                webValueElement.SetAttribute("name", "WEB Origin");
                webValueElement.SetAttribute("attribute", "prefix-web");
                webValueElement.SetAttribute("default", string.Empty);
                webValueElement.SetAttribute("editcontrol", "TextBox");
                webValueElement.SetAttribute("description", "WEB Origin Text");
                metaDataXmlOMSElement.AppendChild(webValueElement);

            Gateway.Common.API.Configuration kioskXml = new Gateway.Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DeviceXml, base.CurrentLocation);
            XmlDocument kioskXmlDoc = new XmlDocument();
            kioskXmlDoc.LoadXml(kioskXml.GetConfiguration());
            foreach (DataRow pcidRow in kioskXml.GetClientPCIDs().Rows)
            {
                string pcid = pcidRow["pcid"].ToString();
                XmlElement KioskNode = (XmlElement)kioskXmlDoc.DocumentElement.SelectSingleNode("//kiosk[@pcid='" + pcid + "']");
                string pctype = KioskNode.GetAttribute("pctype").ToLower();
                if (pctype == "local" || pctype == "eos" || pctype == "kiosk")//|| pctype == "web")
                {
                    //<value name="pcid origin text" attribute="prefix-pcid" default="pcid" editcontrol="TextBox" />
                    XmlElement newValueElement = _metaDataXML.CreateElement("value");
                    newValueElement.SetAttribute("name", pcid + " Origin");
                    newValueElement.SetAttribute("attribute", "prefix-" + pcid.ToLower());
                    newValueElement.SetAttribute("default", string.Empty);
                    newValueElement.SetAttribute("editcontrol", "TextBox");
                    newValueElement.SetAttribute("description", pcid + " Origin Text");
                    metaDataXmlOMSElement.AppendChild(newValueElement);
                }
            }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void grdLayouts_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                //point the grid at our sections table
                grdLayout.DataSource = _sectionsTable;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        //default stuff needed for the page

        #region BasePage Methods Implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get 
            {
                if (CurrentUser.IsNEXTEPUser)
                {
                    return Common.Enumerations.Permissions.SystemManagement_Access;
                }
                else
                {
                    return Common.Enumerations.Permissions.MySystem_SystemTextEditor;
                }
            }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
        }

        #endregion BasePage Methods Implementation

        //end default stuff

        protected void grdLayout_DetailTableDataBind(object sender, GridDetailTableDataBindEventArgs e)
        {
            bool hasLanguageEnable = false;
            try
            {
                //our detail table needs data, but doesn't really tell us much about itself
                foreach (string languageName in _languageList.Keys)
                {
                    bool isActive = false;
                    //hide/show the language columns where appropriate
                    if (_languageList[languageName] != null)
                    {
                        //Show language only when it is active,
                        NEXTEP.Gateway.Common.API.Configuration config = new Common.API.Configuration(ConfigurationFileType.SystemXml, CurrentLocation);
                        XmlDocument configsDoc = config.Get();
                        XmlElement oRoot = configsDoc.DocumentElement;
                        XmlNodeList oList = oRoot.SelectNodes("/SYSTEM/LANGUAGE");

                        foreach (XmlNode oNode in oList)
                        {
                            string name = oNode.Attributes["name"].Value;
                            string active = oNode.Attributes["active"].Value;
                            if (languageName == name)
                            {
                                isActive = active == "false" ? false : true;
                                if (isActive) 
                                {
                                    hasLanguageEnable = true;
                                }
                                break;
                            }
                        }

                        e.DetailTableView.Columns.FindByDataField(languageName.ToLower()).Visible = isActive;                    
                    }
                    else
                    {
                        e.DetailTableView.Columns.FindByDataField(languageName.ToLower()).Visible = false;
                    }
                }

                //Check if no language is enabled, we should set english as default to show
                if (!hasLanguageEnable) 
                {
                    e.DetailTableView.Columns.FindByDataField("english").Visible = true;
                }

                //our table only tells us what "section" it belongs to... which is why we built out the dictionary
                GridDataItem dataItem = e.DetailTableView.ParentItem as GridDataItem;
                string key = (string)dataItem.GetDataKeyValue("section");
                if (key == null)
                {
                    //table doesn't know what section it belongs to, give it one
                    key = getfirstkey();
                }

                //so we have the section, use it as a key to the dictionary to tell the table what to display
                e.DetailTableView.DataSource = _detailTables[key];                
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private string getfirstkey()
        {
            foreach (string k in _detailTables.Keys)
                return k;
            return "";
        }

        protected void Language_TextChanged(object sender, EventArgs e)
        {
            try
            {
                //we need to update everything in _detailTables
                TextBox tb = sender as TextBox;
                //get the language name
                string fieldName = tb.ID.Substring(0, tb.ID.Length - 4);
                GridDataItem row = (GridDataItem)tb.NamingContainer;
                //get the name of the row so we can find it when we brute force _detailTables
                string name = row["name"].Text;

                //brute force until we find a row that contains the key
                foreach (DataTable table in _detailTables.Values)
                {
                    if (table.Rows.Contains(name))
                    {
                        //update the value
                        table.Rows.Find(name).SetField(fieldName, tb.Text);
                    }
                }
                //make sure the session var stays in sync
                Session["_detailTables"] = _detailTables;

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (SaveChanges())
            {
                if (Session["_ignoreThemeChanges"] == null || (bool)Session["_ignoreThemeChanges"] == false)
                    if(Request.QueryString["mySystem"] == "true")
                        Response.Redirect("~/Web/mySystem/Default.aspx");
                    else
                        Response.Redirect("~/Web/SystemManagement/Menu.aspx");
            }
        }
        private bool SaveChanges()
        {
            try
            {
                XmlDocument newKioskText = new XmlDocument();
                //put a wrapper element tag around the various language versions, we're sending them as a batch
                XmlElement rootElement = newKioskText.CreateElement("KIOSKTEXTCHANGES");
                string pcidtofind = Session["lastusedtext"].ToString().ToLower().Trim();
                if (pcidtofind.ToLower() == basetextforpcid.ToLower()) pcidtofind = "";
                newKioskText.AppendChild(rootElement);
                //make each language version
                //make a foreach of each of the location overrides...
                
                foreach (string languageName in _languageList.Keys)
                {
                    if (_languageList[languageName] != null)
                    {
                        //get the original kiosktext.xml is tied to the theme for the selected language. 
                        //overrides will always be written if the theme's kiosk.xml does not have a value present
                        XmlDocument themeKioskText = _kioskTextXML[languageName];

                        XmlElement languageRootElement = newKioskText.CreateElement("KIOSKTEXT");

                        languageRootElement.SetAttribute("language", languageName.ToLower());
                        if (pcidtofind.Length > 0)
                        {
                            languageRootElement.SetAttribute("pcid", pcidtofind.ToLower());
                        }
                        rootElement.AppendChild(languageRootElement);
                        //foreach section
                        foreach (DataRow section in _sectionsTable.Rows)
                        {
                            string key = section["section"].ToString();
                            //create an attribute for each row, this is why we have the attribute column
                            XmlElement tempElement = newKioskText.CreateElement(section["path"].ToString());
                            XmlElement themeKioskTextElement = (XmlElement)themeKioskText.DocumentElement.SelectSingleNode("./" + section["path"].ToString());

                            foreach (DataRow row in _detailTables[key].Rows)
                            {
                                foreach (DataRow initialRow in _detailInitial[key].Rows)
                                {
                                    
                                    if (row["attribute"] == initialRow["attribute"])
                                    {
                                        string attributeValue = (string)row[languageName.ToLower()].ToString().Replace("\r\n", "~").Replace("\n", "~").Replace("\r", "~");
                                        string attributeName = row["attribute"].ToString();

                                        //only write it if it's changed OR if it doesn't exist in the theme
                                        bool differentFromTheme = false;
                                        if (themeKioskTextElement == null)
                                        {
                                            differentFromTheme = true;
                                        }
                                        else if(attributeValue != themeKioskTextElement.GetAttribute(attributeName))
                                        {
                                            differentFromTheme = true;
                                        }

                                        if (differentFromTheme || row[languageName.ToLower()].ToString() != initialRow[languageName.ToLower()].ToString())
                                        {
                                            tempElement.SetAttribute((string)row["attribute"], attributeValue);
                                        }
                                        break;
                                    }
                                }
                            }
                            languageRootElement.AppendChild(tempElement);
                        }
                    }
                }
                NEXTEP.Gateway.Common.API.Configuration config_get = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.KioskTextXML, CurrentLocation);
                XmlDocument configsDoc = config_get.Get();
                XmlNodeList configList_original = configsDoc.GetElementsByTagName("KIOSKTEXT");
                XmlNodeList configList_new = newKioskText.GetElementsByTagName("KIOSKTEXT");
                foreach (XmlElement originalnode in configList_original)
                {
                    if (originalnode.GetAttribute("pcid").ToLower() != pcidtofind)
                    {
                        //necessary for crossing XmlDocument contexts
                        XmlNode importNode = newKioskText.ImportNode(originalnode, true);
                        rootElement.AppendChild(importNode);
                    }
                }
                Dictionary<string, XmlElement> configValues = new Dictionary<string, XmlElement>();

                //save it to the table
                NEXTEP.Gateway.Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.KioskTextXML, CurrentLocation);
                config.Update(newKioskText, "Saving Kiosk Text");
                //if this isn't a forced save as apart of a reset, return to the main menu
                Session["_detailInitial"] = _detailInitial;

                //set the session variables
                Session["_metaDataXML"] = _metaDataXML;
                Session["_languageList"] = _languageList;
                Session["_sectionList"] = _sectionList;
                Session["_kioskTextXML"] = _kioskTextXML;
                Session["_sectionsTable"] = _sectionsTable;
                Session["_detailTables"] = _detailTables;
                return true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return false;
        }

        protected void btnRevert_Click(object sender, EventArgs e)
        {
            //force a reload from disc and eventually a save by setting this session var and refreshing the page
            Session["_ignoreThemeChanges"] = true;
            if(Request.QueryString["mySystem"] == "true")
                Response.Redirect("~/Web/mySystem/Default.aspx");
            else
                Response.Redirect("~/Web/SystemManagement/Shared/KioskTextEditor.aspx");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if(Request.QueryString["mySystem"] == "true")
                Response.Redirect("~/Web/mySystem/Default.aspx");
            else
                Response.Redirect("~/Web/SystemManagement/Menu.aspx");
        }

        protected void grdLayout_ItemDataBound(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item is GridDataItem)
                {

                    GridDataItem item = (GridDataItem)e.Item;
                    GridDataItem parentItem = (GridDataItem)(item.OwnerTableView.ParentItem);
                    string section = "";

                    if (parentItem?.GetDataKeyValue("section") != null)
                    {
                     section = (string)parentItem.GetDataKeyValue("section");
                    }

                    if (section == "Disclaimers")
                    {
                        item.Height = 150;

                        TextBox englishTextBox = item?.FindControl("englishText") as TextBox;
                        if (englishTextBox != null)
                        {
                            UpdateTextBox(englishTextBox);
                        }

                        TextBox frenchTextBox = item?.FindControl("frenchText") as TextBox;
                        if (frenchTextBox != null)
                        {
                            UpdateTextBox(frenchTextBox);
                        }

                        TextBox spanishTextBox = item?.FindControl("spanishText") as TextBox;
                        if (spanishTextBox != null)
                        {
                            UpdateTextBox(spanishTextBox);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private void UpdateTextBox (TextBox txtBox)
        {
            txtBox.Height = 150;
            txtBox.TextMode = TextBoxMode.MultiLine;
        }
    }
}