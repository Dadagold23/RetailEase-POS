using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Web.MenuManagement;
using Telerik.Web.UI;
using System.Data;
using System.Web.SessionState;
using System.Web.Services;

namespace NEXTEP.Gateway.Web.InventoryManagement
{
    public partial class ReconcileInventory : BasePage
    {
        private const string RECONCILE_INVENTORY_TABLE = "ReconcileInventory_ReconcileInventoryTable";
        private const string TRACK_RECONCILE_CHANGES = "ReconcileInventory_ReconcileInventoryTableChanges";
		private bool _isPdfExport = false;

        #region Event Handlers

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                InitializeAll();
            }
        }

        private void InitializeAll()
        {
            ddlReconcileAsOf.Items.Clear();
            ddlReconcileAsOf.Items.Add(new ListItem("Current Date", "0"));
            ddlReconcileAsOf.Items.Add(new ListItem("Previous End of Day", "1"));
            rowEndOfDay.Visible = false;
            ddlReconcileAsOf.SelectedIndex = 0;

            SetStepState(1);

            // Make sure the current order process instance is in place, to prevent exceptions
            // from being risen when the auto complete extenders controls call the web methds.
            // - TODO: fix this crap up, this is a dumb way to do this, ideally just go against the db directly and not waste time loading the items up.
            if (CurrentMenuValues.CurrentOrderProcess == null || CurrentMenuValues.LocationId != CurrentLocation.LocationId)
            {
                CurrentMenuValues.SavedCopy = true;
                CurrentMenuValues.OrderProcessId = "";
                CurrentMenuValues.ItemEditMode = CurrentMenuValues.ItemEditModeEnum.LocalItemEdit;
                CurrentMenuValues.LocationId = CurrentLocation.LocationId;
                string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(CurrentLocation.Company, CurrentLocation.LocationId);
                CurrentMenuValues.LoadOrderProcess(CurrentCompany, true, locationMenuId);
            }

            SetStepState(1);

            DataTable inventoryReconcile = InventoryManager.GetReconcileInventoryForLocation(CompanyId, CurrentLocation.LocationIdentifier);

            if (!PrepopulateInventory())
            {
                ClearInventoryAmounts(inventoryReconcile);
            }

            Session[RECONCILE_INVENTORY_TABLE] = inventoryReconcile;
            //Start with a blank copy of the inventory reconcile table.
            Session[TRACK_RECONCILE_CHANGES] = inventoryReconcile.Clone();
            rg.Rebind();
        }

        private void ClearInventoryAmounts(DataTable inventoryValues)
        {
            foreach (DataRow row in inventoryValues.Select("IsChanged <> 1"))
            {
                row["ReceiveQuantity"] = DBNull.Value;
                row["SubQuantity"] = DBNull.Value;
                row["UseQuantity"] = DBNull.Value;
            }
        }

        private bool PrepopulateInventory()
        {
            try
            {
                string settingValue;
                settingValue = Common.API.Modules.GetSettingByCompanyId(CurrentCompany.CompanyId, "PrepopulateReconcileInventory");
                if (settingValue.Length > 0 && settingValue.ToLower() == "false")
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                //if an exception occurs, just return true as that is the most likely desired behavior.
                return true;
            }
        }

 
        protected void rgInv_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            rg.DataSource = Session[RECONCILE_INVENTORY_TABLE];
        }

        protected void rg_ItemCreated(object sender, GridItemEventArgs e)
        {
            try
            {
               
				bool received = true;
                if (e.Item is GridDataItem)
                {

                    GridDataItem item = (GridDataItem)e.Item;

                    TextBox rq = item.FindControl("rq") as TextBox;
                    TextBox sq = item.FindControl("sq") as TextBox;
                    TextBox uq = item.FindControl("uq") as TextBox;

                    sq.Visible = !(item.GetDataKeyValue("SubUnit") is DBNull || item.GetDataKeyValue("SubUnit").ToString().Length == 0);
                    uq.Visible = !(item.GetDataKeyValue("UseUnit") is DBNull || item.GetDataKeyValue("UseUnit").ToString().Length == 0);

					if (!bool.TryParse(item.GetDataKeyValue("Received").ToString(), out received))
					{
						received = false;
					}

					rq.Enabled = received;
					sq.Enabled = received;
					uq.Enabled = received;
					item.Enabled = received;

                }


                if (_isPdfExport)
                {
                    FormatGridItemForExport(e.Item, received);
                }

            }
            catch (Exception ex)
            {
                base.HandleException(ex);
            }
        }


        protected void rgConfirm_PreRender(object sender, EventArgs e)
        {

        }

        protected void rgConfirm_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            DataTable dt = (DataTable)Session[TRACK_RECONCILE_CHANGES];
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
                    
                    //color rows that are off by the threshold amount...
                    DataRowView drv = (DataRowView)e.Item.DataItem;
                    if (drv != null)
                    {
                        decimal diff = Math.Abs((decimal)drv["Difference"]);
                        decimal estimated = (decimal)drv["ReceiveUnitQuantity"];
                        bool warning = false;

                        if (estimated != 0m)
                        {
                            decimal thresholdPercent = InventoryManager.ReconcileDifferencePercentThreshold;
                            decimal percentDiff = diff / estimated;
                            warning = percentDiff >= thresholdPercent;
                        }

                        if (warning)
                        {
                            e.Item.CssClass = "rgRow gridWarningRow";
                            e.Item.ToolTip = Resources.NotificationMessages.Inventory_ReconcileWarningRow;
                        }
                    }
                }

                if (_isPdfExport)
                {
                    FormatGridItemForExport(e.Item);
                }
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
            }
        }

        protected void rgInv_PreRender(object sender, EventArgs e)
        {

        }

        public void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                //Persist previously changed inventory quantities.
                InventoryManager.PersistChangedInventoryValues((DataTable)Session[RECONCILE_INVENTORY_TABLE], (DataTable)Session[TRACK_RECONCILE_CHANGES], PrepopulateInventory());
 
                //Now fill with results of search.
                DataTable inventoryReconcile = (DataTable) InventoryManager.UpdateReconcileInventoryForLocation(
                    (System.Data.DataTable)Session[TRACK_RECONCILE_CHANGES], CompanyId, CurrentLocation.LocationIdentifier,
                    txtSearch.Text == string.Empty ? null : txtSearch.Text,
                    txtAttributeNAme.Text == string.Empty ? null : txtAttributeNAme.Text,
                    txtAttributeValue.Text == string.Empty ? null : txtAttributeValue.Text, 
                    icpItemClass.ItemClassId, icap.InventoryClassAreaId);

                if(!PrepopulateInventory())
                {
                    ClearInventoryAmounts(inventoryReconcile);
                }

                Session[RECONCILE_INVENTORY_TABLE] = inventoryReconcile;

                if (pnlStep1.Visible)
                {
                    rg.Rebind();
                }
                else if (pnlStep2.Visible)
                {
                    rgConfirm.Rebind();
                }
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
            }
        }

        public void btnBack_Click(object sender, EventArgs e)
        {
            try
            {
                SetStepState(1);
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
            }
        }

        public void rq_TextChanged(Object sender, EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            UpdateRowAmount(txt, "ReceiveQuantity");
        }

        public void sq_TextChanged(Object sender, EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            UpdateRowAmount(txt, "SubQuantity");
        }

        public void uq_TextChanged(Object sender, EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            UpdateRowAmount(txt, "UseQuantity");
        }

        private void UpdateRowAmount(TextBox txt, string column)
        {
            try
            {
                int rowIndex = int.Parse(((GridDataItem)txt.NamingContainer).GetDataKeyValue("RowNumber").ToString()) - 1;
                System.Data.DataRow dr = ((System.Data.DataTable)Session[RECONCILE_INVENTORY_TABLE]).Rows[rowIndex];
                decimal val = 0;
                if (txt.Text.Length > 0 && decimal.TryParse(txt.Text, out val))
                {
                    dr[column] = val;
                }
                else
                {
                    dr[column] = DBNull.Value;
                }

                dr["IsChanged"] = 1;

                InventoryManager.ReconcileQtyResults? result = InventoryManager.GetReconcileQuantityOnUseUnits(dr);
                if (result != null)
                {
                    dr["ActualReceiveQuantity"] = result.Value.ReceiveQty;
                }
                else
                {
                    dr["ActualReceiveQuantity"] = 0m;
                }

                decimal estimatedAmt = (decimal)dr["ReceiveUnitQuantity"];
                decimal actualAmt = (decimal)dr["ActualReceiveQuantity"];
                decimal diff = estimatedAmt - actualAmt;
                dr["Difference"] = diff;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }


        protected void btnSelect_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsReadOnly)
                {
                    return;
                }

				// Commented out because Zoup doesn't want this feature to go live yet. 
				//bool valid = true;
				//foreach (GridDataItem item in rg.Items)
				//{
				//	bool rowvalid = false;

				//	rowvalid = !item.Enabled;

				//	TextBox rq = (TextBox)item.FindControl("rq");
				//	if (rq.Visible && rq.Text != "")
				//	{
				//		rowvalid = true;
				//	}

				//	TextBox sq = (TextBox)item.FindControl("sq");
				//	if (rq.Visible && rq.Text != "")
				//	{
				//		rowvalid = true;
				//	}

				//	TextBox uq = (TextBox)item.FindControl("uq");
				//	if (rq.Visible && rq.Text != "")
				//	{
				//		rowvalid = true;
				//	}

				//	if (rowvalid == false)
				//	{
				//		valid = false;
				//		item.Style.Add("background-color", "#FFBABA");
				//	}
				//	else
				//	{
				//		item.Style.Remove("background-color");
				//	}
				//}

				//if (valid == false)
				//{
				//	AddNotificationError("You have rows with missing values. Please check for red highlighted rows and fill them out before trying again.");
				//	return;
				//}

                InventoryManager.PersistChangedInventoryValues((DataTable)Session[RECONCILE_INVENTORY_TABLE], (DataTable)Session[TRACK_RECONCILE_CHANGES], PrepopulateInventory());
                //move to step 2 to review the entered numbers and commit
                SetStepState(2);
                rgConfirm.Rebind();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsReadOnly)
                {
                    return;
                }


                //commit the entered values to the database. 
                System.Data.DataTable dt = (System.Data.DataTable)Session[TRACK_RECONCILE_CHANGES];
                List<InventoryClass> unsavedClass = InventoryManager.ReconcileInventory(base.CurrentLocation, dt, new Guid(CurrentUser.UserId), GetReconcileTimeStamp(), PrepopulateInventory());

                if (unsavedClass.Count == 0)
                {
                    Response.Redirect("~/Web/InventoryManagement/Menu.aspx");
                }
                else
                {
                    //reset page and display errors for unreconciled classes
                    bool showedExistingHeader = false;
                    bool showedGreaterThanReceiveHeader = false;

                    base.AddNotificationError("Not all inventory classes had reconciles created. All inventory classes not listed below were reconciled successfully.");

                    foreach (InventoryClass ic in unsavedClass)
                    {
                        if (ic.ReconcileFailReason == InventoryClass.UnReconciledReason.RecordsExistAfterDate)
                        {
                            if (!showedExistingHeader)
                            {
                                showedExistingHeader = true;
                                base.AddNotificationError("The following reconciles could not be created because existing inventory transactions (receives, reconciles, etc) have occurred after the reconcile date. ");
                            }
                            base.AddNotificationError(ic.ProductId + " - " + ic.Name);
                        }
                    }

                    foreach (InventoryClass ic in unsavedClass)
                    {
                        if (ic.ReconcileFailReason == InventoryClass.UnReconciledReason.ReconcileGreaterThanReceives)
                        {
                            if (!showedGreaterThanReceiveHeader)
                            {
                                showedGreaterThanReceiveHeader = true;
                                base.AddNotificationError("The following reconciles could not be created because the reconcile quantity is greater than the quantity total of all prior receives for this inventory class. An inventory class cannot be reconciled to a quantity greater than what was received.");
                            }
                            base.AddNotificationError(ic.ProductId + " - " + ic.Name);
                        }
                    }

                    InitializeAll();
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private DateTime GetReconcileTimeStamp()
        {
            if (ddlReconcileAsOf.SelectedIndex == 0)
            {
                //reconcile as of right now.
                return DateTime.Now;
            }
            else
            { 
                //reconcile as of end of day yesterday.
                DateTime yesterday = DateTime.Now.AddDays(-1);
                return new DateTime(DateTime.Now.Year, yesterday.Month, yesterday.Day, 23, 59, 59);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/InventoryManagement/Menu.aspx");
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                _isPdfExport = true;

                if (pnlStep1.Visible)
                {
                    rg.Columns.FindByUniqueName("ReceiveQuantity").Visible = false;
                    rg.Columns.FindByUniqueName("ReceiveQuantityExport").Visible = true;

                    rg.Columns.FindByUniqueName("SubQuantity").Visible = false;
                    rg.Columns.FindByUniqueName("SubQuantityExport").Visible = true;

                    rg.Columns.FindByUniqueName("UseQuantity").Visible = false;
                    rg.Columns.FindByUniqueName("UseQuantityExport").Visible = true;

					if (!PrepopulateInventory())
					{
						rg.Columns.FindByUniqueName("EstimatedQuantity").Visible = false;
					}
					
                    rg.ExportSettings.Pdf.AllowPrinting = true;
                    rg.ExportSettings.Pdf.AllowModify = true;
                    rg.ExportSettings.Pdf.DefaultFontFamily = "'Roboto'";
                    rg.ExportSettings.Pdf.PageTitle = "Reconcile Inventory - " + base.CurrentLocation.LocationIdentifier;
                    rg.ExportSettings.Pdf.Author = "mynextep.net";
                    rg.MasterTableView.ExportToPdf();
                }
                else
                {
                    rgConfirm.ExportSettings.Pdf.AllowPrinting = true;
                    rgConfirm.ExportSettings.Pdf.AllowModify = true;
                    rgConfirm.ExportSettings.Pdf.DefaultFontFamily = "'Roboto'";
                    rgConfirm.ExportSettings.Pdf.PageTitle = "Reconcile Inventory Updates - " + base.CurrentLocation.LocationIdentifier;
                    rgConfirm.ExportSettings.Pdf.Author = "mynextep.net";
                    rgConfirm.MasterTableView.ExportToPdf();
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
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
                btnSelect.Visible = false;
                btnSave.Visible = false;
                btnBack.Visible = false;
                pnlStep2.Visible = false;
            }
        }

        #endregion


        private void SetStepState(int step)
        {
            if (IsReadOnly)
            {
                return;
            }

            btnBack.Visible = (step == 2);
            btnCancel.Visible = (step == 1);
            pnlStep1.Visible = (step == 1);
            pnlStep2.Visible = (step == 2);
            btnSave.Visible = (step == 2);
            btnSelect.Visible = (step == 1);
        }


        protected void FormatGridItemForExport(GridItem item, bool received = true)
        {
            item.Style["font-family"] = "'Roboto'";

            switch (item.ItemType) //mimic a report style for the print out.
            {
                case GridItemType.Item:
                    item.Style["background-color"] = "#FFFFFF";
                    item.Style["color"] = "#000000";
                    item.Style["font-size"] = "12pt";

					if (!received)
					{
						item.Style["background-color"] = "#FFFFFF";
						item.Style["color"] = "#dddddd";
					}

                    break;
                case GridItemType.AlternatingItem:
                    item.Style["background-color"] = "#E5E5E5";
                    item.Style["color"] = "#000000";
                    item.Style["font-size"] = "12pt";
                    break;
                case GridItemType.GroupHeader:
                    item.Style["background-color"] = "#1B3E91";
                    item.Style["color"] = "#FFFFFF";
                    item.Style["font-size"] = "12pt";
                    item.Style["text-align"] = "left";
                    item.Style["vertical-align"] = "middle";
                    break;
            }
        }

        [WebMethod]
        public static void Heartbeat()
        {
            HttpContext.Current.Session["Heartbeat"] = DateTime.Now;
        }

        protected void ddlReconcileAsOf_SelectedIndexChanged(object sender, EventArgs e)
        {
            rowEndOfDay.Visible = (ddlReconcileAsOf.SelectedIndex == 1);
        }

    }
}
