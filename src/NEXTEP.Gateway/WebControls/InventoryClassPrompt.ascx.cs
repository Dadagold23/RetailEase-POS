using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using Telerik.Web.UI;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;


namespace NEXTEP.Gateway.WebControls
{
    public partial class InventoryClassPrompt : BaseUserControl
    {
        public event RadComboBoxSelectedIndexChangedEventHandler SelectedIndexChanged;

        protected void Page_Load(object sender, EventArgs e)
        {
             
        }

        public void FireOnIndexChanged()
        {
            cmbInventory.AutoPostBack = true;
            cmbInventory.SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbInventory_SelectedIndexChanged);
        }

        public DataTable AvailableInventoryClasses
        {
            get {
                if (Session["AvailableInventoryClasses"] != null)
                {
                    return (DataTable)Session["AvailableInventoryClasses"];
                }
                else
                {
                    return null;
                }
            }
            set { Session["AvailableInventoryClasses"] = value; }
        }
        
        public InventoryClass SelectedInventory
        {
            get
            {
                if (InventoryClassId != null && InventoryClassId != Guid.Empty)//  cmbInventory.SelectedValue != null && cmbInventory.SelectedValue.Length > 0)
                {
                    InventoryClass ic = new InventoryClass(InventoryClassId.Value, CurrentLocation);
                    return ic;
                }

                return null;
            }
        }

        public void ClearInventoryClass()
        {
            ViewState["InventoryClassId"] = null;
            ViewState["InventoryClassName"] = null;
            cmbInventory.ClearSelection();
            cmbInventory.Text = string.Empty;
            cmbInventory.Items.Clear(); //remove all the items
        }

        public override void Focus()
        {
            cmbInventory.Focus();
        }

        public Guid? InventoryClassId
        {
            get
            {
                if (cmbInventory.SelectedValue != null && cmbInventory.SelectedValue.Length > 0)
                {
                    string inventoryId = cmbInventory.SelectedValue;
                    return new Guid(inventoryId);
                }
                else if (ViewState["InventoryClassName"] != null &&
                        ViewState["InventoryClassId"] != null &&  
                        cmbInventory.Text == ViewState["InventoryClassName"].ToString())
                {
                    return new Guid(ViewState["InventoryClassId"].ToString());
                }
                return null;
            }
            set
            {
                ClearInventoryClass();
                if (value != null && value.Value != Guid.Empty)
                {
                    InventoryClass ic = new InventoryClass(value.Value, CurrentLocation);
                    cmbInventory.Text = ic.Name;
                    ViewState["InventoryClassId"] = value.Value;
                    ViewState["InventoryClassName"] = ic.Name;
                }
            }
        }


        protected void cmbInventory_DataBound(object sender, EventArgs e)
        {
            //((Literal)cmbInventory.Footer.FindControl("RadComboItemsCount")).Text = Convert.ToString(cmbInventory.Items.Count);
        }

        protected void cmbInventory_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
			try
			{
				int rows = e.NumberOfItems + 10;

				DataTable dt = InventoryClass.GetAllInventoryClasses(CompanyId, CurrentLocation.LocationIdentifier, false, e.Text, rows, AvailableInventoryClasses);

				int itemOffset = e.NumberOfItems;
				int endOffset = Math.Min(itemOffset + 10, dt.Rows.Count);
				e.EndOfItems = rows > dt.Rows.Count; //no more when the number of rows returned is less than the numbe requested

				//remove items that have been already added
				for (int i = 0; i < e.NumberOfItems; i++)
				{
					dt.Rows.RemoveAt(0);
				}
				cmbInventory.Items.Clear();
				cmbInventory.DataSource = dt;
				cmbInventory.DataBind();
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "RequestItemError", "alert('Sorry, there was an error, please try again');", true);
			}
        }


        protected void cmbInventory_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (SelectedIndexChanged != null)
            {
                SelectedIndexChanged(this, e);
            }
        }



        protected void cmbInventory_ItemDataBound(object sender, RadComboBoxItemEventArgs e)
        {
        }

        
        protected void cmbInventory_PreRender(object sender, EventArgs e)
        {

        }

        public bool AutoPostBack
        {
            get
            {
                return cmbInventory.AutoPostBack;
            }
            set
            {
                cmbInventory.AutoPostBack = value;
            }
        }


        public string OnClientSelectedIndexChanged
        {
            get
            {
                return cmbInventory.OnClientSelectedIndexChanged;
            }
            set
            {
                cmbInventory.OnClientSelectedIndexChanged = value;
            }
        }


        
    }
}