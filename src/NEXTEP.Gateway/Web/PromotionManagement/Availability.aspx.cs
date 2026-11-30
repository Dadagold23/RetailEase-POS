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
    public partial class Availability : BasePage
    {

        public struct AvailabilityGridStruct
        {
            public Guid ID
            { get; set; }
            public String Text
            { get; set; }
            public DateTime From
            { get; set; }
            public DateTime To
            { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                XmlDocument promotionsDoc = null;
                if (Session["promotionsXml"] == null)
                {
                    //Load the file
                    NEXTEP.Gateway.Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.PromotionXML, CurrentLocation);

                    promotionsDoc = config.Get();
                    //check preprocessing attribute
                    if (promotionsDoc == null)
                        return;

                    //bind to grid

                    Session["promotionsXML"] = promotionsDoc;
                }
                else
                {
                    promotionsDoc = (XmlDocument)Session["promotionsXML"];
                }
                List<AvailabilityGridStruct> dataSource = new List<AvailabilityGridStruct>();
                foreach (XmlElement availabilityElement in promotionsDoc.DocumentElement.SelectNodes("AVAILABILITY"))
                {  
                    AvailabilityGridStruct availabilityItem = new AvailabilityGridStruct();
                    string guidString = availabilityElement.GetAttribute("id");
                    availabilityItem.ID = new Guid(guidString);
                    availabilityItem.Text = availabilityElement.GetAttribute("name");
                    availabilityItem.From = DateTime.Parse(availabilityElement.GetAttribute("from"));
                    availabilityItem.To = DateTime.Parse(availabilityElement.GetAttribute("to"));
                    dataSource.Add(availabilityItem);
                }
                availabilityGrid.DataSource = dataSource;
                availabilityGrid.DataBind();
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



        protected void btnAvailabilityAdd_Click(object sender, EventArgs e)
        {
            AvailabilityGridStruct newAvailability = new AvailabilityGridStruct();
            newAvailability.ID = Guid.NewGuid();
            newAvailability.Text = txtAvailabilityName.Text;
            string from = string.Empty;
            from = txtStartDate.Text + " 00:00:00";
            newAvailability.From = DateTime.Parse(from);
            string to = string.Empty;
            to = txtEndDate.Text + " 00:00:00";
            newAvailability.To = DateTime.Parse(to);

            XmlDocument promotionsDoc = null;
            promotionsDoc = (XmlDocument)Session["promotionsXML"];
            List<AvailabilityGridStruct> dataSource = new List<AvailabilityGridStruct>();
            dataSource.Add(newAvailability);
            foreach (XmlElement availabilityElement in promotionsDoc.DocumentElement.SelectNodes("AVAILABILITY"))
            {
                AvailabilityGridStruct availabilityItem = new AvailabilityGridStruct();
                string guidString = availabilityElement.GetAttribute("id");
                availabilityItem.ID = new Guid(guidString);
                availabilityItem.Text = availabilityElement.GetAttribute("name");
                availabilityItem.From = DateTime.Parse(availabilityElement.GetAttribute("from"));
                availabilityItem.To = DateTime.Parse(availabilityElement.GetAttribute("to"));
                dataSource.Add(availabilityItem);
            }
            availabilityGrid.DataSource = dataSource;
            availabilityGrid.DataBind();

            XmlElement newAvailabilityElement = promotionsDoc.CreateElement("AVAILABILITY");
            newAvailabilityElement.SetAttribute("id", newAvailability.ID.ToString());
            newAvailabilityElement.SetAttribute("name", newAvailability.Text);
            newAvailabilityElement.SetAttribute("from", newAvailability.From.ToString());
            newAvailabilityElement.SetAttribute("to", newAvailability.To.ToString());

            promotionsDoc.DocumentElement.AppendChild(newAvailabilityElement);
           

            Session["promotionsXML"] = promotionsDoc;
        }

        protected void availabilityGrid_InsertCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

        }

        protected void availabilityGrid_CancelCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

        }

        protected void availabilityGrid_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

        }

        protected void availabilityGrid_DeleteCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

        }

        protected void btnAvailRemove_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                ImageButton button = sender as ImageButton;
                Guid ID = Guid.Parse(button.CommandArgument);
                XmlDocument promotionsDoc = null;
                promotionsDoc = (XmlDocument)Session["promotionsXML"];
                List<AvailabilityGridStruct> dataSource = new List<AvailabilityGridStruct>();
                foreach (XmlElement availabilityElement in promotionsDoc.DocumentElement.SelectNodes("AVAILABILITY"))
                {
                    if (Guid.Parse(availabilityElement.GetAttribute("id")) == ID)
                    {
                        promotionsDoc.DocumentElement.RemoveChild(availabilityElement);
                        continue;
                    }
                    else
                    {
                        AvailabilityGridStruct availabilityItem = new AvailabilityGridStruct();
                        string guidString = availabilityElement.GetAttribute("id");
                        availabilityItem.ID = new Guid(guidString);
                        availabilityItem.Text = availabilityElement.GetAttribute("name");
                        availabilityItem.From = DateTime.Parse(availabilityElement.GetAttribute("from"));
                        availabilityItem.To = DateTime.Parse(availabilityElement.GetAttribute("to"));
                        dataSource.Add(availabilityItem);
                    }
                }

                availabilityGrid.DataSource = dataSource;
                availabilityGrid.DataBind();

                Session["promotionsXML"] = promotionsDoc;
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void okButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/PromotionManagement/PromotionEdit.aspx");
        }
    }
}