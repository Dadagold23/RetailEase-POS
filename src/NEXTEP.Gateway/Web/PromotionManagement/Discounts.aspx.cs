using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using System.Xml.Linq;
using System.Xml;
using Telerik.Web.UI;
using System.Data;
using NEXTEP.Common.Extensions;

namespace NEXTEP.Gateway.Web.PromotionManagement
{
    public partial class Discounts : BasePage
    {

        public struct DiscountsGridStruct
        {
            public Guid ID
            { get; set; }
            public String Text
            { get; set; }
            public bool Enabled
            { get; set; }
            public String PromoCode
            { get; set; }
            public bool AutoDiscount
            { get; set; }
            public bool MenuDiscount
            { get; set; }

        }

        private List<string> AutoDiscountIds = new List<string>();
        private List<string> MenuDiscountIds = new List<string>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Discount_ItemList"] == null
                    || !Request.UrlReferrer.PathAndQuery.Contains("DiscountEdit.aspx"))
                {
                    Dictionary<string, string> itemList = new Dictionary<string, string>();
                    NEXTEP.Gateway.Common.API.MenuManagement menuManager = new Common.API.MenuManagement(CurrentCompany, LocationId, Common.API.MenuManagement.MenuManagementSource.Saved);
                    
                    XmlDocument itemsXml = new XmlDocument();
                    itemsXml.LoadXml(menuManager.ItemsXml);
                    foreach (XmlElement item in itemsXml.DocumentElement.SelectNodes("ITEM"))
                    {
                        if (((XmlElement)item.SelectSingleNode("DETAIL")).GetAttribute("itemtype").ToLower() != "item" || ((XmlElement)item.SelectSingleNode("DETAIL")).GetAttribute("DiscountExempt").ToLower() == "true")
                        {
                            continue;
                        }

                        XmlElement itemAttr = (XmlElement)item.SelectSingleNode("ATTRIBUTE[@name='Discount Exempt']");
                        if (itemAttr != null && itemAttr.GetAttribute("value").ToLower() == "true")
                        { 
                            continue;
                        }

                        if (item.GetAttribute("posid") == string.Empty)
                        {
                            continue;
                        }

                        XmlElement textNode = (XmlElement)item.SelectSingleNode("TEXT");
                        if (textNode == null)
                        {
                            continue;
                        }

                        XmlElement buttonTextNode = (XmlElement)textNode.SelectSingleNode("BUTTONTEXT");
                        if (buttonTextNode == null)
                        {
                            continue;
                        }

                        string posid = item.GetAttribute("posid");
                        string text = string.Empty;

                        text = buttonTextNode.GetAttribute("buttontext") + " - " + item.GetAttribute("posid");

                        //don't add it twice.
                        if (!itemList.ContainsKey(posid))
                        {
                            itemList.Add(posid, text);
                        }
                    }
                    //set item list for edit pages to use
                    Session["Discount_ItemList"] = itemList;
                }

                XDocument profileDoc = null;
                if (Session["profileXML"] == null)
                {
                    //Load TMProfile
                    NEXTEP.Gateway.Common.API.Configuration profile = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, CurrentLocation);
                    XmlDocument profileXml = profile.Get();
                    profileDoc = ToXDocument(profileXml);

                    foreach (XElement node in profileDoc.Descendants("DISCOUNT"))
                    {
                        AutoDiscountIds.Add(node.FirstAttribute.Value.ToString());
                    }

                    Session["profileXML"] = ToXmlDocument(profileDoc);
                }
                else
                {
                    profileDoc = ToXDocument((XmlDocument)Session["profileXML"]);

                    foreach (XElement node in profileDoc.Descendants("DISCOUNT"))
                    {
                        AutoDiscountIds.Add(node.FirstAttribute.Value.ToString());
                    }
                }

                DataTable locationMenuIds = Common.API.MenuManagement.GetLocationMenuIdsForLocation(CurrentCompany, LocationId);

                foreach (DataRow dr in locationMenuIds.Rows)
                {
                    string locationMenuId = dr["LocationMenuId"].ToString();

                    Common.API.MenuManagement mm = new Common.API.MenuManagement(CurrentCompany, LocationId, locationMenuId, Common.API.MenuManagement.MenuManagementSource.Saved);
                    
                    XmlDocument menuXml = new XmlDocument();
                    menuXml.LoadXml(mm.MenusXml);

                    XmlNodeList menuButtonsXml = menuXml.SelectNodes("//MENUBUTTON");

                    foreach(XmlElement menuButtonXml in menuButtonsXml)
                    {
                        string discountid = menuButtonXml.GetAttribute("discountid");

                        if (discountid != "")
                        {
                            MenuDiscountIds.Add(discountid);
                        }
                    }
                }

                XDocument discountsDoc = null;
                if (Session["discountsXML"] == null)
                {
                    //Load the file
                    NEXTEP.Gateway.Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DiscountXML, CurrentLocation);
                    XmlDocument configXml = config.Get();
                    if (String.IsNullOrEmpty(configXml.OuterXml))
                    {
                        configXml.LoadXml("<DISCOUNTS />");
                    }
                    discountsDoc = ToXDocument(configXml);
                    //check preprocessing attribute
                    if (discountsDoc == null)
                        return;
                    XmlDocument newDiscountsDoc = null;
                    if (discountsDoc.Root.Attribute("Processed") == null)
                    {
                        //preprocess
                        newDiscountsDoc = new XmlDocument();
                        XmlElement root = newDiscountsDoc.CreateElement("DISCOUNTS");
                        root.SetAttribute("Processed", "true");
                        newDiscountsDoc.AppendChild(root);

                        foreach (XElement discountElement in discountsDoc.Root.Elements())
                        {
                            XmlElement newDiscountElement = newDiscountsDoc.CreateElement("DISCOUNT");
                            foreach (XAttribute attribute in discountElement.Attributes())
                            {
                                newDiscountElement.SetAttribute(attribute.Name.ToString(), attribute.Value);
                            }
                            foreach (XElement receiptText in discountElement.Elements("RECEIPTTEXT"))
                            {
                                XmlElement newReceiptText = newDiscountsDoc.CreateElement("RECEIPTTEXT");
                                foreach (XAttribute receiptTextAttribute in receiptText.Attributes())
                                {
                                    newReceiptText.SetAttribute(receiptTextAttribute.Name.ToString(), receiptTextAttribute.Value);
                                }
                                newDiscountElement.AppendChild(newReceiptText);
                            }
                            foreach (XElement item in discountElement.Elements("ITEM"))
                            {
                                XmlElement newItem = newDiscountsDoc.CreateElement("ITEM");
                                foreach (XAttribute itemAttribute in item.Attributes())
                                {
                                    newItem.SetAttribute(itemAttribute.Name.ToString(), itemAttribute.Value);
                                }
                                newDiscountElement.AppendChild(newItem);
                            }
                            newDiscountElement.SetAttribute("ID", (Guid.NewGuid()).ToString());
                            root.AppendChild(newDiscountElement);
                        }

                        //save over xml document

                        config.Update(newDiscountsDoc);
                    }
                    else
                    {
                        newDiscountsDoc = ToXmlDocument(discountsDoc);
                    }
                    //bind to grid
                    discountsDoc = ToXDocument(config.Get());
                    Session["discountsXML"] = newDiscountsDoc;
                }
                else
                {
                    discountsDoc = ToXDocument((XmlDocument)Session["discountsXML"]);
                }
                RefreshPageDiscounts(discountsDoc);


            }

        }

        public void RefreshPageDiscounts(XDocument discountsDoc)
        {
            // do this again just in case it lost it
            XDocument profileDoc = null;
            if (Session["profileXML"] == null)
            {
                //Load TMProfile
                NEXTEP.Gateway.Common.API.Configuration profile = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, CurrentLocation);
                XmlDocument profileXml = profile.Get();
                profileDoc = ToXDocument(profileXml);

                foreach (XElement node in profileDoc.Descendants("DISCOUNT"))
                {
                    AutoDiscountIds.Add(node.FirstAttribute.Value.ToString());
                }

                Session["profileXML"] = ToXmlDocument(profileDoc);
            }
            else
            {
                profileDoc = ToXDocument((XmlDocument)Session["profileXML"]);

                foreach (XElement node in profileDoc.Descendants("DISCOUNT"))
                {
                    AutoDiscountIds.Add(node.FirstAttribute.Value.ToString());
                }
            }

            DataTable locationMenuIds = Common.API.MenuManagement.GetLocationMenuIdsForLocation(CurrentCompany, LocationId);

            foreach (DataRow dr in locationMenuIds.Rows)
            {
                string locationMenuId = dr["LocationMenuId"].ToString();

                Common.API.MenuManagement mm = new Common.API.MenuManagement(CurrentCompany, LocationId, locationMenuId, Common.API.MenuManagement.MenuManagementSource.Saved);                

                XmlDocument menuXml = new XmlDocument();
                menuXml.LoadXml(mm.MenusXml);

                XmlNodeList menuButtonsXml = menuXml.SelectNodes("//MENUBUTTON");

                foreach (XmlElement menuButtonXml in menuButtonsXml)
                {
                    string discountid = menuButtonXml.GetAttribute("discountid");

                    if (discountid != "")
                    {
                        MenuDiscountIds.Add(discountid);
                    }
                }
            }

            List<DiscountsGridStruct> dataSource = new List<DiscountsGridStruct>();
            foreach (XElement discountElement in discountsDoc.Root.Elements())
            {
                if (discountElement.Name.Equals("DISCOUNT") || !string.IsNullOrEmpty(discountElement.GetAttribute("ID")))
                {
                    DiscountsGridStruct discount = new DiscountsGridStruct();
                    string guidString = discountElement.GetAttribute("ID");
                    discount.ID = new Guid(guidString);
                    discount.Text = discountElement.GetAttribute("name").Trim();
                    string enabled = discountElement.GetAttribute("enabled");

                    discount.PromoCode = discountElement.GetAttribute("promocode");

                    if (string.IsNullOrEmpty(enabled))
                    {
                        discount.Enabled = true;
                    }
                    else
                    {
                        bool discountEnabled = false;
                        bool.TryParse(enabled, out discountEnabled);
                        discount.Enabled = discountEnabled;
                    }
                   
                    //see if discount is part of Auto Discount List
                    if (AutoDiscountIds.Contains(guidString))
                    {
                        discount.AutoDiscount = true;
                    }

                    //see if discount is part of Menu Discount List
                    if (MenuDiscountIds.Contains(guidString))
                    {
                        discount.MenuDiscount = true;
                    }

                    dataSource.Add(discount);
                }
            }
            discountsGrid.DataSource = dataSource;
            discountsGrid.DataBind();
            

        }

        public XmlDocument ToXmlDocument(XDocument xDocument)
        {
            var xmlDocument = new XmlDocument();
            using (var xmlReader = xDocument.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }
            return xmlDocument;
        }

        public XDocument ToXDocument(XmlDocument xmlDocument)
        {
            string outerXml = xmlDocument.OuterXml;
            if (!string.IsNullOrEmpty(outerXml))
            {
                return XDocument.Parse(outerXml, (LoadOptions.PreserveWhitespace |
                     LoadOptions.SetBaseUri |
                     LoadOptions.SetLineInfo));
            }
            else
            {
                return new XDocument();
            }
        }

        #region BasePage Methods Implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Promotions_Discounts; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            //no read only view so move along...
        }

        #endregion

        protected void discountsGrid_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = e.Item as GridDataItem;

                dynamic DataValues = item.DataItem;
                bool AutoDiscount = DataValues.AutoDiscount;
                bool MenuDiscount = DataValues.MenuDiscount;
                if (AutoDiscount || MenuDiscount)
                {
                    (item["deleteColumn"].Controls[0] as ImageButton).Enabled = false;
                    (item["deleteColumn"].Controls[0] as ImageButton).Visible = false;
                    (item["deleteColumn"].Controls[0] as ImageButton).ImageUrl = "~/Images/DeleteDisabled.png";
                    (item["deleteColumn"].Controls[0] as ImageButton).ToolTip = "Delete is disabled while in use by Auto Discounts";
                }
            }
        }

        protected void discountsGrid_CancelCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

        }

        protected void discountsGrid_InsertCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

        }

        protected void discountsGrid_DeleteCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            try
            {
                ImageButton button = sender as ImageButton;
                //RemoveMenu(button.CommandArgument);
                //grdMenus.Rebind();

                XmlDocument discountsXML = (XmlDocument)Session["discountsXML"];
                string removeItem;
                Telerik.Web.UI.GridDataItem gridItem = e.Item as Telerik.Web.UI.GridDataItem;
                removeItem = gridItem.GetDataKeyValue("ID").ToString();
                foreach (XmlElement discount in discountsXML.DocumentElement.SelectNodes("DISCOUNT"))
                {
                    if (discount.GetAttribute("ID") == removeItem)
                    {
                        discountsXML.DocumentElement.RemoveChild(discount);
                        break;
                    }
                }

                XDocument discountsDoc = ToXDocument((XmlDocument)Session["discountsXML"]);
                RefreshPageDiscounts(discountsDoc);
                Session["discountsXML"] = discountsXML;
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void discountsGrid_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if (e.CommandName == "EditDiscounts")
            {
                Guid ID = (Guid)e.CommandArgument;
                Session["discountEditId"] = ID;
                Response.Redirect("~/Web/PromotionManagement/DiscountEdit.aspx");
            }
            else if (e.CommandName == "Enable")
            {
                Guid ID = Guid.Parse(e.CommandArgument.ToString());
                XmlDocument discountsXMLDoc = (XmlDocument)Session["discountsXML"];
                if(discountsXMLDoc.SelectSingleNode(@"//DISCOUNTS/DISCOUNT[@ID = '" + ID.ToString() + "']") != null)
                {
                    XmlElement discountXML = discountsXMLDoc.SelectSingleNode(@"//DISCOUNTS/DISCOUNT[@ID = '" + ID.ToString() + "']") as XmlElement;
                    bool enabled = true;
                    if (!string.IsNullOrWhiteSpace(discountXML.GetAttribute("enabled")))
                    {
                        bool.TryParse(discountXML.GetAttribute("enabled"), out enabled);
                    }
                    
                    discountXML.SetAttribute("enabled", (!enabled).ToString().ToLower());
                }

                Session["discountsXML"] = discountsXMLDoc;

                XDocument discountsDoc = ToXDocument((XmlDocument)Session["discountsXML"]);
                RefreshPageDiscounts(discountsDoc);
            }
        }

        protected void EditDiscounts(object sender, EventArgs e)
        {
            LinkButton link = sender as LinkButton;
            Guid ID = new Guid(link.CommandArgument);
            
            Session["discountEditId"] = ID;
            Response.Redirect("~/Web/PromotionManagement/DiscountEdit.aspx");
        }


        protected void addNew_Click(object sender, EventArgs e)
        {
            Guid newId;
            newId = Guid.NewGuid();
            Session["discountEditId"] = newId;
            Response.Redirect("~/Web/PromotionManagement/DiscountEdit.aspx");
        }

        protected void save_Click(object sender, EventArgs e)
        {
            NEXTEP.Gateway.Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DiscountXML, CurrentLocation);
			config.Update((XmlDocument)Session["discountsXML"], "Saving Discounts");
            AddNotificationMsg("Save", "Discounts Saved. Don't Forget To Publish.");
        }

        protected void publish_Click(object sender, EventArgs e)
        {
            NEXTEP.Gateway.Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DiscountXML, CurrentLocation);
            XmlDocument discountsDoc = (XmlDocument)Session["discountsXML"];
			config.Update(discountsDoc, "Saving Discounts");
            if (config.Publish(null, Guid.NewGuid(), CurrentCompany, false) == Common.API.Configuration.ConfigurationPublishResults.Success)
            {
                Common.API.Configuration.CleanOldConfiguraitonBackups(CurrentCompany.CompanyId);
                Response.Redirect("~/Web/PromotionManagement/Default.aspx");
            }
            else
            {
                //show error message
            }
        }

        protected void advancedPublish_Click(object sender, EventArgs e)
        {
            Session["Promotions_AdvancedPublishType"] = "Discounts";
            Response.Redirect("~/Web/PromotionManagement/AdvancedPublish.aspx");
        }

        protected void discountsGrid_PreRender(object sender, EventArgs e)
        {
            foreach (GridDataItem row in discountsGrid.Items)
            {
                ImageButton lnkEnable = (ImageButton)row["Enable"].FindControl("lnkEnable");

                if (lnkEnable != null)
                {
                    if (lnkEnable.AlternateText.ToLower() == "true")
                    {
                        lnkEnable.ImageUrl = "~/Images/enable.png";
                        lnkEnable.ToolTip = "On";
                    }
                    else
                    {
                        lnkEnable.ImageUrl = "~/Images/Disable.png";
                        lnkEnable.ToolTip = "Off";
                    }
                }
            }
        }
    }
}