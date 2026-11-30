using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using NEXTEP.Gateway.Common.API;
using System.Data;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Common.Enumerations;
using System.Text.RegularExpressions;

namespace NEXTEP.Gateway.Web.LaborManagement
{
    public partial class Employees : BasePage
    {
        #region Event Handlers

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                StateProvinceDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

                // Load employee list.
                if (!IsPostBack)
                {
                    //if the employee length is set in the modules make turn it on and set the validation. 
                    lengthValidator.Enabled = false;
                    string employeeNumberLength = NEXTEP.Gateway.Common.API.Modules.GetSettingByCompanyId(CurrentCompany.CompanyId, "EmployeeNumberLength", "");
                    if (!string.IsNullOrWhiteSpace(employeeNumberLength))
                    {
                        int employeeNumberLengthInt;
                        bool isInt = int.TryParse(employeeNumberLength, out employeeNumberLengthInt);
                        if (isInt)
                        {
                            lengthValidator.ErrorMessage = $"Incorrect Employee Number Length, {employeeNumberLengthInt} is the expected length.";
                            lengthValidator.ValidationExpression = "^[0-9]{" + employeeNumberLengthInt + "}$";
                            lengthValidator.Enabled = true;
                        }

                    }

                    // Activate third state here ....
                    BindEmployees();
                    ddAvailablePositions.DataSource = Common.API.Positions.GetPositionsForLocation(CurrentCompany.CompanyId, CurrentLocation.LocationIdentifier, null);
                    ddAvailablePositions.DataBind();
                    rdEffectiveDate.MinDate = DateTime.Today;
                    cbIsDefaultRate.Enabled = false;
                    cbIsDefaultRate.Checked = false;
                }

                bool alwaysNotify = false;
                if (Request.QueryString["NotifyPublish"] != null)
                {
                    bool.TryParse(Request.QueryString["NotifyPublish"], out alwaysNotify);


                }

                CheckForPublishingItems(alwaysNotify);

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                HandleException(ex);
            }
        }

        protected void btnAddEmployee_Click(object sender, EventArgs e)
        {
            // New employee.
            ShowEditor(null);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindEmployees();
        }

        protected void btnSaveEmployee_Click(object sender, EventArgs e)
        {
            // See if partial Employee Position information has been entered prior to attempting a save, which will close out the current employee
            bool employeeSaved = AddNewEmployeePosition();

            if (ViewState["EmployeeId"] == null)
            {
                if (employeeSaved || SaveEmployee())
                {
                    HandleTabs(EmployeePositionsPnl, true);
                    AddNotificationMsg("Assign Positions", "Employee must be assigned a position now.");

                    if ((!String.IsNullOrEmpty(txtFirstName.Text)) || (!String.IsNullOrEmpty(txtLastName.Text)))
                    {
                        lblTitle.Text += " - ";
                        if (!String.IsNullOrEmpty(txtFirstName.Text))
                        {
                            lblTitle.Text += txtFirstName.Text + " ";
                        }
                        if (!String.IsNullOrEmpty(txtLastName.Text))
                        {
                            lblTitle.Text += txtLastName.Text;
                        }
                    }
                }
            }
            else
            {
                if (employeeSaved || SaveEmployee())
                {
                    ShowList();
                    Response.Redirect("~/Web/LaborManagement/Menu.aspx");
                }
            }
        }

        protected void btnCancelEmployee_Click(object sender, EventArgs e)
        {
            ShowList();
            Response.Redirect("~/Web/LaborManagement/Menu.aspx");
        }

        #endregion

        #region BasePage Methods Implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.LaborManagement_EmployeeMaintenance; }

        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            //no read only view so move along...
            if (rights == Common.Enumerations.PermissionRights.ReadOnly)
            {
                btnSaveEmployee.Visible = false;
                btnAddEmployee.Visible = false;
            }
        }

        #endregion

        private void BindEmployees()
        {
            ((Parameter)EmployeeeDataSource.SelectParameters["locationIdentifier"]).DefaultValue = CurrentLocation.LocationIdentifier;
            EmployeeeDataSource.DataBind();
            dgEmployees2.DataBind();
        }

        private void ClearFields()
        {
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtSSN.Text = string.Empty;
            ddlGender.SelectedIndex = 0;
            txtDOB.Text = string.Empty;
            txtAddressLine1.Text = string.Empty;
            txtAddressLine2.Text = string.Empty;
            txtCity.Text = string.Empty;
            if (ddlState.Items.Count > 0)
            {
                ddlState.SelectedIndex = 0;
            }
            else
            {
                // Get the state data.
                StateProvinceDataSource.DataBind();
                ddlState.DataBind();
            }
            txtZip.Text = string.Empty;
            txtPhone1.Text = string.Empty;
            txtPhone2.Text = string.Empty;
            txtPhone3.Text = string.Empty;
            txtMobilePhone1.Text = string.Empty;
            txtMobilePhone2.Text = string.Empty;
            txtMobilePhone3.Text = string.Empty;

            txtEmail.Text = string.Empty;
            if (ddlRole.Items.Count > 1)
            {
                ddlRole.SelectedIndex = 0;
            }
            else
            {
                ((Parameter)EmployeeRolesDataSource.SelectParameters["locationIdentifier"]).DefaultValue = CurrentLocation.LocationIdentifier;
                EmployeeRolesDataSource.DataBind();
                ddlRole.DataBind();
                if (ddlRole.Items.Count <= 0)
                {
                    AddNotificationError("No Roles were set for this location.");
                }
            }
            txtHireDate.Text = string.Empty;
            txtReleaseDate.Text = string.Empty;
            chkActive.Checked = true;
            cbCard.Checked = false;
            cbBio.Checked = false;
            btnCardReset.Visible = false;
            btnBioReset.Visible = false;
            txtEmployeeNumber.Text = string.Empty;
            txtPIN.Text = string.Empty;


            ddAvailablePositions.ClearSelection();
            cbIsPrimary.Checked = true;
            rcHourlyRate.Text = string.Empty;
            rcOvertimeRate.Text = string.Empty;
            rdEffectiveDate.MinDate = DateTime.Today;
            rdEffectiveDate.SelectedDate = DateTime.Today;

            rgPositions.Rebind();

        }


        private void Delete(string employeeId)
        {
            if (IsReadOnly)
            {
                return;
            }

            try
            {
                Employee.SQLResults result = Employee.Delete(new Guid(employeeId), base.CompanyId, base.CurrentLocation.LocationIdentifier);
                if (result == Employee.SQLResults.DeleteFail_EmployeeTiedToOrders)
                {
                    AddNotificationError("This employee is tied to placed orders and cannot be deleted. Deactivate this employee instead.");
                }

                BindEmployees();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private void ShowEditor(string employeeId)
        {
            string ssnMask = "*****";

            try
            {
                pnlList.Visible = false;
                pnlEdit.Visible = true;

                ViewState["EmployeeId"] = employeeId;

                // Start fresh.
                ClearFields();

                HandleTabs(EmployeeInfoPnl, true);


                if (employeeId == null)
                {
                    lblTitle.Text = "Add Employee";
                }
                else
                {
                    lblTitle.Text = "Edit Employee";

                    // Load the employee data.
                    Employee employee = new Employee(new Guid(employeeId), base.CompanyId);

                    if ((!String.IsNullOrEmpty(employee.FirstName)) || (!String.IsNullOrEmpty(employee.LastName)))
                    {
                        lblTitle.Text += " - ";
                        if (!String.IsNullOrEmpty(employee.FirstName))
                        {
                            lblTitle.Text += employee.FirstName + " ";
                        }
                        if (!String.IsNullOrEmpty(employee.LastName))
                        {
                            lblTitle.Text += employee.LastName;
                        }
                    }
                    txtFirstName.Text = employee.FirstName;
                    txtLastName.Text = employee.LastName;

                    if (employee.SSN != null && employee.SSN.Length > 4)
                    {
                        // We only want the last for digits to be displayed
                        int startIndex = employee.SSN.Length - 4;

                        txtSSN.Text = ssnMask + employee.SSN.Substring(startIndex);
                    }

                    ddlGender.SelectedIndex = (int)employee.Gender;
                    if (employee.DateOfBirth != null && employee.DateOfBirth != DateTime.MaxValue)
                    {
                        txtDOB.Text = employee.DateOfBirth.ToShortDateString();
                    }
                    txtAddressLine1.Text = employee.Address1;
                    txtAddressLine2.Text = employee.Address2;
                    txtCity.Text = employee.City;
                    ddlState.SelectedValue = employee.State;
                    txtZip.Text = employee.Zip;

                    txtEmployeeNumber.Text = employee.EmployeeNumber;
                    txtPIN.Text = employee.EmployeePIN;

                    rgPositions.Rebind();

                    // Parse out the phone number parts if there is enough data.
                    if (employee.Phone.Length >= 3)
                    {
                        txtPhone1.Text = employee.Phone.Substring(0, 3);
                    }
                    else
                    {
                        txtPhone1.Text = string.Empty;
                    }

                    if (employee.Phone.Length >= 6)
                    {
                        txtPhone2.Text = employee.Phone.Substring(3, 3);
                    }
                    else
                    {
                        txtPhone2.Text = string.Empty;
                    }
                    if (employee.Phone.Length >= 10)
                    {
                        txtPhone3.Text = employee.Phone.Substring(6);
                    }
                    else
                    {
                        txtPhone3.Text = string.Empty;
                    }

                    if (employee.MobilePhone.Length >= 3)
                    {
                        txtMobilePhone1.Text = employee.MobilePhone.Substring(0, 3);
                    }
                    else
                    {
                        txtMobilePhone1.Text = string.Empty;
                    }

                    if (employee.MobilePhone.Length >= 6)
                    {
                        txtMobilePhone2.Text = employee.MobilePhone.Substring(3, 3);
                    }
                    else
                    {
                        txtMobilePhone2.Text = string.Empty;
                    }
                    if (employee.MobilePhone.Length >= 10)
                    {
                        txtMobilePhone3.Text = employee.MobilePhone.Substring(6);
                    }
                    else
                    {
                        txtMobilePhone3.Text = string.Empty;
                    }

                    txtEmail.Text = employee.Email;
                    // The first item in the drop down list has been assigned when initializing this form - if the list was not empty.
                    // To modify that assignment, the following must to be satisfied:
                    //    1. The drop down list is not empty
                    //    2. The employee's role id is not an empty guid.

                    if (ddlRole.Items.Count > 0 && employee.RoleId != Guid.Empty)
                    {
                        if (ddlRole.Items.FindByValue(employee.RoleId.ToString()) != null)
                        {
                            ddlRole.SelectedValue = employee.RoleId.ToString();
                        }
                    }

                    if (employee.HireDate != null && employee.HireDate != DateTime.MaxValue)
                    {
                        txtHireDate.Text = employee.HireDate.ToShortDateString();
                        rdEffectiveDate.MinDate = employee.HireDate;
                        rdEffectiveDate.SelectedDate = employee.HireDate;
                    }

                    if (employee.ReleaseDate != null && employee.ReleaseDate != DateTime.MaxValue)
                    {
                        txtReleaseDate.Text = employee.ReleaseDate.ToShortDateString();
                    }

                    chkActive.Checked = employee.Active;

                    cbBio.Checked = employee.Biometrics;
                    cbCard.Checked = employee.Card;

                    btnBioReset.Visible = employee.Biometrics;
                    btnCardReset.Visible = employee.Card;


                }
            }
            catch (Exception ex)
            {
                AddNotificationError("Error Opening Employee!");
                Logger.Publish(ex);
                HandleException(ex);
            }
        }

        private void ShowList()
        {
            ViewState["EmployeeId"] = null;
            pnlList.Visible = true;
            pnlEdit.Visible = false;

            BindEmployees();
        }

        private void HandleTabs(Panel tab, bool valid)
        {
            if (!valid)
            {
                if (EmployeePositionsPnl.Visible && !ShouldValidateEmployeePositions())
                {
                    valid = true;
                }
                if (!valid)
                {
                    Page.Validate();
                    valid = Page.IsValid;
                }
            }

            if (valid)
            {
                EmployeeInfoPnl.Visible = false;
                EmployeePositionsPnl.Visible = false;
                tab.Visible = true;
            }
        }


        private bool ShouldValidateEmployeePositions()
        {
            bool shouldValidate = false;

            if (EmployeePositionsPnl.Visible)
            {
                if ((ddAvailablePositions.SelectedValue != "blank" && !String.IsNullOrEmpty(ddAvailablePositions.SelectedValue)) ||
                    !String.IsNullOrEmpty(rcHourlyRate.SelectedValue) ||
                    !String.IsNullOrEmpty(rcOvertimeRate.SelectedValue))
                {
                    shouldValidate = true;
                }
            }

            return shouldValidate;
        }


        private bool SaveEmployee(bool shouldPublish = true)
        {
            string ssn = "";

            //sanity check to prevent bad save
            if (IsReadOnly)
            {
                return false;
            }

            try
            {
                Page.Validate("EmployeeInfo");
                if (!Page.IsValid)
                {
                    return false;
                }
                if (ddlRole.SelectedIndex < 0)
                {
                    AddNotificationError("No Roles were set for this location.");
                    return false;
                }
                if (!IsValidPhoneNumber() || !IsValidMobilePhoneNumber())
                {
                    AddNotificationError("Incorrect Phone Number, either empty or \"xxx xxx xxxx\" expected.");
                    return false;
                }

                Employee employee = null;

                if (ViewState["EmployeeId"] == null)
                {
                    //add
                    employee = new Employee(base.CompanyId, base.CurrentLocation.LocationIdentifier, Guid.Empty);
                }
                else
                {
                    //update
                    employee = new Employee(new Guid(ViewState["EmployeeId"].ToString()), base.CompanyId);
                }

                ssn = txtSSN.Text;

                employee.EmployeePIN = txtPIN.Text;
                employee.EmployeeNumber = txtEmployeeNumber.Text;
                employee.FirstName = txtFirstName.Text;

                if (!ssn.Contains("*") && ssn != employee.SSN)
                {
                    employee.SSN = ssn;
                }

                employee.LastName = txtLastName.Text;
                employee.Gender = (Employee.Genders)ddlGender.SelectedIndex;
                DateTime tempDate;
                if (DateTime.TryParse(txtDOB.Text, out tempDate))
                {
                    employee.DateOfBirth = tempDate;
                }
                else
                {
                    employee.DateOfBirth = DateTime.MaxValue;
                }
                employee.Address1 = txtAddressLine1.Text;
                employee.Address2 = txtAddressLine2.Text;
                employee.City = txtCity.Text;
                employee.State = ddlState.SelectedValue;
                employee.Zip = txtZip.Text;

                employee.Phone = txtPhone1.Text + txtPhone2.Text + txtPhone3.Text;
                employee.MobilePhone = txtMobilePhone1.Text + txtMobilePhone2.Text + txtMobilePhone3.Text;

                employee.Email = txtEmail.Text;
                employee.RoleId = (ddlRole.SelectedValue == string.Empty) ? Guid.Empty : new Guid(ddlRole.SelectedValue);


                if (DateTime.TryParse(txtHireDate.Text, out tempDate))
                {
                    employee.HireDate = tempDate;
                }
                else
                {
                    employee.HireDate = DateTime.MaxValue;
                }

                if (DateTime.TryParse(txtReleaseDate.Text, out tempDate))
                {
                    employee.ReleaseDate = tempDate;
                }
                else
                {
                    employee.ReleaseDate = DateTime.MaxValue;
                }

                employee.Active = chkActive.Checked;
                employee.Biometrics = cbBio.Checked;
                employee.Card = cbCard.Checked;


                Employee.SQLResults result = employee.Save(base.CurrentUser);
                Logger.Publish(Log.LogLevel.Informational, "Employees.SaveEmployee: Employee Save Result: [" + result.ToString() + "]");
                if (result == Employee.SQLResults.SaveFail_DuplicateEmployeeNumber)
                {
                    AddNotificationError("The employee number entered is already assigned to another employee");
                    return false;
                }
                else if (result == Employee.SQLResults.SaveFail_PositionInUser)
                {
                    AddNotificationError("Positions that are on the current schedule cannot be removed.");
                    return false;
                }
                else if (result == Employee.SQLResults.SaveFail_DuplicateEmployeePIN)
                {
                    AddNotificationError("The employee PIN is already assigned to another employee.");
                    return false;
                }
                else if (result == Employee.SQLResults.Fail_Other)
                {
                    AddNotificationError("Error On Save");
                    return false;
                }
                else
                {
                    ViewState["EmployeeId"] = employee.EmployeeId;
                    ddAvailablePositions.ClearSelection();
                    rcHourlyRate.ClearSelection();
                    rcOvertimeRate.ClearSelection();

                    // Publish functionality moved to here for each save; no need for Save/Publish distinction for employees. This prevents TM/database employee position discrepancies
                    if (shouldPublish)
                    {
                        PublishEmployees();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                HandleException(ex);
            }

            return false;
        }

        private void PublishEmployees()
        {
            Employee.PublishEmployees(CurrentCompany.CompanyId, CurrentLocation.LocationIdentifier);
            EmployeeRole.PublishRoles(CurrentLocation);
        }

        private bool IsValidPhoneNumber()
        {
            return (txtPhone1.Text == string.Empty && txtPhone2.Text == string.Empty && txtPhone3.Text == string.Empty)
                || (txtPhone1.Text.Length == 3 && txtPhone2.Text.Length == 3 && txtPhone3.Text.Length == 4);
        }

        private bool IsValidMobilePhoneNumber()
        {
            return (txtMobilePhone1.Text == string.Empty && txtMobilePhone2.Text == string.Empty && txtMobilePhone3.Text == string.Empty)
                || (txtMobilePhone1.Text.Length == 3 && txtMobilePhone2.Text.Length == 3 && txtMobilePhone3.Text.Length == 4);
        }

        protected void dgEmployees2_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            string employeeId = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "ShowEmployee":
                    ShowEditor(employeeId);
                    break;
                case "DeleteEmployee":
                    Delete(employeeId);
                    break;
            }
        }

        protected void btnBioReset_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["EmployeeId"] != null)
                {
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    XmlWriter writer = XmlTextWriter.Create(sb);
                    writer.WriteStartElement("RESETVERIFICATION");
                    writer.WriteAttributeString("locationid", CurrentLocation.LocationIdentifier);
                    writer.WriteAttributeString("employeenumber", ViewState["EmployeeId"].ToString());
                    writer.WriteAttributeString("type", "biometric");
                    writer.WriteEndElement();
                    writer.Close();

                    System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                    doc.LoadXml(sb.ToString());

                    NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(CurrentCompany.CompanyIdentifier, CurrentLocation.LocationIdentifier, doc.DocumentElement);
                }
            }
            catch (Exception ex)
            {
                AddNotificationError("Employee biometrics reset failed.");
                Logger.Publish(ex);
                HandleException(ex);
            }
        }

        protected void btnCardReset_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["EmployeeId"] != null)
                {
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    XmlWriter writer = XmlTextWriter.Create(sb);
                    writer.WriteStartElement("RESETVERIFICATION");
                    writer.WriteAttributeString("locationid", CurrentLocation.LocationIdentifier);
                    writer.WriteAttributeString("employeenumber", ViewState["EmployeeId"].ToString());
                    writer.WriteAttributeString("type", "card");
                    writer.WriteEndElement();
                    writer.Close();

                    System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                    doc.LoadXml(sb.ToString());

                    NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(CurrentCompany.CompanyIdentifier, CurrentLocation.LocationIdentifier, doc.DocumentElement);
                }
            }
            catch (Exception ex)
            {
                AddNotificationError("Employee card reset failed.");
                Logger.Publish(ex);
                HandleException(ex);
            }
        }

        protected void cbBio_CheckedChanged(object sender, EventArgs e)
        {
            btnBioReset.Visible = cbBio.Checked;
        }

        protected void cbCard_CheckedChanged(object sender, EventArgs e)
        {
            btnCardReset.Visible = cbCard.Checked;
        }



        private void CheckForPublishingItems(bool alwaysNotify)
        {
            //TODO: add in employees isWaiting check
            bool isWaiting = PublishItemTracking.GetPublishItemStatus(CurrentLocation.LocationId, PublishItemCategory.EmployeeData, PublishItemType.Employees);

            if (isWaiting)
            {
                AddNotificationMsg("Publishing Status", "Employee Information is still waiting to be published!");

                MasterPage.MasterScriptManager.Services.Add(new ServiceReference("~/WebServices/PublishStatus.asmx"));
                string args = string.Concat("{", string.Format("location: '{0}', cat: {1}, type: {2}, isWaiting: true", "LaborManagement/Positions", (int)PublishItemCategory.EmployeeData, (int)PublishItemType.Employees), "}");
                Page.ClientScript.RegisterStartupScript(this.GetType(), "SystemManagement_CheckForPublishComplete", "CheckForPublishItemIsWaiting(" + args + ");", true);
            }
            else
            {
                if (alwaysNotify)
                {
                    AddNotificationMsg("Publishing Status", "No Employee Information is still waiting to be published.");
                }
            }
        }

        protected void gridPositions_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {

            Guid? employeeId = null;
            if (ViewState["EmployeeId"] != null)
            {
                if (ViewState["EmployeeId"].ToString().Length > 0)
                {
                    employeeId = new Guid(ViewState["EmployeeId"].ToString());
                }
            }

            rgPositions.DataSource = Common.API.EmployeePosition.GetEmployeePositions(base.CompanyId, this.LocationId, employeeId, true);

        }


        protected void addNewPositionBtn_Click(object sender, EventArgs e)
        {
            AddNewEmployeePosition();
        }

        // returns true if the employee was saved as a part of this process (because it's a new one)
        protected bool AddNewEmployeePosition()
        {
            bool employeeNewlySaved = false;

            try
            {
                if (ShouldValidateEmployeePositions())
                {
                    Page.Validate("PosValGroup");
                    if (Page.IsValid)
                    {
                        // Get these now since they get cleared if SaveEmployee succeeds
                        string positionId = ddAvailablePositions.SelectedValue;
                        double rate = 0;
                        double.TryParse(rcHourlyRate.Text.Replace("$", ""), out rate);
                        double overtime = 0;
                        double.TryParse(rcOvertimeRate.Text.Replace("$", ""), out overtime);
                        bool useDefaultRates = cbIsDefaultRate.Checked;
                        // If a new employee hasn't been saved yet because the user clicked over to the Position panel directly, save it now
                        bool employeeSaved = true;
                        if (ViewState["EmployeeId"] == null)
                        {
                            employeeNewlySaved = SaveEmployee(false);  // Save the new employee but don't publish yet
                            employeeSaved = employeeNewlySaved;
                        }

                        if (employeeSaved)

                        {
                            EmployeePosition.AddNewEmployeePosition(CurrentLocation.LocationId, ViewState["EmployeeId"].ToString(), positionId, rate, overtime, rdEffectiveDate.SelectedDate.Value, cbIsPrimary.Checked, useDefaultRates);

                            ddAvailablePositions.ClearSelection();
                            cbIsPrimary.Checked = true;
                            rcHourlyRate.Text = string.Empty;
                            rcHourlyRate.SelectedValue = string.Empty;
                            rcOvertimeRate.Text = string.Empty;
                            rcOvertimeRate.SelectedValue = string.Empty;
                            rdEffectiveDate.MinDate = DateTime.Today;
                            rdEffectiveDate.SelectedDate = DateTime.Today;
                            rgPositions.Rebind();

                            // This is for cases when the user has entered a new employee and position all at once and clicked Ok - the employee gets saved before the position, so Publish is delayed until both are saved.
                            if (employeeNewlySaved)
                            {
                                PublishEmployees();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }

            return employeeNewlySaved;
        }

        protected void cancelNewPosBtn_Click(object sender, EventArgs e)
        {
            ddAvailablePositions.ClearSelection();
            cbIsPrimary.Checked = true;
            rcHourlyRate.Text = string.Empty;
            rcOvertimeRate.Text = string.Empty;
            rdEffectiveDate.SelectedDate = DateTime.Today;
        }

        protected void rgDeletePosition_Click(object sender, EventArgs e)
        {
            try
            {
                EmployeePosition.Delete(CurrentCompany.CompanyId, int.Parse(((Button)sender).CommandArgument));
                rgPositions.Rebind();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void rgEndPosition_Click(object sender, EventArgs e)
        {
            try
            {
                EmployeePosition.End(CurrentCompany.CompanyId, int.Parse(((Button)sender).CommandArgument));
                rgPositions.Rebind();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnInfo_click(object sender, EventArgs e)
        {
            HandleTabs(EmployeeInfoPnl, false);
        }

        protected void btnPositions_click(object sender, EventArgs e)
        {
            HandleTabs(EmployeePositionsPnl, false);
        }

        protected void ddAvailablePositions_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindRates(ddAvailablePositions.SelectedValue);
        }

        protected void ddAvailablePositions_TextChanged(object sender, EventArgs e)
        {
            BindRates(ddAvailablePositions.SelectedValue);
        }

        private void BindRates(string position)
        {
            rcHourlyRate.Items.Clear();
            rcOvertimeRate.Items.Clear();


            // use default rates and disable the drop down for rates

            if (!string.IsNullOrEmpty(ddAvailablePositions.SelectedValue))
            {
                DataSet ds1 = Common.API.Positions.GetPositionDefaultHourlyRates(ddAvailablePositions.SelectedValue, CurrentCompany.CompanyId);
                DataSet ds2 = Common.API.Positions.GetPositionDefaultOverTimeRates(ddAvailablePositions.SelectedValue, CurrentCompany.CompanyId);
                string defaultHoyrlyRate = ds1.Tables[0].Rows[0][0].ToString();
                string defaultOverTimeeRate = ds2.Tables[0].Rows[0][0].ToString();

                if (!(String.IsNullOrEmpty(defaultHoyrlyRate) || String.IsNullOrEmpty(defaultOverTimeeRate)) && cbIsDefaultRate.Checked)
                {
                    cbIsDefaultRate.Checked = true;
                    cbIsDefaultRate.Enabled = true;
                    rcHourlyRate.Text = '$' + ds1.Tables[0].Rows[0][0].ToString();
                    rcHourlyRate.Enabled = false;
                    rcOvertimeRate.Text = '$' + ds2.Tables[0].Rows[0][0].ToString();
                    rcOvertimeRate.Enabled = false;
                }

                else if (!(String.IsNullOrEmpty(defaultHoyrlyRate) || String.IsNullOrEmpty(defaultOverTimeeRate)) && !cbIsDefaultRate.Checked)
                {
                    rcHourlyRate.Enabled = true;
                    rcHourlyRate.DataSource = EmployeePosition.GetEmployeePositionRegularRates(ddAvailablePositions.SelectedValue, CurrentCompany.CompanyId);
                    rcOvertimeRate.DataSource = EmployeePosition.GetEmployeePositionOvertimeRates(ddAvailablePositions.SelectedValue, CurrentCompany.CompanyId);
                    rcHourlyRate.DataBind();
                    rcOvertimeRate.DataBind();
                    rcOvertimeRate.Enabled = true;
                    cbIsDefaultRate.Enabled = true;
                }

                else if ((String.IsNullOrEmpty(defaultHoyrlyRate) || String.IsNullOrEmpty(defaultOverTimeeRate)))
                {

                    rcHourlyRate.Text = null;
                    rcOvertimeRate.Text = null;
                    cbIsDefaultRate.Enabled = false;
                    rcHourlyRate.DataSource = EmployeePosition.GetEmployeePositionRegularRates(ddAvailablePositions.SelectedValue, CurrentCompany.CompanyId);
                    rcOvertimeRate.DataSource = EmployeePosition.GetEmployeePositionOvertimeRates(ddAvailablePositions.SelectedValue, CurrentCompany.CompanyId);
                    rcHourlyRate.DataBind();
                    rcOvertimeRate.DataBind();
                    rcHourlyRate.Enabled = true;
                    rcOvertimeRate.Enabled = true;
                }

            }


            // Minimum date for position will be the employee's hire date if they've never held the position, otherwise today
            if (ViewState["EmployeeId"] != null)
            {
                try
                {
                    Guid employeeId;
                    object employeeGeneric = ViewState["EmployeeId"];
                    if (employeeGeneric.GetType() == typeof(System.Guid))
                    {
                        employeeId = (System.Guid)employeeGeneric;
                    }
                    else
                    {
                        employeeId = new Guid(employeeGeneric.ToString());
                    }
                    Employee employee = new Employee(employeeId, base.CompanyId);

                    DataSet employeePositions = Common.API.EmployeePosition.GetEmployeePositions(base.CompanyId, this.LocationId, employeeId, true);
                    DataRow[] positionRows = employeePositions.Tables[0].Select("PositionId='" + position + "'");

                    if (positionRows.Count() > 0)
                    {
                        rdEffectiveDate.MinDate = DateTime.Now;
                        rdEffectiveDate.SelectedDate = DateTime.Now;
                    }
                    else
                    {   // Setting effective date to the employee's hire date eliminates possibilities of entry mistakes; since they can't edit these afterward it's the safest option
                        rdEffectiveDate.MinDate = employee.HireDate;
                        rdEffectiveDate.SelectedDate = employee.HireDate;
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }
            else
            {
                DateTime hireDate;
                if (DateTime.TryParse(txtHireDate.Text, out hireDate))
                {
                    rdEffectiveDate.MinDate = hireDate;
                    rdEffectiveDate.SelectedDate = hireDate;
                }
            }
        }

        protected void dgEmployees2_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item.ItemType == Telerik.Web.UI.GridItemType.Item || e.Item.ItemType == Telerik.Web.UI.GridItemType.AlternatingItem)
            {
                if (e.Item.Cells[4].Text == "" || e.Item.Cells[4].Text == "No Primary Position!")
                {
                    e.Item.Cells[4].Style.Add("background-color", "red");
                    e.Item.Cells[4].Style.Add("font-weight", "bold");
                    e.Item.Cells[4].Style.Add("color", "black");
                }
            }
        }

        protected void cbIsDefaultRate_CheckedChanged(object sender, EventArgs e)
        {
            BindRates(ddAvailablePositions.SelectedValue);
        }

    }
}
