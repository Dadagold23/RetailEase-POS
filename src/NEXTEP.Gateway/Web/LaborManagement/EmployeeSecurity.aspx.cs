using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.WebTemplates;
using Telerik.Web.UI;
using NEXTEP.Common.Enumerations;
using System.Web.Services;
using System.Web.UI.HtmlControls;

namespace NEXTEP.Gateway.Web.LaborManagement
{
	public partial class EmployeeSecurity : BasePage
	{
		private const string CAPABILITIES_TO_ROLES_TABLE = "CapabilitiesToRolesTable";
		private const string EMPLOYEE_ROLES_TABLE = "EmployeeRolesTable";
		private const string BINDING_ACTION = "BindingAction";

        private List<CheckBox> _cbRolesList;

		private enum BindingAction
		{
			NoAction = 0,
			RequiresDataBinding = 1,
			DataBindingComplete = 2
		}

		#region Event Handlers

		protected void Page_Init(object sender, EventArgs e)
		{

			DataTable roles;
			DataTable capabilitiesToRoles;
			// In this stage of the page's life cycle:
			//
			// 1. All the controls are instanciated according to their definition in the markup
			//    and initialized with their default values. Any control that needs to have its
			//    definition changed must be handled within this event handler.
			//    We need to intergate the definition of the capabilitys-to-roles grid to match
			//    the columns of the data source table.
			//
			// 2. View-state information is not available because it has not been populated yet.
			//    This holds for any of the controls, including the page itself.
			//
			if (Session[EMPLOYEE_ROLES_TABLE] == null && Session[CAPABILITIES_TO_ROLES_TABLE] == null)
			{
				// Get the tables to bind the grids with form the db.
				roles = EmployeeRole.GetRolesForLocation(CompanyId, CurrentLocation.LocationIdentifier).Tables[0];
				capabilitiesToRoles = EmployeeRoleCapability.GetCapabilityToRoleAssignmentsForLocation( CompanyId, CurrentLocation.LocationIdentifier, roles);
			   
				Session[CAPABILITIES_TO_ROLES_TABLE] = capabilitiesToRoles;
				Session[EMPLOYEE_ROLES_TABLE] = roles;
			}
			else
			{
				roles = (DataTable)Session[EMPLOYEE_ROLES_TABLE];
				capabilitiesToRoles = (DataTable)Session[CAPABILITIES_TO_ROLES_TABLE];
			}

			if ((dlgCapabilitiesToRoles2.Columns.Count - 1) < roles.Rows.Count)   // -1 for left hand "Capability" column
			{
				// Add the role columns to the grid.
				int columnIndex = 2;
				foreach (DataRow rdr in roles.Rows)
				{
                    string colName = capabilitiesToRoles.Columns[++columnIndex].ColumnName;

                    GridTemplateColumn tf = new GridTemplateColumn();
                    // for each row, create a new checkbox with the (string)rdr.ItemArray[1] value
                    CheckBox chkAll = new CheckBox()
                    {
                        ID = $"cbAll{colName}_{(string)rdr.ItemArray[1]}",
                        AutoPostBack = true,
                        Text = $"Check All/None {(string)rdr.ItemArray[1]}",
                        CssClass = "labelText"
                    };
                    chkAll.CheckedChanged += ChkAll_CheckedChanged;
                    chkAll.Style.Add("margin-right", "10px");
                    chkAll.Style.Add("float", "right");
                    divCheckAlls.Controls.Add(chkAll);

                    tf.HeaderTemplate = new EmployeeRoleColumnHeaderTemplate(ListItemType.Header, (string)rdr.ItemArray[1]);
					tf.ItemTemplate = new EmployeeRoleColumnItemTemplate(ListItemType.Item, colName, chkItemCheckedChanged);
					tf.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
					tf.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
					dlgCapabilitiesToRoles2.Columns.Add(tf);

                    

                }
			}
		}

        private void ChkAll_CheckedChanged(object sender, EventArgs e)
        {
            // Find the [row-column] coordinate in the capabilities-to-role data source table
			// that the check box in which the change happened maps into.
			CheckBox chkData = (CheckBox)sender;
			string colkey = chkData.ID;

			if (string.IsNullOrEmpty(colkey))
				return;

			colkey = colkey.Substring(6);
			colkey = colkey.Substring(0, colkey.IndexOf('_', 0));

			int colInd;
            if (int.TryParse(colkey, out colInd))
            {
                colInd++;
                colInd++;         
            }
            else
            {
                return;
            }

			DataTable capabilitiesToRoles = (DataTable)Session[CAPABILITIES_TO_ROLES_TABLE];

            if (capabilitiesToRoles.Rows.Count > 0)
            {
                for (int i = 0; i < capabilitiesToRoles.Rows.Count; i++)
                {
                    object[] rowData = capabilitiesToRoles.Rows[i].ItemArray;
                    rowData[colInd] = chkData.Checked;
                    capabilitiesToRoles.Rows[i].ItemArray = rowData;
                }

                Session[CAPABILITIES_TO_ROLES_TABLE] = capabilitiesToRoles;
                BindGrids();
            }
			
        }
        

		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				if (((DataTable)Session[CAPABILITIES_TO_ROLES_TABLE]).Rows.Count <= 0)
					btnEditRoles.Enabled = false;
				BindGrids();
			}
			else
			{
				// Bind only if there is a change to be displayed.
				if (Session[BINDING_ACTION] != null && (int)Session[BINDING_ACTION] == (int)BindingAction.RequiresDataBinding)
				{
					BindCapabilitiesToRolesGrid();
					Session[BINDING_ACTION] = (int)BindingAction.DataBindingComplete;
				}
			}

			DataTable roles = (DataTable)Session[EMPLOYEE_ROLES_TABLE];

            // The role columns are re-added each time through Page_Init because the Columns.Count is back to 1 there. But when it gets here the count is increased for each time through.
            // But without this happening (re-adding them each time above) the role columns won't show up. So this hides the extras...and it had a bug in the indexing that was causing out of range before.
			if ((dlgCapabilitiesToRoles2.Columns.Count - 1) > roles.Rows.Count)  // -1 for left hand "Capability" column
            {
				for (int columnToHide = dlgCapabilitiesToRoles2.Columns.Count - 1; columnToHide > roles.Rows.Count; columnToHide -- )
                {
					dlgCapabilitiesToRoles2.Columns[columnToHide].Visible = false;
				}
			}

			bool alwaysNotify = false;
			if (Request.QueryString["NotifyPublish"] != null)
			{
				bool.TryParse(Request.QueryString["NotifyPublish"], out alwaysNotify);
			}

			CheckForPublishingItems(alwaysNotify);
		}

		protected void btnEditRoles_Click(object sender, EventArgs e)
		{
			pnlList.Visible = false;
			pnlEdit.Visible = true;
			txtRoleName.Text = string.Empty;
			txtRoleName.Focus();
		}

		protected void btnSave_Click(object sender, EventArgs e)
		{
			// At this point ALL the data in the data source tables should be in synk with the UI.
			// So, use the data from the binding tables to update the db and send the cmd message.
			//
			DataTable rolesDb = EmployeeRole.GetRolesForLocation(CompanyId, CurrentLocation.LocationIdentifier).Tables[0];
			DataTable rolesWS = (DataTable)Session[EMPLOYEE_ROLES_TABLE];
			//
			// Remove those roles that are no longer there.
			foreach (DataRow rdb in rolesDb.Rows)
			{
				bool found = false;
				Guid roleDbId = (Guid)rdb.ItemArray[0];
				foreach (DataRow rws in rolesWS.Rows)
				{
					if (roleDbId == (Guid)rws.ItemArray[0])
					{
						found = true;
						break;
					}
				}
				if (!found)
				{
					EmployeeRole.Delete(roleDbId, CompanyId);
				}
			}

			// Insert those roles that were not there at the beginning.
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			XmlWriter writer = XmlTextWriter.Create(sb);
			writer.WriteStartElement("SAVEEMPLOYEESECURITY");
			writer.WriteAttributeString("locationid", CurrentLocation.LocationIdentifier);
			writer.WriteStartElement("EMPLOYEEROLES");
			int roleColumnsIndex = 1;
			foreach (DataRow rws in ((DataTable)Session[EMPLOYEE_ROLES_TABLE]).Rows)
			{
				bool found = false;
				Guid roleWSId = (Guid)rws.ItemArray[0];
				foreach (DataRow rdb in rolesDb.Rows)
				{
					if (roleWSId == (Guid)rdb.ItemArray[0])
					{
						found = true;
						break;
					}
				}
				if (!found)
				{
					EmployeeRole role = new EmployeeRole(CompanyId, CurrentLocation.LocationIdentifier);
					role.Name = (string)rws.ItemArray[1];
					role.Insert(roleWSId);
				}

				writer.WriteStartElement("ROLE");
				writer.WriteAttributeString("guid", rws.ItemArray[0].ToString());
				writer.WriteAttributeString("name", rws.ItemArray[1].ToString());
                writer.WriteAttributeString("ver", "2");

				roleColumnsIndex++;
                if(roleColumnsIndex == 2)
                {
                    roleColumnsIndex++;
                }

                foreach (DataRow rcr in ((DataTable)Session[CAPABILITIES_TO_ROLES_TABLE]).Rows)
				{
					bool assigned = (bool)rcr.ItemArray[roleColumnsIndex];
					if (assigned)
					{
						writer.WriteStartElement("CAPABILITY");
						writer.WriteAttributeString("id", rcr.ItemArray[0].ToString());
						writer.WriteEndElement();
					}
					EmployeeRoleCapability.UpdateCapabilityToRoleAssignment(CompanyId, (int)rcr.ItemArray[0], (Guid)rws.ItemArray[0], assigned);
				}
				writer.WriteEndElement();
			}

			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.Close();

			// Reset session state variables.
			Session[CAPABILITIES_TO_ROLES_TABLE] = null;
			Session[EMPLOYEE_ROLES_TABLE] = null;
			Session[BINDING_ACTION] = null;

			try
			{
				System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
				doc.LoadXml(sb.ToString());

				NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(CurrentCompany.CompanyIdentifier, CurrentLocation.LocationIdentifier, doc.DocumentElement);

				PublishItemTracking.TrackPublishItemChange(CurrentLocation.LocationId, PublishItemCategory.EmployeeData, PublishItemType.EmployeeRoles, true);

				Response.Redirect("~/Web/LaborManagement/Menu.aspx");
			}
			catch (HttpException)
			{
				// Do not log since System.Web.HttpException is risen as designed.
			}
			catch (Exception ex)
			{
				AddNotificationError("Save Employee Security publishing failed.");
				Logger.Publish(ex);
				HandleException(ex);
			}
		}

		protected void dlgRoles_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			string roleId = e.CommandArgument.ToString();
			switch (e.CommandName)
			{
				case "Remove":
					RemoveRole(new Guid(roleId));
					break;
			}
		}

		protected void btnAddRole_Click(object sender, EventArgs e)
		{
			if (IsValid)
			{
				// Reject duplicate names.
				DataTable roles = (DataTable)Session[EMPLOYEE_ROLES_TABLE];
				foreach (DataRow rdr in roles.Rows)
				{
					if (rdr.ItemArray[1].ToString().ToUpper() == txtRoleName.Text.ToUpper())
					{
						AddNotificationError("Duplicate role names are not allowed.");
						return;
					}
				}

				// Update roles table.
				object[] roleData = new object[2];
				roleData[0] = Guid.NewGuid();
				roleData[1] = txtRoleName.Text;
				roles.Rows.Add(roleData);
				Session[EMPLOYEE_ROLES_TABLE] = roles;
				BindRolesGrid();

				// Update main table. Do NOT bind yet.
				DataTable matrix = (DataTable)Session[CAPABILITIES_TO_ROLES_TABLE];
				int roleColumnMark = matrix.Columns.Count - 1;
				matrix.Columns.Add(string.Format("R{0}_Assigned", (roleColumnMark - 1).ToString()), typeof(bool));

				foreach (DataRow mdr in matrix.Rows)
				{
					// For any given role, most of the capabilities are assigned, so start with full rights.
					object[] capabilityToRoleData = new object[matrix.Columns.Count];
					int dataIndex;
					for (dataIndex = 0; dataIndex <= roleColumnMark; dataIndex++)
						capabilityToRoleData[dataIndex] = mdr[dataIndex];
					capabilityToRoleData[dataIndex] = false;
					mdr.ItemArray = capabilityToRoleData;
				}
				Session[CAPABILITIES_TO_ROLES_TABLE] = matrix;
				Session[BINDING_ACTION] = (int)BindingAction.RequiresDataBinding;

				// Set for a possible new input.
				txtRoleName.Text = string.Empty;
				txtRoleName.Focus();
			}
		}

		protected void btnBack_Click(object sender, EventArgs e)
		{
			pnlList.Visible = true;
			pnlEdit.Visible = false;
		}

		/// <summary>
		/// Updates the capabilities-to-role data source table to reflect the change in the UI.
		/// </summary>
		/// <param name="sender">The CheckBox instance on which the event happened.</param>
		/// <param name="e">The argument of the event.</param>
		protected void chkItemCheckedChanged(object sender, EventArgs e)
		{
			// Find the [row-column] coordinate in the capabilities-to-role data source table
			// that the check box in which the change happened maps into.
			CheckBox chkData = (CheckBox)sender;
			string colkey = chkData.ID;

			if (string.IsNullOrEmpty(colkey))
				return;

			colkey = colkey.Substring(4);
			colkey = colkey.Substring(0, colkey.IndexOf('_', 0));

			int colInd;
            if (int.TryParse(colkey, out colInd))
            {
                colInd++;
                colInd++;         
            }
            else
            {
                return;
            }

			GridDataItem container = (GridDataItem)chkData.NamingContainer;
			int rowInd = container.ItemIndex;
			//
			// Update the data source table.
			DataTable capabilitiesToRoles = (DataTable)Session[CAPABILITIES_TO_ROLES_TABLE];
            //colInd++;
			object[] rowData = capabilitiesToRoles.Rows[rowInd].ItemArray;
			rowData[colInd] = chkData.Checked;
			capabilitiesToRoles.Rows[rowInd].ItemArray = rowData;
			Session[CAPABILITIES_TO_ROLES_TABLE] = capabilitiesToRoles;
		}

		#endregion

		#region BasePage Methods Implementation

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.LaborManagement_SecurityRolesandCapabilities; }
		}

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{
			if (rights == Common.Enumerations.PermissionRights.ReadOnly)
			{
				btnEditRoles.Visible = false;
				btnSave.Visible = false;
			}
		}

		#endregion

		private void BindGrids()
		{
			BindCapabilitiesToRolesGrid();
			BindRolesGrid();
		}

		private void BindCapabilitiesToRolesGrid()
		{
			dlgCapabilitiesToRoles2.DataSource = Session[CAPABILITIES_TO_ROLES_TABLE];
			dlgCapabilitiesToRoles2.DataBind();
		}

		private void BindRolesGrid()
		{
			dlgRoles2.DataSource = Session[EMPLOYEE_ROLES_TABLE];
			dlgRoles2.DataBind();
		}

		private void RemoveRole(Guid roleId)
		{
			if (IsReadOnly)
			{
				return;
			}

			// Find whether the given role is the default one.
			DataTable roles = (DataTable)Session[EMPLOYEE_ROLES_TABLE];
			int roleIndex = -1;
			foreach (DataRow rdr in roles.Rows)
			{
				roleIndex++;
				if ((Guid)rdr.ItemArray[0] == roleId)
				{
					if (rdr.ItemArray[1].ToString().ToUpper().Contains("ADMIN"))
					{
						AddNotificationError("The \"Administrator\" role is the default and cannot be reomved.");
						return;
					}
					break;
				}
			}

			// Find whether the given role is tied to an employee.
			if (EmployeeRole.IsRoleAssignedToEmployee(roleId, CompanyId))
			{
				AddNotificationError("This role is assigned to employees and cannot be romoved.");
				return;
			}

			// Update roles table.
			roles.Rows.RemoveAt(roleIndex);
			Session[EMPLOYEE_ROLES_TABLE] = roles;
			BindRolesGrid();

			// Update main table. Do NOT bind yet.
			DataTable matrix = (DataTable)Session[CAPABILITIES_TO_ROLES_TABLE];
			matrix.Columns.RemoveAt(3 + roleIndex);
			// Remove column's naming gap.
			for (int h = 3 + roleIndex; h < matrix.Columns.Count; h++)
				matrix.Columns[h].ColumnName = string.Format("R{0}_Assigned", (h - 2).ToString());
			Session[CAPABILITIES_TO_ROLES_TABLE] = matrix;
			Session[BINDING_ACTION] = (int)BindingAction.RequiresDataBinding;

			// Set for a possible new input.
			txtRoleName.Focus();
		}

		protected void dlgRoles2_ItemCommand(object sender, GridCommandEventArgs e)
		{
			string roleId = e.CommandArgument.ToString();
			switch (e.CommandName)
			{
				case "Remove":
					RemoveRole(new Guid(roleId));
					break;
			}
		}

        [WebMethod]
        protected void ProcessCheckAll(string roleName, string isChecked)
        {
            var x = string.Empty;
        }

		private void CheckForPublishingItems(bool alwaysNotify)
		{
			//TODO: add in employees isWaiting check
			bool isWaiting = PublishItemTracking.GetPublishItemStatus(CurrentLocation.LocationId, PublishItemCategory.EmployeeData, PublishItemType.EmployeeRoles);

			if (isWaiting)
			{
				AddNotificationMsg("Publishing Status", "Employee Information is still waiting to be published!");

				MasterPage.MasterScriptManager.Services.Add(new ServiceReference("~/WebServices/PublishStatus.asmx"));
				string args = string.Concat("{", string.Format("location: '{0}', cat: {1}, type: {2}, isWaiting: true", "LaborManagement/Positions", (int)PublishItemCategory.EmployeeData, (int)PublishItemType.EmployeeRoles), "}");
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



        protected void rgDlgCapabilitiesToRoles2_ItemDataBound(object sender, GridItemEventArgs e)
        {
            GridDataItem gridItem = e.Item as GridDataItem;
            if(gridItem != null)
            {
            
                int id = (int)gridItem.GetDataKeyValue("EmployeeCapability_Id"); 
                if (id > 0)
                {
                    DataTable capabilitiesToRoles = (DataTable)Session[CAPABILITIES_TO_ROLES_TABLE];
                    DataRow capabilityRow = capabilitiesToRoles.AsEnumerable().SingleOrDefault(s => s.Field<int>("EmployeeCapability_Id") == id);
                    if (capabilityRow != null)
                    {
                        string toolTip = capabilityRow["EmployeeCapability_Description"].ToString();

                        TableCell name = gridItem["EmployeeCapability_Name"];
                        name.ToolTip = toolTip;
                    }
                }
            }
        }

        }
}
