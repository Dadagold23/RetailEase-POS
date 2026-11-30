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
    public partial class ItemClassPrompt : BaseUserControl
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



        protected void Page_Load(object sender, EventArgs e)
        {
            ICPcmbCat.SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(ICPcmbCat_SelectedIndexChanged);
          
            base.MasterPage.MasterScriptManager.RegisterPostBackControl(ICPbtnSaveDelete);
			base.MasterPage.MasterScriptManager.RegisterPostBackControl(ICPbtnSaveEdit);
			base.MasterPage.MasterScriptManager.RegisterPostBackControl(ICPbtnSaveNew);
			base.MasterPage.MasterScriptManager.RegisterPostBackControl(ICPbtnSaveNewSub);
            
            if (Page.IsPostBack)
            {
                //check the postback args for the savedelete or saveedit
                if (Request.Form["__EVENTTARGET"] != null)
                {
					if (Request.Form["__EVENTTARGET"] == ICPbtnSaveEdit.ClientID)
                    {
                        string arg = Request.Form["__EVENTARGUMENT"];
                        Guid id = new Guid(arg.Substring(0,36));
                        string name = arg.Substring(36,arg.Length-36);
                        EditItemClass(id, name);
                    }
					else if (Request.Form["__EVENTTARGET"] == ICPbtnSaveDelete.ClientID)
                    {
                        string arg = Request.Form["__EVENTARGUMENT"];
                        Guid id = new Guid(arg.Substring(0, 36));
                        DeleteItemClass(id);
                    }
					else if (Request.Form["__EVENTTARGET"] == ICPbtnSaveNew.ClientID)
                    {
                        string arg = Request.Form["__EVENTARGUMENT"];
                        AddItemClass(arg, false);
                    }
					else if (Request.Form["__EVENTTARGET"] == ICPbtnSaveNewSub.ClientID)
                    {
                        string arg = Request.Form["__EVENTARGUMENT"];
                        AddItemClass(arg, true);
                    }
                    
                }
            }
        }

        private void AddItemClass(string name, bool sub)
        {
            if (ReadOnly)
                return;

            try
            {
                if (base.LocationId == null)
                {
                    return;
                }

                ItemClass ic = new ItemClass(base.CompanyId, base.CurrentLocation.LocationIdentifier);
                ic.Name = name;
                Guid parentId = Guid.Empty;
                if (sub)
                {
                    if (ICPcmbCat.SelectedValue != null && ICPcmbCat.SelectedValue.Length > 0)
                    {
                        parentId = new Guid(ICPcmbCat.SelectedValue);
                    }
                    else
                    {
                        base.BasePage.AddNotificationError("Unable to save sub category. First select a category");
                        return;
                    }
                }

                ic.ParentItemClassId = parentId;

                ItemClass.SaveResults result = ic.Save();
                if (result == ItemClass.SaveResults.Success)
                {
                    //reload to add the new item class and set it as the current
                    if (sub)
                    {
                        LoadSubCat(ic.ParentItemClassId);
                    }
                    else
                    {
                        LoadItems();
                    }
                    ItemClassId = ic.ItemClassId;
                }
                else
                {
                    if (sub)
                    {
                        BasePage.AddNotificationError("Unable to add this Sub Category. Ensure that the name doesn't already exist.");
                    }
                    else
                    {
                        //raise error...
                        BasePage.AddNotificationError("Unable to add this Category. Ensure that the name doesn't already exist.");
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void EditItemClass(Guid itemClassId, string name)
        {
            if (ReadOnly)
                return;
            try
            {
                if (base.LocationId == null)
                {
                    return;
                }

                ItemClass ic = new ItemClass(itemClassId, base.CompanyId, base.CurrentLocation.LocationIdentifier);
                ic.Name = name;
                ItemClass.SaveResults result = ic.Save();
                if (result == ItemClass.SaveResults.Success)
                {
                    Guid selectedItemClassId = ItemClassId;
                    //reload and reset selected itemclassid
                    if (ic.ParentItemClassId != Guid.Empty)
                    {
                        LoadSubCat(ic.ParentItemClassId);
                    }
                    else
                    {
                        LoadItems();
                    }
                    ItemClassId = selectedItemClassId;
                }
                else
                {
                    if (ic.ParentItemClassId != Guid.Empty)
                    {
                        BasePage.AddNotificationError("Unable to rename this Sub Category. Ensure that the name doesn't already exist."); 
                    }
                    else
                    {
                        BasePage.AddNotificationError("Unable to rename this Category. Ensure that the name doesn't already exist.");
                    }

                    //raise error...
                    
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void DeleteItemClass(Guid itemClassId)
        {
            if (ReadOnly)
                return;
            try
            {
                if (base.LocationId == null)
                {
                    return;
                }

                ItemClass ic = new ItemClass(itemClassId, base.CompanyId, base.CurrentLocation.LocationIdentifier);

                ItemClass.SaveResults result = ItemClass.DeleteItemClass(itemClassId, base.CompanyId);
                if (result == ItemClass.SaveResults.Success)
                {
                    Guid selectedItemClassId = ItemClassId;
                    //reload and reset selected itemclassid
                    if (ic.ParentItemClassId != Guid.Empty)
                    {
                        LoadSubCat(ic.ParentItemClassId);
                    }
                    else
                    {
                        LoadItems();
                    }
                    ItemClassId = selectedItemClassId;
                }
                else
                {
                    if (ic.ParentItemClassId != Guid.Empty)
                    {
                        BasePage.AddNotificationError("Unable to Delete this Sub Category. It is in use.");
                    }
                    else
                    {
                        BasePage.AddNotificationError("Unable to Delete this Category. It is in use.");
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        void ICPcmbCat_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                tdCatCol.Style.Clear();
                tdSubCol.Style.Clear();

                tdCatCol.Style.Add(HtmlTextWriterStyle.Width, TextColWidth.ToString() + "px");
                tdSubCol.Style.Add(HtmlTextWriterStyle.Width, TextColWidth.ToString() + "px");

                if (this.Visible && !IsLoaded)
                {
                    LoadItems();
                }

                ICPpnlSub.Style.Clear();
                if (ICPcmbCat.SelectedIndex <= 0 || ICPcmbCat.SelectedValue == null || ICPcmbCat.SelectedValue == string.Empty)
                {
                    ICPpnlSub.Style.Add("display", "none");
                }
                else
                {
                    ICPpnlSub.Style.Add("display", "block");
                }

                ibNewCat.Visible = !ReadOnly;
                ibNewSub.Visible = !ReadOnly;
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
            if (base.LocationId != null)
            {
                //always start with an empty row
                System.Data.DataTable icTable = ItemClass.GetAllItemClasses(base.CompanyId, base.CurrentLocation.LocationIdentifier, null, null);
                AddEmptyItemClassRow(icTable);
                ICPcmbCat.DataSource = icTable;
                ICPcmbCat.DataBind();
            }
            ICPcmbCat.ClearSelection();
            IsLoaded = true;
            LoadSubCat(null);
        }

        private void AddEmptyItemClassRow(System.Data.DataTable dt)
        {
            System.Data.DataRow dr = dt.NewRow();
            dr["ItemClassId"] = Guid.Empty;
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


        public ItemClass SelectedItemClass
        {
            get
            {
                Guid itemClassId = ItemClassId;

                if (itemClassId != Guid.Empty)
                {
                    try
                    {
                        ItemClass ic = new ItemClass(itemClassId, base.CompanyId, base.CurrentLocation.LocationIdentifier);
                        return ic;
                    }
                    catch(Exception ex)
                    {
                        Logger.Publish(ex);
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }
        }
        /// <summary>
        /// get/set the selectd item class id
        /// </summary>
        public Guid ItemClassId
        {
            get
            {
                if (ICPcmbCat.SelectedValue != null && ICPcmbCat.SelectedValue.Length > 0 && new Guid(ICPcmbCat.SelectedValue) != Guid.Empty)
                {
                   
                    if (ICPcmbSub.Text.Length > 0)
                    {
                        //if the sub has text, but no selection it is probably because ofthe client asycn load so look up by text
                        string subText = ICPcmbSub.Text;
                        LoadSubCat(new Guid(ICPcmbCat.SelectedValue));
                        RadComboBoxItem cmbItem;
                        //this is a sub, find and set the parent
                        ICPcmbSub.ClearSelection();
                        cmbItem = ICPcmbSub.FindItemByText(subText);
                        if (cmbItem != null)
                        {
                            cmbItem.Selected = true;
                            return new Guid(cmbItem.Value);
                        }
                    }
                    else if (ICPcmbSub.SelectedValue != null && ICPcmbSub.SelectedValue.Length > 0 && new Guid(ICPcmbSub.SelectedValue) != Guid.Empty)
                    {
                        return new Guid(ICPcmbSub.SelectedValue);
                    }

                    return new Guid(ICPcmbCat.SelectedValue);
                }
                else
                {
                    return Guid.Empty;
                }
            }
            set {

                ICPcmbCat.ClearSelection();
                ICPcmbSub.ClearSelection();

                if (!IsLoaded)
                {
                    LoadItems();
                }

                //if resetting to empty/null then hide sub and clear cat
                if (value == Guid.Empty)
                {
                    LoadSubCat(null);
                    ICPcmbCat.SelectedIndex = 0;
                }
                else
                {
                    ItemClass ic = null;
                    try
                    {
                        //set the item class
                        ic = new ItemClass(value, base.CompanyId, base.CurrentLocation.LocationIdentifier);
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }

                    if (ic == null)
                    {
                        LoadSubCat(null);
                        ICPcmbCat.SelectedIndex = 0;
                    }
                    else
                    {
                        if (ic.ParentItemClassId != Guid.Empty)
                        {
                            RadComboBoxItem cmbItem;

                            //this is a sub, find and set the parent
                            ICPcmbCat.ClearSelection();
                            cmbItem = ICPcmbCat.FindItemByValue(ic.ParentItemClassId.ToString());
                            if (cmbItem != null)
                            {
                                cmbItem.Selected = true;
                                //load the sub, and then set the sub
                                LoadSubCat(ic.ParentItemClassId);

                                cmbItem = ICPcmbSub.FindItemByValue(ic.ItemClassId.ToString());
                                if (cmbItem != null)
                                {
                                    cmbItem.Selected = true;
                                }
                            }
                            else
                            {
                                LoadSubCat(null);
                            }
                        }
                        else
                        {
                            RadComboBoxItem cmbItem;

                            ICPcmbCat.ClearSelection();
                            cmbItem = ICPcmbCat.FindItemByValue(ic.ItemClassId.ToString());
                            if (cmbItem != null)
                            {
                                cmbItem.Selected = true;
                            }
                            LoadSubCat(ic.ItemClassId);
                        }
                    }
                }
            }
        }

        private void LoadSubCat(Guid? parent)
        {
            if (parent == null || parent.Value == Guid.Empty)
            {
                ICPcmbSub.Items.Clear();
                ICPcmbSub.Items.Add(new RadComboBoxItem(string.Empty, Guid.Empty.ToString()));
                ICPcmbSub.SelectedIndex = 0;
            }
            else
            {
                if (base.LocationId != null)
                {
                    System.Data.DataTable icTable = ItemClass.GetAllItemClasses(base.CompanyId, base.CurrentLocation.LocationIdentifier, parent.Value, null);
                    AddEmptyItemClassRow(icTable);
                    ICPcmbSub.DataSource = icTable;
                    ICPcmbSub.DataBind();
                    ICPcmbSub.ClearSelection();
                    ICPcmbSub.SelectedIndex = 0;
                }
            }
        }

        protected void ICPcmbSub_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            try
            {
                e.EndOfItems = true;
                if (e.Context.ContainsKey("Text") && e.Context["Text"].ToString().Length > 12)
                {
                    LoadSubCat(new Guid(e.Context["Text"].ToString()));
                }
                else
                {
                    LoadSubCat(null);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }


        protected void ICPcmbCat_DataBound(object sender, EventArgs e)
        {
        }

        protected void ICPcmbCat_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
        }

        protected void ICPcmbCat_ItemDataBound(object sender, RadComboBoxItemEventArgs e)
        {
            try
            {
                ImageButton ibDelete = (ImageButton)e.Item.FindControl("ibDelete");
                ImageButton ibEdit = (ImageButton)e.Item.FindControl("ibEdit");

                if (!ReadOnly)
                {
                    string id = ((System.Data.DataRowView)e.Item.DataItem)["ItemClassId"].ToString();
                    if (id == Guid.Empty.ToString())
                    {
                        ibDelete.Visible = false;
                        ibEdit.Visible = false;
                    }
                    else
                    {
                        string name = ((System.Data.DataRowView)e.Item.DataItem)["Name"].ToString();

                        ibDelete.OnClientClick = "return icp_delete('" + id + "','" + name + "');";
                        ibEdit.OnClientClick = "return icp_edit('" + id + "','" + name + "');";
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

      
        protected void ICPcmbCat_PreRender(object sender, EventArgs e)
        {
        }

        protected void ibNew_Click(object sender, ImageClickEventArgs e)
        {
        }

        protected void ibEdit_Click(object sender, ImageClickEventArgs e)
        {
        }

        protected void ibDelete_Click(object sender, ImageClickEventArgs e)
        {
        }
    }
}