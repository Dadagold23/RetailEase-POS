using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using Telerik.Web.UI;
using NEXTEP.Common.Enumerations;
using System.Web.Services;
using System.Web.Script.Services;
using System.Xml;
using System.Threading;

namespace NEXTEP.Gateway.Web.InventoryManagement
{
	public partial class ReceiveInventory : BasePage
	{
		private const string RECEIVE_INVENTORY_TABLE = "ReceiveInventoryTable";
		private const string RECEIVE_TIED_TO_PO = "ReceiveInventoryTiedToPO";
	 
		#region Event Handlers

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Initialize(null);
            }
        }

        private void Initialize(List<InventoryClass> unsavedClass)
        {
            Session["Submitting"] = null;
            Session[RECEIVE_TIED_TO_PO] = false;
            Session["ReceiveInventorySalesTax"] = 0;

            if (Request.QueryString["ReceivedInventoryId"] != null)
            {
                //If there is a received inventory id, they have come to this screen from Edit Inventory. 
                //Need to populate the grid with the previously received inventory records.
                //Also need to set whether or not they can edit, this is passed in from Edit Inventory. if the 
                //inventory was received more than 24 hours ago, it's read only.
                ReceivedInventoryId = Request.QueryString["ReceivedInventoryId"];
                Session[RECEIVE_INVENTORY_TABLE] = InventoryManager.GetReceivedInventory(CompanyId, ReceivedInventoryId);
                SetParentControlValues((DataTable)Session[RECEIVE_INVENTORY_TABLE]);

                if (((DataTable)Session[RECEIVE_INVENTORY_TABLE]).Rows.Count > 0)
                {
                    DateTime createdDate = Convert.ToDateTime(((DataTable)Session[RECEIVE_INVENTORY_TABLE]).Rows[0]["CreatedDate"]);
                    lblOriginalReceiveDate.Text = createdDate.ToString("MM/dd/yyyy hh:mm tt");
                }

                if (Request.QueryString["AllowEdit"] != null)
                {
                    AllowEdit = (Request.QueryString["AllowEdit"] == "1");
                }
                else
                {
                    AllowEdit = true;
                }

                if (unsavedClass != null && unsavedClass.Count > 0)
                {
                    base.AddNotificationError("Receive amounts for the following inventory classes could not be updated because existing inventory transactions (receives, reconciles, etc) have occurred since the original receive date. All inventory classes not listed below were updated successfully");
                    foreach(InventoryClass ic in unsavedClass)
                    {
                        base.AddNotificationError(ic.ProductId + " - " + ic.Name);
                    }
                }
            }
            else
            {
                Session[RECEIVE_INVENTORY_TABLE] = InventoryManager.InitializeReceiveInventory();
                txtStartDate.Text = DateTime.Now.ToString(ceStartDate.Format);
                AllowEdit = true;
                ReceivedInventoryId = string.Empty;
                PopulatePurchaseOrders();
            }

            dgRI.DataSource = (DataTable)Session[RECEIVE_INVENTORY_TABLE];
            dgRI.DataBind();

            // No action on this page until inventory actions are set.
            if (InventoryAction.GetAllActions(CompanyId).Tables[0].Rows.Count <= 0)
            {
                AddNotificationError("No Inventory Actions have been set yet.");
                //btnAddReceiveInventory.Enabled = false;
                btnOK.Enabled = false;
            }

            SetPageMode();

            //The purchase order management has different rights than the other options, check here to hide. We still will check rights inside each of PO the pages.
            if (RoleProvider.GetRightsForPermission(CurrentUser, Common.Enumerations.Permissions.PurchaseOrderManagement_Access) == NEXTEP.Gateway.Common.Enumerations.PermissionRights.None || Request.QueryString["ReceivedInventoryId"] != null)
            {
                HidePurchaseOrders();
            }
            else
            {
                btnReceivePurchaseOrder.Enabled = false;
                ddlPurchaseOrders.Enabled = false;
            }
        }


		private void HidePurchaseOrders()
		{
			trPurchaseOrders.Visible = false;
			trPurchaseOrderChoices.Visible = false;
		}


		private void PopulatePurchaseOrders()
		{ 
			PurchaseOrder po = new PurchaseOrder();
			ddlPurchaseOrders.DataSource = po.GetAll(this.CurrentLocation, null, null, null, PurchaseOrderStatus.Open, null, null, null);
			ddlPurchaseOrders.DataBind();
		}


		/// <summary>
		/// Check the CostDifference and QuantityDifference columns. If they are 0, return false, otherwise true.
		/// Scenario is when the user made changes, then changed it back to the original value. Those records should not
		/// show as an exception record.
		/// </summary>
		/// <param name="row"></param>
		/// <returns></returns>
		private static bool CheckForDifferences(DataRow row)
		{
			decimal costDifference;
			decimal quantityDifference;

			if(!decimal.TryParse(row["CostDifference"].ToString(), out costDifference))
			{
				costDifference = 0;
			}

			if (!decimal.TryParse(row["QuantityDifference"].ToString(), out quantityDifference))
			{
				quantityDifference = 0;
			}

			return quantityDifference != 0 || costDifference != 0;
		}


		private void RefreshScreen()
		{
			SetTotalCostLabel();
			DataTable dt = (DataTable)Session[RECEIVE_INVENTORY_TABLE];
			dt.DefaultView.RowFilter = "";
			dgRI.DataSource = dt;
			dgRI.Rebind();
		}


		protected void rgConfirm_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			DataTable dt = (DataTable)Session[RECEIVE_INVENTORY_TABLE];
			DataView dv = dt.DefaultView;
			dv.RowFilter = "IsChanged = 1";
			rgConfirm.DataSource = dv;
		}


		protected void rgConfirm_ItemCreated(object sender, GridItemEventArgs e)
		{
			try
			{
				if (e.Item is GridDataItem)
				{
					//color rows that don't match
					DataRowView drv = (DataRowView)e.Item.DataItem;
					if (drv != null)
					{
						decimal quantityDiff;
						if(!decimal.TryParse(drv["QuantityDifference"].ToString(), out quantityDiff))
						{
							quantityDiff = 0;
						}

						decimal costDiff;
						if(!decimal.TryParse(drv["CostDifference"].ToString(), out costDiff))
						{
							costDiff = 0;
						}
						
						if(costDiff != 0 || quantityDiff != 0)
						{
							e.Item.CssClass = "rgRow gridWarningRow";
							e.Item.ToolTip = Resources.NotificationMessages.Inventory_ReceivePurchaseOrderMismatch;
						}
					}
				}
			}
			catch (Exception ex)
			{
				base.HandleException(ex);
			}
		}


		protected void btnNext_Click(object sender, EventArgs e)
		{
			pnlList.Visible = false;
			pnlStep2.Visible = true;

			//If they click next, it means they are linked to a purchase order. We can't let them unlink on the review screen.
			trPurchaseOrderChoices.Disabled = true;
			chkReceiveViaPurchaseOrder.Enabled = false;
			ddlPurchaseOrders.Enabled = false;
			btnReceivePurchaseOrder.Visible = false;
			txtSalesTax.Enabled = false;
			txtInvoiceNumber.Enabled = false;
			ceStartDate.Enabled = false;

			btnBack.Visible = true;
			btnNext.Visible = false;

			SetTotalCostLabel();
			//have to rebind to force population, since the grid was hidden on page load.
			rgConfirm.Rebind();
		}


		protected void btnBack_Click(object sender, EventArgs e)
		{
			pnlList.Visible = true;
			pnlStep2.Visible = false;

			ceStartDate.Enabled = true;
			trPurchaseOrderChoices.Disabled = false;
			chkReceiveViaPurchaseOrder.Enabled = true;
			ddlPurchaseOrders.Enabled = true;
			btnReceivePurchaseOrder.Visible = true;
			txtSalesTax.Enabled = true;
			txtInvoiceNumber.Enabled = true;
			btnBack.Visible = false;
			btnNext.Visible = true;

			SetTotalCostLabel();
			SetOKButton(false);
			RefreshScreen();
		}


		private void SetOKButton(bool visible)
		{
			ScriptManager.RegisterStartupScript(this, this.GetType(), "ReceivePurchaseOrderClick", "SetButtons(" + visible.ToString().ToLower() + ");", true);
		}


		protected void btnOK_Click(object sender, EventArgs e)
		{
            bool fail = false;
            DataTable rt = (DataTable)Session[RECEIVE_INVENTORY_TABLE];
    
			if (Session["Submitting"] == null)
			{
				Session["Submitting"] = true;

				try
				{
					if (IsReadOnly || !AllowEdit)
					{
						Response.Redirect("~/Web/InventoryManagement/EditInventory.aspx", false);
						ClearSessionValues();
						return;
					}

					DateTime startDate = DateTime.Now;

                    if (rt.Rows.Count == 0)
                    {
                        AddNotificationError("Enter inventory to receive");
                        fail = true;
                    }
                    
                    //not an edit so ensure that all inventory has an amount > 0
                    if (string.IsNullOrEmpty(ReceivedInventoryId))
                    {
                        foreach (DataRow dr in rt.Rows)
                        {
                            if ((decimal)dr["ReceiveQuantity"] <= 0m)
                            {
                                InventoryClass ic = new InventoryClass(new Guid(dr["InventoryClassId"].ToString()), CurrentLocation);
                                AddNotificationError(ic.ProductId + " -" + ic.Name + " cannot be received with a zero quantity");
                                fail = true;
                            }
                        }
                    }

					if (rt.Rows.Count > 0 && !DateTime.TryParse(txtStartDate.Text, out startDate))
					{
                        fail = true;
                        AddNotificationError("If inventory has been received, Date Received is required.");
						return;
					}

                    if (!fail)
                    {

                        //if today then don't lose the time
                        if (startDate.Date.Ticks == DateTime.Now.Date.Ticks)
                        {
                            startDate = DateTime.Now;
                        }

                        decimal? salesTax = (decimal?)txtSalesTax.Value;
                        Guid? purchaseOrderId = null;
                        if (ddlPurchaseOrders.SelectedValue.Length > 0)
                        {
                            purchaseOrderId = new Guid(ddlPurchaseOrders.SelectedValue);
                        }

                        List<InventoryClass> unsavedClasses = InventoryManager.ReceiveInventory(base.CurrentLocation, rt, new Guid(CurrentUser.UserId), startDate, txtInvoiceNumber.Text, salesTax, ReceivedInventoryId, purchaseOrderId);

                        if (chkReceiveViaPurchaseOrder.Checked && ddlPurchaseOrders.SelectedValue.Length > 0)
                        {
                            PurchaseOrder po = new PurchaseOrder();
                            po.ReceiveInventoryFromPurchaseOrder(new Guid(ddlPurchaseOrders.SelectedValue), rt, this.CompanyId, new Guid(this.UserId));
                        }

                        if (ReceivedInventoryId.Length > 0)
                        {
                            if (unsavedClasses.Count > 0)
                            {
                                Initialize(unsavedClasses);
                            }
                            else
                            {
                                Response.Redirect("~/Web/InventoryManagement/EditInventory.aspx", false);
                            }
                        }
                        else
                        {
                            Response.Redirect("~/Web/InventoryManagement/Menu.aspx", false);
                        }

                        ClearSessionValues();
                    }

				}
				catch (System.Threading.ThreadAbortException)
				{
				}
				catch (Exception ex)
				{
					Logger.Publish(ex);
				}

				Session["Submitting"] = null;

                if (fail)
                {
                    dgRI.DataSource = rt;
                    dgRI.DataBind();
                }
			}
			else
			{
				Logger.Publish(Log.LogLevel.Informational, "Receive Inventory Session['Submitting'] is not null");
			}
		}


		protected void btnCancel_Click(object sender, EventArgs e)
		{
			try
			{
			   
				if (ReceivedInventoryId.Length == 0)
				{
					Response.Redirect("~/Web/InventoryManagement/Menu.aspx", false);
				}
				else
				{ 
					//they came in from edit inventory, send them back there.
					Response.Redirect("~/Web/InventoryManagement/EditInventory.aspx", false);
				}
				ClearSessionValues();

			}
			
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}


		[WebMethod(true)]
		[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
		public static string SalesTaxChanged(decimal tax)
		{
			try{
				HttpContext.Current.Session["ReceiveInventorySalesTax"] = tax;
				return (String.Format("{0:c}", GetRunningTotalCost()));
			} catch(Exception ex) {
				Logger.Publish(ex);
				return "";
			}
		}

		#endregion


		#region BasePage Methods Implementation

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.InventoryManagement_Access; }
		}

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{
			if (rights == Common.Enumerations.PermissionRights.ReadOnly)
			{
				btnOK.Visible = false;
				//btnAddReceiveInventory.Visible = false;

			}
		}

		#endregion

		#region Properties

		public static string ReceivedInventoryId
		{
			get
			{
                if (HttpContext.Current != null && HttpContext.Current.Session["ReceivedInventoryId"] != null)
				{
                    return HttpContext.Current.Session["ReceivedInventoryId"].ToString();
				}

				return string.Empty;
			}
			set
			{
                HttpContext.Current.Session["ReceivedInventoryId"] = value;
			}
		}

		public bool AllowEdit
		{
			get
			{
				if (Session["AllowEdit"] != null)
				{
					return (bool)Session["AllowEdit"];
				}
				
				return true;
			}
			set
			{
				Session["AllowEdit"] = value;
			}
		}

		#endregion

		#region Private Methods

		private void SetTotalCostLabel()
		{
			lblTotalCost.Text = String.Format("{0:c}", GetRunningTotalCost());
		}

		private void SetPageMode()
		{
			string clientClickMessage = string.Empty;
            rowEditInfo.Visible = (ReceivedInventoryId != string.Empty);
			if (!AllowEdit)
			{
				txtInvoiceNumber.Enabled = false;
				txtSalesTax.Enabled = false;
				ceStartDate.Enabled = false;
				txtStartDate.Enabled = false;
				addInventoryRecords.Visible = false;
				clientClickMessage = "return true;";
                lblWarning.Visible = false;
			}
			else
			{
                if (ReceivedInventoryId != string.Empty)
				{
					addInventoryRecords.Visible = false;
                    lblWarning.Visible = true;
                }
                else
                {
                    addInventoryRecords.Visible = true;
                    lblWarning.Visible = false;
                }

				if (ReceivedInventoryId.Length == 0)
				{
					clientClickMessage = "return confirm('Cancel changes and return to the main menu without saving?');";
				}
				else
				{
					clientClickMessage = "return confirm('Cancel changes and return to the inventory search without saving?');";
				}
			}
			btnCancel.OnClientClick = clientClickMessage;
		}

		//Set the invoice number and sales tax value, this means they are editing a previously entered set of inventory.
		private void SetParentControlValues(DataTable receivedInventoryRecords)
		{
			if (receivedInventoryRecords.Rows.Count > 0)
			{
			   
				txtInvoiceNumber.Text = receivedInventoryRecords.Rows[0]["InvoiceNumber"].ToString();
				double salesTax;
				if (Double.TryParse(receivedInventoryRecords.Rows[0]["SalesTax"].ToString(), out salesTax))
				{
					txtSalesTax.Value = salesTax;
					Session["ReceiveInventorySalesTax"] = salesTax;
				}
				DateTime receivedDate;
				if (DateTime.TryParse(receivedInventoryRecords.Rows[0]["DateReceived"].ToString(), out receivedDate))
				{
					txtStartDate.Text = String.Format("{0:MM/dd/yyyy}", receivedDate);
				}
				txtStartDate.Enabled = false;
				ceStartDate.Enabled = false;


				SetTotalCostLabel();
			}
		}

		private void ShowList()
		{
			pnlList.Visible = true;
		}

		private static decimal GetRunningTotalCost()
		{
			decimal totalCost = 0;
			try
			{
				System.Data.DataRowCollection rows = ((System.Data.DataTable)HttpContext.Current.Session[RECEIVE_INVENTORY_TABLE]).Rows;
				foreach (DataRow r in rows)
				{ 
					decimal rowCost = 0;
					decimal numberOfUnits = 0;
					if (Decimal.TryParse(r["Cost"].ToString(), out rowCost) && Decimal.TryParse(r["ReceiveQuantity"].ToString(), out numberOfUnits))
					{
						totalCost += (rowCost * numberOfUnits);
					}
				}

				decimal salesTax = 0;
				if (HttpContext.Current.Session["ReceiveInventorySalesTax"] != null)
				{
					Decimal.TryParse(HttpContext.Current.Session["ReceiveInventorySalesTax"].ToString(), out salesTax);
					totalCost += salesTax;
				}

			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
			return totalCost;
		}

		protected void btnReceivePurchaseOrder_Click(Object sender, EventArgs e)
		{
			if (ddlPurchaseOrders.SelectedValue.Length > 0)
			{
				//Clear out existing items that were already added.
				DataTable rt = (DataTable)Session[RECEIVE_INVENTORY_TABLE];
				rt.Rows.Clear();

				PurchaseOrderItem poi = new PurchaseOrderItem();
				poi.CompanyId = this.CompanyId;
				poi.PurchaseOrderId = new Guid(ddlPurchaseOrders.SelectedValue);
				DataSet purchaseOrderItems = poi.GetAll();

			  // PurchaseOrderId
			  //  PurchaseOrderItemId

				foreach (DataRow row in purchaseOrderItems.Tables[0].Rows)
				{
					InventoryClass ic = new InventoryClass(new Guid(row["InventoryClassId"].ToString()), this.CurrentLocation);
					decimal quantity;
					decimal cost;
					decimal.TryParse(row["Quantity"].ToString(), out quantity);
					decimal.TryParse(row["Cost"].ToString(), out cost);

					InventoryManager.AddReceiveInventory(rt, ic, quantity, cost, row["PurchaseOrderItemId"].ToString());
				}

				SetTotalCostLabel();
				dgRI.DataSource = rt;
				dgRI.DataBind();
				btnNext.Visible = true;
				SetOKButton(false);

				Session[RECEIVE_TIED_TO_PO] = true;
			}
		}

		private void ClearSessionValues()
		{
			Session["ReceiveInventorySalesTax"] = null;
			Session["ReceivedInventoryId"] = null;
			Session["AllowEdit"] = null;
		}

		#endregion

		[WebMethod(true)]
		public static void TiedToPO(string tied)
		{
			try
			{
				HttpContext.Current.Session[RECEIVE_TIED_TO_PO] = (tied != null && tied.ToLower() == "true");
			} catch(Exception ex) {
				Logger.Publish(ex);
			}
		}


		[WebMethod(true)]
		public static decimal GetInventoryCost(string inventoryClassId)
		{
			try
			{
				if (inventoryClassId == null || inventoryClassId.Length == 0)
				{
					return 0m;
				}

				double cost = InventoryManager.GetLastInventoryCost(inventoryClassId, HttpContext.Current.Session["CompanyId"].ToString(), HttpContext.Current.Session["LocationId"].ToString());
				return (decimal)cost;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return (decimal)0;
			}
		}


		[WebMethod(true)]
		[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
		public static ReceivedCostValues QtyChanged(string val, string row)
		{
			ReceivedCostValues result = new ReceivedCostValues();
			
			try
			{
				int rowIndex = int.Parse(row);
				System.Data.DataRow dr = ((System.Data.DataTable)HttpContext.Current.Session[RECEIVE_INVENTORY_TABLE]).Rows[rowIndex];
				
				decimal quauntity;
				if (!decimal.TryParse(val, out quauntity))
				{
					quauntity = 0m;
				}

				decimal cost;
				if (!decimal.TryParse(dr["Cost"].ToString(), out cost))
				{
					cost = 0m;
				}

				dr["ReceiveQuantity"] = quauntity;
				dr["CostForClassId"] = cost * quauntity;

				if (HttpContext.Current.Session[RECEIVE_TIED_TO_PO] != null && (bool)HttpContext.Current.Session[RECEIVE_TIED_TO_PO])
				{
					decimal purchaseOrderQuantity;
					if (!decimal.TryParse(dr["PurchaseOrderQuantity"].ToString(), out purchaseOrderQuantity))
					{
						purchaseOrderQuantity = 0;
					}

					dr["QuantityDifference"] = quauntity - purchaseOrderQuantity;
					dr["IsChanged"] = CheckForDifferences(dr);
				}
				else
				{
					//If not using purchase orders, and they changed the receive quantity, mark as such.
					//This is used when editing inventory to only process records that were changed.
					dr["IsChanged"] = true;
				}

				result.ItemCost = cost * quauntity;
				result.TotalCost = GetRunningTotalCost();
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}

			return result;
		}


		[WebMethod(true)]
		[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
		public static string GetRunningTotalCostJSON()
		{
			try
			{
				return String.Format("{0:c}", GetRunningTotalCost());
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return "";
			}
		}


		[WebMethod(true)]
		[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
		public static ReceivedCostValues CostChanged(string val, string row)
		{
			ReceivedCostValues result = new ReceivedCostValues();
			try
			{
				//pull out the cost
				int rowIndex = int.Parse(row);
				System.Data.DataRow dr = ((System.Data.DataTable)HttpContext.Current.Session[RECEIVE_INVENTORY_TABLE]).Rows[rowIndex];
				decimal cost;
				if (!decimal.TryParse(val, out cost))
				{
					cost = 0m;
				}
				decimal quantity;
				if (!decimal.TryParse(dr["ReceiveQuantity"].ToString(), out quantity))
				{
					quantity = 0m;
				}
				dr["Cost"] = cost;
				dr["CostForClassId"] = cost * quantity;

				if (HttpContext.Current.Session[RECEIVE_TIED_TO_PO] != null && (bool)HttpContext.Current.Session[RECEIVE_TIED_TO_PO])
				{
					decimal purchaseOrderCost = 0;
					if (dr.Table.Columns.Contains("PurchaseOrderCost"))
					{
						if (!decimal.TryParse(dr["PurchaseOrderCost"].ToString(), out purchaseOrderCost))
						{
							purchaseOrderCost = 0;
						}
					}

					dr["CostDifference"] = cost - purchaseOrderCost;
					dr["IsChanged"] = CheckForDifferences(dr);

				}
				else
				{
					//If not using purchase orders, and they changed the cost, mark as such.
					//This is used when editing inventory, to only process records that were changed.
					dr["IsChanged"] = true;
				}

				result.ItemCost = cost * quantity;
				result.TotalCost = GetRunningTotalCost();

			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}

			return result;
		}

		[WebMethod(true)]
		[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
		public static List<ReceiveInventoryClass> RefreshGrid()
		{
			try
			{
				DataTable ReceiveInventoryTable = (DataTable)HttpContext.Current.Session[RECEIVE_INVENTORY_TABLE];
				return BuildInventoryList(ReceiveInventoryTable);
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				throw;
			}
		}


		[WebMethod(true)]
		[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
		public static List<ReceiveInventoryClass> AddItem(Guid id, decimal quant, decimal cost)
		{
			DataTable ReceiveInventoryTable = null;

			try{

                if (string.IsNullOrEmpty(ReceivedInventoryId))
                {
					ReceiveInventoryTable = (DataTable)HttpContext.Current.Session[RECEIVE_INVENTORY_TABLE];
                    Locations loc = Locations.GetLocation(HttpContext.Current.Session["LocationId"].ToString());
                    InventoryClass ic = new InventoryClass(id, loc);
					InventoryManager.AddReceiveInventory(ReceiveInventoryTable, ic, quant, cost, null);

					return BuildInventoryList(ReceiveInventoryTable);
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, "ReceiveInventory - unable to add items to inventory that is in edit mode. id: " + ReceivedInventoryId);
					return null;
                }
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				throw;
			}
		}


        [WebMethod(true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<ReceiveInventoryClass> RemoveItem(string index)
        {
            DataTable receiveTable = null;

            try
            {

                if (string.IsNullOrEmpty(ReceivedInventoryId))
                {
                    int i = int.Parse(index.Split('_')[1]);
                    receiveTable = (DataTable)HttpContext.Current.Session[RECEIVE_INVENTORY_TABLE];
                    receiveTable.Rows.RemoveAt(i);
                    return BuildInventoryList(receiveTable);
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, "ReceiveInventory - unable to add items to inventory that is in edit mode. id: " + ReceivedInventoryId);
                    return null;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                throw;
            }
        }


		private static List<ReceiveInventoryClass> BuildInventoryList(DataTable ReceiveInventoryTable)
		{
			try
			{
				if (ReceiveInventoryTable == null)
				{
					ReceiveInventoryTable = (DataTable)HttpContext.Current.Session[RECEIVE_INVENTORY_TABLE];
				}

				List<ReceiveInventoryClass> InventoryClassList = new List<ReceiveInventoryClass>();

				if (ReceiveInventoryTable != null)
				{
					foreach (DataRow x in ReceiveInventoryTable.Rows)
					{
						ReceiveInventoryClass ric = new ReceiveInventoryClass(x);
						InventoryClassList.Add(ric);
					}
				}

				return InventoryClassList;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return null;
			}
		}

		[WebMethod]
		[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
		public static void Heartbeat()
		{
			try
			{
				HttpContext.Current.Session["Heartbeat"] = DateTime.Now;
			}
			catch(Exception ex)
			{
				Logger.Publish(ex);
			}
		}

		protected void OnInventoryPromptError(object sender, EventArgs e)
		{
			Logger.Publish(Log.LogLevel.Informational, "Unknown Error in the Inventory Class Prompt");
		}

        protected void dgRI_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "remove")
                {
                    DataTable dt = (DataTable)Session[RECEIVE_INVENTORY_TABLE];
                    //remove the row for this inventory class
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[0];
                        if (dr["InventoryClassId"].ToString() == e.CommandArgument.ToString())
                        {
                            dt.Rows.RemoveAt(i);
                            break;
                        }
                    }

                    dgRI.DataSource = (DataTable)Session[RECEIVE_INVENTORY_TABLE];
                    dgRI.DataBind();

                }
            }
            catch(Exception ex)
            {
                HandleError(ex);
            }
        }
	}

	public class ReceivedCostValues
	{
		public ReceivedCostValues()
		{
			ItemCost = 0m;
			TotalCost = 0m;
		}

		public decimal ItemCost { get; set; }
		public decimal TotalCost { get; set; }
		public string ItemCostString
		{
			get
			{
				return String.Format("{0:c}", ItemCost);
			}
		}

		public string TotalCostString
		{
			get
			{
				return String.Format("{0:c}", TotalCost);
			}
		}
		
	}

	[Serializable]
	public class ReceiveInventoryClass
	{
		public ReceiveInventoryClass() { }

		public ReceiveInventoryClass(DataRow dr)
		{
			try { InventoryClassId = (Guid)dr["InventoryClassId"]; } catch { }
			try { InventoryLocationId = (Guid)dr["InventoryLocationId"]; } catch { }
			try { Name = (string)dr["Name"]; } catch { }
			try { ProductId = (string)dr["ProductId"];} catch { }
			try { ReceiveQuantity = (decimal)dr["ReceiveQuantity"];} catch { }
			try { Cost = (decimal)dr["Cost"];} catch { }
			try { Units = (string)dr["Units"];} catch { }
			try { CostForClassId = (decimal)dr["CostForClassId"]; } catch { }
			try { InventoryCostId = (UniqueId)dr["InventoryCostId"]; } catch { }
			try { IsChanged = (bool)dr["IsChanged"]; } catch { }
			try { PurchaseOrderCost = (decimal)dr["PurchaseOrderCost"]; } catch { }
			try { PurchaseOrderQuantity = (decimal)dr["PurchaseOrderQuantity"]; } catch { }
			try { CostDifference = (decimal)dr["CostDifference"]; } catch { }
			try { QuantityDifference = (decimal)dr["QuantityDifference"]; } catch { }
			try { SubRatio = (decimal)dr["SubRatio"]; } catch { }
			try { UseRatio = (decimal)dr["UseRatio"]; } catch { }
			try { SubUnit = (int)dr["SubUnit"]; } catch { }
			try { UseUnit = (int)dr["UseUnit"]; } catch { }
			try { PurchaseOrderItemId = (string)dr["PurchaseOrderItemId"]; } catch { }
			try { InventoryReceivedTransactionId = (string)dr["InventoryReceivedTransactionId"]; } catch { }
		}

		public Guid InventoryClassId { get; set; }
		public Guid InventoryLocationId { get; set; }
		public string Name { get; set; }
		public string ProductId { get; set; }
		public decimal ReceiveQuantity { get; set; }
		public decimal Cost { get; set; }
		public string Units { get; set; }
		public decimal CostForClassId { get; set; }
		public UniqueId InventoryCostId { get; set; }
		public bool IsChanged { get; set; }
		public decimal PurchaseOrderCost { get; set; }
		public decimal PurchaseOrderQuantity { get; set; }
		public decimal CostDifference { get; set; }
		public decimal QuantityDifference { get; set; }
		public decimal SubRatio { get; set; }
		public decimal UseRatio { get; set; }
		public int SubUnit { get; set; }
		public int UseUnit { get; set; }
		public string PurchaseOrderItemId { get; set; }
		public string InventoryReceivedTransactionId { get; set; }
	}
}
