using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Web.SystemManagement.Shared
{
	public partial class PrintJobCriteriaEditForm : NEXTEP.Gateway.WebControls.BaseUserControl
	{
		private object _dataItem = null;

		protected void Page_Load(object sender, EventArgs e)
		{
		  
		}

		private void InitializeControls()
		{
			string selectedPrintJobType = string.Empty;

			if (Session["SelectedPrintJobType"] != null)
			{ 
				selectedPrintJobType = (string)Session["SelectedPrintJobType"];
			}

			if (selectedPrintJobType == "8" || selectedPrintJobType == "10")
			{
				//only label and prep have attribute and category and unfulfilled only
				ddlType.Items.Add(new ListItem("Attribute", "0"));
				ddlType.Items.Add(new ListItem("Category", "2"));
                ddlType.Items.Add(new ListItem("Unfulfilled Items Only", "8"));
            }

            if (selectedPrintJobType == "14")
            {
                //we don't support item receipts printing by attribute
                ddlType.Items.Add(new ListItem("Category", "2"));
            }

            // remove the other options when the print job is 9 becuase 9 can only have Origin as a option.
            if (selectedPrintJobType != "9")
			{
				ddlType.Items.Add(new ListItem("Device Type", "1"));
				ddlType.Items.Add(new ListItem("Event", "3"));
				ddlType.Items.Add(new ListItem("Order Type", "4"));
				ddlType.Items.Add(new ListItem("Receipt Delivery Type", "7"));
			}


            if (selectedPrintJobType == "0" || selectedPrintJobType == "2" || selectedPrintJobType == "8" || selectedPrintJobType == "10")
            {
                ddlType.Items.Add(new ListItem("Device Name", "5"));
            }

			if (selectedPrintJobType == "0" || selectedPrintJobType == "2" || selectedPrintJobType == "8" || selectedPrintJobType == "9" || selectedPrintJobType == "10")
			{
				ddlType.Items.Add(new ListItem("Origin", "6"));
			}

			ddlOperator.Items.Add(new ListItem("=", "0"));
			ddlOperator.Items.Add(new ListItem("!=", "1"));
			ddlOperator.Items.Add(new ListItem("If Exists", "2"));

			ddlPrintEvent.Items.Add(new ListItem("Complete Order", "Complete Order"));
			ddlPrintEvent.Items.Add(new ListItem("Reprint", "Reprint"));
			ddlPrintEvent.Items.Add(new ListItem("Hold", "Hold"));

			ddlPrintOrder.Items.Add(new ListItem("Dine In", "DineIn"));
            ddlPrintOrder.Items.Add(new ListItem("Take Out", "TakeOut"));
            ddlPrintOrder.Items.Add(new ListItem("Delivery", "Delivery"));
            List<OrderType> customOrderTypes = OrderType.GetAllGenericOrderTypes(CompanyId, LocationId);
            foreach (OrderType orderType in customOrderTypes)
            {
                if (orderType.Description != null && !orderType.Description.Replace(" ", string.Empty).Equals(orderType.OrderTypeId.ToString()))
                {
                    ddlPrintOrder.Items.Add(new ListItem(orderType.Description, orderType.OrderTypeId.ToString()));
                }
            }

            ddOrigin.Items.Add(new ListItem("Kiosk", "1"));
			ddOrigin.Items.Add(new ListItem("DTD", "2"));
			ddOrigin.Items.Add(new ListItem("Web", "3"));
			ddOrigin.Items.Add(new ListItem("POS", "5"));

			ddDelivery.Items.Add(new ListItem("Print", "0"));
			ddDelivery.Items.Add(new ListItem("Email", "1"));
			ddDelivery.Items.Add(new ListItem("None", "2"));

		}

		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			this.DataBinding += new System.EventHandler(this.PrintJobCriteriaEditForm_DataBinding);
			InitializeControls();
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


		public string Id
		{
			get
			{
				return (ViewState["Id"].ToString());
			}
		}

		protected void PrintJobCriteriaEditForm_DataBinding(object sender, System.EventArgs e)
		{
			object Id = DataBinder.Eval(DataItem, "id");
			object type = DataBinder.Eval(DataItem, "type");
			object name = DataBinder.Eval(DataItem, "name");
			object criteriaOperator = DataBinder.Eval(DataItem, "operator");
			object value = DataBinder.Eval(DataItem, "value");

			if (Id != DBNull.Value)
			{
				ViewState["Id"] = Id.ToString();
				btnSave.CommandName = "Update";
			}
			else
			{
				btnSave.CommandName = "PerformInsert";
			}

			if (type != DBNull.Value)
			{
				ListItem typeItem = ddlType.Items.FindByValue(type.ToString());
				if(typeItem != null)
				{
					ddlType.SelectedValue = typeItem.Value;
				}
			}

			if (name != DBNull.Value)
			{
				txtName.Text = name.ToString();
			}

			if (criteriaOperator != DBNull.Value)
			{
				ListItem operatorItem = ddlOperator.Items.FindByValue(criteriaOperator.ToString());
				if (operatorItem != null)
				{
					ddlOperator.SelectedValue = operatorItem.Value;
				}
			}

			if (value != DBNull.Value)
			{
				int eventValue = (int)CriteriaType.Event;
				int orderValue = (int)CriteriaType.Order;
				int originValue = (int)CriteriaType.Origin;
				int deliveryValue = (int)CriteriaType.Delivery;


				if (ddlType.SelectedValue == eventValue.ToString())
				{
					ListItem li = ddlPrintEvent.Items.FindByValue(value.ToString());
					if (li != null)
					{
						li.Selected = true;
					}
				}
				else if (ddlType.SelectedValue == orderValue.ToString())
				{
					ListItem li = ddlPrintOrder.Items.FindByValue(value.ToString());
					if (li != null)
					{
						li.Selected = true;
					}
				}
				else if (ddlType.SelectedValue == originValue.ToString())
				{
					ListItem li = ddOrigin.Items.FindByValue(value.ToString());
					if (li != null)
					{
						li.Selected = true;
					}
				}
				else if (ddlType.SelectedValue == deliveryValue.ToString())
				{
					ListItem li = ddDelivery.Items.FindByValue(value.ToString());
					if (li != null)
					{
						li.Selected = true;
					}
				}
				else
				{
					txtValue.Text = value.ToString();
				}
				
			}

		}

		/// <summary>
		/// returns non empty string if there is a validation error with the entry controls
		/// </summary>
		/// <returns></returns>
		public string GetValidationError()
		{
			if (Page.IsValid)
			{
				if (ddlType.Text.Length == 0)
				{
					return "Type is required.";
				}

				if (ddlOperator.Text.Length == 0)
				{
					return "Operator is required.";
				}

				if (txtName.Text.Trim().Length == 0)
				{
					//Name is not required for device or event
					if (ddlType.SelectedItem.Text == NEXTEP.Common.Enumerations.CriteriaType.Attribute.ToString() || ddlType.SelectedValue == CriteriaType.Category.ToString())
					{
						return "Name is required.";
					}
				}

				if (txtValue.Text.Trim().Length == 0 && ddlType.SelectedValue == CriteriaType.Device.ToString())
				{
					return "Value is required.";
				}

				if (ddlPrintEvent.SelectedValue == string.Empty && ddlType.SelectedValue == CriteriaType.Event.ToString())
				{
					return "Print Event is required.";
				}

				if (ddlPrintOrder.SelectedValue == string.Empty && ddlType.SelectedValue == CriteriaType.Order.ToString())
				{
					return "Print Order is required.";
				}
			}
			else
			{
				return "invalid";
			}

			return string.Empty;
		}

		public string Type
		{
			get
			{
				return ddlType.SelectedValue;
			}
		}

		public string Name
		{
			get
            {
                if (ddlType.SelectedItem.Value == ((int)CriteriaType.UnfulfilledItemsOnly).ToString())
                {
                    return string.Empty;
                }
                return txtName.Text;
			}
		}

		public string Operator
		{
			get
			{
				return ddlOperator.SelectedValue;
			}
		}

		public string Value
		{
			get
			{
                if (ddlType.SelectedItem.Value == ((int)CriteriaType.Event).ToString())
                {
                    return ddlPrintEvent.SelectedItem.Value;
                }
                else if (ddlType.SelectedItem.Value == ((int)CriteriaType.Order).ToString())
                {
                    return ddlPrintOrder.SelectedItem.Value;
                }
                else if (ddlType.SelectedItem.Value == ((int)CriteriaType.Origin).ToString())
                {
                    return ddOrigin.SelectedItem.Value;
                }
                else if (ddlType.SelectedItem.Value == ((int)CriteriaType.Delivery).ToString())
                {
                    return ddDelivery.SelectedItem.Value;
                }
                else if (ddlType.SelectedItem.Value == ((int)CriteriaType.UnfulfilledItemsOnly).ToString())
                {
                    return string.Empty;   
                }
                else
                {
                    return txtValue.Text;
                }
			}
		}

		public void Initialize()
		{
			InitializeControls();
		}
	}
}