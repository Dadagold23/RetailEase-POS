using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Xml;
using System.Data.SqlClient;
using NEXTEP.Gateway.OrderProcess.Item;

namespace NEXTEP.Gateway.Common.API.ReportClasses.Export
{
    class ItemExport : ExportReport
    {
        private int _modifierCount = 0;
        private int _recipeCount = 0;
        private int _pricesCount = 0;
        private OrderProcess.OrderProcess _op;

        private List<string> _attributeColumnMapping = new List<string>();
        private Dictionary<string, string> _currentItemAttributes = new Dictionary<string, string>();
        
        protected override DataSet GetData(SqlConnection sqlConnection, string[] prms)
        {
            string companyIdentifier = prms[1];
            string locationIdentifier = prms[0];

            Company comp = Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
            Locations loc = Locations.GetLocation(comp.CompanyId, locationIdentifier);

            string locationMenuId = MenuManagement.FindActiveLocationMenuId(loc.Company, loc.LocationId);
            _op = new OrderProcess.OrderProcess(loc.Company, new Guid(loc.LocationId), locationMenuId, false, true, new Guid(comp.CompanyId));

            DataTable dt = _op.GetItemsDataTable(true, null, null);
            DataSet ds = new DataSet();
            ds.Tables.Add(dt);

            return ds;
        }

        protected override void CreateExportFile(System.IO.StreamWriter writer, System.Data.DataSet ds)
        {
            DataTable dt = ds.Tables[0];

            XmlDocument itemColXml = new XmlDocument();
            itemColXml.LoadXml(base.Settings.Items);

            GetColumnCounts(ds);

            //write out the header
            WriteValue(writer, "POSID", "", itemColXml);
            WriteValue(writer, "Button Text", "Button Text", itemColXml);
            WriteValue(writer, "POSText", "POS Text", itemColXml);
            WriteValue(writer, "Menu Board Text", "Menu Board Text", itemColXml);
            WriteValue(writer, "Receipt Text", "Receipt Text", itemColXml);
            WriteValue(writer, "Kitchen Text", "Kitchen Text", itemColXml);
            WriteValue(writer, "Description", "Description", itemColXml);
            WriteValue(writer, "Menu Board Description", "Menu Board Description", itemColXml);
            WriteValue(writer, "Category", "Category", itemColXml);
            WriteValue(writer, "SubCategory", "SubCategory", itemColXml);
            WriteValue(writer, "Price", "Price", itemColXml);

            for (int p = 0; p < _pricesCount; p++)
            {
                // write 2 columns for price level(s)
                WriteValue(writer, $"pricelevel{p}", "Price", itemColXml);
                WriteValue(writer, $"price{p}", "Price", itemColXml);
            }

            WriteValue(writer, "Enabled", "Enabled", itemColXml);
            WriteValue(writer, "Image", "Image", itemColXml);
            WriteValue(writer, "Item or Mod", "Item or Mod", itemColXml);
            WriteValue(writer, "Upsell", "Upsell", itemColXml);
            WriteValue(writer, "Alcohol", "Alcohol", itemColXml);
            WriteValue(writer, "Daypart", "Daypart", itemColXml);
            WriteValue(writer, "BuildGroup", "Build Group", itemColXml);
            WriteValue(writer, "Menu Board Image", "Menu Board Image", itemColXml);
            WriteValue(writer, "IsLookupOnly", "IsLookupOnly", itemColXml);

            for (int i = 0; i < _attributeColumnMapping.Count; i++)
            {
                //need 2 columns attr0 and attrvalue0
                WriteValue(writer, "attr" + i.ToString(), "Attributes", itemColXml);
                WriteValue(writer, "attrvalue" + i.ToString(), "Attributes", itemColXml);
            }

            for (int i = 0; i < _modifierCount; i++)
            {
                WriteValue(writer, "suggested" + i.ToString(), "Suggested Modifiers", itemColXml);
            }

            for (int i = 0; i < _recipeCount; i++)
            {
                WriteValue(writer, "recipe" + i.ToString(), "Recipes", itemColXml);
            }

            string posId = "";
            string previousTitleValue = "";
            string previousModValue = "";
            string previousRecipeValue = "";


            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow dr = dt.Rows[i];
                string currentPosid = dr["POSID"].ToString();

                if(currentPosid != posId)
                {
                    writer.Write(Environment.NewLine);
                    posId = currentPosid;
                    previousTitleValue = "";
                    previousModValue = "";
                    previousRecipeValue = "";
                 
                    #region single item stuff
                    WriteValue(writer, dr["POSID"].ToString(), "", itemColXml);
                    WriteValue(writer, dr["ButtonText"].ToString(), "Button Text", itemColXml);
                    WriteValue(writer, dr["POSText"].ToString(), "POS Text", itemColXml);
                    WriteValue(writer, dr["MenuBoardText"].ToString(), "Menu Board Text", itemColXml);
                    WriteValue(writer, dr["ReceiptText"].ToString(), "Receipt Text", itemColXml);
                    WriteValue(writer, dr["KitchenText"].ToString(), "Kitchen Text", itemColXml);
                    WriteValue(writer, dr["Description"].ToString(), "Description", itemColXml);
                    WriteValue(writer, dr["MenuBoardDescription"].ToString(), "Menu Board Description", itemColXml);
                    WriteValue(writer, dr["Category"].ToString(), "Category", itemColXml);
                    WriteValue(writer, dr["SubCategory"].ToString(), "SubCategory", itemColXml);
                    WriteValue(writer, dr["Price"].ToString(), "Price", itemColXml);

                    for (int p = 0; p < _pricesCount; p++)
                    {
                        Item currentItem = _op.Items.FindByPOSIDRecursive(posId, null);

                        if (currentItem.Prices.Count > 1 && currentItem.Prices.Count > p)
                        {
                            Price currentPriceObj = currentItem.Prices.Values.ElementAt(p);

                            string priceLevelName = currentPriceObj.Name;
                            string priceLevelPrice = currentPriceObj.ItemPrice?.ToString("F");

                            WriteValue(writer, priceLevelName, "Price", itemColXml);
                            WriteValue(writer, priceLevelPrice, "Price", itemColXml);
                        }
                        else
                        {
                            WriteValue(writer, string.Empty, "Price", itemColXml);
                            WriteValue(writer, string.Empty, "Price", itemColXml);
                        }
                    }

                    WriteValue(writer, dr["Enabled"].ToString(), "Enabled", itemColXml);
                    WriteValue(writer, dr["Image"].ToString(), "Image", itemColXml);
                    WriteValue(writer, dr["ItemorModifier"].ToString(), "Item or Mod", itemColXml);
                    WriteValue(writer, dr["Upsellflag"].ToString(), "Upsell", itemColXml);
                    WriteValue(writer, dr["Alcoholflag"].ToString(), "Alcohol", itemColXml);
                    WriteValue(writer, dr["Daypart"].ToString(), "Daypart", itemColXml);
                    WriteValue(writer, dr["Buildgroup"].ToString(), "Build Group", itemColXml);
                    WriteValue(writer, dr["MenuBoardImage"].ToString(), "Menu Board Image", itemColXml);
                    WriteValue(writer, dr["IsLookupOnly"].ToString(), "IsLookupOnly", itemColXml);
                    #endregion

                    _currentItemAttributes = new Dictionary<string, string>();
                    for (int a = 0; a < _attributeColumnMapping.Count; a++)
                    {
                        string attributePosid = string.Empty;
                        DataRow attributeRow = null;
                        if (dt.Rows.Count > i + a)
                        {
                            attributeRow = dt.Rows[i + a];
                        }
                       
                        if (attributeRow != null)
                        {
                            attributePosid = attributeRow["POSID"].ToString();
                        }

                        if (currentPosid == attributePosid 
                            && attributeRow["AttributeTitleValue"] != DBNull.Value

                            )
                        {
                            string currentAttributeTitle = attributeRow["AttributeTitleValue"].ToString();
                            if (currentAttributeTitle.Length > 0 
                                && currentAttributeTitle != previousTitleValue
                                )
                            {
                                previousTitleValue = currentAttributeTitle;
                                if (!_currentItemAttributes.ContainsKey(previousTitleValue))
                                {
                                    _currentItemAttributes.Add(previousTitleValue, attributeRow["AttributeValueValue"].ToString());
                                }
                            }
                        }
                    }

                    foreach(string key in _attributeColumnMapping)
                    {
                        if (_currentItemAttributes.ContainsKey(key))
                        {
                            WriteValue(writer, key, "Attributes", itemColXml);
                            WriteValue(writer, _currentItemAttributes[key], "Attributes", itemColXml);
                        }
                        else
                        {
                            WriteValue(writer, string.Empty, "Attributes", itemColXml);
                            WriteValue(writer, string.Empty, "Attributes", itemColXml);
                        }
                    }

                    int modsWritten = 0;

                    for (int m = 0; m < 100; m++)
                    {
                        string modifierPosid = string.Empty;
                        DataRow modifierRow = null;
                        if (dt.Rows.Count > i + m)
                        {
                            modifierRow = dt.Rows[i + m];
                        }

                        if (modifierRow != null)
                        {
                            modifierPosid = modifierRow["POSID"].ToString();
                        }

                        if(currentPosid != modifierPosid)
                        {
                            break;
                        }

                        if (currentPosid == modifierPosid && modifierRow["SuggestedModifierValue"] != DBNull.Value)
                        {
                            
                            string currentModifier = modifierRow["SuggestedModifierValue"].ToString();
                            if (currentModifier.Length > 0 && currentModifier != previousModValue)
                            {
                                modsWritten++;
                                previousModValue = currentModifier;
                                WriteValue(writer, previousModValue, "Suggested Modifiers", itemColXml);

                            }
                        }
                    }

                    for (int mod = 0; mod < _modifierCount - modsWritten ; mod++)
                    {
                        WriteValue(writer, string.Empty, "Suggested Modifiers", itemColXml);
                    }

                    for (int r = 0; r < _recipeCount; r++)
                    {
                        string recipePosid = string.Empty;
                        DataRow recipeRow = null;
                        if (dt.Rows.Count > i + r)
                        {
                            recipeRow = dt.Rows[i + r];
                        }

                        if (recipeRow != null)
                        {
                            recipePosid = recipeRow["POSID"].ToString();
                        }

                        if (currentPosid == recipePosid && recipeRow["RecipeItemColumnValue"] != DBNull.Value)
                        {
                            string currentRecipe = recipeRow["RecipeItemColumnValue"].ToString();
                            if (currentRecipe.Length > 0 && currentRecipe != previousRecipeValue)
                            {
                                previousRecipeValue = currentRecipe;
                                WriteValue(writer, previousRecipeValue, "Recipes", itemColXml);
                            }
                            else
                            {
                                WriteValue(writer, string.Empty, "Recipes", itemColXml);
                            }
                        }
                        else
                        {
                            WriteValue(writer, string.Empty, "Recipes", itemColXml);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Count distinct values.
        /// </summary>
        /// <param name="ds"></param>
        private void GetColumnCounts(System.Data.DataSet ds)
        {
            DataTable dt = ds.Tables[0];

            string previousTitleValue ="";
            string previousModifierValue = "";
            string previousItemColumnValue = "";
            string posId = "";
            int currentRecipeCount = 0;
            int currentModifierCount = 0;


            // Anytime one attribute is different than the previous in a value, increment the count for that attribute.
            foreach (DataRow dr in dt.Rows)
            {
                string attributeTitleValue = dr["AttributeTitleValue"] != DBNull.Value ? dr["AttributeTitleValue"].ToString() : string.Empty;
                string suggestedModifierValue = dr["SuggestedModifierValue"] != DBNull.Value ? dr["SuggestedModifierValue"].ToString() : string.Empty;
                string recipeItemColumnValue = dr["RecipeItemColumnValue"] != DBNull.Value ? dr["RecipeItemColumnValue"].ToString() : string.Empty;
                string multipricedAttrValue = dr["Multipriced"] != DBNull.Value ? dr["Multipriced"].ToString() : string.Empty;

                if (posId != dr["POSID"].ToString())
                {
                     posId = dr["POSID"].ToString();
                     currentRecipeCount = 0;
                     currentModifierCount = 0;
                }

                if (multipricedAttrValue.Equals("True") && _op != null)
                {
                    Item currItem = _op.Items.FindByPOSIDRecursive(posId, null);

                    if (currItem != null && currItem.PriceCount > 1 && currItem.PriceCount > _pricesCount)
                    {
                        _pricesCount = currItem.PriceCount;
                    }
                }

                if (attributeTitleValue != previousTitleValue && !string.IsNullOrEmpty(attributeTitleValue))
                {
                    if (!_attributeColumnMapping.Contains(attributeTitleValue))
                    {
                        _attributeColumnMapping.Add(attributeTitleValue);
                    }
                    previousTitleValue = attributeTitleValue;
                }

                if (suggestedModifierValue != previousModifierValue && !string.IsNullOrEmpty(suggestedModifierValue))
                {
                    currentModifierCount++;
                    if (_modifierCount < currentModifierCount)
                    {
                        _modifierCount = currentModifierCount;
                    }

                    previousModifierValue = suggestedModifierValue;
                }

                if (recipeItemColumnValue != previousItemColumnValue && !string.IsNullOrEmpty(recipeItemColumnValue))
                {
                    currentRecipeCount++;

                    if(_recipeCount < currentRecipeCount)
                    {
                        _recipeCount = currentRecipeCount;

                    }
                    previousItemColumnValue = recipeItemColumnValue;
                }
            }
        }

        protected override string GetFileName()
        {
            return "ItemExport.txt";
        }

        private void WriteValue(System.IO.StreamWriter writer, string value, string columnName, XmlDocument itemColXml)
        {
            /*
            <items>
	            <item itemIdentifier="Button Text" itemName="Button Text" />
	            <item itemIdentifier="Menu Board Text" itemName="Menu Board Text" />
	            <item itemIdentifier="POS Text" itemName="POS Text" />
	            <item itemIdentifier="Receipt Text" itemName="Receipt Text" />
            </items>
            */
            value = value.Replace(Environment.NewLine, string.Empty);
            bool doWrite = true;
            if (columnName.Length > 0)
            {
                XmlElement itemXml = (XmlElement)itemColXml.DocumentElement.SelectSingleNode($"./item[@itemIdentifier = '{ columnName }']");
                doWrite = (itemXml != null);
            }

            if (doWrite)
            {
                writer.Write(value);
                writer.Write("\t");
            }

        }
    }
}
