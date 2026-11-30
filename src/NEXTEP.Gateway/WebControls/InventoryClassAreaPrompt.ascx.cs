using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.WebControls
{
    public partial class InventoryClassAreaPrompt : BaseUserControl
    {
        public bool ReadOnly
        {
            get
            {
                if (ViewState["ReadOnly"] == null)
                {
                    ViewState["ReadOnly"] = false;
                }

                return (bool)ViewState["ReadOnly"];
            }
            set
            {
                ViewState["ReadOnly"] = value;
            }
        }
        public int TextColWidth
        {
            get
            {
                if (ViewState["TextColWidth"] == null)
                {
                    ViewState["TextColWidth"] = 100;
                }

                return (int)ViewState["TextColWidth"];
            }
            set
            {
                ViewState["TextColWidth"] = value;
            }
        }

        public Unit AreaComboBoxWidth
        {
            get
            {
                return cmbArea.Width;
            }
            set
            {
                cmbArea.Width = value;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            cmbArea.SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbCat_SelectedIndexChanged);

            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSaveDelete);
            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSaveEdit);
            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSaveNew);
            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSaveNewSub);
            
            if (Page.IsPostBack)
            {
                //check the postback args for the savedelete or saveedit
                if (Request.Form["__EVENTTARGET"] != null)
                {
                    if(Request.Form["__EVENTTARGET"] == btnSaveEdit.ClientID)
                    {
                        string arg = Request.Form["__EVENTARGUMENT"];
                        Guid id = new Guid(arg.Substring(0,36));
                        string name = arg.Substring(36,arg.Length-36);
                        EditInventoryClassArea(id, name);
                    }
                    else if (Request.Form["__EVENTTARGET"] == btnSaveDelete.ClientID)
                    {
                        string arg = Request.Form["__EVENTARGUMENT"];
                        Guid id = new Guid(arg.Substring(0, 36));
                        DeleteInventoryClassArea(id);
                    }
                    else if (Request.Form["__EVENTTARGET"] == btnSaveNew.ClientID)
                    {
                        string arg = Request.Form["__EVENTARGUMENT"];
                        AddInventoryClassArea(arg);
                    }
                }
            }
        }

        private void AddInventoryClassArea(string name)
        {
            if (ReadOnly)
                return;

            try
            {
                InventoryClassArea ic = new InventoryClassArea(base.CompanyId, base.CurrentLocation.LocationIdentifier);
                ic.Name = name;
                Guid parentId = Guid.Empty;
                
                InventoryClassArea.SaveResults result = ic.Save();
                if (result == InventoryClassArea.SaveResults.Success)
                {
                    //reload to add the new item class and set it as the current
                    
                        LoadItems();
                    
                    InventoryClassAreaId = ic.InventoryClassAreaId;
                }
                else
                {
                    //raise error...
                    BasePage.AddNotificationError("Unable to add this Area. Ensure that the name doesn't already exist."); 
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void EditInventoryClassArea(Guid inventoryClassAreaId, string name)
        {
            if (ReadOnly)
                return;
            try
            {
                InventoryClassArea ic = new InventoryClassArea(inventoryClassAreaId, base.CompanyId, base.CurrentLocation.LocationIdentifier);
                ic.Name = name;
                InventoryClassArea.SaveResults result = ic.Save();
                if (result == InventoryClassArea.SaveResults.Success)
                {
                    Guid selectedItemClassId = InventoryClassAreaId;
                    //reload and reset selected itemclassid
                    LoadItems();
                    InventoryClassAreaId = selectedItemClassId;
                }
                else
                {
                    BasePage.AddNotificationError("Unable to rename this Area. Ensure that the name doesn't already exist.");
                    //raise error...
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void DeleteInventoryClassArea(Guid inventoryClassAreaId)
        {
            if (ReadOnly)
                return;
            try
            {
                InventoryClassArea ic = new InventoryClassArea(inventoryClassAreaId, base.CompanyId, base.CurrentLocation.LocationIdentifier);

                InventoryClassArea.SaveResults result = InventoryClassArea.DeleteInventoryClassArea(inventoryClassAreaId, base.CompanyId);
                if (result == InventoryClassArea.SaveResults.Success)
                {
                    Guid selectedInventoryClassAreaId = InventoryClassAreaId;
                    //reload and reset selected itemclassid
                    LoadItems();
                    InventoryClassAreaId = selectedInventoryClassAreaId;
                }
                else
                {
                    BasePage.AddNotificationError("Unable to Delete this Area. It is in use."); 
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        void cmbCat_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                tdCatCol.Style.Clear();
                
                tdCatCol.Style.Add(HtmlTextWriterStyle.Width, TextColWidth.ToString() + "px");
                
                if (this.Visible && !IsLoaded)
                {
                    LoadItems();
                }

                ibNewArea.Visible = !ReadOnly;
            }

            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }


        /// <summary>
        /// reload the item classes and set none as selected
        /// </summary>
        private void LoadItems()
        {
            //always start with an empty row
            System.Data.DataTable icTable = InventoryClassArea.GetAllInventoryClassAreas(base.CompanyId, base.CurrentLocation.LocationIdentifier, null);
            AddEmptyInventoryClassAreaRow(icTable);
            cmbArea.DataSource = icTable;
            cmbArea.DataBind();
            cmbArea.ClearSelection();
            IsLoaded = true;
        }

        private void AddEmptyInventoryClassAreaRow(System.Data.DataTable dt)
        {
            System.Data.DataRow dr = dt.NewRow();
            dr["InventoryClassAreaId"] = Guid.Empty;
            dr["Name"] = string.Empty;
            dt.Rows.InsertAt(dr, 0);
        }
        
        public bool IsLoaded
        {
            get
            {
                if (ViewState["IsLoaded"] == null)
                {
                    return false;

                }
                return (bool)ViewState["IsLoaded"];

            }
            set { ViewState["IsLoaded"] = value; }
        }

        
        /// <summary>
        /// get/set the selectd item class id
        /// </summary>
        public Guid InventoryClassAreaId
        {
            get
            {
                if (cmbArea.SelectedValue != null && cmbArea.SelectedValue.Length > 0 && new Guid(cmbArea.SelectedValue) != Guid.Empty)
                {
                    
                    return new Guid(cmbArea.SelectedValue);
                }
                else
                {
                    return Guid.Empty;
                }
            }
            set {

                if (!IsLoaded)
                {
                    LoadItems();
                }

                //if resetting to empty/null then hide sub and clear cat
                if (value == Guid.Empty)
                {
                    cmbArea.SelectedIndex = 0;
                }
                else
                {
                    InventoryClassArea ic = null;
                    try
                    {
                        //set the item class
                        ic = new InventoryClassArea(value, base.CompanyId, base.CurrentLocation.LocationIdentifier);
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }

                    if (ic == null)
                    {
                        cmbArea.SelectedIndex = 0;
                    }
                    else
                    {
                        RadComboBoxItem cmbItem;

                        cmbArea.ClearSelection();
                        cmbItem = cmbArea.FindItemByValue(ic.InventoryClassAreaId.ToString());
                        if (cmbItem != null)
                        {
                            cmbItem.Selected = true;
                        }
                        
                    }
                }
            }
        }

        protected void cmbArea_ItemDataBound(object sender, RadComboBoxItemEventArgs e)
        {
            try
            {
                ImageButton ibDelete = (ImageButton)e.Item.FindControl("ibDelete");
                ImageButton ibEdit = (ImageButton)e.Item.FindControl("ibEdit");

                if (!ReadOnly)
                {
                    string id = ((System.Data.DataRowView)e.Item.DataItem)["InventoryClassAreaId"].ToString();
                    if (id == Guid.Empty.ToString())
                    {
                        ibDelete.Visible = false;
                        ibEdit.Visible = false;
                    }
                    else
                    {
                        string name = ((System.Data.DataRowView)e.Item.DataItem)["Name"].ToString();

                        ibDelete.OnClientClick = "return icap_delete('" + id + "','" + name + "');";
                        ibEdit.OnClientClick = "return icap_edit('" + id + "','" + name + "');";
                    }
                }
                else
                {
                    ibDelete.Visible = false;
                    ibEdit.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void cmbCat_DataBound(object sender, EventArgs e)
        {
        }

        protected void cmbCat_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
        }

        protected void cmbCat_PreRender(object sender, EventArgs e)
        {
        }
    }
}