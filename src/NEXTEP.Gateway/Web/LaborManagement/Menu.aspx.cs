using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Web.LaborManagement
{
    public partial class Menu : BasePage
    {
        private const string CAPABILITIES_TO_ROLES_TABLE = "CapabilitiesToRolesTable";
        private const string EMPLOYEE_ROLES_TABLE = "EmployeeRolesTable";
        private const string BINDING_ACTION = "BindingAction";

        private enum LocationManagementArea
        {
            Employees = 0,
            EmployeeSecurity = 1,
            Positions = 2,
            Scheduling = 3,
            TimeEntry = 4,
			Overtime = 5
        }


        public override bool AllowCompanyChange
        {
            get
            {
                return true;
            }
        }

        #region Event Handlers

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Common.API.Users.SetLastModule(User.Identity.Name, "LaborManagement");

                lblPositions.Text = $"Manage { RevenueCenterLabeltext } Positions";
                lblEmployees.Text = $"Manage { RevenueCenterLabeltext } Employees";
            }

            switch (Modules.GetDataBaseTypeByCompanyIdentifier(CurrentCompany.CompanyIdentifier))
			{
				case Modules.DataBaseType.Deli:
					scheduling_menuArea.Visible = false;
					timeEntry_menuArea.Visible = false;
					positions_menuArea.Visible = false;
					break;
				case Modules.DataBaseType.Kiosk:
                    scheduling_menuArea.Visible = true;
					timeEntry_menuArea.Visible = true;
					positions_menuArea.Visible = true;
					break;
				default:
					scheduling_menuArea.Visible = true;
					timeEntry_menuArea.Visible = true;
					positions_menuArea.Visible = true;
					break;
			}

            SetControlsForPageRights(Common.Enumerations.PermissionRights.None);
            
            bool alwaysNotify = false;
			if (Request.QueryString["NotifyPublish"] != null)
			{
				bool.TryParse(Request.QueryString["NotifyPublish"], out alwaysNotify);
			}

			CheckForPublishingItems(alwaysNotify);
        }

        protected void btnEmployees_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(LocationManagementArea.Employees);
        }

        protected void lnkEmployees_Click(object sender, EventArgs e)
        {
            Navigate(LocationManagementArea.Employees);
        }

        protected void btnEmployeeSecurity_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(LocationManagementArea.EmployeeSecurity);
        }

        protected void lnkEmployeeSecurity_Click(object sender, EventArgs e)
        {
            Navigate(LocationManagementArea.EmployeeSecurity);
        }

        protected void btnPositions_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(LocationManagementArea.Positions);
        }

        protected void lnkPositions_Click(object sender, EventArgs e)
        {
            Navigate(LocationManagementArea.Positions);
        }

         protected void btnScheduling_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(LocationManagementArea.Scheduling);
        }

        protected void lnkScheduling_Click(object sender, EventArgs e)
        {
            Navigate(LocationManagementArea.Scheduling);
        }

        protected void btnTimeEntry_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(LocationManagementArea.TimeEntry);
        }

        protected void lnkTimeEntry_Click(object sender, EventArgs e)
        {
            Navigate(LocationManagementArea.TimeEntry);
        }
        
        #endregion

        #region BasePage Methods Implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.None; }
        }
        
        protected override Common.Enumerations.Permissions[] AllPermissionForView
        {
            get
            {
                Common.Enumerations.Permissions[] allPermissions = new Common.Enumerations.Permissions[6];
                allPermissions[0] = Common.Enumerations.Permissions.LaborManagement_EmployeeMaintenance;
                allPermissions[1] = Common.Enumerations.Permissions.LaborManagement_SecurityRolesandCapabilities;
                allPermissions[2] = Common.Enumerations.Permissions.LaborManagement_Positions;
                allPermissions[3] = Common.Enumerations.Permissions.LaborManagement_Scheduling;
                allPermissions[4] = Common.Enumerations.Permissions.LaborManagement_TimeEntry;
                allPermissions[5] = Common.Enumerations.Permissions.LaborManagement_OvertimeRules;

                return allPermissions;
            }
        }
        
        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            // ReadOnly and FUll access are the same for all myEmployees sections
            Common.Enumerations.PermissionRights customRights;

            // Gets the permission for employee Maintenence page
            customRights = CurrentUser.GetRights(Common.Enumerations.Permissions.LaborManagement_EmployeeMaintenance);
            employees_menuArea.Visible = (customRights == Common.Enumerations.PermissionRights.ReadOnly || customRights == Common.Enumerations.PermissionRights.Full);

            // Gets the permission for employee Security page
            customRights = CurrentUser.GetRights(Common.Enumerations.Permissions.LaborManagement_SecurityRolesandCapabilities);
            security_menuArea.Visible = (customRights == Common.Enumerations.PermissionRights.ReadOnly || customRights == Common.Enumerations.PermissionRights.Full);

            // Get the permission for employee Positions page
            customRights = CurrentUser.GetRights(Common.Enumerations.Permissions.LaborManagement_Positions);
            positions_menuArea.Visible = (customRights == Common.Enumerations.PermissionRights.ReadOnly || customRights == Common.Enumerations.PermissionRights.Full);

            // Get the permission for employee scheduling page
            customRights = CurrentUser.GetRights(Common.Enumerations.Permissions.LaborManagement_Scheduling);
            scheduling_menuArea.Visible = (customRights == Common.Enumerations.PermissionRights.ReadOnly || customRights == Common.Enumerations.PermissionRights.Full);

            // Get the permission for employee Timeentry page
            customRights = CurrentUser.GetRights(Common.Enumerations.Permissions.LaborManagement_TimeEntry);
            timeEntry_menuArea.Visible = (customRights == Common.Enumerations.PermissionRights.ReadOnly || customRights == Common.Enumerations.PermissionRights.Full);

            // Get the permission for employee OverTime Rules
            customRights = CurrentUser.GetRights(Common.Enumerations.Permissions.LaborManagement_OvertimeRules);
            overTime_menuArea.Visible = (customRights == Common.Enumerations.PermissionRights.ReadOnly || customRights == Common.Enumerations.PermissionRights.Full);
        }

        #endregion

        private void Navigate(LocationManagementArea area)
        {
            try
            {
                switch (area)
                {
                    case LocationManagementArea.Employees:
						switch (Modules.GetDataBaseTypeByCompanyIdentifier(CurrentCompany.CompanyIdentifier))
						{
							case Modules.DataBaseType.Deli:
								Response.Redirect("~/Web/LaborManagement/DeliEmployees.aspx");
								break;
							case Modules.DataBaseType.Kiosk:
								Response.Redirect("~/Web/LaborManagement/Employees.aspx");
								break;
							default:
								Response.Redirect("~/Web/LaborManagement/Employees.aspx");
								break;
						}
                        
                        break;
                    case LocationManagementArea.EmployeeSecurity:
                        Session[CAPABILITIES_TO_ROLES_TABLE] = null;
                        Session[EMPLOYEE_ROLES_TABLE] = null;
                        Session[BINDING_ACTION] = null;
                        Response.Redirect("~/Web/LaborManagement/EmployeeSecurity.aspx");
                        break;
                    case LocationManagementArea.Positions:
                        Response.Redirect("~/Web/LaborManagement/Positions.aspx");
                        break;
                    case LocationManagementArea.Scheduling:
                        Response.Redirect("~/Web/LaborManagement/EmployeeSchedule.aspx");
                        break;

                    case LocationManagementArea.TimeEntry:
                        Response.Redirect("~/Web/LaborManagement/ClockInOut.aspx");
                        break;
					case LocationManagementArea.Overtime:
						Response.Redirect("~/Web/LaborManagement/Overtime.aspx");
						break;

                }
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
        }

		private void CheckForPublishingItems(bool alwaysNotify)
		{
			//TODO: add in employees isWaiting check
			bool isWaiting = PublishItemTracking.GetPublishItemStatus(CurrentLocation.LocationId, PublishItemCategory.EmployeeData, PublishItemType.Employees);

			if (isWaiting)
			{
				AddNotificationMsg("Publishing Status", "Employee Information is still waiting to be published!");

				MasterPage.MasterScriptManager.Services.Add(new ServiceReference("~/WebServices/PublishStatus.asmx"));
				string args = string.Concat("{", string.Format("location: '{0}', cat: {1}, type: {2}, isWaiting: true", "LaborManagement/Menu", (int)PublishItemCategory.EmployeeData, (int)PublishItemType.NullType), "}");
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

		protected void btnOvertime_Click(object sender, ImageClickEventArgs e)
		{
			Navigate(LocationManagementArea.Overtime);
		}

		protected void lnkOvertime_Click(object sender, EventArgs e)
		{
			Navigate(LocationManagementArea.Overtime);
		}
    }
}
