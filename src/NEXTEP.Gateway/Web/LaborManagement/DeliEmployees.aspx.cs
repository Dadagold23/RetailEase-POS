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

namespace NEXTEP.Gateway.Web.LaborManagement
{
    public partial class DeliEmployees : BasePage
    {
        #region Event Handlers

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                // Load employee list.
                if (!IsPostBack)
                {
                    BindEmployees();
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

        protected void btnPublish_Click(object sender, EventArgs e)
        {
            if (Employee.PublishEmployees(CurrentCompany.CompanyId, CurrentLocation.LocationIdentifier))
            {
                PublishItemTracking.TrackPublishItemChange(CurrentLocation.LocationId, PublishItemCategory.EmployeeData, PublishItemType.Employees, true);
                CheckForPublishingItems(true);
            }
            else
            {
                AddNotificationError("Error Publishing Employees!");
            }

            if (EmployeeRole.PublishRoles(CurrentLocation))
            {
                PublishItemTracking.TrackPublishItemChange(CurrentLocation.LocationId, PublishItemCategory.EmployeeData, PublishItemType.EmployeeRoles, true);
                CheckForPublishingItems(true);
            }
            else
            {
                AddNotificationError("Error Publishing Employee Roles!");
            }

        }

        protected void btnSaveEmployee_Click(object sender, EventArgs e)
        {
            if (SaveEmployee())
            {
                ShowList();
            }
        }

        protected void btnCancelEmployee_Click(object sender, EventArgs e)
        {
            ShowList();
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

            chkActive.Checked = true;
            cbCard.Checked = false;
            btnCardReset.Visible = false;
            txtPIN.Text = string.Empty;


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
            try
            {

                pnlList.Visible = false;
                pnlEdit.Visible = true;

                ViewState["EmployeeId"] = employeeId;

                // Start fresh.
                ClearFields();

                if (employeeId == null)
                {
                    lblTitle.Text = "Add Employee";
                }
                else
                {
                    lblTitle.Text = "Edit Employee";

                    // Load the employee data.
                    Employee employee = new Employee(new Guid(employeeId), base.CompanyId);

                    txtFirstName.Text = employee.FirstName;
                    txtLastName.Text = employee.LastName;


                    txtPIN.Text = employee.EmployeePIN;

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

                    chkActive.Checked = employee.Active;

                    cbCard.Checked = employee.Card;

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

            // Show publish button if there is a pending change.
            btnPublishChanges.Visible = LaborChangeTracking.GetChangeTracking(base.CompanyId, base.CurrentLocation.LocationIdentifier, LaborChangeTracking.LaborCategory.Employee).PendingChange;
        }

        private bool SaveEmployee()
        {
            //sanity check to prevent bad save
            if (IsReadOnly)
            {
                return false;
            }

            try
            {
                Page.Validate();
                if (!Page.IsValid)
                {
                    return false;
                }
                if (ddlRole.SelectedIndex < 0)
                {
                    AddNotificationError("No Roles were set for this location.");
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

                employee.EmployeePIN = txtPIN.Text;
                employee.FirstName = txtFirstName.Text;
                employee.LastName = txtLastName.Text;
                employee.EmployeeNumber = txtPIN.Text;
                employee.Gender = Employee.Genders.Male;

                employee.RoleId = (ddlRole.SelectedValue == string.Empty) ? Guid.Empty : new Guid(ddlRole.SelectedValue);

                employee.Active = chkActive.Checked;
                employee.Card = cbCard.Checked;

                Employee.SQLResults result = employee.Save(base.CurrentUser);

                if (result == Employee.SQLResults.SaveFail_DuplicateEmployeeNumber)
                {
                    AddNotificationError("The employee number/PIN entered is already assigned to another employee");
                    return false;
                }
                else if (result == Employee.SQLResults.SaveFail_PositionInUser)
                {
                    AddNotificationError("Positions that are on the current schedule cannot be removed.");
                    return false;
                }
                else if (result == Employee.SQLResults.SaveFail_DuplicateEmployeePIN)
                {
                    AddNotificationError("The employee number/PIN is already assigned to another employee.");
                    return false;
                }
                else if (result == Employee.SQLResults.Fail_Other)
                {
                    AddNotificationError("Error On Save");
                    return false;
                }
                else
                {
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
    }
}
