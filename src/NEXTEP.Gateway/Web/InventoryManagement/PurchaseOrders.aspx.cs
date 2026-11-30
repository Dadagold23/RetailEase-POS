using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using NEXTEP.Gateway.Common.API;
using System.Data.SqlClient;
using System.Text;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Provider;
using Microsoft.Reporting.WebForms;
using System.IO;
using System.Net.Mail;

namespace NEXTEP.Gateway.Web.InventoryManagement
{
	public partial class PurchaseOrders : BasePage
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				SetLocationMaster(string.Empty, string.Empty);
				InitializeControls();

				if (Request["PurchaseOrderIds"] != null)
				{
					ViewState["CreatedPurchaseOrderIds"] = Request["PurchaseOrderIds"];
				}
				else
				{
					//If they didn't come to this page from generating purchase orders, don't need to lock the purchase orders,
					//so hide the done button.
					btnDone.Visible = false;
				}
			}
		}

		private void InitializeControls()
		{ 
			ddlStatus.Items.Add(new ListItem("", ""));
			ddlStatus.Items.Add(new ListItem("Open", PurchaseOrderStatus.Open.ToString()));
			ddlStatus.Items.Add(new ListItem("Closed", PurchaseOrderStatus.Closed.ToString()));
			ddlStatus.Items.Add(new ListItem("Exception", PurchaseOrderStatus.Exception.ToString()));
			
			if (Session["LocationMasterId"] != null)
			{
				LoadVendors(ddlVendors);
				LoadVendors(ddlVendorEntry);
			}

			SetVisiblePanel(panGrid);
			ddlVendorEntry.Enabled = false;
		}

		private void LoadVendors(DropDownList vendors)
		{
			DataSet ds = NEXTEP.Gateway.Common.API.Vendor.GetAllVendors(Session["LocationMasterId"].ToString(), this.CompanyId, string.Empty);
			AddEmptyRow(ds);
			vendors.DataSource = ds;
			vendors.DataBind();
		}

		private void AddEmptyRow(DataSet ds)
		{
			if (ds.Tables.Count > 0)
			{
				if (ds.Tables[0].Columns.Count > 0)
				{
					DataRow dr = ds.Tables[0].NewRow();
					ds.Tables[0].Rows.InsertAt(dr, 0);
				}
			}
		}

		protected void grdPurchaseOrders_ItemDataBound(object sender, GridItemEventArgs e)
		{
			try
			{
				if (e.Item is GridDataItem)
				{

					GridDataItem dataItem = e.Item as GridDataItem;
					string status = dataItem.GetDataKeyValue("Status").ToString();
					//Don't show the print exceptions link if the status of the purchase order is not exception.
					if (status != "Exception")
					{
						LinkButton printExceptions = (LinkButton)e.Item.FindControl("lnkPrintPurchaseOrderException");
						printExceptions.Visible = false;  
					}
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void grdPurchaseOrderItems_ItemDataBound(object sender, GridItemEventArgs e)
		{
			try
			{
				if (IsReadOnly)
				{
					if (e.Item is GridDataItem)
					{
					
						GridDataItem item = (GridDataItem)e.Item;
						LinkButton editButton = (LinkButton)item["EditCommandColumn"].Controls[0];
						editButton.Enabled = false;

						ImageButton deleteButton = (ImageButton)item["DeletePurchaseOrderItem"].Controls[0];
						deleteButton.Enabled = false;
					}

					if (e.Item is GridCommandItem)
					{
						LinkButton insertButton = (LinkButton)e.Item.FindControl("InitInsertButton");
						insertButton.Visible = false;
					} 
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void EditPurchaseOrder(Object sender, CommandEventArgs e)
		{
			Guid purchaseOrderId;
			if(Guid.TryParse(e.CommandArgument.ToString(), out purchaseOrderId))
			{
				PurchaseOrder poManager = new PurchaseOrder(purchaseOrderId, this.CompanyId);
				StringBuilder sb = new StringBuilder();
				lblTitle.Text = string.Empty;
				Status = poManager.Status;
				LockedForEditing = poManager.LockedForEditing;

				if (Status != PurchaseOrderStatus.Closed)
				{
					sb.Append("Edit Purchase Order #");
				}
				else
				{
					sb.Append("View Purchase Order #");
				}

				sb.Append(poManager.PurchaseOrderNumber);

				lblTitle.Text = sb.ToString();

				ddlVendorEntry.ClearSelection();
				ListItem item = ddlVendorEntry.Items.FindByValue(poManager.VendorId.ToString());

				if(item != null)
				{
					item.Selected = true;

					Vendor vendorMgr = new Vendor(this.CompanyId);
					vendorMgr.VendorId = new Guid(item.Value);
					DataSet inventoryClasses = vendorMgr.GetAllInventoryClassesAssociatedWithVendor();
					inventoryClasses.Tables[0].Columns.Remove("Name");
					icp.AvailableInventoryClasses = inventoryClasses.Tables[0];
				}

				if (poManager.VendorTermsId != null)
				{
					vtpVendorTerms.VendorTermId = (Guid)poManager.VendorTermsId;
				}

				dteDeliveryDate.SelectedDate = poManager.DeliveryDate;
				PurchaseOrderId = purchaseOrderId;
				SetVisiblePanel(panEdit);
				//Need to force rebind because grid was initially not shown.
				grdPurchaseOrderItems.Rebind();
				btnSavePurchaseOrder.Visible = !IsReadOnly;
				vtpVendorTerms.ReadOnly = IsReadOnly;
			}
		}

		protected void PrintPurchaseOrder(Object sender, CommandEventArgs e)
		{
			Common.API.Reports reportData = new NEXTEP.Gateway.Common.API.Reports(base.CompanyId, "PurchaseOrder");
			ReportSettings settings = new ReportSettings();
			settings.Report = reportData;

			SqlParameter param = new SqlParameter("PurchaseOrderId", SqlDbType.UniqueIdentifier);
			param.Value = new Guid(e.CommandArgument.ToString());

			settings.AppendDBParam(param);
			settings.CompanyIdentifier = base.CurrentCompany.CompanyIdentifier;
			settings.ReportName = "PurchaseOrder";
			settings.Format = "Text";
			Session["ReportSettings"] = settings;

			ScriptManager.RegisterClientScriptBlock((Control)sender, this.GetType(), "PrintPurchaseOrder", "<script>myWindow=window.open('" + Page.ResolveClientUrl("~/Web/Reporting/ViewReportPopup.aspx") + "','','width=750,height=1000,top=0,left=0');myWindow.focus();</script>", false);
		}

		protected void PrintPurchaseOrderException(Object sender, CommandEventArgs e)
		{
			Common.API.Reports reportData = new NEXTEP.Gateway.Common.API.Reports(base.CompanyId, "PurchaseOrderException");
			ReportSettings settings = new ReportSettings();
			settings.Report = reportData;

			SqlParameter param = new SqlParameter("PurchaseOrderId", SqlDbType.UniqueIdentifier);
			param.Value = new Guid(e.CommandArgument.ToString());

			settings.AppendDBParam(param);
			settings.CompanyIdentifier = base.CurrentCompany.CompanyIdentifier;
			settings.ReportName = "PurchaseOrderException";
			settings.Format = "Text";
			Session["ReportSettings"] = settings;

			ScriptManager.RegisterClientScriptBlock((Control)sender, this.GetType(), "PrintPurchaseOrder", "<script>myWindow=window.open('" + Page.ResolveClientUrl("~/Web/Reporting/ViewReportPopup.aspx") + "','','width=750,height=1000,top=0,left=0');myWindow.focus();</script>", false);
		}

		protected void grdPurchaseOrders_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			try
			{
				NEXTEP.Gateway.Common.API.PurchaseOrder purchaseOrders = new Common.API.PurchaseOrder();
				
				int? purchaseOrder = null;
				int purchaseOrderValue;
				if(int.TryParse(txtPurchaseOrder.Text, out purchaseOrderValue))
				{
					purchaseOrder = purchaseOrderValue;
				}

				PurchaseOrderStatus? status = null;
				if (ddlStatus.SelectedValue.Length > 0)
				{
					PurchaseOrderStatus statusValue;
					if(PurchaseOrderStatus.TryParse(ddlStatus.SelectedValue, out statusValue))
					{
						status = statusValue;
					}
				}

				Guid? vendorId = null;
				if (ddlVendors.SelectedValue.Length > 0)
				{
					vendorId = new Guid(ddlVendors.SelectedValue);
				}

				string generatedPurchaseOrders = string.Empty;
				if (ViewState["CreatedPurchaseOrderIds"] != null)
				{
					generatedPurchaseOrders = ViewState["CreatedPurchaseOrderIds"].ToString();
				}
			  
				grdPurchaseOrders.DataSource = purchaseOrders.GetAll(this.CurrentLocation, purchaseOrder, txtStart.SelectedDate, txtEnd.SelectedDate, status, vendorId, icp.InventoryClassId, generatedPurchaseOrders);
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void DeletePurchaseOrder(object sender, EventArgs e)
		{
			try
			{
				ImageButton btn = sender as ImageButton;
				PurchaseOrder po = new PurchaseOrder();
				po.Delete(new Guid(btn.CommandArgument), this.CurrentLocation);
				grdPurchaseOrders.Rebind();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnSearch_Click(object sender, EventArgs e)
		{
			grdPurchaseOrders.Rebind();
		}

		protected void btnDone_Click(object sender, EventArgs e)
		{ 
			if (ViewState["CreatedPurchaseOrderIds"] != null)
			{
				string purchaseOrderIds = ViewState["CreatedPurchaseOrderIds"].ToString();
				foreach (string purchaseOrderId in purchaseOrderIds.Split(','))
				{
					LockPurchaseOrder(new Guid(purchaseOrderId));
				}
			}
			Response.Redirect("~/Web/InventoryManagement/Menu.aspx", false);
		}

		private void LockPurchaseOrder(Guid purchaseOrderId)
		{
			//Update the purchase orders that were just generated in the grid to be locked for editing.
			PurchaseOrder poManager = new PurchaseOrder();
			poManager.ChangedUserId = new Guid(this.UserId);
			poManager.PurchaseOrderId = purchaseOrderId;
			poManager.CompanyId = this.CompanyId;
			poManager.LockForEditing();
		}
		
		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.PurchaseOrderManagement_Access; }
		}

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
			if (rights == Common.Enumerations.PermissionRights.ReadOnly)
			{
				btnSavePurchaseOrder.Visible = false;
				grdPurchaseOrderItems.AllowAutomaticInserts = false;
			}
		}

		private void SetVisiblePanel(Panel visiblePanel)
		{
			panGrid.Visible = false;
			panEdit.Visible = false;
			visiblePanel.Visible = true;
			if (visiblePanel == panGrid)
			{
				Session["AvailableInventoryClasses"] = null;
			}
		}

		protected void btnSavePurchaseOrder_Click(Object sender, EventArgs e)
		{
			SavePurchaseOrder();
			
		}

		private void SavePurchaseOrder()
		{
			try
			{
				if (IsReadOnly)
				{
					return;
				}
				if (CheckBusinessRules())
				{
					PurchaseOrder po = new PurchaseOrder();
					po.CompanyId = this.CompanyId;
					po.PurchaseOrderId = PurchaseOrderId;
					po.DeliveryDate = dteDeliveryDate.SelectedDate.Value;
					if (vtpVendorTerms.VendorTermId != Guid.Empty)
					{
						po.VendorTermsId = vtpVendorTerms.VendorTermId;
					}
					po.VendorId = new Guid(ddlVendorEntry.SelectedValue);
					po.ChangedUserId = new Guid(this.UserId);
					po.Update();
					SetVisiblePanel(panGrid);
					grdPurchaseOrders.Rebind();        
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		private bool CheckBusinessRules()
		{
			bool returnValue = true;
			if (ddlVendorEntry.SelectedValue.Length == 0)
			{
				AddNotificationError("Enter a vendor.");
				returnValue = false;
			}

			if (dteDeliveryDate.SelectedDate == null)
			{
				AddNotificationError("Enter a delivery date.");
				returnValue = false;
			}
			else if (dteDeliveryDate.SelectedDate < System.DateTime.Now.Date)
			{
				AddNotificationError("Delivery date cannot be before today's date.");
				returnValue = false;
			}
			
			return returnValue;
		}

		protected void btnCancelPurchaseOrder_Click(Object sender, EventArgs e)
		{
			SetVisiblePanel(panGrid);
		}

		private Guid PurchaseOrderId
		{
			get { return (Guid)Session["PurchaseOrderId"]; }
			set { Session["PurchaseOrderId"] = value; }
		}

		private PurchaseOrderStatus Status
		{
			get { return (PurchaseOrderStatus)Session["PurchaseOrderStatus"]; }
			set { Session["PurchaseOrderStatus"] = value; }
		}

		protected bool EmailIsEnabled
		{
			get
			{
				if (ViewState["EmailIsEnabled"] == null)
				{
					ViewState["EmailIsEnabled"] = CurrentUser.GetRights(Common.Enumerations.Permissions.PurchaseOrderManagement_Email) == Common.Enumerations.PermissionRights.Full;
				}

				return (bool)ViewState["EmailIsEnabled"];
			}
		}

		private bool LockedForEditing
		{
			get { return (bool)Session["PurchaseOrderLockedForEditing"]; }
			set { Session["PurchaseOrderLockedForEditing"] = value; }
		}

		protected void grdPurchaseOrderItems_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			try
			{
				PurchaseOrderItem poiManager = new PurchaseOrderItem();
				poiManager.PurchaseOrderId = PurchaseOrderId;
				poiManager.CompanyId = this.CompanyId;
				grdPurchaseOrderItems.DataSource = poiManager.GetAll();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void grdPurchaseOrderItems_ItemCommand(object source, GridCommandEventArgs e)
		{

			if (IsReadOnly)
			{
				return;
			}

			switch (Convert.ToString(e.CommandName))
			{

				case "InitInsert":
					grdPurchaseOrderItems.MasterTableView.ClearEditItems();
					break;

				case "Edit":
					e.Item.OwnerTableView.IsItemInserted = false;
					break;
			}
		}

		protected void grdPurchaseOrderItems_DeleteCommand(object sender, GridCommandEventArgs e)
		{
			if (IsReadOnly)
			{
				e.Canceled = true;
				return;
			}
			PurchaseOrderItem poItem = new PurchaseOrderItem();

			Guid purchaseOrderItemId = new Guid((e.Item as GridDataItem).GetDataKeyValue("PurchaseOrderItemId").ToString());
			
			poItem.Delete(purchaseOrderItemId, this.CurrentLocation);
			grdPurchaseOrderItems.Rebind();
		}

		protected void grdPurchaseOrderItems_UpdateCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				if (this.IsReadOnly)
				{
					e.Canceled = true;
					return;
				}

				GridEditableItem editedItem = e.Item as GridEditableItem;
				PurchaseOrderItemEditForm userControl = (PurchaseOrderItemEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

				List<string> errors = userControl.GetValidationError();
				if (errors.Count > 0)
				{
					foreach (string error in errors)
					{
						base.AddNotificationError(error);
					}
					e.Canceled = true;
					return;
				}

				PurchaseOrderItem poi = new PurchaseOrderItem();
				SetCommonPurchaseOrderItemProperties(poi, userControl);
				poi.PurchaseOrderItemId = userControl.PurchaseOrderItemId;
				poi.Update();
			}
			catch (Exception ex)
			{
				e.Canceled = true;
				HandleException(ex);
			}
		}

		protected void grdPurchaseOrderItems_CancelCommand(object sender, GridCommandEventArgs e)
		{

		}

		protected void grdPurchaseOrderItems_InsertCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				if (this.IsReadOnly)
				{
					e.Canceled = true;
					return;
				}
				GridEditableItem editedItem = e.Item as GridEditableItem;
				PurchaseOrderItemEditForm userControl = (PurchaseOrderItemEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

				List<string> errors = userControl.GetValidationError();
				if (errors.Count > 0)
				{
					foreach (string error in errors)
					{
						base.AddNotificationError(error);
					}
					e.Canceled = true;
					return;
				}

				PurchaseOrderItem poi = new PurchaseOrderItem();
				SetCommonPurchaseOrderItemProperties(poi, userControl);
				poi.PurchaseOrderId = PurchaseOrderId;
				poi.Add();
			}
			catch (Exception ex)
			{
				e.Canceled = true;
				HandleException(ex);
			}
		}

		private void SetCommonPurchaseOrderItemProperties(PurchaseOrderItem item, PurchaseOrderItemEditForm control)
		{
			item.CompanyId = this.CompanyId;
			item.ChangedUserId = new Guid(this.UserId);
			item.InventoryClassId = control.InventoryClassId;
			item.Cost = control.Cost;
			item.Quantity = control.Quantity;
		}

		/// <summary>
		/// Gets whether this page is read-only.
		/// </summary>
		public override bool IsReadOnly
		{
			get
			{
				return (PageRights() == Common.Enumerations.PermissionRights.ReadOnly) || Status == PurchaseOrderStatus.Closed || LockedForEditing == true;
			}
		}

		protected void EmailPurchaseOrder(object sender, CommandEventArgs e)
		{

			try
			{
				Guid purchaseOrderId;
				if (Guid.TryParse(e.CommandArgument.ToString(), out purchaseOrderId))
				{
					PurchaseOrder poManager = new PurchaseOrder(purchaseOrderId, this.CompanyId);
					Vendor poVendor = new Vendor(poManager.VendorId.ToString(), poManager.CompanyId);

					if (!String.IsNullOrEmpty(poVendor.Email))
					{
						Common.API.Reports reportData = new NEXTEP.Gateway.Common.API.Reports(base.CompanyId, "PurchaseOrder");
						ReportSettings settings = new ReportSettings();
						settings.Report = reportData;

						SqlParameter param = new SqlParameter("PurchaseOrderId", SqlDbType.UniqueIdentifier);
						param.Value = new Guid(e.CommandArgument.ToString());

						settings.AppendDBParam(param);
						settings.CompanyIdentifier = base.CurrentCompany.CompanyIdentifier;
						settings.ReportName = "PurchaseOrder";
						settings.Format = "Text";

                        byte[] reportBytes;
                        if (settings.IsServerReport)
                        {
                            ServerReport sr = new ServerReport();
                            reportBytes = Common.API.ReportUtility.ProcessAndRenderReport(sr, settings, Common.API.ReportSettings.ReportRenderFormat.PDF);
                        }
                        else
                        {
                            LocalReport lr = new LocalReport();
                            lr.ReportPath = settings.GetFullFilePath();
                            reportBytes = Common.API.ReportUtility.ProcessAndRenderReport(lr, settings, Common.API.ReportSettings.ReportRenderFormat.PDF);
                        }                        

						if (reportBytes != null && reportBytes.Length > 0)
						{
							//standard reports are always done as an attachment
							MemoryStream stream = new MemoryStream(reportBytes);
							stream.Seek(0, SeekOrigin.Begin);
							Attachment a = new Attachment(stream, string.Format("{0} {1} Order.pdf", CurrentCompany.Name, DateTime.Now.Date.ToShortDateString()));

							MailMessage email = new MailMessage();
							email.From = new MailAddress(CurrentUser.UserName, CurrentUser.FirstName + " " + CurrentUser.LastName);
							email.ReplyToList.Add(new MailAddress(CurrentUser.UserName, CurrentUser.FirstName + " " + CurrentUser.LastName));
							email.Sender = new MailAddress("noreply@nextepsystems.com", "Nextep Systems");
							email.To.Add(poVendor.Email);
							email.Attachments.Add(a);
							email.Subject = "Testing Purchase Order Email";
							email.Body = "This is a Purchase Order Test Email";

							SmtpClient smtpc = new SmtpClient();
							smtpc.Send((MailMessage)email);
                            smtpc.Dispose();
                            radWindowManager.CssClass = "radSussess";
							radWindowManager.RadAlert(string.Format("Purchase Order {0} Email Sent to {1}", poManager.PurchaseOrderNumber, poVendor.Email), 400, 150, "Email Sent", null);
						}
						else
						{
							radWindowManager.CssClass = "radError";
							radWindowManager.RadAlert("Purchase Order Report is blank, Purchase Order not Sent!", 400, 150, "Email Failed to Send", null);
						}
					}
					else
					{
						radWindowManager.CssClass = "radError";
						radWindowManager.RadAlert("Vendor Email is blank, Purchase Order not Sent!", 400, 150, "Email Failed to Send", null);
					}

				}
			}
			catch (Exception ex)
			{
				Log.Logger.Publish(ex);
				HandleException(ex);
			}
		}
	}
}