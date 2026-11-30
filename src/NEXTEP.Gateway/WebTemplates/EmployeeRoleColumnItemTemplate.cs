using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.WebTemplates
{
	public class EmployeeRoleColumnItemTemplate : EmployeeRoleColumnBaseTemplate
	{
		private EventHandler ItemCheckedChanged;
		//
		private string _columnName;

		public EmployeeRoleColumnItemTemplate(ListItemType type, string colname, EventHandler chkChangedHandler)
			: base(type)
		{
			if (chkChangedHandler == null)
				ItemCheckedChanged = chkChangedHandler;
			else
				ItemCheckedChanged += chkChangedHandler;
			_columnName = colname;
		}

		protected override void InstantiateAndAddTo(Control container)
		{
			switch (TemplateType)
			{
				case ListItemType.Item:
					// Tie the control ID to the column name.
					CheckBox chkColumn = new CheckBox();
					chkColumn.ID = "chk" + _columnName;
					chkColumn.EnableViewState = true;
					chkColumn.DataBinding += chkColumn_DataBinding;
					if (ItemCheckedChanged != null)
					{
						chkColumn.CheckedChanged += chkColumn_CheckedChanged;
						chkColumn.AutoPostBack = true;
					}
					container.Controls.Add(chkColumn);
					break;
				default:
					// Any other case won't be handled.
					break;
			}
		}

		/// <summary>
		/// Assign the check box upon the binding event being risen, aka whenever invoking the DataBind method on the grid.
		/// </summary>
		/// <param name="sender">The check box control to assign the checking status to.</param>
		/// <param name="e">The event info.</param>
		private void chkColumn_DataBinding(object sender, EventArgs e)
		{
			CheckBox chkData = (CheckBox)sender;
			GridDataItem container = (GridDataItem)chkData.NamingContainer;
			object dataValue = DataBinder.Eval(container.DataItem, _columnName);
			if (dataValue != DBNull.Value)
			{
				chkData.Checked = (bool)dataValue;
			}
		}

		private void chkColumn_CheckedChanged(object sender, EventArgs e)
		{
			// Sanity verification.
			if (ItemCheckedChanged != null)
			{
				ItemCheckedChanged(sender, e);
			}
		}
	}
}
