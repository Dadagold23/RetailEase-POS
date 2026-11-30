using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using NEXTEP.Log;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Import;
using NEXTEP.Import.Exceptions;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public class ChangePOSID
    {
        private Common.API.Company _company = null;
        private Common.API.Locations _location = null;
        private Common.API.MenuManagement _menu = null;
        private XElement _itemsDoc = null;
        private Dictionary<string, ImportPOSIDValue> _importValues = null;
        private List<string> _existingPOSIDs;
        private string _locationMenuId;
        
        public ChangePOSID(Common.API.Company company, Locations location, string locationMenuId)
        {
            _company = company;
            _location = location;
            _locationMenuId = locationMenuId;
            _menu = new Common.API.MenuManagement(_company, _location.LocationId, _locationMenuId, Common.API.MenuManagement.MenuManagementSource.Saved);
            _itemsDoc = XElement.Parse(_menu.ItemsXml);

            _existingPOSIDs = new List<string>();
            // build a list of existing POSID since it will be faster than perfoming a LINQ query for each POSID; 
            // the list of POSIDs are unique so no need to check the list before adding
            foreach (XElement item in _itemsDoc.Elements("ITEM"))
            {
                item.Attribute("posid").Value = ScrubValue(item.Attribute("posid").Value); // ensure leading and trailing spaces are removed
                _existingPOSIDs.Add(item.Attribute("posid").Value);
            }
        }

        public bool ParseImportFile(string fileName, SourceFileType fileFormat)
        {
            bool parseSuccesful = false;
            _importValues = ParseFile(fileName, fileFormat);
            if((_importValues != null) && (_importValues.Count > 0))
            {
                parseSuccesful = true;
            }

            return parseSuccesful;
        }


        public bool IsValid()
        {
            return ValidateImportData();
        }

        public UpdatePOSIDResult UpdateMenus(string currentPOSID, string currentIdentifier, string replacePOSID, string replaceIdentifier)
        {
            
            _importValues = new Dictionary<string, ImportPOSIDValue>();
            _importValues.Add(currentPOSID, new ImportPOSIDValue() {
                CurrentIdentifier = currentIdentifier,
                CurrentPOSID = currentPOSID,
                ReplaceIdentifier = replaceIdentifier,
                ReplacePOSID = replacePOSID
            });

            return UpdateDependentFiles(_importValues);
        }

        public UpdatePOSIDResult Update()
        {
            UpdatePOSIDResult result = new UpdatePOSIDResult();
            result.Items = new XmlDocument();
            
            if (_importValues != null)
            {
                Log.Logger.Publish(LogLevel.Informational, $"ChangePOSID.Update - # of POSIDs to update: {_importValues.Count}");
                if (_importValues.Count > 0)
                {
                    Dictionary<string, string> overlappingPOSIDs = new Dictionary<string, string>();
                    string overlapKey = Guid.NewGuid().ToString();
                    // look for overlapping POSIDs; new POSIDS that match existing POSIDs
                    foreach(ImportPOSIDValue value in _importValues.Values)
                    {
                        if(_existingPOSIDs.Contains(value.ReplacePOSID))
                        {
                            string overlapValue = $"{value.ReplacePOSID}-{overlapKey}";
                            overlappingPOSIDs.Add(overlapValue, value.ReplacePOSID);
                            value.ReplacePOSID = overlapValue;
                            value.ReplacePOSID = overlapValue;
                        }
                    }
                    
                    result = UpdateDependentFiles(_importValues);
                    result.Items = UpdateItems(_importValues);

                    // make a second pass to update overlapping POSIDs
                    if(overlappingPOSIDs.Count > 0)
                    {
                        Dictionary<string, ImportPOSIDValue> overlappingValues = new Dictionary<string, ImportPOSIDValue>();
                        foreach(KeyValuePair<string, string> overlapPOSID in overlappingPOSIDs)
                        {
                            overlappingValues.Add(overlapPOSID.Key, new ImportPOSIDValue()
                            {
                                CurrentIdentifier = overlapPOSID.Key,
                                CurrentPOSID = overlapPOSID.Key,
                                ReplaceIdentifier = overlapPOSID.Value,
                                ReplacePOSID = overlapPOSID.Value
                            });
                        }

                        result = UpdateDependentFiles(overlappingValues);
                        result.Items = UpdateItems(overlappingValues);
                    }

                    Log.Logger.Publish(LogLevel.Informational, "ChangePOSID.Update - Import of POSIDS is finished");
                }
                else
                {
                    throw new ValidationException("No import data", new string[] { "No data available to import. Verify that the file type selected matched the file that is being imported." });
                }
            }
            else
            {
                Log.Logger.Publish(LogLevel.Informational, "ChangePOSID.Update - Data to import is not available");
            }        

            return result;
        }

        private XmlDocument UpdateItems(Dictionary<string, ImportPOSIDValue> changeValues, bool updateItemPOSID = true)
        {
            XmlDocument updateItems = null;
            try
            {   
                // update item posid and identifier
                foreach (XElement item in _itemsDoc.Elements("ITEM"))
                {
                    if (changeValues.ContainsKey(item.Attribute("posid").Value) && updateItemPOSID)
                    {
                        item.Attribute("identifier").Value = changeValues[item.Attribute("posid").Value].ReplaceIdentifier;
                        item.Attribute("posid").Value = changeValues[item.Attribute("posid").Value].ReplaceIdentifier;
                    }

                    IEnumerable<XElement> attrList = item.Elements("ATTRIBUTE")
                            .Where(i => (i.Attribute("name")?.Value == "Less Item") ||
                                        (i.Attribute("name")?.Value == "More Item") ||
                                        (i.Attribute("name")?.Value == "None Item") ||
                                        (i.Attribute("name")?.Value == "Extra Item") ||
                                        (i.Attribute("name")?.Value == "No Item"));
                    foreach (XElement attr in attrList)
                    {
                        if (changeValues.ContainsKey(attr.Attribute("value").Value))
                        {
                            attr.Attribute("value").Value = changeValues[attr.Attribute("value").Value].ReplacePOSID;
                        }
                    }

                    IEnumerable<XElement> recipeList = item.Elements("RECIPE");
                    foreach (XElement recipe in recipeList)
                    {
                        if (changeValues.ContainsKey(recipe.Attribute("posid")?.Value))
                        {
                            recipe.Attribute("identifier").Value = changeValues[recipe.Attribute("posid")?.Value].ReplaceIdentifier;
                            recipe.Attribute("posid").Value = changeValues[recipe.Attribute("posid")?.Value].ReplacePOSID;
                        }
                    }
                }

                // item updates
                Log.Logger.Publish(LogLevel.Informational, "ChangePOSID.Update - replace POSIDs finsihed");

                // save items
                updateItems = new XmlDocument();
                updateItems.LoadXml(_itemsDoc.ToString());
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                throw ex;
            }

            return updateItems;
        }

        private UpdatePOSIDResult UpdateDependentFiles(Dictionary<string, ImportPOSIDValue> changeValues)
        {
            UpdatePOSIDResult result = new UpdatePOSIDResult();
            try
            {
                XElement menusXmlDoc = XElement.Parse(CurrentMenuValues.GetLoadedMenus(false).DocumentElement.OuterXml);
                XElement eosMenusXmlDoc = XElement.Parse(CurrentMenuValues.GetLoadedMenus(true).DocumentElement.OuterXml);
                XElement menuBoardDoc = XElement.Parse(CurrentMenuValues.GetLoadedMenuBoards().DocumentElement.OuterXml);
         
                // get promotions
                Common.API.Configuration promotionConfig = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.PromotionXML, _location);
                XDocument promotionsDoc = promotionConfig.GetXDocument();
                
                // discounts
                Common.API.Configuration discountConfig = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DiscountXML, _location);
                XDocument discountDoc = discountConfig.GetXDocument();

                // combos                            
                OrderProcess.OrderProcess op = new OrderProcess.OrderProcess(_company, new Guid(_location.LocationId), _locationMenuId, false, false, new Guid(_company.CompanyId));
                XElement combosDoc = XElement.Parse(op.CombosXml);

                Log.Logger.Publish(LogLevel.Informational, "ChangePOSID.Update - replace POSIDs start");
                foreach (ImportPOSIDValue value in changeValues.Values)
                {

                    UpdatePOSIDInMenu(value.CurrentPOSID, value.ReplacePOSID, menusXmlDoc);
                    UpdatePOSIDInMenu(value.CurrentPOSID, value.ReplacePOSID, eosMenusXmlDoc);

                    IEnumerable<XElement> menuItems = menuBoardDoc.Elements("MENUBOARD").Elements("MENUITEM").Elements("MENUBOARDITEM")
                                                .Where(e => (e.Attribute("posid")?.Value == value.CurrentPOSID));

                    foreach (XElement menuItem in menuItems)
                    {
                        menuItem.Attribute("posid").Value = value.ReplacePOSID;
                    }

                    // update promotions
                    if (promotionsDoc != null)
                    {
                        IEnumerable<XElement> promotionItems = promotionsDoc.Elements("PROMOTIONS").Elements("PROMOTION").Elements("ITEM")
                                                                    .Where(i => i.Attribute("posid")?.Value == value.CurrentPOSID);

                        if (promotionItems.Count() > 0)
                        {
                            result.PromotionsUpdated = true;
                        }

                        foreach (XElement promotionItem in promotionItems)
                        {
                            promotionItem.Attribute("posid").Value = value.ReplacePOSID;                            
                        }
                    }

                    // update discounts
                    if (discountDoc != null)
                    {
                        IEnumerable<XElement> discountItems = discountDoc.Elements("DISCOUNTS").Elements("DISCOUNT").Elements("ITEM")
                                                                   .Where(i => i.Attribute("posid")?.Value == value.CurrentPOSID);
                        if (discountItems.Count() > 0)
                        {
                            result.DiscountsUpdated = true; 
                        }
                        foreach (XElement discountItem in discountItems)
                        {
                            discountItem.Attribute("posid").Value = value.ReplacePOSID;
                        }
                    }

                    // update combos
                    IEnumerable<XElement> comboItems = combosDoc.Elements("COMBO").Elements("COMBOITEMS").Elements("COMBOITEM")
                                                            .Where(ci => ci.Attribute("posid")?.Value == value.CurrentPOSID);
                    if (comboItems.Count() > 0)
                    {
                        result.CombosUpdated = true;
                    }
                    foreach (XElement comboItem in comboItems)
                    {
                        comboItem.Attribute("posid").Value = value.ReplacePOSID;
                    }
                }
                
                // item updates
                Log.Logger.Publish(LogLevel.Informational, "ChangePOSID.Update - replace POSIDs finsihed");

                XmlDocument kioskMenu = new XmlDocument();
                XmlDocument eosMenu = new XmlDocument();
                XmlDocument menuboardXml = new XmlDocument();

                kioskMenu.LoadXml(menusXmlDoc.ToString());
                eosMenu.LoadXml(eosMenusXmlDoc.ToString());
                menuboardXml.LoadXml(menuBoardDoc.ToString());

                CurrentMenuValues.SaveMenustoSession(kioskMenu, false);
                CurrentMenuValues.SaveMenustoSession(eosMenu, true);
                CurrentMenuValues.SaveMenusBoardsXml(menuboardXml);
                
                // save promotions
                if (promotionsDoc != null)
                {
                    promotionConfig.Update(promotionsDoc.ToString(), "Import - Change POSIDs");
                }

                // discounts
                if (discountDoc != null)
                {
                    discountConfig.Update(discountDoc.ToString(), "Import - Change POSIDs");
                }

                // combos
                op.CombosXml = combosDoc.ToString();
                op.SaveOrderProcessRecord();
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                throw ex;
            }

            return result;
        }
       
        private void UpdatePOSIDInMenu(string oldPosId, string posId, XElement menuDoc)
        {
            if (menuDoc == null && menuDoc.Elements().Count() == 0)
            {
                return;
            }

            IEnumerable<XElement> menuItems = (IEnumerable<XElement>)menuDoc.Elements("MENU").Elements("MENUITEM")
                                        .Where(mi => mi.Attribute("buttontype").Value == "SELECTONE" ||
                                                     mi.Attribute("buttontype").Value == "SELECTONEQUANTITY" ||
                                                     mi.Attribute("buttontype").Value == "SELECTONEMODIFIER" ||
                                                     mi.Attribute("buttontype").Value == "SELECTMANYMODIFIER" ||
                                                     mi.Attribute("buttontype").Value == "LESSMORE" ||
                                                     mi.Attribute("buttontype").Value == "SELECTNE").Elements()
                                        .Where(b => b.Attribute("posid")?.Value == oldPosId ||
                                                    b.Attribute("posid1")?.Value == oldPosId ||
                                                    b.Attribute("posid2")?.Value == oldPosId ||
                                                    b.Attribute("posid3")?.Value == oldPosId);

            foreach (XElement button in menuItems)
            {
                if (button.Attribute("posid")?.Value == oldPosId)
                {
                    button.Attribute("posid").Value = posId;
                }
                if (button.Attribute("posid1")?.Value == oldPosId)
                {
                    button.Attribute("posid1").Value = posId;
                }
                if (button.Attribute("posid2")?.Value == oldPosId)
                {
                    button.Attribute("posid2").Value = posId;
                }
                if (button.Attribute("posid3")?.Value == oldPosId)
                {
                    button.Attribute("posid3").Value = posId;
                }
            }

            // SELECTOTHER BUTTON
            menuItems = (IEnumerable<XElement>)menuDoc.Elements("MENU").Elements("MENUITEM").Elements("SELECTOTHER").Elements("SELECTITEM")
                                        .Where(b => b.Attribute("posid")?.Value == oldPosId);

            foreach (XElement button in menuItems)
            {
                if (button.Attribute("posid")?.Value == oldPosId)
                {
                    button.Attribute("posid").Value = posId;
                }
            }
        }

        private Dictionary<string, ImportPOSIDValue> ParseFile(string fileName, SourceFileType fileType)
        {
            if (fileType != SourceFileType.CSV && fileType != SourceFileType.Tab)
            {
                throw new Exception($"ChangePOSID.ParseImportFile - {fileType.ToString()} is an unsupported file type. Only comma-delimited or tab-delimited files are supported to import POSIDs.");
            }
            else if (!File.Exists(fileName))
            {
                throw new Exception($"ChangePOSID.ParseImportFile - File {fileName} not found");
            }
            else
            {
                Dictionary<string, ImportPOSIDValue> values = new Dictionary<string, ImportPOSIDValue>();
                string[] lines = File.ReadAllLines(fileName);
                int currentPOSIDIndex = -1;
                int replacePOSIDIndex = -1;
                List<string> replaceList = new List<string>();
                List<string> currentList = new List<string>();
                List<string> posIdWarnings = new List<string>();
                int lineCounter = 0;
                foreach (string line in lines)
                {
                    lineCounter++;
                    string[] parts = line.Split(fileType == SourceFileType.Tab ? '\t' : ',');

                    if ((currentPOSIDIndex == -1) || (replacePOSIDIndex == -1))
                    {
                        for (int i = 0; i < parts.Length; i++)
                        {
                            string part = parts[i].Replace(" ", "").ToLower();
                            if (part == "currentposid")
                            {
                                currentPOSIDIndex = i;
                            }
                            else if (part == "newposid")
                            {
                                replacePOSIDIndex = i;
                            }
                        }
                    }
                    else if (line.Trim().Length > 0)
                    {
                        string[] lineValues = line.Split(fileType == SourceFileType.Tab ? '\t' : ',');
                        // remove leading and trailing white space from POSIDs being imported
                        string replacePOSID = ScrubValue(lineValues[replacePOSIDIndex]);
                        string currentPOSID = ScrubValue(lineValues[currentPOSIDIndex]);

                        if ((replacePOSID.Length > 0) && (currentPOSID.Length > 0))
                        {
                            if (replaceList.Contains(replacePOSID))
                            {
                                posIdWarnings.Add($"The New POSID {replacePOSID} is specified more than once");
                            }
                            else
                            {
                                replaceList.Add(replacePOSID);
                            }

                            if (currentList.Contains(currentPOSID))
                            {
                                posIdWarnings.Add($"The Current POSID {currentPOSID} is specified more than once");
                            }
                            else
                            {
                                currentList.Add(currentPOSID);
                            }

                            if (!values.ContainsKey(currentPOSID))
                            {
                                values.Add(currentPOSID, new ImportPOSIDValue()
                                {
                                    CurrentIdentifier = currentPOSID,
                                    CurrentPOSID = currentPOSID,
                                    ReplacePOSID = replacePOSID,
                                    ReplaceIdentifier = replacePOSID
                                });
                            }
                        }
                        else
                        {
                            if ((currentPOSID.Length == 0) && (replacePOSID.Length == 0))
                            {
                                posIdWarnings.Add($"The both current and new POSID are an empty string at line {lineCounter}");
                            }
                            else
                            {
                                posIdWarnings.Add($"The Current POSID and New POSID cannot be an empty string; Current POSID: [{currentPOSID}]; New POSID: [{replacePOSID}]");
                            }
                        }
                    }
                    else
                    {
                        Log.Logger.Publish(LogLevel.Informational, $"ChangePOSID.ParseFile - Skipping line {lineCounter} because it is a blank line");
                    }
                }

                if ((currentPOSIDIndex == -1) || (replacePOSIDIndex == -1))
                {
                    posIdWarnings.Add($"The column headers Current POSID and New POSID are missing. Please make sure the file format selected matches the contents of the file being imported.");
                }

                if (posIdWarnings.Count > 0)
                {
                    throw new ValidationException("POSIDs errors", posIdWarnings.ToArray());
                }

                return values;                
            }
        }

        private bool ValidateImportData()
        {
            bool isValid = false;
                    
            List<string> posIdWarnings = new List<string>();

            //Check if numericPOSIDS are required from the modules table. 
            string numericPosIdsValuesOnly = NEXTEP.Gateway.Common.API.Modules.GetSettingByCompanyId(_company.CompanyId, "NumericPosid", "false");            
            foreach (ImportPOSIDValue import in _importValues.Values)
            {
                if (numericPosIdsValuesOnly.Trim().ToLower() == "true")
                {
                    int result = 0;
                    if (!int.TryParse(import.ReplacePOSID, out result))
                    {
                        posIdWarnings.Add($"{import.ReplacePOSID} is not numeric or is not a positive number");
                    }
                }
                
                if (posIdWarnings.Count > 20) break; // If more then 20 errors break out of loop. 
            }

            if (posIdWarnings.Count > 0)
            {
                throw new ValidationException("POSIDs errors", posIdWarnings.ToArray());
            }
            else
            {

                // determine if all POSIDs are being update are unique
                int updateCount = 0;
                if (_importValues.Count == _itemsDoc.Elements("ITEM").Count())
                {
                    // verify the that all POSIDs are being update; it is possible the data being import contains POSIDs to update do not exist
                    foreach (string currentPOSID in _importValues.Keys)
                    {
                        if (_existingPOSIDs.Contains(currentPOSID))
                        {
                            updateCount++;
                        }
                        else
                        {
                            Log.Logger.Publish(LogLevel.Informational, $"POSID {currentPOSID} does not exist");
                        }
                    }
                }
                else
                {
                    updateCount = _importValues.Count;
                }

                // when the number of POSIDs is less than the total numbers for the location then verify that a new POSID does not already exist
                if (updateCount != _itemsDoc.Elements("ITEM").Count())
                {
                    foreach(ImportPOSIDValue posidValues in _importValues.Values)
                    {
                        if(_existingPOSIDs.Contains(posidValues.ReplacePOSID))
                        {
                            posIdWarnings.Add($"The POSID {posidValues.ReplacePOSID} already assgined to an item. Make sure the New POSID is not an already existing POSID if you are updating a subset items.");
                        }
                    }

                    isValid = (posIdWarnings.Count == 0);
                    if(posIdWarnings.Count > 0)
                    {
                        throw new ValidationException("POSIDs errors", posIdWarnings.ToArray());
                    }
                }
                else
                {
                    isValid = true;
                }
            }
            
            return isValid;
        }

        protected string ScrubValue(string val)
        {
            // remove leading and trailing quotes
            if (val.StartsWith("\""))
            {
                val = val.Substring(1);
            }

            if (val.EndsWith("\""))
            {
                val = val.Substring(0, val.Length - 1);
            }

            // replace double double quotes ("") with a single double quote
            val = val.Replace("\"\"", "\"");

            val = val.Trim();

            return val;
        }
    }

    public class ImportPOSIDValue
    {
        public string CurrentPOSID { get; set; }
        public string CurrentIdentifier { get; set; }
        public string ReplacePOSID { get; set; }
        public string ReplaceIdentifier { get; set; }
    }

    public class UpdatePOSIDResult
    {
        public bool PromotionsUpdated { get; set; }
        public bool DiscountsUpdated { get; set; }
        public bool CombosUpdated { get; set; }
        public XmlDocument Items { get; set; }
    }
}