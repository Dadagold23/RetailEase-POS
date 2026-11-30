using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using System.Xml.Linq;
using System.Xml;

namespace NEXTEP.Gateway.Web.PromotionManagement
{
    public partial class Promotions : BasePage
    {

        public struct PromotionsGridStruct
        {
            public Guid ID
            { get; set; }
            public String Text
            { get; set; }
            public String Availability
            { get; set; }
            public bool Available
            { get; set; }
            public String Pricing
            { get; set; }
            public String Amount
            { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (CurrentUser.GetRights(Common.Enumerations.Permissions.Promotions_AdvancedPublish) == Common.Enumerations.PermissionRights.Full)
                {
                    advancedPublish.Visible = true;
                }
                else
                {
                    advancedPublish.Visible = false;
                }
                XmlDocument promotionsDoc = null;
                if (Session["promotionsXml"] == null)
                {
                    //Load the file
                    NEXTEP.Gateway.Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.PromotionXML, CurrentLocation);
                   
                    promotionsDoc = config.Get();
                    //check preprocessing attribute
                    if (promotionsDoc == null)
                    {
                        //return;
                    }

                    //bind to grid
                    Session["promotionsXml"] = promotionsDoc;
                    
                }
                else
                {
                    promotionsDoc = (XmlDocument)Session["promotionsXML"];
                }
                if (promotionsDoc == null || promotionsDoc.OuterXml == string.Empty)
                {
                    promotionsDoc = new XmlDocument();
                    promotionsDoc.LoadXml(@"<PROMOTIONS></PROMOTIONS>");
                    Session["promotionsXml"] = promotionsDoc;
                }
                List<PromotionsGridStruct> dataSource = new List<PromotionsGridStruct>();
                foreach (XmlElement promotionElement in promotionsDoc.DocumentElement.SelectNodes("PROMOTION"))
                {                  
                    PromotionsGridStruct promotion = new PromotionsGridStruct();
                    string guidString = promotionElement.GetAttribute("id");
                    promotion.ID = new Guid(guidString);
                    promotion.Text = promotionElement.GetAttribute("name");
                    promotion.Availability = promotionElement.GetAttribute("availability");
                    promotion.Pricing = promotionElement.GetAttribute("pricing");
                    if (promotion.Pricing == "amount")
                        promotion.Pricing = "Amount Off";
                    else if (promotion.Pricing == "fixed")
                        promotion.Pricing = "Fixed Price";
                    else if (promotion.Pricing == "percent")
                        promotion.Pricing = "Percent Off";
                    promotion.Amount = promotionElement.GetAttribute("amount");
                    XmlElement availabilityElement = (XmlElement)promotionsDoc.DocumentElement.SelectSingleNode("./AVAILABILITY[@name='" + promotion.Availability + "']");
                    promotion.Available = false;
                    if (availabilityElement != null && !String.IsNullOrEmpty(promotionElement.GetAttribute("disabled")) && promotionElement.GetAttribute("disabled") == "false")
                    {
                        if(DateTime.Parse(availabilityElement.GetAttribute("from")) == DateTime.Parse(availabilityElement.GetAttribute("to")))
                        {
                            availabilityElement.SetAttribute("to", (((DateTime.Parse(availabilityElement.GetAttribute("to"))).AddDays(1).AddSeconds(-1)).ToString()));
                        }
                        if (DateTime.Now.CompareTo(DateTime.Parse(availabilityElement.GetAttribute("from"))) >= 0 && DateTime.Now.CompareTo(DateTime.Parse(availabilityElement.GetAttribute("to"))) < 0)
                        {
                            promotion.Available = true;
                        }
                    }

                    dataSource.Add(promotion);                   
                }
                promotionsGrid.DataSource = dataSource;
                promotionsGrid.DataBind();
            }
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
            get { return Common.Enumerations.Permissions.Promotions_Promotions; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            //no read only view so move along...
        }

        #endregion

        protected void EditPromotions(object sender, EventArgs e)
        {
            LinkButton link = sender as LinkButton;
            Guid ID = new Guid(link.CommandArgument);

            Session["promotionEditId"] = ID;
            Response.Redirect("~/Web/PromotionManagement/PromotionEdit.aspx");
        }
        protected void RemovePromotion(object sender, EventArgs e)
        {
            try
            {
                ImageButton button = sender as ImageButton;
                Guid ID = Guid.Parse(button.CommandArgument);
                XmlDocument promotionsDoc = null;
                promotionsDoc = (XmlDocument)Session["promotionsXML"];
                List<PromotionsGridStruct> dataSource = new List<PromotionsGridStruct>();
                foreach (XmlElement promotionElement in promotionsDoc.DocumentElement.SelectNodes("PROMOTION"))
                {
                    if (Guid.Parse(promotionElement.GetAttribute("id")) == ID)
                    {
                        promotionElement.ParentNode.RemoveChild(promotionElement);
                        continue;
                    }
                    else
                    {
                        PromotionsGridStruct promotionItem = new PromotionsGridStruct();
                        string guidString = promotionElement.GetAttribute("id");
                        promotionItem.ID = new Guid(guidString);
                        promotionItem.Text = promotionElement.GetAttribute("name");
                        promotionItem.Availability = promotionElement.GetAttribute("availability");
                        promotionItem.Pricing = promotionElement.GetAttribute("pricing");
                        if (promotionItem.Pricing == "amount")
                            promotionItem.Pricing = "Amount Off";
                        else if (promotionItem.Pricing == "fixed")
                            promotionItem.Pricing = "Fixed Price";
                        else if (promotionItem.Pricing == "percent")
                            promotionItem.Pricing = "Percent Off";
                        promotionItem.Amount = promotionElement.GetAttribute("amount");
                        dataSource.Add(promotionItem);
                    }
                }

                promotionsGrid.DataSource = dataSource;
                promotionsGrid.DataBind();

                Session["promotionsXML"] = promotionsDoc;

                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Promotion removed: " + ID + " for Location: " + CurrentLocation.LocationId);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }


        protected void addNew_Click(object sender, EventArgs e)
        {
            Guid newId;
            newId = Guid.NewGuid();
            Session["promotionEditId"] = newId;

            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Promotion added: " + newId + " for Location: " + CurrentLocation.LocationId);

            Response.Redirect("~/Web/PromotionManagement/PromotionEdit.aspx");
        }


        protected void promotionsGrid_InsertCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

        }

        protected void promotionsGrid_CancelCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

        }

        protected void promotionsGrid_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if (e.CommandName == "EditPromotions")
            {
                Guid ID = (Guid)e.CommandArgument;
                Session["promotionEditId"] = ID;
                Response.Redirect("~/Web/PromotionManagement/PromotionEdit.aspx");
            }
        }

        protected void promotionsGrid_DeleteCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

        }

        protected void save_Click(object sender, EventArgs e)
        {
            NEXTEP.Gateway.Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.PromotionXML, CurrentLocation);
            config.Update((XmlDocument)Session["promotionsXML"], "Saving Promotions");
            AddNotificationMsg("Save", "Promotions Saved. Don't Forget To Publish.");
        }

        protected void publish_Click(object sender, EventArgs e)
        {
            NEXTEP.Gateway.Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.PromotionXML, CurrentLocation);
            config.Update((XmlDocument)Session["promotionsXML"], "Publishing Promotions");

            if (config.Publish(null, Guid.NewGuid(), CurrentCompany) == Common.API.Configuration.ConfigurationPublishResults.Success)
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
            Session["Promotions_AdvancedPublishType"] = "Promotions";
            Response.Redirect("~/Web/PromotionManagement/AdvancedPublish.aspx");
        }
    }
}