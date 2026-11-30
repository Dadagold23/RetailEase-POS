using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using Telerik.Web.UI;
using Logger = NEXTEP.Gateway.Common.API.Logger;

namespace NEXTEP.Gateway.Web.OrderManagement
{
    [ScriptService]
    public partial class Default : BasePage
    {
        private bool _bindOrders = false;
        private int _orderNumberLength = 2;

        public override bool AllowCompanyChange
        {
            get
            {
                return true;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            bool refreshFromExport = false;

            if (Session["CollectionOfSAFiles"] != null)
            {
                string file = Session["CollectionOfSAFiles"].ToString();
                if (System.IO.File.Exists(file))
                {
                    Session.Remove("CollectionOfSAFiles");
                    Common.Utilities.HttpUtility.SendFileToClient(Response, "Results.zip", "application/text", file);
                    refreshFromExport = true;
                }
            }
            if (Session["OrderNumberLength"] != null)
            {
                _orderNumberLength = (int)Session["OrderNumberLength"];
            }
            else
            {
                _orderNumberLength = GetOrderNumberLength();
                Session["OrderNumberLength"] = _orderNumberLength;
            }

            if (!Page.IsPostBack || refreshFromExport)
            {
                Session.Remove("CollectionOfSAFiles");
                Users.SetLastModule(User.Identity.Name, "OrderManagement");

                txtStartDate.Text = DateTime.Now.ToShortDateString();
                txtEndDate.Text = DateTime.Now.ToShortDateString();

                _bindOrders = true;

                // Build the dropdown out for the possible receipt types.
                ReceiptTypeDropdown.DataSource = Enum.GetNames(typeof(OrderViewReceiptType));
                ReceiptTypeDropdown.DataBind();

                // Default to the customer receipt type.
                ReceiptTypeDropdown.SelectedValue = Enum.GetName(typeof(OrderViewReceiptType), OrderViewReceiptType.Customer);
                TotalItems.Value = grdOrders.PageSize.ToString();
            }

            //Get PosInterface for the location, and if its Epicore display the Create SA File button, otherwise hide it.
            bool isEpicore = Common.API.OrderManagement.IsInterfaceEpicor(CurrentCompany.CompanyId, CurrentLocation.LocationId);
            if (isEpicore)
            {
                BtnRecreateSAFile.Visible = true;
                grdOrders.ClientSettings.Selecting.AllowRowSelect = true;
                grdOrders.AllowMultiRowSelection = true;
                grdOrders.MasterTableView.GetColumn("selectOrder").Display = true;
            }
            else
            {
                BtnRecreateSAFile.Visible = false;
                grdOrders.MasterTableView.GetColumn("selectOrder").Display = false;
            }
            GridPagerStyle gps = grdOrders.PagerStyle;
            gps.Visible = false;
        }

        public override void CompanyChanged()
        {
            //will fire location changed anyways...      
        }

        public override void LocationChanged()
        {
            Session["OrdersTable"] = null;
            _bindOrders = true;
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                if (_bindOrders)
                {
                    BindOrders();
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        /// <summary>
        /// Users should be able to pick different types of receipts to view, e.g. kitchen vs customer.
        /// This tracks which receipt type they have chosen.
        /// </summary>
        private OrderViewReceiptType ReceiptTypeChosen
        {
            get
            {
                // Return what is in the ViewState if it is available; otherwise, a default of Customer.
                OrderViewReceiptType result = OrderViewReceiptType.Customer;
                if (ViewState["OrderViewReceiptType"] is OrderViewReceiptType)
                {
                    result = (OrderViewReceiptType)ViewState["OrderViewReceiptType"];
                }
                return result;
            }
            set
            {
                ViewState["OrderViewReceiptType"] = value;
            }
        }

        protected void btnSelect_Click(object sender, EventArgs e)
        {
            Session["OrdersTable"] = null;
            _bindOrders = true;
            grdOrders.ClientSettings.Scrolling.ScrollTop = "0";
        }

        protected void grdOrders_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                DateTime startDate = DateTime.Now.Date;
                DateTime endDate = DateTime.Now.Date;
                DateTime.TryParse(txtStartDate.Text, out startDate);
                DateTime.TryParse(txtEndDate.Text, out endDate);
                endDate = endDate.Date.AddDays(1);

                DataTable ordersTable;

                if (Session["OrdersTable"] != null)
                {
                    ordersTable = (DataTable)Session["OrdersTable"];
                }
                else
                {
                    ordersTable = Common.API.OrderManagement.GetOrders(CompanyId, LocationId, startDate, endDate, txtSearch.Text.Replace("'", "''"), ddlSearchBy.SelectedIndex, _orderNumberLength, true);
                    Session["OrdersTable"] = ordersTable;
                }

                DataView ordersView = ordersTable.DefaultView;

                ordersView.Sort = "FulfillmentDate DESC";

                int orderCount = ordersTable.Rows.Count;
                if (orderCount > 100)
                {
                    DisplayedItems.Value = "100";
                }
                else
                {
                    DisplayedItems.Value = orderCount.ToString();
                }
                TotalItems.Value = orderCount.ToString();
                grdOrders.DataSource = ordersView;
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void OrdersIncreasePageSize_Click(object sender, EventArgs e)
        {
            grdOrders.PageSize += 100;
            DisplayedItems.Value = grdOrders.PageSize.ToString();
            grdOrders.Rebind();
        }

        protected void grdOrders_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case "Sort":
                        BindOrders();
                        break;
                    case "SelectOrder":
                        //pnlDetails.Visible = true;
                        //pnlOrders.Visible = false;

                        break;
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnPrintGrid_Click(object sender, EventArgs e)
        {
            try
            {
                grdOrders.ExportSettings.Pdf.AllowPrinting = true;
                grdOrders.ExportSettings.Pdf.AllowModify = true;
                grdOrders.ExportSettings.Pdf.DefaultFontFamily = "'Roboto'";
                grdOrders.ExportSettings.Pdf.PageTitle = "Orders - " + base.CurrentLocation.LocationIdentifier;
                grdOrders.ExportSettings.Pdf.Author = "mynextep.net";

                grdOrders.MasterTableView.ExportToPdf();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private void BindOrders()
        {
            grdOrders.Rebind();
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.OrderManagement_Access; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {

        }

        /// <summary>
        /// Recreates SA fle for the selected orders and save in locationFileTable
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void BtnRecreateSAFile_Click(object sender, EventArgs e)
        {
            try
            { // List of SA files for the selected orders
                Dictionary<string, string> ListOfSAFiles = new Dictionary<string, string>();
                // List of orders that will pass to TM to recreate SA file
                Dictionary<string, string> listOfOrders = new Dictionary<string, string>();

                foreach (GridDataItem item in grdOrders.SelectedItems)
                {
                    string orderId = item.GetDataKeyValue("OrderId").ToString();
                    // Get oe order at a time
                    Common.API.OrderManagement selectedOrders = new Common.API.OrderManagement(CompanyId, orderId);
                    // Check the LocationFile table if selected order already exists
                    DataTable order = Common.API.OrderManagement.OrdersInLocationFile(CompanyId, LocationId, selectedOrders.OrderNumber);
                    // if it exists, then don't add the order in command, rather retrieve file add in the file list
                    if (order.Rows.Count > 0)
                    {

                        ListOfSAFiles.Add(order.Rows[0]["fileName"].ToString(), order.Rows[0]["content"].ToString());
                    }
                    else
                    {
                        // Add order in list, so they can be send in commands to recreate SA file
                        string completeOrderXml = Common.API.OrderManagement.GetCompleteOrderXml(CurrentCompany.CompanyIdentifier, selectedOrders.OrderId);
                        listOfOrders.Add(selectedOrders.OrderNumber, completeOrderXml);
                    }
                }

                if (listOfOrders.Count > 0)
                {
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
                    settings.OmitXmlDeclaration = true;
                    System.Xml.XmlWriter writer = System.Xml.XmlTextWriter.Create(sb, settings);
                    writer.WriteStartElement("CREATESAFILE");
                    writer.WriteAttributeString("locationnumber", base.CurrentLocation.LocationIdentifier);
                    foreach (KeyValuePair<string, string> order in listOfOrders)
                    {
                        XmlDocument orderDoc = new XmlDocument();
                        orderDoc.LoadXml(order.Value);
                        // Add an attribute in complete order for each, so it can recreate SA file for the same order
                        XmlAttribute attr = orderDoc.CreateAttribute("ordernumber");
                        attr.Value = order.Key;
                        orderDoc.DocumentElement.SetAttributeNode(attr);
                        if (!String.IsNullOrEmpty(order.Value))
                        {
                            writer.WriteRaw(orderDoc.OuterXml.ToString());
                        }
                    }
                    writer.WriteEndElement();
                    writer.Close();
                    try
                    {
                        Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "sending command CREATESAFILE to recreate files for selected orders");
                        Common.Utilities.LicensingUtility.SendCommand(Locations.GetLocation(LocationId), "CREATESAFILE", sb.ToString());
                    }
                    catch (Exception ex)

                    {
                        AddNotificationError("Could not Execute CREATEFILE, command timed out");
                        Logger.Publish(ex);
                        HandleException(ex);
                    }
                }

                //get all SA files that are being recreated and saved in locationFile table through 'SAVEFILE'
                foreach (KeyValuePair<string, string> order in listOfOrders)
                {
                    DataTable dtOrder = Common.API.OrderManagement.OrdersInLocationFile(CompanyId, LocationId, order.Key);
                    if (dtOrder.Rows.Count > 0)
                    {
                        string fileName = dtOrder.Rows[0]["fileName"].ToString();
                        string content = dtOrder.Rows[0]["content"].ToString();
                        ListOfSAFiles.Add(fileName, content);
                    }
                }
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "finished creating and saving SA files for the selected orders");
                // Creates temporary path
                string tempFilePath = Common.Process.TempFileCleanUp.GetProcess().CreateTempFileForSession(Session.SessionID, "zipFiles.tmp\\");
                //Pass the path to generate Zip files for SA files for all selected orders
                string zipFileName = NEXTEP.Gateway.Common.API.ReportClasses.ZipExport.LocationFileDetails.GenerateZipFiles(ListOfSAFiles, tempFilePath, CurrentLocation.LocationIdentifier);
                Session.Add("CollectionOfSAFiles", zipFileName);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "RecreateSaFiles", "__doPostBack();", true);
            }

            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private int GetOrderNumberLength()
        {
            int orderNumberLength = 0;
            Common.API.Configuration config = new Common.API.Configuration(ConfigurationFileType.SystemXml, base.CurrentLocation);
            XmlDocument systemXml = config.Get();
            if ((systemXml != null) && (systemXml.HasChildNodes))
            {
                string length = systemXml.DocumentElement.GetAttribute("ordernumberlength");
                if (!string.IsNullOrEmpty(length))
                {
                    int parsedLength = 2;
                    //we really don't want this to fail
                    if (int.TryParse(length, out parsedLength))
                    {
                        orderNumberLength = parsedLength;
                    }
                }
            }
            return orderNumberLength;
        }

        protected void signatureRepeater_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            HiddenField hf = e.Item.FindControl("hdnSigBytes") as HiddenField;
            if (hf != null)
            {
                string val = hf.Value;
                Image img = e.Item.FindControl("sigImage") as Image;
                img.ImageUrl = "data:image;base64," + val;
            }
        }

        private void GetReceiptAndSignatures(string orderId)
        {
            DataTable ordersSignatureTable;
            DataTable ordersReceiptTable;

            DateTime startDate = DateTime.Now.Date;
            DateTime endDate = DateTime.Now.Date;

            if(Session["OrdersReceiptTable"] != null)
            {
                ordersReceiptTable = (DataTable)Session["OrdersReceiptTable"];
            }
            else
            {
                ordersReceiptTable = Common.API.OrderManagement.GetOrderReceipt(CompanyId, orderId);
            }

            if (Session["OrdersSignaturesTable"] != null)
            {
                ordersSignatureTable = (DataTable)Session["OrdersSignaturesTable"];
            }
            else
            {
                ordersSignatureTable = Common.API.OrderManagement.GetOrderSignatures(CompanyId, orderId);
                Session["OrdersSignaturesTable"] = ordersSignatureTable;
            }
        }

        //[System.Web.Script.Services.ScriptService]
        [WebMethod]
        [ScriptMethod]
        [HttpPost]
        public static string GetReceiptsAndSignatures(string companyIdentifier, string orderId)
        {
            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            serializer.MaxJsonLength = Int32.MaxValue;


            OrderReceiptAndSignature ors = new OrderReceiptAndSignature();
            companyIdentifier = Guid.Parse(companyIdentifier).ToString();
            orderId = Guid.Parse(orderId).ToString();
            DataTable receiptDt = Common.API.OrderManagement.GetOrderReceipt(companyIdentifier, orderId);
            DataTable signatureDt = Common.API.OrderManagement.GetOrderSignatures(companyIdentifier, orderId);

            ors.CustomerReceipt = receiptDt.Rows[0]["CustomerReceipt"].ToString();
            ors.KitchenReceipt = receiptDt.Rows[0]["KitchenReceipt"].ToString();

            foreach (DataRow signatureDr in signatureDt.Rows)
            {
                Signature sig = new Signature();
                sig.CardType = signatureDr["CardType"].ToString();
                sig.CardNumber = signatureDr["CardNumber"].ToString();
                sig.Amount = signatureDr["Amount"].ToString();
                sig.Base64EncodedSignatureData = signatureDr["SignatureBytes"].ToString();
                ors.Signatures.Add(sig);
            }

            return serializer.Serialize(ors);
        }

        //[System.Web.Script.Services.ScriptService]
        [WebMethod]
        [ScriptMethod]
        [HttpPost]
        public static string RemoteVoidOrder(string locationGuid, string orderNumberVal, string companyId, string orderId)
        {
            string response = "Success: Remote Void Queued";

            Users user = Users.GetCurrentLoggedInUser();
            if (user != null && user.GetRights(Common.Enumerations.Permissions.VoidOrder_Access) == Common.Enumerations.PermissionRights.Full)
            {
                Common.API.OrderManagement om = new Common.API.OrderManagement(companyId, orderId);
                Locations loc = Locations.GetLocation(locationGuid);
                XDocument commandDoc = new XDocument();
                XElement rootelement = new XElement("REMOTEVOIDORDER");
                rootelement.SetAttributeValue("orderid", om.LocationOrderId);
                rootelement.SetAttributeValue("ordernum", om.OrderNumber);
                rootelement.SetAttributeValue("source", "mynextep");
                rootelement.SetAttributeValue("totalamount", om.Total);
                rootelement.SetAttributeValue("email", user.UserName);
                rootelement.SetAttributeValue("name", (user.FirstName ?? string.Empty) + " " + (user.LastName ?? string.Empty));
                commandDoc.Add(rootelement);

                bool commandResponse = Common.Utilities.LicensingUtility.SendCommand(loc, "REMOTEVOIDORDER", commandDoc.ToString());
                if (!commandResponse) {
                    response = "Unable to void order";
                }
            }
            else
            {
                response = "Unable to void order";
            }

            //  SendRemoteVoidEmail(loc, Users.GetCurrentLoggedInUser(), companyId, orderId);
            return response;
        }

        /*
        private static void SendRemoteVoidEmail(Locations loc, Users currentUser, string companyId, string orderId)
        {
            Email.SendEmail(Email.DefaultFromEmail, currentUser.UserName, GetRemoteVoidEmailSubject(orderId, companyId), GetRemoteVoidEmailBody(currentUser.FirstName, currentUser.LastName, loc.Name, DateTime.Now, companyId, orderId));
        }

        private static string GetRemoteVoidEmailBody(string firstName, string lastName, string locationName, DateTime dateTime, string companyId, string orderId)
        {
            Common.API.OrderManagement om = new Common.API.OrderManagement(companyId, orderId);
            string successFailure = !string.IsNullOrEmpty(om.VoidOrderId) ? "Success" : "Failure";
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Name: {firstName} {lastName}");
            sb.AppendLine($"Location: {locationName}");
            sb.AppendLine($"Time: {dateTime}");
            sb.AppendLine($"Void: {successFailure}");
            return sb.ToString();
        }

        private static string GetRemoteVoidEmailSubject(string orderNumberVal, string companyId)
        {
            Common.API.OrderManagement om = new Common.API.OrderManagement(companyId, orderNumberVal);
            string successFailure = !string.IsNullOrEmpty(om.VoidOrderId) ? "Success" : "Failure";
            return $"Order # {om.OrderNumber} - Void {successFailure}";
        }

        */

        //[System.Web.Script.Services.ScriptService]
        [WebMethod]
        [ScriptMethod]
        [HttpPost]
        public static bool CanOrderBeRemoteVoided(string orderId, string orderDate, string paymentType, string companyId)
        {
            try
            {
                //don't bother check if user doesn't have rights 
                if (Users.GetCurrentLoggedInUser().GetRights(Common.Enumerations.Permissions.VoidOrder_Access) != Common.Enumerations.PermissionRights.Full)
                {
                    return false;
                }

                Common.API.OrderManagement om = new Common.API.OrderManagement(companyId, orderId);
                if (om == null || string.IsNullOrWhiteSpace(om.OrderId) || !om.IsVoidable)
                {
                    return false;
                }

                //check order time against the setting 
                decimal maxOrderAge = Properties.Settings.Default.RemoteVoidMaxOrderAge;
                if(DateTime.Now > om.OrderDate.AddHours((double)maxOrderAge))
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }

            return true;
        }

        protected void grdOrders_PreRender(object sender, EventArgs e)
        {
            foreach (GridDataItem row in ((RadGrid)sender).Items)
            {
                if (row.ItemType == GridItemType.AlternatingItem || row.ItemType == GridItemType.Item)
                {                  
                    if (row["IsNewAddedOrder"].Text.ToLower() == "true") //new created
                    {
                        SetOrdersGridColor(row, System.Drawing.Color.FromArgb(116, 116, 116));
                    }

                    if (row["IsVoidOrder"].Text.ToLower() == "true")  //void order
                    {
                        SetOrdersGridColor(row, System.Drawing.Color.Red);
                    }
                }
            }
        }

        private void SetOrdersGridColor(GridDataItem row, System.Drawing.Color color)
        {
            ((LinkButton)row.FindControl("lnkOrderId")).ForeColor = color;
            row["OrderNumber"].ForeColor = color;
            row["OrderNumberFull"].ForeColor = color;
            row["OrderDate"].ForeColor = color;
            row["OrderTotal"].ForeColor = color;
            row["PaymentType"].ForeColor = color;
            row["PcId"].ForeColor = color;
            row["OrderStatus"].ForeColor = color;
        }
    }
}

