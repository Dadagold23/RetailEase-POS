using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.LaborManagement
{
    public partial class ClockInOut : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulateEmployees();
                txtStart.SelectedDate = DateTime.Now.AddDays(-7).Date;
                txtEnd.SelectedDate = DateTime.Now.Date;
            }
        }

        private void PopulateEmployees()
        {
            ddlEmployee.Items.Clear();
            ddlEmployee.AppendDataBoundItems = true;
            ddlEmployee.Items.Add(new ListItem(string.Empty, string.Empty));
            ddlEmployee.DataSource = Employee.GetEmployeesForLocation(base.CurrentCompany.CompanyId, base.CurrentLocation.LocationIdentifier, false, string.Empty);
            ddlEmployee.DataBind();
        }

        protected void grdTimeEntry_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                Guid? employeeId = null;
                if (ddlEmployee.SelectedValue != string.Empty)
                {
                    employeeId = new Guid(ddlEmployee.SelectedValue);
                }

                grdTimeEntry.DataSource = EmployeeTimeEntry.SearchTimeEntry(base.CurrentLocation, employeeId, txtStart.SelectedDate.Value, txtEnd.SelectedDate.Value);
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        public DropDownList EmployeeDropDown
        {
            get
            {
                return ddlEmployee;
            }
        }

        private void ShowSaveError(int ret)
        {
            string error = "Error saving time entry";
            switch (ret)
            {
                case -1:
                    error = "Time entry cannot overlap with an existing time entry. Select a different date or time";
                    break;
            }

            base.AddNotificationError(error);
        }

        protected void grdTimeEntry_InsertCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
                GridEditableItem editedItem = e.Item as GridEditableItem;
                ClockInOutEditForm userControl = (ClockInOutEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);
                
                string error = userControl.GetValidationError();
                if (error.Length > 0)
                {
                    base.AddNotificationError(error);
                    e.Canceled = true;
                    return;
                }

                EmployeeTimeEntry te = new EmployeeTimeEntry(base.CompanyId);
                te.EmployeeId = userControl.EmployeeId;
                te.ClockInDateTime = userControl.ClockInDate.Value;
                te.ClockOutDateTime = userControl.ClockOutDate.Value;
				te.EmployeePositionId = userControl.EmployeePositionId;

                int ret = te.Save(base.CurrentUser);
                if (ret != 0)
                {
                    ShowSaveError(ret);
                    e.Canceled = true;
                }
            }
            catch (Exception ex)
            {
                {
                    e.Canceled = true;
                    base.AddNotificationError(ex.ToString());
                }
            }
        }

        protected void grdTimeEntry_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
                GridEditableItem editedItem = e.Item as GridEditableItem;
                ClockInOutEditForm userControl = (ClockInOutEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                string error = userControl.GetValidationError();
                if (error.Length > 0)
                {
                    base.AddNotificationError(error);
                    e.Canceled = true;
                    return;
                }

                EmployeeTimeEntry te = new EmployeeTimeEntry(base.CompanyId);
                te.ClockInDateTime = userControl.ClockInDate.Value;
                te.ClockOutDateTime = userControl.ClockOutDate.Value;
                te.ClockInId = userControl.ClockInId;
				te.EmployeePositionId = userControl.EmployeePositionId;

                int ret = te.Save(base.CurrentUser);
                if (ret != 0)
                {
                    ShowSaveError(ret);
                    e.Canceled = true;
                }
            }
            catch (Exception ex)
            {
                {
                    e.Canceled = true;
                    base.AddNotificationError(ex.ToString());
                }
            }
        }

        protected void grdTimeEntry_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }

                Guid clockInId = new Guid((e.Item as GridDataItem).GetDataKeyValue("ClockInId").ToString());
                EmployeeTimeEntry.Delete(CurrentLocation, clockInId, CurrentUser);
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                Logger.Publish(ex);
            }
        }

        protected void grdTimeEntry_CancelCommand(object sender, GridCommandEventArgs e)
        {

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                grdTimeEntry.Rebind();
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        
        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.LaborManagement_TimeEntry; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            grdTimeEntry.MasterTableView.CommandItemSettings.ShowAddNewRecordButton = (rights == Common.Enumerations.PermissionRights.Full);
            
        }

        protected void ddlEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            grdTimeEntry.Rebind();
        }

        protected void grdTimeEntry_ItemCommand(object source, GridCommandEventArgs e)
        {

            switch (Convert.ToString(e.CommandName))
            {

                case "InitInsert":
                    grdTimeEntry.MasterTableView.ClearEditItems();
                    break;

                case "Edit":
                    e.Item.OwnerTableView.IsItemInserted = false;
                    break;
            }
        }

        protected void grdTimeEntry_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode) 
            { 
                GridEditableItem editItem = (GridEditableItem)e.Item; 
                UserControl cntrl = (UserControl)editItem.FindControl(GridEditFormItem.EditFormUserControlID); 
                timeEntryStart.Value = (cntrl.FindControl("txtEntryStart")).ClientID; 
                timeEntryEnd.Value = (cntrl.FindControl("txtEntryEnd")).ClientID; 
            } 
        }

    }
}