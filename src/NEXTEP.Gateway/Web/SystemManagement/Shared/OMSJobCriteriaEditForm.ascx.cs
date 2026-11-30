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
    public partial class OMSJobCriteriaEditForm : NEXTEP.Gateway.WebControls.BaseUserControl
    {
        private object _dataItem = null;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private void InitializeControls()
        {
            string selectedOMSJobType = string.Empty;

            if (Session["SelectedOMSJobType"] != null)
            {
                selectedOMSJobType = (string)Session["SelectedOMSJobType"];
            }

            //if (selectedPrintJobType == "8" || selectedPrintJobType == "10")
            //{
            //    //only label and prep have attribute and category
            //    ddlType.Items.Add(new ListItem("Attribute", "0"));
            //    ddlType.Items.Add(new ListItem("Category", "2"));
            //}

            ddlType.Items.Add(new ListItem("Device Type", "1"));
            ddlType.Items.Add(new ListItem("Device Name", "5"));
            ddlType.Items.Add(new ListItem("Order Type", "4"));
            ddlType.Items.Add(new ListItem("Attribute", "0"));
            //if (selectedOMSJobType == "0" || selectedOMSJobType == "2" || selectedOMSJobType == "8")
            //{
            //    ddlType.Items.Add(new ListItem("Device Name", "5"));
            //}

            ddlOperator.Items.Add(new ListItem("=", "0"));
            ddlOperator.Items.Add(new ListItem("!=", "1"));
            ddlOperator.Items.Add(new ListItem("If Exists", "2"));

            ddlPrintEvent.Items.Add(new ListItem("Complete Order", "Complete Order"));
            ddlPrintEvent.Items.Add(new ListItem("Reprint", "Reprint"));
            ddlPrintEvent.Items.Add(new ListItem("Hold", "Hold"));

            ddlPrintOrder.Items.Add(new ListItem("Dine In", "DineIn"));
            ddlPrintOrder.Items.Add(new ListItem("Take Out", "TakeOut"));
            ddlPrintOrder.Items.Add(new ListItem("Drive Thru", "DriveThru"));
            List<OrderType> customOrderTypes = OrderType.GetAllGenericOrderTypes(CompanyId, LocationId);
            foreach (OrderType orderType in customOrderTypes)
            {
                if (orderType.Description != null && !orderType.Description.Replace(" ", string.Empty).Equals(orderType.OrderTypeId.ToString()))
                {
                    ddlPrintOrder.Items.Add(new ListItem(orderType.Description, orderType.OrderTypeId.ToString()));
                }
            }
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
                if (typeItem != null)
                {
                    ddlType.SelectedValue = typeItem.Value;
                    //if (ddlType.SelectedValue == "Device Type")
                    //{
                    //    ddlPrintEvent.Visible = false;
                    //}
                    //else
                    //{
                    //    txtValue.Visible = false;
                    //}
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