using System;
using System.Xml;
using System.Collections.Generic;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.OrderProcess.Combos
{
    public class ComboCollection : System.Collections.Generic.List<string>, IDisposable
    {
        private bool IsACorpCombo(XmlElement comboElement)
        {
            bool isCorpCombo = false;
            if (comboElement.HasAttribute("iscorpcombo") && !string.IsNullOrEmpty(comboElement.GetAttribute("iscorpcombo")))
            {
                bool.TryParse(comboElement.GetAttribute("iscorpcombo"), out isCorpCombo);
            }

            return isCorpCombo;
        }

        private bool IsComboEnabled(XmlElement comboElement)
        {
            bool enabled = true;
            if (comboElement.HasAttribute("enabled") && !string.IsNullOrEmpty(comboElement.GetAttribute("enabled")))
            {
                bool.TryParse(comboElement.GetAttribute("enabled"), out enabled);
            }

            return enabled;
        }

        public ComboCollection()
        {
            _isLoaded = false;
        }

        private bool _isLoaded;

        public bool IsLoaded
        {
            get { return _isLoaded; }
            set { _isLoaded = value; }
        }

        /// <summary>
        /// loads combos up from an xml file
        /// </summary>
        /// <param name="xml"></param>
        public List<Combo> LoadCombos(string xml)
        {
            List<Combo> ComboList = new List<Combo>();

            this.Clear();

            if (xml == null || xml.Length == 0)
            {
                Logger.Publish(NEXTEP.Log.LogLevel.Informational, "LoadCombos - No combos to load");
                return ComboList;
            }

            XmlDocument comboXml = new XmlDocument();
            comboXml.LoadXml(xml);

            foreach (XmlElement comboElement in comboXml.DocumentElement.SelectNodes("COMBO"))
            {
                try
                {
                    Combo combo = new Combo
                    {
                        comboDefId = new Guid(comboElement.GetAttribute("id")),
                        comboName = comboElement.GetAttribute("name"),
                        comboPrice = comboElement.GetAttribute("price"),
                        IsEnabled = IsComboEnabled(comboElement),
                        IsCorpCombo = IsACorpCombo(comboElement)
                    };

                    XmlElement detailNode = comboElement.SelectSingleNode("DETAIL") as XmlElement;
                    if (detailNode.HasAttribute("daypart") == false)
                    {
                        combo.detail.DayPart = "Always";
                    }
                    else
                    {
                        combo.detail.DayPart = detailNode.GetAttribute("daypart");
                    }

                    combo.detail.Image = detailNode.GetAttribute("image");
                    combo.detail.MenuBoardImage = detailNode.GetAttribute("menuboardimage");

                    XmlElement textNode = comboElement.SelectSingleNode("TEXT") as XmlElement;
                    XmlElement receiptTextNode = textNode.SelectSingleNode("RECEIPTTEXT") as XmlElement;
                    combo.receiptText.LanguageId = receiptTextNode.GetAttribute("languageid");
                    combo.receiptText.ReceiptText = receiptTextNode.GetAttribute("receipttext");

                    XmlElement menuBoardDescriptionNode = textNode.SelectSingleNode("MENUBOARDDESCRIPTION") as XmlElement;
                    combo.menuBoardDescription.LanguageId = menuBoardDescriptionNode.GetAttribute("languageid");
                    combo.menuBoardDescription.MenuBoardDesc = menuBoardDescriptionNode.GetAttribute("menuboarddescription");

                    XmlElement menuBoardTextNode = textNode.SelectSingleNode("MENUBOARDTEXT") as XmlElement;
                    combo.menuBoardText.LanguageId = menuBoardTextNode.GetAttribute("languageid");
                    combo.menuBoardText.MenuBoardText = menuBoardTextNode.GetAttribute("menuboardtext");

                    XmlElement comboItemsNode = comboElement.SelectSingleNode("COMBOITEMS") as XmlElement;
                    foreach (XmlElement comboItemNode in comboItemsNode.ChildNodes)
                    {
                        ComboItem comboItem = new ComboItem();
                        comboItem.ComboItemType = Convert.ToInt16(comboItemNode.GetAttribute("comboitemtype"));
                        comboItem.PosId = comboItemNode.GetAttribute("posid");
                        comboItem.Name = comboItemNode.GetAttribute("name");
                        comboItem.PriceLevel = comboItemNode.GetAttribute("pricelevel");
                        comboItem.Price = Convert.ToDecimal(comboItemNode.GetAttribute("price"));
                        comboItem.Category = comboItemNode.GetAttribute("category");
                        comboItem.Subcategory = comboItemNode.GetAttribute("subcategory");
                        comboItem.ItemClassId = comboItemNode.GetAttribute("itemclassid");
                        comboItem.ParentItemClassId = comboItemNode.GetAttribute("parentitemclassid");
                        comboItem.AttributeName = comboItemNode.GetAttribute("attributename");
                        comboItem.AttributeValue = comboItemNode.GetAttribute("attributevalue");
                        combo.items.Add(comboItem);
                    }

                    ComboList.Add(combo);
                }
                catch (Exception ex)
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "LoadCombos - Error loading combo " + comboElement.GetAttribute("id") + " : " + ex.InnerException);
                }
            }

            _isLoaded = true;

            return ComboList;
        }

        public void Dispose()
        {

        }
    }
}
