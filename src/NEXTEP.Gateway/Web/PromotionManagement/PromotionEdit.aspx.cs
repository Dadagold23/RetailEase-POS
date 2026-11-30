using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using System.Xml;
using System.Collections;

namespace NEXTEP.Gateway.Web.PromotionManagement
{
    public partial class PromotionEdit : BasePage
    {
        public Guid promoID
        { get; set; }

        public XmlElement Promotion
        { get; set; }

        public struct PromotionItemGridStruct
        {
            public String ID { get; set; }
            public String Text { get; set; }
            public String PriceLevel { get; set; }
        }



        public struct POSIDPriceLevelstruct
        {
            public String POSID { get; set; }
            public List<String> PriceLevel { get; set; }
        }

        protected List<PromotionItemGridStruct> _promotionItems;
        protected Dictionary<String, POSIDPriceLevelstruct> _itemList;
        protected Dictionary<String, String> _availabilityList;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Promotion_ItemList"] != null)
            {
                _itemList = (Dictionary<String, POSIDPriceLevelstruct>)Session["Promotion_ItemList"];
            }
            if (Session["Promotion_PromotionItems"] != null)
            {
                _promotionItems = (List<PromotionItemGridStruct>)Session["Promotion_PromotionItems"];
            }
            if (Session["Promotion_Promotion"] != null)
            {
                Promotion = (XmlElement)Session["Promotion_Promotion"];
            }
            if (!IsPostBack)
            {
                _availabilityList = new Dictionary<string, string>();
                _promotionItems = new List<PromotionItemGridStruct>();
                if (_itemList == null || _itemList.Count != 0)
                {
                    _itemList = new Dictionary<string, POSIDPriceLevelstruct>();
                }
                NEXTEP.Gateway.Common.API.MenuManagement menuManager = new Common.API.MenuManagement(CurrentCompany, LocationId, Common.API.MenuManagement.MenuManagementSource.Saved);
                XmlDocument itemsXml = new XmlDocument();
                itemsXml.LoadXml(menuManager.ItemsXml);
                foreach (XmlElement item in itemsXml.DocumentElement.SelectNodes("ITEM"))
                {
                    if (((XmlElement)item.SelectSingleNode("DETAIL")).GetAttribute("itemtype").ToLower() != "item")
                    {
                        continue;
                    }
                    string posid = item.GetAttribute("posid");
                    string text = string.Empty;
                    XmlElement textNode = (XmlElement)item.SelectSingleNode("TEXT");
                    XmlElement buttonTextNode = (XmlElement)textNode.SelectSingleNode("BUTTONTEXT");
                    text = buttonTextNode?.GetAttribute("buttontext") + " - " + item?.GetAttribute("posid");
                    POSIDPriceLevelstruct itemStruct = new POSIDPriceLevelstruct();
                    itemStruct.POSID = posid;
                    if (itemStruct.PriceLevel == null)
                    {
                        itemStruct.PriceLevel = new List<string>();
                    }
                    foreach (XmlElement pricelevel in item.SelectNodes("PRICELEVEL"))
                    {
                        itemStruct.PriceLevel.Add(pricelevel.GetAttribute("name"));
                    }
                    if (posid == string.Empty)
                    {
                        continue;
                    }
                    _itemList.Add(text, itemStruct);
                }
                //itemsXml parsed
                Session["Promotion_ItemList"] = _itemList;
                promoID = (Guid)Session["promotionEditId"];
     
                XmlElement promotionsElement = ((XmlDocument)Session["promotionsXML"]).DocumentElement;
                bool newElement = true;
                foreach (XmlElement element in promotionsElement.SelectNodes("PROMOTION"))
                {
                    if (new Guid(element.GetAttribute("id")) == promoID)
                    {
                        newElement = false;
                        Promotion = element;
                        break;
                    }
                }
                if (newElement)
                {
                    Promotion = promotionsElement.OwnerDocument.CreateElement("PROMOTION");
                    Promotion.SetAttribute("id", promoID.ToString());
                }
                Session["Promotion_Promotion"] = Promotion;
                foreach (XmlElement ele in promotionsElement.SelectNodes("AVAILABILITY"))
                {
                    _availabilityList.Add(ele.GetAttribute("name"), ele.GetAttribute("id"));
                }
                if (_availabilityList.Count == 0)
                {
                }
                //bind data to the controls.
                try
                {
                    txtName.Text = Promotion.GetAttribute("name");
                    txtValue.Text = Promotion.GetAttribute("amount");
                    chkPause.Checked = (!(String.IsNullOrEmpty(Promotion.GetAttribute("disabled"))) && Promotion.GetAttribute("disabled") == "true");
                    chkShowOnReceipt.Checked = String.Equals(Promotion.GetAttribute("showonreceipt"), "true");
                    ddlType.SelectedValue = Promotion.GetAttribute("pricing");
                    //ddlAvailability.DataSource = _availabilityList;
                    //ddlAvailability.DataBind();
                    //ddlAvailability.SelectedValue = Promotion.GetAttribute("availability");
                    if (_availabilityList.Count != 0 && !String.IsNullOrEmpty(Promotion.GetAttribute("availability")))
                        PromotionAvailabilityPrompt1.SetSelectedValue(_availabilityList[Promotion.GetAttribute("availability")]);
                    else if (String.IsNullOrEmpty(Promotion.GetAttribute("availability")))
                        PromotionAvailabilityPrompt1.SetSelectedValue("");
                    List<string> itemListKeys = _itemList.Keys.ToList();
                    foreach (XmlElement item in Promotion.SelectNodes("ITEM"))
                    {
                        PromotionItemGridStruct newItem = new PromotionItemGridStruct();
                        newItem.ID = item.GetAttribute("posid");
                        string text = "";
                        XmlElement itemsXmlItem = ((XmlElement)itemsXml.DocumentElement.SelectSingleNode("./ITEM[@posid='" + newItem.ID + "']"));
                        if (itemsXmlItem != null)
                        {
                            XmlElement textNode = (XmlElement)itemsXmlItem.SelectSingleNode("TEXT");
                            XmlElement buttonTextNode = (XmlElement)textNode.SelectSingleNode("BUTTONTEXT");
                            text = buttonTextNode.GetAttribute("buttontext");
                            newItem.Text = text + " - " + newItem.ID;
                            newItem.PriceLevel = item.GetAttribute("pricelevel");
                            _promotionItems.Add(newItem);
                            itemListKeys.Remove(newItem.Text);
                        }
                    }
                    itemListKeys.Sort();
                    lbAvailableItems.DataSource = itemListKeys;
                    lbAvailableItems.DataBind();
                    lbSelectedItems.DataSource = _promotionItems;
                    lbSelectedItems.DataTextField = "Text";
                    lbSelectedItems.DataValueField = "ID";
                    lbSelectedItems.DataBind();
                    Session["Promotion_PromotionItems"] = _promotionItems;
                }
                catch (Exception ex)
                {
                    Logger.Publish(Log.LogLevel.Informational, "page load error" + ex.ToString());
                }
                if (_availabilityList.Count != 0 && !String.IsNullOrEmpty(Promotion.GetAttribute("availability")))
                    PromotionAvailabilityPrompt1.SetSelectedValue(_availabilityList[Promotion.GetAttribute("availability")]);
            }
        }

        #region BasePage Methods Implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Promotions_Promotions; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            //no read only view so move along...
        }

        #endregion

        protected void okButton_Click(object sender, EventArgs e)
        {
            promoID = (Guid)Session["promotionEditId"];
            XmlElement promotionsElement = ((XmlDocument)Session["promotionsXML"]).DocumentElement;
            bool newElement = true;
            updateAttributes();
            foreach (XmlElement element in promotionsElement.SelectNodes("PROMOTION"))
            {
                if (new Guid(element.GetAttribute("id")) == promoID)
                {
                    newElement = false;
                    promotionsElement.ReplaceChild(element,Promotion);
                    break;
                }
            }
            if (newElement)
            {
                promotionsElement.AppendChild(Promotion); //Document context
            }
            Session["promotionsXML"] = promotionsElement.OwnerDocument;
            Response.Redirect("~/Web/PromotionManagement/Promotions.aspx");
        }

        protected void updateAttributes()
        {
            float valueNumber;
            if (!float.TryParse(txtValue.Text, out valueNumber))
            {
                valueNumber = 0.00f;
            }
            Promotion.SetAttribute("name", txtName.Text);
            Promotion.SetAttribute("amount", valueNumber.ToString("F"));
            Promotion.SetAttribute("showonreceipt", chkShowOnReceipt.Checked.ToString().ToLower());
            Promotion.SetAttribute("pricing", ddlType.SelectedValue);
            Promotion.SetAttribute("availability", PromotionAvailabilityPrompt1.SelectedAvailabilityName);
            if (chkPause.Checked)
            {
                Promotion.SetAttribute("disabled", "true");
            }
            else
            {
                Promotion.SetAttribute("disabled", "false");
            }

            foreach (XmlNode itemNode in Promotion.SelectNodes("ITEM"))
            {
                Promotion.RemoveChild(itemNode);
            }
            if (_promotionItems == null)
            {
                _promotionItems = (List<PromotionItemGridStruct>)Session["Promotion_PromotionItems"];
            }
            if (_promotionItems != null)
            {
                foreach (PromotionItemGridStruct item in _promotionItems)
                {
                    XmlElement itemNode = Promotion.OwnerDocument.CreateElement("ITEM");
                    itemNode.SetAttribute("posid", item.ID);
                    itemNode.SetAttribute("pricelevel", item.PriceLevel);
                    Promotion.AppendChild(itemNode);

                }
            }
            Session["Promotion_Promotion"] = Promotion;
        }

        protected void btnNewAvailability_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/PromotionManagement/Availability.aspx");
        }

        protected void btnAddPromotions_Click(object sender, EventArgs e)
        {
            for (int i = lbAvailableItems.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbAvailableItems.Items[i];

                if (Item.Selected == true)
                {
                    if (Item.Text.LastIndexOf(" - ") >= 0)
                    {
                        Item.Value = Item.Text.Substring(Item.Text.LastIndexOf(" - ") + 2).Trim();
                    }
                    else
                    {
                        Logger.Publish(Log.LogLevel.Informational, string.Format("Could not parse Promotional Iitem: ", Item.Text));
                    }
                    lbSelectedItems.Items.Insert(0, Item);
                    lbAvailableItems.Items.Remove(Item);
                }
            }

            SortListBoxes(lbSelectedItems);
            UpdatePromotionItemsSelected();
        }

        protected void btnRemovePromotions_Click(object sender, EventArgs e)
        {
            for (int i = lbSelectedItems.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedItems.Items[i];

                if (Item.Selected == true)
                {
                    Item.Value = Item.Text;
                    lbSelectedItems.Items.Remove(Item);
                    lbAvailableItems.Items.Insert(0, Item);
                }
            }

            SortListBoxes(lbAvailableItems);
            UpdatePromotionItemsSelected();
        }

        private void SortListBoxes(ListBox lb)
        {
            SortedList sl = new SortedList();

            foreach (ListItem Item in lb.Items)
            {
                sl.Add(Item.Text, Item);
            }

            lb.Items.Clear();

            for (int i = 0; i <= sl.Count - 1; i++)
            {
                lb.Items.Add((ListItem)sl.GetByIndex(i));
            }
        }

        private void UpdatePromotionItemsSelected()
        {
            _promotionItems.Clear();
            foreach (ListItem item in lbSelectedItems.Items)
            {
                PromotionItemGridStruct newItem = new PromotionItemGridStruct();
                newItem.ID = item.Value;
                newItem.Text = item.Text;
                _promotionItems.Add(newItem);
            }
            Session["Promotion_PromotionItems"] = _promotionItems;
        }
    }
}