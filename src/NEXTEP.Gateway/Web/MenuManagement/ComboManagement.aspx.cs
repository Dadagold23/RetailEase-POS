using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.OrderProcess.Item;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class ComboManagement : BasePage
    {
        private bool IsNotCorpComboUI()
        {
            return Request.QueryString["corp"] != "true";
        }
        private bool IsCorpComboUI()
        {
            return Request.QueryString["corp"] == "true";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && !IsCorpComboUI())
            {
               btnPublishCorpCombo.Visible = false;             
            }

            #region location lock

            Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();

            pnlList.Visible = true;

            if (status.IsLocked)
            {
                Locking menuLock = Locking.GetLockByLocationId(LocationId);

                if (menuLock != null)
                {
                    if (menuLock.LockedByUser != new Guid(UserId)
                        && DateTime.Now > menuLock.LockedDate)
                    {
                        string message = String.Format(Resources.NotificationMessages.Location_NA_MenuLockedWaiting, menuLock.lockedByUserName);
                        AddNotificationMsg(Resources.NotificationMessages.Location_NA_Title, message, status.IsLocked);
                        pnlList.Visible = false;

                        return;
                    }
                }
                else
                {
                    AddNotificationError(Resources.ErrorMessages.Locking_FailedToGetLock);
                    return;
                }
            }
            #endregion
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.MenuManagement_Access; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            
        }

        protected List<Combo> ComboList
        {
            get
            {
                return CurrentMenuValues.CurrentOrderProcess.Combos.LoadCombos(CurrentMenuValues.CurrentOrderProcess.CombosXml);
            }
        }

        protected void btnPublishCorpCombos_Click(object sender, EventArgs e)
        {
            Log.Logger.Publish(Log.LogLevel.Informational, $"Publsing combos for corp list: {CurrentMenuValues.CurrentOrderProcess.Name}, {CurrentMenuValues.CurrentOrderProcess.OrderProcessId}");
            Response.Redirect("~/Web/MenuManagement/PublishCorporateItems.aspx");
        }

        protected void rgComboDefs_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                switch (Convert.ToString(e.CommandName))
                {
                    case "InitInsert":
                        rgComboDefs.MasterTableView.ClearEditItems();
                        break;

                    case "Copy":
                        if (e.Item is GridDataItem)
                        {
                            int row = e.Item.ItemIndex;

                            if (IsReadOnly)
                            {
                                e.Canceled = true;
                                return;
                            }

                            List<Combo> editComboList = ComboList;
                            List<Combo> tempComboList = ComboList;
                            Combo tempCombo = new Combo();

                            if (editComboList.Count > row)
                            {
                                tempCombo = tempComboList[row];
                                tempCombo.comboDefId = Guid.NewGuid();
                                tempCombo.comboName = tempCombo.comboName + " Copy";
                                editComboList.Add(tempCombo);

                                Combo combo = new Combo();
                                string combosXml = combo.WriteComboXml(editComboList);
                                SaveComboXml(combosXml);

                                rgComboDefs.Rebind();
                            }
                        }
                        break;
                    case "Enable":
                        if (IsReadOnly)
                        {
                            e.Canceled = true;
                            return;
                        }

                        EditComboEnable(e);
                        break;
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private void EditComboEnable(GridCommandEventArgs e)
        {
            List<Combo> editComboList = ComboList;

            if (editComboList[e.Item.ItemIndex].IsEnabled == null)
            {
                editComboList[e.Item.ItemIndex].IsEnabled = true;
            }
            else
            {
                editComboList[e.Item.ItemIndex].IsEnabled = !editComboList[e.Item.ItemIndex].IsEnabled;
            }

            Combo combo = new Combo();
            string combosXml = combo.WriteComboXml(editComboList);
            SaveComboXml(combosXml);

            rgComboDefs.Rebind();
        }

        protected void rgComboDefs_CancelCommand(object sender, GridCommandEventArgs e)
        {
            rgComboDefs.MasterTableView.ClearEditItems();
            rgComboDefs.Rebind();
        }

        protected void rgComboDefs_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            rgComboDefs.DataSource = ComboList;
        }

        protected void rgComboDefs_PreRender(object sender, EventArgs e)
        {

            if (!IsPostBack && rgComboDefs.MasterTableView.Items.Count > 1)
            {
                rgComboDefs.MasterTableView.Rebind();
            }

            int corpCount = ComboList.Where(x => x.IsCorpCombo == true).Count();
            if (Request.QueryString["corp"] != "true" && corpCount > 0)
            {
                for (int i = 0; i < rgComboDefs.Items.Count; i++)
                {
                    PopulateRowControls(rgComboDefs.Items[i], ComboList[i]);
                }
            }
            else
            {
                rgComboDefs.MasterTableView.GetColumn("EnableCol").Visible = false;
                rgComboDefs.MasterTableView.GetColumn("CorpCol").Visible = false;
            }

        }

        private void PopulateRowControls(GridDataItem row, Combo combo)
        {
            ImageButton lnkEnable = (ImageButton)row["EnableCol"].FindControl("lnkEnable");
            LinkButton lnkCopy = (LinkButton)row["CopyCol"].FindControl("lnkCopy");
            LinkButton lnkDel = (LinkButton)row["DeleteCol"].FindControl("lnkDelete");
            Image corpImage = (Image)row["CorpCol"].FindControl("corpImage");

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

            if((bool)combo.IsCorpCombo)
            {
                corpImage.ImageUrl = "~/Images/Checked.png";
                corpImage.ToolTip = "Corporate";
                lnkCopy.Visible = false;
                lnkDel.Visible = false;
            }
            else
            {
                lnkEnable.Visible = false;
                lnkEnable.ImageUrl = "~/Images/EnableDisabled.png";
                corpImage.ImageUrl = "~/Images/Checked-Blue.png";
                corpImage.ToolTip = "Location";
            }
        }

        protected void rgComboDefs_RowDrop(object sender, GridDragDropEventArgs e)
        {
            try
            {
                GridDataItem dest = e.DestDataItem;

                // cannot move to a destination that does not currently have an index
                if (dest == null)
                {
                    rgComboDefs.Rebind();
                    return;
                }

                // combo being moved
                GridDataItem source = e.DraggedItems[0];

                List<Combo> editComboList = ComboList;
                Combo srcCombo = editComboList[source.ItemIndex];

                // remove the combo being moved and insert it into the destination index
                editComboList.RemoveAt(source.ItemIndex);
                editComboList.Insert(dest.ItemIndex, srcCombo);

                // save the new order and rebind the grid
                string combosXml = srcCombo.WriteComboXml(editComboList);
                SaveComboXml(combosXml);
                rgComboDefs.Rebind();
            }

            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void rgComboDefs_InsertCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }

                GridEditableItem editedItem = e.Item as GridEditableItem;
                ComboEdit userControl = (ComboEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                string error = userControl.GetValidationError();
                if (error.Length > 0)
                {
                    base.AddNotificationError(error);
                    e.Canceled = true;
                    return;
                }

                HiddenField hdnComboDefId = (HiddenField)userControl.FindControl("hdnComboDefId");
                hdnComboDefId.Value = Guid.NewGuid().ToString();

                Common.API.Combo combo = userControl.GetCombo();
                if (combo == null)
                {
                    e.Canceled = true;
                    return;
                }

                if (IsCorpComboUI())
                {
                    combo.IsEnabled = true;
                    combo.IsCorpCombo = true;
                }

                List<Combo> newComboList = ComboList;
                newComboList.Add(combo);

                string combosXml = combo.WriteComboXml(newComboList);
                SaveComboXml(combosXml);
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                HandleException(ex);
            }
        }

        protected void rgComboDefs_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            if (ComboList == null || ComboList.Count == 0)
            {//catch the null reference before we do anything. This combo is a new combo as there are no existing and needs to be inserted. 
                rgComboDefs_InsertCommand(sender, e);
                return;
            }
            try
            {
                int row = e.Item.ItemIndex;

                if (IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
                GridEditableItem editedItem = e.Item as GridEditableItem;
                ComboEdit userControl = (ComboEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                string error = userControl.GetValidationError();
                if (error.Length > 0)
                {
                    base.AddNotificationError(error);
                    e.Canceled = true;
                    return;
                }

                Common.API.Combo updatedCombo = userControl.GetCombo();
                if (updatedCombo == null)
                {
                    e.Canceled = true;
                    return;
                }
                List<Combo> editComboList = ComboList;


                Combo originalCombo = editComboList.Where(c => c.comboDefId == updatedCombo.comboDefId).FirstOrDefault();
                if (originalCombo == null)
                {
                    // Catch the null reference. This combo is more than likely a new combo and needs to be inserted. 
                    rgComboDefs_InsertCommand(sender, e);
                    return;
                }
                if (IsCorpComboUI())
                {
                    originalCombo.IsCorpCombo = true;
                    updatedCombo.IsCorpCombo = true;
                }

                originalCombo.IsEnabled = true;
                updatedCombo.IsEnabled = true;

                originalCombo.comboDefId = updatedCombo.comboDefId;
                originalCombo.comboName = updatedCombo.comboName;
                originalCombo.comboPrice = updatedCombo.comboPrice;
                originalCombo.detail.DayPart = updatedCombo.detail.DayPart;
                originalCombo.detail.Image = updatedCombo.detail.Image;
                originalCombo.detail.MenuBoardImage = updatedCombo.detail.MenuBoardImage;
                originalCombo.receiptText = updatedCombo.receiptText;
                originalCombo.menuBoardDescription = updatedCombo.menuBoardDescription;
                originalCombo.menuBoardText = updatedCombo.menuBoardText;
                originalCombo.items = updatedCombo.items;


                string combosXml = updatedCombo.WriteComboXml(editComboList);

                SaveComboXml(combosXml);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void rgComboDefs_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                int row = e.Item.ItemIndex;

                if (IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }

                List<Combo> editComboList = ComboList;

                if (editComboList.Count > row)
                {
                    editComboList.RemoveAt(row);
                }

                Common.API.Combo combo = new Common.API.Combo();
                string combosXml = combo.WriteComboXml(editComboList);
                SaveComboXml(combosXml);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="saveToAllLocations"></param>
        /// <param name="combosXml"></param>
        private void SaveComboXml(string combosXml)
        {
            if (IsReadOnly)
            {
                return;
            }

            try
            {
                HttpContext.Current.Session["LoadedCombosXml"] = combosXml;
                CurrentMenuValues.CurrentOrderProcess.CombosXml = combosXml;
                string activeLocationMenuId = HttpContext.Current.Session["LocationMenuId"].ToString();
                Logger.Publish(Log.LogLevel.Informational, string.Format("ComboManagement.SaveComboXml - Customer: {3}, Location {0}, Item Edit Mode {1}, OP Id: {2}, LocationMenuId: {4}, new combos length: {5}",
                                                    base.CurrentLocation.LocationIdentifier,
                                                    CurrentMenuValues.ItemEditMode,
                                                    CurrentMenuValues.CurrentOrderProcess.OrderProcessId,
                                                    base.CurrentLocation.CompanyIdentifier,
                                                    activeLocationMenuId,
                                                    combosXml.Length.ToString()));

                CurrentMenuValues.CurrentOrderProcess.SaveOrderProcessRecord(true);

                //Only deals with xml files if doing a normal publish.
                if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.LocalItemEdit)
                {
                    CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true, false);
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }
    }
}