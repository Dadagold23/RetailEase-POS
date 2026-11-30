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
    public partial class VendorTermsPrompt : BaseUserControl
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

        public string DisplayText
        {
            get
            {
                if (ViewState["DisplayText"] == null)
                {
                    ViewState["DisplayText"] = "Terms:";
                }

                return (string)ViewState["DisplayText"];
            }
            set
            {
                ViewState["DisplayText"] = value;
            }
        }

        public bool ShowLabel
        {
            get
            {
                if (ViewState["ShowLabel"] == null)
                {
                    ViewState["ShowLabel"] = true;
                }

                return (bool)ViewState["ShowLabel"];
            }
            set
            {
                ViewState["ShowLabel"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            cmbVendorTerm.SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbCat_SelectedIndexChanged);

            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSaveDelete);
            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSaveEdit);
            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSaveNew);
            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSaveNewSub);

            if (Page.IsPostBack)
            {
                //check the postback args for the savedelete or saveedit
                if (Request.Form["__EVENTTARGET"] != null)
                {
                    if (Request.Form["__EVENTTARGET"] == btnSaveEdit.ClientID)
                    {
                        string arg = Request.Form["__EVENTARGUMENT"];
                        Guid id = new Guid(arg.Substring(0, 36));
                        string term = arg.Substring(36, arg.Length - 36);
                        EditVendorTerm(id, term);
                    }
                    else if (Request.Form["__EVENTTARGET"] == btnSaveDelete.ClientID)
                    {
                        string arg = Request.Form["__EVENTARGUMENT"];
                        Guid id = new Guid(arg.Substring(0, 36));
                        DeleteVendorTerm(id);
                    }
                    else if (Request.Form["__EVENTTARGET"] == btnSaveNew.ClientID)
                    {
                        string arg = Request.Form["__EVENTARGUMENT"];
                        AddVendorTerm(arg);
                    }
                }
            }
        }

        private void AddVendorTerm(string termToAdd)
        {
            if (ReadOnly)
                return;

            try
            {
                VendorTerm term = new VendorTerm(base.CompanyId, Session["LocationMasterId"].ToString());
                term.VendorTermText = termToAdd;
                term.LastChangedUser = base.CurrentUser.UserId;
                if (term.Save() == NEXTEP.Gateway.Common.API.VendorTerm.SaveResults.Success)
                {
                    LoadItems();
                    VendorTermId = term.VendorTermId;
                }
                else
                {
                    //raise error...
                    BasePage.AddNotificationError("Unable to add this term. Ensure that the name doesn't already exist.");
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void EditVendorTerm(Guid vendorTermId, string term)
        {
            if (ReadOnly)
                return;
            try
            {
                VendorTerm vt = new VendorTerm(vendorTermId, base.CompanyId, Session["LocationMasterId"].ToString());
                vt.VendorTermText = term;
                vt.LastChangedUser = base.CurrentUser.UserId;
                VendorTerm.SaveResults result = vt.Save();
                if (result == VendorTerm.SaveResults.Success)
                {
                    Guid selectedVendorTermId = VendorTermId;
                    //reload and reset selected vendortermid
                    LoadItems();
                    VendorTermId = selectedVendorTermId;
                }
                else
                {
                    BasePage.AddNotificationError("Unable to save this term. Ensure that a duplicate term doesn't already exist.");
                    //raise error...
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void DeleteVendorTerm(Guid vendorTermId)
        {
            if (ReadOnly)
                return;
            try
            {
                VendorTerm vt = new VendorTerm(vendorTermId, base.CompanyId, Session["LocationMasterId"].ToString());

                VendorTerm.SaveResults result = VendorTerm.Delete(vendorTermId, base.CompanyId);
                if (result == VendorTerm.SaveResults.Success)
                {
                    Guid selectedVendorTermId = VendorTermId;
                    //reload and reset selected itemclassid
                    LoadItems();
                    VendorTermId = selectedVendorTermId;
                }
                else
                {
                    BasePage.AddNotificationError("Unable to Delete this Vendor Term. It is in use.");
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
                if (ShowLabel)
                {
                    tdTermCol.Style.Clear();
                    tdTermCol.Style.Add(HtmlTextWriterStyle.Width, TextColWidth.ToString() + "px");
                    lblTitle.Text = DisplayText;
                }
                else
                {
                    tdTermCol.Visible = false;
                }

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
            System.Data.DataTable vtTable = VendorTerm.GetAllVendorTerms(base.CompanyId, new Guid(Session["LocationMasterId"].ToString()));
            AddEmptyRow(vtTable);
            cmbVendorTerm.DataSource = vtTable;
            cmbVendorTerm.DataBind();
            cmbVendorTerm.ClearSelection();
            IsLoaded = true;
        }

        private void AddEmptyRow(System.Data.DataTable dt)
        {
            System.Data.DataRow dr = dt.NewRow();
            dr["VendorTermId"] = Guid.Empty;
            dr["VendorTerm"] = string.Empty;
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

        public VendorTerm SelectedVendorTerm
        {
            get
            {
                if (VendorTermId != null && VendorTermId != Guid.Empty)
                {
                    VendorTerm vt = new VendorTerm(VendorTermId, base.CompanyId, Session["LocationMasterId"].ToString());
                    return vt;
                }

                return null;
            }
        }
            
        /// <summary>
        /// get/set the selected VendorTermId
        /// </summary>
        public Guid VendorTermId
        {
            get
            {
                if (cmbVendorTerm.SelectedValue != null && cmbVendorTerm.SelectedValue.Length > 0 && new Guid(cmbVendorTerm.SelectedValue) != Guid.Empty)
                {

                    return new Guid(cmbVendorTerm.SelectedValue);
                }
                else
                {
                    return Guid.Empty;
                }
            }
            set
            {

                if (!IsLoaded)
                {
                    LoadItems();
                }

                //if resetting to empty/null then hide sub and clear cat
                if (value == Guid.Empty)
                {
                    cmbVendorTerm.SelectedIndex = 0;
                }
                else
                {
                    VendorTerm vt = null;
                    try
                    {
                        vt = new VendorTerm(value, base.CompanyId, Session["LocationMasterId"].ToString());
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }

                    if (vt == null)
                    {
                        cmbVendorTerm.SelectedIndex = 0;
                    }
                    else
                    {
                        RadComboBoxItem cmbItem;

                        cmbVendorTerm.ClearSelection();
                        cmbItem = cmbVendorTerm.FindItemByValue(vt.VendorTermId.ToString());
                        if (cmbItem != null)
                        {
                            cmbItem.Selected = true;
                        }

                    }
                }
            }
        }

        protected void cmbVendorTerm_ItemDataBound(object sender, RadComboBoxItemEventArgs e)
        {
            try
            {
                ImageButton ibDelete = (ImageButton)e.Item.FindControl("ibDelete");
                ImageButton ibEdit = (ImageButton)e.Item.FindControl("ibEdit");

                if (!ReadOnly)
                {
                    string id = ((System.Data.DataRowView)e.Item.DataItem)["VendorTermId"].ToString();
                    if (id == Guid.Empty.ToString())
                    {
                        ibDelete.Visible = false;
                        ibEdit.Visible = false;
                    }
                    else
                    {
                        string name = ((System.Data.DataRowView)e.Item.DataItem)["VendorTerm"].ToString();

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

        protected void cmbVendorTerm_DataBound(object sender, EventArgs e)
        {
        }

        protected void cmbVendorTerm_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
        }

        protected void cmbVendorTerm_PreRender(object sender, EventArgs e)
        {
        }
    }
}