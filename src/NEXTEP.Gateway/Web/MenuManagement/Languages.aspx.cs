using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Xml;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate;
using NEXTEP.Gateway.Web.MenuManagement.Language;
using System.Collections.Generic;
using NEXTEP.Gateway.OrderProcess.Item;
using System.Data;
using System.Web;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class Languages : BasePage
    {
        protected LanguageSettings _importedLanguageSettings = new LanguageSettings();
        protected LanguageSettings _exportLanguageSettings = new LanguageSettings();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();

                if (status.IsLocked)
                {
                    NEXTEP.Gateway.Common.API.Locking menuLock = NEXTEP.Gateway.Common.API.Locking.GetLockByLocationId(LocationId);

                    if (menuLock != null)
                    {
                        if (menuLock.LockedByUser != new Guid(UserId)
                            && DateTime.Now > menuLock.LockedDate)
                        {
                            string message = String.Format(Resources.NotificationMessages.Location_NA_MenuLockedWaiting, menuLock.lockedByUserName);

                            AddNotificationMsg(Resources.NotificationMessages.Location_NA_Title, message, status.IsLocked);

                            pnlLanguage.Visible = false;
                        }
                    }
                    else
                    {
                        AddNotificationError(Resources.ErrorMessages.Locking_FailedToGetLock);
                    }
                }
            }
        }

        protected void btnImport_Click(object sender, EventArgs e)
        {
            ImportClicked();
        }


        protected void btnExport_Click(object sender, EventArgs e)
        {
            ExportClicked();
        }

        private XmlDocument LoadItemText()
        {
            NEXTEP.Gateway.Common.API.MenuManagement itemText = new Common.API.MenuManagement(CurrentCompany, LocationId, Common.API.MenuManagement.MenuManagementSource.Saved);
            XmlDocument itemsXml = new XmlDocument();
            itemsXml.LoadXml(itemText.ItemsXml);
            return itemsXml;
        }

        private XmlDocument LoadMenuText()
        {
            NEXTEP.Gateway.Common.API.MenuManagement menuText = new Common.API.MenuManagement(CurrentCompany, LocationId, Common.API.MenuManagement.MenuManagementSource.Saved);
            XmlDocument menusXml = new XmlDocument();
            menusXml.LoadXml(menuText.MenusXml);
            return menusXml;
        }

        private XmlDocument LoadKioskText()
        {
            XmlDocument kioskDoc = new XmlDocument();

            string kioskTextxml = Preview.Utility.GetMediaFile("Text", "kiosktext.xml");


            if (kioskTextxml.Length > 0)
            {
                kioskDoc.LoadXml(kioskTextxml);

                XmlElement fileText;
                XmlNodeList fileList = kioskDoc.DocumentElement.SelectNodes("./FILE");
                foreach (XmlNode fileNode in fileList)
                {
                    string fileName = ((XmlElement)fileNode).GetAttribute("filename");
                    string fileContents = Preview.Utility.GetMediaFile("Text", fileName);

                    if (fileContents != null)
                    {
                        fileText = kioskDoc.CreateElement("FILETEXT");
                        fileText.InnerText = fileContents;
                        fileNode.AppendChild(fileText);
                    }
                }
            }
            return kioskDoc;
        }

        private List<string> GetLanguageKioskText()
        {

            Common.API.Locations location = Common.API.Locations.GetLocation(LocationId);

            List<string> languages = new List<string>();
            
            string systemXml = new NEXTEP.Gateway.Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.SystemXml, location).GetConfiguration();

            XmlDocument systemXmldoc = new XmlDocument();
            systemXmldoc.LoadXml(systemXml);

            XmlNodeList languageNodes = systemXmldoc.DocumentElement.SelectNodes("LANGUAGE");
            foreach (XmlNode languageNode in languageNodes)
            {
                languages.Add(languageNode.Attributes["name"].Value);
            }

            return languages;  
        }


        private XmlDocument LoadLangsKioskText(XmlDocument langsKioskDoc, string language)
        {
            if (String.IsNullOrEmpty(language))
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Non-English Kiosk Text does not exist when doing export for languages.");
            }
            else
            {
                string langKioskTextXml = Preview.Utility.GetMediaFile("Text\\" + language, "kiosktext.xml");

                if (langKioskTextXml.Length > 0)
                {
                    langsKioskDoc.LoadXml(langKioskTextXml);

                    XmlElement fileText;
                    XmlNodeList fileList = langsKioskDoc.DocumentElement.SelectNodes("./FILE");
                    foreach (XmlNode fileNode in fileList)
                    {
                        string fileName = ((XmlElement)fileNode).GetAttribute("filename");
                        string fileContents = Preview.Utility.GetMediaFile("Text", fileName);

                        if (fileContents != null)
                        {
                            fileText = langsKioskDoc.CreateElement("FILETEXT");
                            fileText.InnerText = fileContents;
                            fileNode.AppendChild(fileText);
                        }
                    }
                }
            }
            return langsKioskDoc;
        }



        private void ExtractMenuText(XmlDocument menusXml, LanguageSettings languageSettings)
        {
            if (menusXml != null)
            {
                XmlNodeList menuHeaders = menusXml.DocumentElement.SelectNodes(string.Format("./MENU"));
                foreach (XmlNode menu in menuHeaders)
                {
                    languageSettings.AddFromNode(menu, "./HEADER", "headertext");
                }
            }
        }

        private void ExtractMenuDescriptionText(XmlDocument menusXml, LanguageSettings languageSettings)
        {
            if (menusXml != null)
            {
                XmlNodeList menuDescriptions = menusXml.DocumentElement.SelectNodes(string.Format("./MENU"));
                foreach (XmlNode menu in menuDescriptions)
                {
                    languageSettings.AddFromNode(menu, "./MENUDESCRIPTION", "menudescriptiontext");
                }
            }
        }

        private void ExtractMenuButtons(XmlDocument menusXml, LanguageSettings languageSettings)
        {
            XmlNodeList menubuttons = menusXml.DocumentElement.SelectNodes(string.Format("./MENU/MENUITEM/MENUBUTTON"));
            foreach (XmlNode menubutton in menubuttons)
            {
                languageSettings.AddFromNode(menubutton, "./BUTTONTEXT", "buttontext");
            }
        }

        private void ExtractItemText(XmlDocument itemsXml, LanguageSettings languageSettings)
        {
            if (itemsXml != null)
            {
                XmlNodeList itemNodes = itemsXml.DocumentElement.SelectNodes(string.Format("//ITEM/TEXT"));
                foreach (XmlNode text in itemNodes)
                {
                    languageSettings.AddFromNode(text, "./BUTTONTEXT", "buttontext");
                }
            }
        }

        private void ExtractItemDescriptions(XmlDocument itemsXml, LanguageSettings languageSettings)
        {
            if (itemsXml != null)
            {
                XmlNodeList itemNodes = itemsXml.DocumentElement.SelectNodes(string.Format("//ITEM/TEXT"));
                foreach (XmlNode text in itemNodes)
                {
                    languageSettings.AddFromNode(text, "./DESCRIPTION", "descriptiontext");
                }
            }
        }     

        private void ExtractKioskText(XmlDocument kioskTextXml)
        {
            if (kioskTextXml == null)
            {
                return;
            }

            foreach (XmlNode textXml in kioskTextXml.DocumentElement.ChildNodes)
            {
                if (textXml is XmlElement)
                {
                    foreach (XmlAttribute attr in textXml.Attributes)
                    {
                        if (!string.IsNullOrEmpty(attr.InnerText))
                        {
                            _exportLanguageSettings.Add(attr.Name, "english", attr.InnerText);
                        }
                    }
                }
            }
        }

        private void ExtractLangsKioskText(XmlDocument langsKioskTextXml, string languageId)
        {
            if (langsKioskTextXml.DocumentElement == null)
            {
                return;
            }

            foreach (XmlNode textXml in langsKioskTextXml.DocumentElement.ChildNodes)
            {
                if (textXml is XmlElement)
                {
                    foreach (XmlAttribute attr in textXml.Attributes)
                    {
                        if (!string.IsNullOrEmpty(attr.InnerText))
                        {
                            _exportLanguageSettings.Add(attr.Name, languageId, attr.InnerText);
                        }
                    }
                }
            }
        }

        public XmlDocument UpdateItems(XmlDocument itemsXml, LanguageGrid languageGrid)
        {
            if (itemsXml == null)
            {
                return itemsXml;
            }
            if (!languageGrid.IsMinimimumSize)
            {
                return itemsXml;
            }

            bool isItemDescription;

            string languageId, englishValue, escapedEnglishValue, otherValue;
            for (int row = 1; row < languageGrid.RowCount; row++)
            {
                isItemDescription = false;
                englishValue = languageGrid.GetEnglishValue(row);
                escapedEnglishValue = englishValue.Replace("'", "&#39;");
                XmlNodeList itemNodes = itemsXml.SelectNodes($"//ITEM[TEXT/BUTTONTEXT[normalize-space(@buttontext)='{escapedEnglishValue}']]");
                if(itemNodes.Count == 0)
                {
                    itemNodes = itemsXml.SelectNodes($"//ITEM[TEXT/DESCRIPTION[normalize-space(@descriptiontext)='{escapedEnglishValue}']]");
                    isItemDescription = true;
                }

                for (int col = 1; col < languageGrid.ColCount; col++)
                {
                    languageId = languageGrid.GetLanguageId(col);
                    otherValue = languageGrid.GetTranslationValue(englishValue, languageId);
                    foreach (XmlElement item in itemNodes)
                    {
                        if (isItemDescription)
                        {
                            UpdateItemDescriptionElement(item, languageId, otherValue);
                        }
                        else
                        {
                            UpdateItemElements(item, languageId, otherValue);
                        }
                    }
                            
                }

            }
            return itemsXml;
        }

        public void UpdateItemElements(XmlElement item, string languageId, string otherValue)
        {
            languageId = ToTitleCase(languageId);
            UpdateTextElement((XmlElement)item.SelectSingleNode("./TEXT"), "BUTTONTEXT", "buttontext", otherValue, languageId);
            UpdateTextElement((XmlElement)item.SelectSingleNode("./TEXT"), "KITCHENTEXT", "kitchentext", otherValue.Replace('~', ' '), languageId);
            UpdateTextElement((XmlElement)item.SelectSingleNode("./TEXT"), "RECEIPTTEXT", "receipttext", otherValue, languageId);
        }
        public void UpdateItemDescriptionElement(XmlElement item, string languageId, string otherValue)
        {
            languageId = ToTitleCase(languageId);
            UpdateTextElement((XmlElement)item.SelectSingleNode("./TEXT"), "DESCRIPTION", "descriptiontext", otherValue, languageId);
        }

        public XmlDocument UpdateMenus(XmlDocument menusXml, LanguageGrid languageGrid)
        {
            if (menusXml == null)
            {
                return menusXml;
            }
                
            if (!languageGrid.IsMinimimumSize)
            {
                return menusXml;
            }

            XmlNodeList menuHeaders, menubuttons, multimenubuttons, menudescriptions;
            string englishValue, languageId, otherValue, escapedEnglishValue;

            for (int row = LanguageGrid.FIRST_ROW; row < languageGrid.RowCount; row++)
            {
                englishValue = languageGrid.GetEnglishValue(row);
                escapedEnglishValue = englishValue.Replace("'", "&apos;");

                menuHeaders =      menusXml.DocumentElement.SelectNodes($"./MENU[./HEADER[@languageid='English' and @headertext='{escapedEnglishValue}']]");
                menubuttons = menusXml.DocumentElement.SelectNodes($"./MENU/MENUITEM/MENUBUTTON[./BUTTONTEXT[@languageid='English' and @buttontext='{escapedEnglishValue}']]");
                multimenubuttons = menusXml.DocumentElement.SelectNodes($"./MENU/MENUITEM/MULTIMENUBUTTON[./BUTTONTEXT[@languageid='English' and @buttontext='{escapedEnglishValue}']]");
                menudescriptions = menusXml.DocumentElement.SelectNodes($"./MENU[./MENUDESCRIPTION[@languageid='English' and @menudescriptiontext='{escapedEnglishValue}']]");

                for (int col = LanguageGrid.FIRST_COL; col < languageGrid.ColCount; col++)
                {
                    languageId = languageGrid.GetLanguageId(col);
                    otherValue = languageGrid.GetValue(row, col);

                    foreach (XmlElement menu in menuHeaders)
                    {
                        UpdateMenuElements(menu, otherValue, languageId);
                    }
                    foreach (XmlElement menubutton in menubuttons)
                    {
                        UpdateMenuButtonElements(menubutton, otherValue, languageId);
                    }
                    foreach (XmlElement multimenumenubutton in multimenubuttons)
                    {
                        UpdateMultiMenuButtonElements(multimenumenubutton, otherValue, languageId);
                    }
                    foreach (XmlElement menudescription in menudescriptions)
                    {
                        UpdateMenuDescriptionElements(menudescription, otherValue, languageId);
                    }
                }
            }
            return menusXml;
        }

        private void UpdateMenuElements(XmlElement menu, string value, string languageId)
        {
           UpdateTextElement(menu, "HEADER", "headertext", value, languageId);
        }

        private void UpdateMenuButtonElements(XmlElement menubutton, string value, string languageId)
        {
            UpdateTextElement(menubutton, "BUTTONTEXT", "buttontext", value, languageId);
        }

        private void UpdateMultiMenuButtonElements(XmlElement multimenumenubutton, string value, string languageId)
        {
            UpdateTextElement(multimenumenubutton, "BUTTONTEXT", "buttontext", value, languageId);
        }

        private void UpdateMenuDescriptionElements(XmlElement menudescription, string value, string languageId)
        {
            UpdateTextElement(menudescription, "MENUDESCRIPTION", "menudescriptiontext", value, languageId);
        }

        public static string ToTitleCase(string s)
        {
            // the kiosk menus will be looking for all caps (KVI) when using the language selector
            if (s.ToLower() == "kvi")
            {
                return "KVI";
            }
            else
            {
                return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s.ToLower());
            }
        }

        static void UpdateTextElement(XmlElement item, string elementName, string attributeName, string attributeValue, string languageId)
        {
            if (item == null)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Language.UpdateTextElement: item XmlElement is null.");
                return;
            }
            if (string.IsNullOrEmpty(languageId))
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Language.UpdateTextElement: null language id.");
                return;
            }

            languageId = ToTitleCase(languageId);

            XmlElement textElement = (XmlElement)item.SelectSingleNode($"./{elementName}[@languageid='{languageId}']");
            if (textElement == null)
            {
                // Create the element if it does not exist.
                textElement = item.OwnerDocument.CreateElement(elementName);
                textElement.SetAttribute(attributeName, attributeValue);
                textElement.SetAttribute("languageid", languageId);
                item.AppendChild(textElement); 
            }
            else
            {
                // Update the existing element if it does exist.
                textElement.SetAttribute(attributeName, attributeValue);
            }

        }

        public XmlDocument UpdateKioskText(string languageId, LanguageGrid languageGrid)
        {
            // Load the XML files
            XmlDocument kioskText = LoadKioskText();

            UpdateKioskTextFile(kioskText, languageId, languageGrid);
            return kioskText;
        }

        public XmlDocument UpdateKioskTextFile(XmlDocument kiosk, string language, LanguageGrid languageGrid)
        {
            if (kiosk == null)
            {
                throw new ArgumentNullException(nameof(kiosk));
            }

            string currentText = String.Empty;
            string englishValue, languageId, otherValue;
            for (int row = LanguageGrid.FIRST_ROW; row < languageGrid.RowCount; row++)
            {
                englishValue = languageGrid.GetEnglishValue(row);
                for (int col = LanguageGrid.FIRST_COL; col < languageGrid.ColCount; col++)
                {
                    languageId = languageGrid.GetLanguageId(col);
                    foreach (XmlNode node in kiosk.DocumentElement.ChildNodes)
                    {
                        if (node is XmlElement)
                        {
                            foreach (XmlAttribute attr in node.Attributes)
                            {
                                if (englishValue == attr.Value)
                                {
                                    otherValue = languageGrid.GetTranslationValue(englishValue, languageId);

                                    if (!string.IsNullOrWhiteSpace(otherValue))
                                    {
                                        attr.Value = otherValue;
                                    }
                                }
                            }
                        }
                    }
                }   
            }
            return kiosk;
        }


        private void WriteKioskText(XmlDocument kiosk, string language)
        {
            //save the file to the theme
            string kioskTextXml = kiosk.DocumentElement.OuterXml;
            FileTransferStream file = new FileTransferStream();
            file.folderPath = "TEXT\\" + language.ToUpper();
            file.fileData = System.Text.UTF8Encoding.UTF8.GetBytes(kioskTextXml);
            file.fileName = "kiosktext.xml";
            PublishSoftwareUpdateWse update = new PublishSoftwareUpdateWse();
            update.RequireMtom = true;
            update.PublishFile(CurrentCompany.CompanyIdentifier, CurrentLocation.Theme.ThemeName, FileType.Media, file);
        }


        private void WriteExportFile(LanguageSettings exportLanguageSettings)
        {
            LanguageGrid exportGrid = new LanguageGrid(exportLanguageSettings);
            string tempFile = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetTempFileName(Session.SessionID, "export", true);

            using (StreamWriter sw = new StreamWriter(tempFile, false))
            {
                string line, content;
                for (int row = 0; row < exportGrid.RowCount; row++)
                {
                    line = String.Empty;
                    for (int col = 0; col < exportGrid.ColCount; col++)
                    {
                        content = exportGrid.GetValue(row, col);
                        content = content.Trim();

                        line += content + "\t";
                    }
                    sw.WriteLine(line);
                }
            }
            //send the file to browser for download
            Common.Utilities.HttpUtility.SendFileToClient(Response, "Language Export.txt", "text/plain", tempFile);
        }


        private void ImportClicked()
        {
            if (!IsValid)
            {
                return;
            }

            string languageSpecified = string.Empty;
            if (fileImport.HasFile)
            {
                using (MemoryStream fileStream = new MemoryStream(fileImport.FileBytes))
                using (StreamReader fileReader = new StreamReader(fileStream))
                { 
                    string[] columnHeaders = new string[0];

                    if (_importedLanguageSettings != null)
                    {
                        _importedLanguageSettings.Clear();
                    }

                    // Get the language the user specified out of the header. 
                    if (!fileReader.EndOfStream)
                    {
                        string line = fileReader.ReadLine();
                        line = line.Trim();
                        if (!String.IsNullOrWhiteSpace(line))
                        {
                            string[] pair = line.Split('\t');

                            List<string> newlangs = new List<string>();

                            foreach(string lan in pair)
                            {
                                string lang = lan.Trim();
                                if (!string.IsNullOrWhiteSpace(lang))
                                {
                                    newlangs.Add(lang);
                                }
                            }

                            if (newlangs.Count > 1)
                            {
                                languageSpecified = newlangs[1].ToLower();
                            }  
                        }
                    }

                    // Read the rest of the file.
                    while (!fileReader.EndOfStream)
                    {
                        string line = fileReader.ReadLine();
                        _importedLanguageSettings.AddFromLine(languageSpecified, line);
                    }
                }


                // Get the last saved menu text.
                LanguageGrid languageGrid = new LanguageGrid(_importedLanguageSettings);

                XmlDocument menusXml = LoadMenuText();
                UpdateMenus(menusXml, languageGrid);

                XmlDocument itemsXml = LoadItemText();
                UpdateItems(itemsXml, languageGrid);

                //create an orderprocess object, fill with xml, and then merge it
                OrderProcess.OrderProcess opFromXml = null;

                string locationMenuId = CurrentMenuValues.CurrentOrderProcess.LocationMenuId;
                opFromXml = new OrderProcess.OrderProcess(CurrentCompany, new Guid(CurrentMenuValues.LocationId), locationMenuId, false, false);

                //pass in the xml that you've created...
                opFromXml.Items.Deserialize(itemsXml.DocumentElement.OuterXml);
                CurrentMenuValues.CurrentOrderProcess.MergeOrderProcess(opFromXml);
                Session["LoadedItemsXml"] = CurrentMenuValues.CurrentOrderProcess.Items.Serialize(true);
                Session["LoadedMenusXml"] = menusXml.DocumentElement.OuterXml;
                Session["LoadedMenusXml_Doc"] = null;
                CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true, false);
                SaveAllItemChanges(ItemSaveType.SaveCurrentOnly);
                UpdateKioskText(languageGrid);
            }
        }

        private enum ItemSaveType
        {
            SaveCurrentOnly,
            SaveCurrentToAll,
            SaveChangesToAll
        }

        private void SaveAllItemChanges(ItemSaveType itemSaveType)
        {
            if (IsReadOnly) return;

            try
            {
                string currentLocationMenuId = HttpContext.Current.Session["LocationMenuId"].ToString();
                string activeLocationMenuId = currentLocationMenuId;

                if (itemSaveType != ItemSaveType.SaveCurrentOnly)
                {
                    activeLocationMenuId = "All Menus";
                }
                Common.API.Logger.Publish(Log.LogLevel.Informational, string.Format("Saving change items. Save all: {0}, Location {1}, Item Edit Mode {2}, OP Id: {3}, LocationId: {4}, LocationMenuId: {5}",
                                                    itemSaveType.ToString(),
                                                    base.CurrentLocation.LocationIdentifier,
                                                    CurrentMenuValues.ItemEditMode,
                                                    CurrentMenuValues.CurrentOrderProcess.OrderProcessId,
                                                    CurrentMenuValues.LocationId,
                                                    activeLocationMenuId));


                // Commit changes to the order process to the database, but don't save the collection because the tracked items will be saved next
                // need to save the order process first because it may not exist already.

                //first update the current location menu
                CurrentMenuValues.CurrentOrderProcess.SaveTrackedItems();

                List<string> trackedItemPosids = new List<string>();
                foreach (Item item in CurrentMenuValues.CurrentOrderProcess.Items.Values)
                {
                    //don't track deletes...
                    if (!item.IsSuppressed)
                    {
                        trackedItemPosids.Add(item.POSId);
                    }
                }

                // Only deals with xml files if doing a normal publish.
                if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.LocalItemEdit)
                {
                    // Generate the items.xml based on what is saved in the database.
                    CurrentMenuValues.SaveItemsXml(CurrentMenuValues.CurrentOrderProcess.Items.Serialize(true));

                    //Passing saveToAllLocation as true will make changes to all published menu and saves the copy in locationmenuSaves to publish for later.
                    CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true, false);
                }

                try
                {
                    if (itemSaveType != ItemSaveType.SaveCurrentOnly)
                    {
                        //now, update the other locationmenuid records as needed.

                        //steps:
                        //1. get all the other locationmenuids for this location.
                        //2. for each one check for an existing save copy. if one doesn't exist make one
                        //3. update the saved copy order process for each as requested. either with the changed items or all items
                        //4. save the order process items and save the update items.xml to the locationmenusaves table
                        DataSet ds = Common.API.MenuManagement.GetSavedMenusForLocation(CurrentCompany, CurrentLocation.LocationId);
                        DataTable dt = ds.Tables[0];

                        //create an empty order process record to save the item xml into
                        NEXTEP.Gateway.OrderProcess.OrderProcess opFromXml = new NEXTEP.Gateway.OrderProcess.OrderProcess(CurrentCompany, string.Empty);
                        opFromXml.Items.Deserialize(Session["LoadedItemsXml"].ToString());

                        foreach (DataRow dr in dt.Rows)
                        {
                            string locLocationMenuId = dr["LocationMenuid"].ToString();
                            bool saveExists = Convert.ToBoolean(dr["SaveExists"]);
                            string menuName = dr["MenuName"].ToString();
                            if (locLocationMenuId != currentLocationMenuId)
                            {
                                Common.API.Logger.Publish(Log.LogLevel.Informational, $"Saving location menu: {currentLocationMenuId}'s items to location menu: {locLocationMenuId} for location {CurrentLocation.LocationIdentifier}. Save type:{itemSaveType.ToString()}");

                                Common.API.MenuManagement locMM = new Common.API.MenuManagement(CurrentCompany, CurrentLocation.LocationId, locLocationMenuId, Common.API.MenuManagement.MenuManagementSource.Saved);

                                if (!saveExists)
                                {
                                    //make a new saved copy if one doesn't exist
                                    Common.API.MenuManagement.SaveToSavedCopy(CurrentCompany, locMM.LocationMenuId, CurrentLocation.LocationId,
                                        locMM.MenusXml, locMM.ItemsXml, locMM.DayPartsXml, locMM.UDFXml, "<SYSTEM />", locMM.PriceLevelsXml, locMM.MenuBoardsXml, locMM.EOSMenusXml, locMM.DDMDXml, null);
                                }

                                //merge the order process as needed
                                NEXTEP.Gateway.OrderProcess.OrderProcess locOp = new OrderProcess.OrderProcess(CurrentCompany, new Guid(CurrentLocation.LocationId), locLocationMenuId, true, false, new Guid(CurrentCompany.CompanyId));
                                locOp.ParentOrderProcess = CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess;
                                locOp.Items.Load(false);

                                if (itemSaveType == ItemSaveType.SaveChangesToAll)
                                {
                                    NEXTEP.Gateway.OrderProcess.Item.Item origItem = null;
                                    foreach (string posid in trackedItemPosids)
                                    {
                                        //only merge the tracked items
                                        NEXTEP.Gateway.OrderProcess.Item.Item trackedItem = opFromXml.Items.FindItemRecursive(posid);
                                        if (trackedItem != null)
                                        {
                                            //if item exist already delete it and add this new item
                                            origItem = locOp.Items.FindItemRecursive(posid);
                                            if (origItem == null)
                                            {
                                                origItem = trackedItem.Clone(locOp);
                                                locOp.TrackChangedItem(origItem);
                                            }
                                            else
                                            {
                                                //only do more action if they are not the same....
                                                if (!origItem.Equals(trackedItem))
                                                {
                                                    //item was found and they don't match.
                                                    if (origItem.ContainingOrderProcess.OrderProcessId == locOp.OrderProcessId)
                                                    {
                                                        //item is already overridden at the location level. update local item with new changes
                                                        origItem.SyncWithItem(trackedItem);
                                                        locOp.TrackChangedItem(origItem);
                                                    }
                                                    else
                                                    {
                                                        Item newItem = trackedItem.Clone(locOp);
                                                        newItem.Save_OriginalItem = origItem;
                                                        origItem.IsOverridden = true;
                                                        locOp.TrackChangedItem(newItem);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    locOp.MergeOrderProcess(opFromXml);
                                }
                                locOp.SaveTrackedItems();

                                string locItemXml = locOp.Items.Serialize();

                                locOp.Dispose();
                                locOp = null;

                                Common.API.Audit audit = new Common.API.Audit(CurrentCompany.CompanyId, Common.API.Audit.AuditAction.Update, "LocationMenus", new Guid(CurrentMenuValues.LocationId), $"Location menu {locLocationMenuId.ToString()} was updated with item save type of :{itemSaveType.ToString()} from location menu:{currentLocationMenuId}");
                                audit.AddDetail(Common.API.Audit.AuditAction.Informational, null, string.Empty);
                                audit.Save();

                                Common.API.MenuManagement.SaveToSavedCopy(CurrentCompany, locMM.LocationMenuId, CurrentLocation.LocationId,
                                        locMM.MenusXml, locItemXml, locMM.DayPartsXml, locMM.UDFXml, "<SYSTEM />", locMM.PriceLevelsXml, locMM.MenuBoardsXml, locMM.EOSMenusXml, locMM.DDMDXml, audit.AuditId);
                            }
                        }
                    }
                }
                catch (Exception ex2)
                {
                    Common.API.Logger.Publish(ex2);
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }


        private void UpdateKioskText(LanguageGrid languageGrid)
        {
            for (int j = LanguageGrid.FIRST_COL; j < languageGrid.ColCount; j++)
            { 
                string language = languageGrid.GetLanguageId(j);
                XmlDocument kiosk = UpdateKioskText(language, languageGrid);
                WriteKioskText(kiosk, language);
            }
        }

        protected void PopulateBaseDictionary()
        {
            if (_exportLanguageSettings != null)
            {
                _exportLanguageSettings.Clear();
                _exportLanguageSettings = null;
            }

             _exportLanguageSettings = new LanguageSettings();

            XmlDocument menusXml = LoadMenuText();
            ExtractMenuText(menusXml, _exportLanguageSettings);
            ExtractMenuButtons(menusXml, _exportLanguageSettings);
            ExtractMenuDescriptionText(menusXml, _exportLanguageSettings);


            XmlDocument itemsXml = LoadItemText();
            ExtractItemText(itemsXml, _exportLanguageSettings);
            ExtractItemDescriptions(itemsXml, _exportLanguageSettings);

            XmlDocument kioskTextXml = LoadKioskText();
            ExtractKioskText(kioskTextXml);
        }

        private void ExportClicked()
        {
            PopulateBaseDictionary();
            List<string> languages = GetLanguageKioskText();

           
            foreach (string language in languages.Where(n => n != "English"))
            {
                // This will load the kiosktext from the language folder.
                XmlDocument langKioskTextXml = new XmlDocument();
                LoadLangsKioskText(langKioskTextXml, language);

                ExtractLangsKioskText(langKioskTextXml, language);
            }
            WriteExportFile(_exportLanguageSettings);
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {

        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get
            {
                //only NEXTEP users for now
                return Common.Enumerations.Permissions.CustomerMaintenance_Access;
            }
        }
    }
}
