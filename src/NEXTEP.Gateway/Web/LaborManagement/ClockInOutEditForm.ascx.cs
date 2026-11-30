using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.LaborManagement
{
    public partial class ClockInOutEditForm : NEXTEP.Gateway.WebControls.BaseUserControl
    {
        private object _dataItem = null;

        protected void Page_Load(object sender, EventArgs e)
        {
			
        }

        private void PopulateEmployees()
        {
            ddlEmployee.Items.Clear();
            ddlEmployee.DataSource = Employee.GetEmployeesForLocation(base.CurrentCompany.CompanyId, base.CurrentLocation.LocationIdentifier, false, string.Empty);
            ddlEmployee.DataBind();
        }
        
        
        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            this.DataBinding += new System.EventHandler(this.ClockInOutEditForm_DataBinding);
            base.OnInit(e);
        }

        #endregion

        public object DataItem
        {
            get
            {
                return this._dataItem;
            }
            set
            {
                this._dataItem = value;
            }
        }


        public Guid ClockInId
        {
            get
            {
                return Guid.Parse(ViewState["clockInId"].ToString());
            }
        }


        protected void ClockInOutEditForm_DataBinding(object sender, System.EventArgs e)
        {
            object clockInId = DataBinder.Eval(DataItem, "ClockInId");
            object clockInTime = DataBinder.Eval(DataItem, "ClockInTime");
            object clockOutTime = DataBinder.Eval(DataItem, "ClockOutTime");
            object employeeId = DataBinder.Eval(DataItem, "EmployeeId");
            object employeeName = DataBinder.Eval(DataItem, "EmployeeName");
			object employeePositionId = DataBinder.Eval(DataItem, "EmployeePositionId");

            if (clockInTime != DBNull.Value)
            {
                txtEntryStart.SelectedDate = (DateTime)clockInTime;
            }
            else
            {
                txtEntryStart.SelectedDate = DateTime.Now.Date;
            }

            if (clockOutTime != DBNull.Value)
            {
                txtEntryEnd.SelectedDate = (DateTime)clockOutTime;
            }
            else
            {
                txtEntryEnd.SelectedDate = DateTime.Now.Date;
            }

            if (employeeId != DBNull.Value)
            {
                ddlEmployee.Visible = false;
                lblEmployeeName.Visible = true;
                lblEmployeeName.Text = employeeName.ToString();
				BindPositions(employeeId);
            }
            else
            {
                ddlEmployee.Visible = true;
                lblEmployeeName.Visible = false;
                PopulateEmployees();
                //default to the searched on employee name if there is one 
                ClockInOut ciopage = (ClockInOut)this.Page;
                if (ciopage != null)
                {
                    string selectedEmployee = ciopage.EmployeeDropDown.SelectedValue;
                    if (selectedEmployee != null && selectedEmployee.Length > 0)
                    {
                        ddlEmployee.SelectedValue = selectedEmployee;
                    }
                }
                if (! String.IsNullOrEmpty(ddlEmployee.SelectedValue))
                {
				    BindPositions(new Guid(ddlEmployee.SelectedValue));
                }
            }

            if (clockInId != DBNull.Value)
            {
                ViewState["clockInId"] = Guid.Parse(clockInId.ToString());
                btnSave.CommandName = "Update";
            }
            else
            {
                btnSave.CommandName = "PerformInsert";
            }
			
			if (employeePositionId != DBNull.Value)
			{
				ddposition.SelectedValue = employeePositionId.ToString();
			}
        }

        /// <summary>
        /// returns non empty if there is a validation error with the entry controls
        /// </summary>
        /// <returns></returns>
        public string GetValidationError()
        {
            if (Page.IsValid)
            {
                if (txtEntryStart.SelectedDate == null)
                {
                    return "Clock in Date/Time is not valid";
                }

                if (txtEntryEnd.SelectedDate == null)
                {
                    return "Clock in Date/Time is not valid";
                }

                TimeSpan diff = txtEntryEnd.SelectedDate.Value.Subtract(txtEntryStart.SelectedDate.Value);

                if (diff.TotalHours <= 0)
                {
                    return "Clock Out must be after Clock In";
                }

                if (diff.TotalHours > 24)
                {
                    return "Number of hours entered cannot exceed 24";
                }

                if (txtEntryStart.SelectedDate > DateTime.Now.Date.AddDays(1) || txtEntryEnd.SelectedDate > DateTime.Now.Date.AddDays(1))
                {
                    return "Time entry cannot be entered for a future date";
                }

                if (ddlEmployee.Visible && (ddlEmployee.SelectedValue == null || ddlEmployee.SelectedValue == string.Empty))
                {
                    return "An employee must be selected";
                }

                // Make sure selected Employee Position is valid for this employee on the date selected
                //System.Data.DataSet ep = (System.Data.DataSet)ddposition.DataSource;
                System.Data.DataSet ep = (System.Data.DataSet)ViewState["EmployeePositions"];
                System.Data.DataRow[] dr = ep.Tables[0].Select("EmployeePositionId=" + EmployeePositionId.ToString());
                if (dr.Count() > 0)
                {
                    DateTime? effectiveDate = (DateTime?)dr[0]["EffectiveDate"];
                    DateTime? throughDate;
                    //if (dr[0]["ThroughDate"] == null)
                    if (dr[0].IsNull("ThroughDate"))
                    {
                        throughDate = txtEntryEnd.SelectedDate;
                    }
                    else
                    {
                        throughDate = (DateTime?)dr[0]["ThroughDate"];
                    }
                    
                    if (txtEntryStart.SelectedDate < effectiveDate || txtEntryEnd.SelectedDate > throughDate)
                    {
                        return "The selected Position is only valid for this employee starting " + String.Format("{0:M/d/yy}", effectiveDate) + (dr[0].IsNull("ThroughDate") ? "" : " through " + String.Format("{0:M/d/yy}", throughDate));
                    }
                }
                else
                {
                    return "A Position must be selected";
                }
            }
            else
            {
                return "invalid";
            }


            return string.Empty;
        }


        public DateTime? ClockInDate
        {
            get
            {
                return txtEntryStart.SelectedDate.Value;
            }
        }

        public DateTime? ClockOutDate
        {
            get
            {
                return txtEntryEnd.SelectedDate.Value;
            }
        }

        public Guid EmployeeId
        {
            get
            {
                return new Guid(ddlEmployee.SelectedValue);
            }
        }

		public int EmployeePositionId
		{
			get
			{
				return int.Parse(ddposition.SelectedValue);
			}
		}

		protected void ddlEmployee_SelectedIndexChanged(object sender, EventArgs e)
		{
			BindPositions(new Guid(ddlEmployee.SelectedValue));
		}

		private void BindPositions(object employeeId)
		{
			ddposition.Items.Clear();

            // Get existing EmployeePositionId in case it's a Legacy or disabled position; those will still be selectable for this one clockin
            try
            {
                System.Data.DataSet ep = null;
                if (DataBinder.Eval(DataItem, "EmployeePositionId") != null)
                {
                    object employeePositionGeneric = DataBinder.Eval(DataItem, "EmployeePositionId");
                    if (employeePositionGeneric.GetType() == typeof(int?) || employeePositionGeneric.GetType() == typeof(int))
                    {
                        int? employeePosition = (int?)employeePositionGeneric;
                        ep = EmployeePosition.GetEmployeePositions(base.CurrentCompany.CompanyId, base.CurrentLocation.LocationId, employeeId == DBNull.Value ? null : (Guid?)employeeId, true, employeePosition);
                    }

                }
                if (ep == null)
                {
                    ep = EmployeePosition.GetEmployeePositions(base.CurrentCompany.CompanyId, base.CurrentLocation.LocationId, employeeId == DBNull.Value ? null : (Guid?)employeeId, true);
                }
                ViewState["EmployeePositions"] = ep;
                FilterPositions(ep);
            }

            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
		}

        public void FilterPositions(System.Data.DataSet ep)
        {
            System.Data.DataRow[] availablePositions = ep.Tables[0].Select("effectivedate <= '" + ((DateTime)txtEntryStart.SelectedDate).ToShortDateString() + "' and (throughdate is null or throughdate >= '" + ((DateTime)txtEntryStart.SelectedDate).ToShortDateString() + "')");

            ddposition.Items.Clear();
            if (availablePositions.Count() > 0)
            {
                System.Data.DataTable availableTable = new System.Data.DataTable();
                availableTable = availablePositions.CopyToDataTable();

			    ddposition.DataSource = availableTable;
			    ddposition.DataTextField = "PositionInfo";
			    ddposition.DataValueField = "EmployeePositionId";
			    ddposition.DataBind();
                lblNoPositions.Visible = false;
            }
            else
            {
                lblNoPositions.Visible = true;
            }
        }

        // When clockin date is changed, update the available position list
        protected void txtEntryStart_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            FilterPositions((System.Data.DataSet)ViewState["EmployeePositions"]);
        }

    }
}