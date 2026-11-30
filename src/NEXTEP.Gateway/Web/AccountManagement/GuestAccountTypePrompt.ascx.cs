using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API.GuestAccounts;

namespace NEXTEP.Gateway.Web.AccountManagement
{
    public partial class GuestAccountTypePrompt : WebControls.BaseUserControl
    {
        public event RadComboBoxSelectedIndexChangedEventHandler OnSelectedIndexChanged;
        public event EventHandler OnIsLoaded;
        private GuestAccountLocalType _guestAccountLocal;

        //NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocalUsageType

        public NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocalUsageTypeFilters? FilterBy
        {
            get
            {
                if (ViewState["FilterBy"] == null)
                {
                    return null;
                }

                return (NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocalUsageTypeFilters)ViewState["FilterBy"];
            }
            set
            {
                ViewState["FilterBy"] = value;
                IsLoaded = false;
                cmbAccountType.Items.Clear();
            }
        }

        public bool DisbleDropDown
        {
            get
            {
                if (ViewState["DisbleDropDown"] == null)
                {
                    ViewState["DisbleDropDown"] = false;
                }

                return (bool)ViewState["DisbleDropDown"];
            }
            set
            {
                ViewState["DisbleDropDown"] = value;
            }
        }

        public bool LoadEmptyRow
        {
            get
            {
                if (ViewState["LoadEmptyRow"] == null)
                {
                    ViewState["LoadEmptyRow"] = false;
                }

                return (bool)ViewState["LoadEmptyRow"];
            }
            set
            {
                ViewState["LoadEmptyRow"] = value;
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

        public bool AutoPostBacK
        {
            get
            {
                return cmbAccountType.AutoPostBack;
            }
            set
            {
                cmbAccountType.AutoPostBack = true;
            }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            cmbAccountType.SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbCat_SelectedIndexChanged);

            if (Page.IsPostBack)
            {
                if (Request.Form["__EVENTARGUMENT"] != null &&
                    Request.Form["__EVENTARGUMENT"] == "refresh")
                {
                    IsLoaded = false;
                }
            }
        }

        void cmbCat_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "GuestAccountTypePromptScript", "function cmbAccountType_ClientDropDownOpening(sender, args) { if (typeof cmbAccountType_DropDownOpening === 'function'){cmbAccountType_DropDownOpening(sender, args);}}", true);

                cmbAccountType.Enabled = !DisbleDropDown;

                if (this.Visible && !IsLoaded)
                {
                    LoadItems();
                }
                
            }
            catch (Exception ex)
            {
                NEXTEP.Gateway.Common.API.Logger.Publish(ex);
            }
        }

        private void LoadItems()
        {
            System.Data.DataTable dt = GuestAccountLocalType.Search(CurrentCompany.CompanyIdentifier, null, true, CurrentUser).Tables[0];
            if (dt.Rows.Count == 0 || LoadEmptyRow)
            {
                System.Data.DataRow dr = dt.NewRow();
                dr["LocalTypeId"] = -1;
                dr["Name"] = string.Empty;
                dr["IsActive"] = false;
                dr["UsageType"] = 0;
                dr["UsageName"] = string.Empty;
                dr["UsageAmount"] = 0.0m;
                dt.Rows.InsertAt(dr, 0);
            }

            int? preSelectedAccountTypeId = LocalTypeId;

            if (FilterBy != null)
            {
                System.Data.DataView dv = dt.DefaultView;
                // filter by usagetype and keep the empty row, if it exists
                if ((int)FilterBy.Value != 99)
                {
                    dv.RowFilter = $"LocalTypeId = -1 OR UsageType = { (int)FilterBy.Value }";
                }
                else
                {
                    dv.RowFilter = $"LocalTypeId = -1 OR UsageType = 0 OR UsageType = 1";
                }
                cmbAccountType.DataSource = dv;
            }
            else
            {
                cmbAccountType.DataSource = dt;
            }

            cmbAccountType.DataBind();
            cmbAccountType.ClearSelection();
            IsLoaded = true;

            LocalTypeId = preSelectedAccountTypeId;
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
            set 
            {
                if (OnIsLoaded != null && value == true)
                {
                    OnIsLoaded.Invoke(this, EventArgs.Empty);
                }
                ViewState["IsLoaded"] = value; 
            }
        }

        
        /// <summary>
        /// returns an object for the selected GuestAccountLocalType. Will return NULL if no type is selected in the dropdown
        /// </summary>
        public GuestAccountLocalType GetAccountType()
        {
            if (_guestAccountLocal == null && LocalTypeId != null)
            {
                _guestAccountLocal = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, LocalTypeId.Value);
            }

            return _guestAccountLocal;

        }

        /// <summary>
        /// get/set the selected AccountTypeId. will be -1 if none is selected
        /// </summary>
        public int? LocalTypeId
        {
            get
            {
                if (cmbAccountType.SelectedValue != null && cmbAccountType.SelectedValue.Length > 0 && cmbAccountType.SelectedValue != "-1")
                {
                    return int.Parse(cmbAccountType.SelectedValue);
                }
                else
                {
                    return null;
                }
            }
            set
            {
                _guestAccountLocal = null;

                if (!IsLoaded)
                {
                    LoadItems();
                }

                //if resetting to empty/null then hide sub and clear cat
                cmbAccountType.SelectedIndex = 0;
                if (value != null)
                {
                    RadComboBoxItem cmbItem;

                    cmbAccountType.ClearSelection();
                    cmbItem = cmbAccountType.FindItemByValue(value.Value.ToString());
                    if (cmbItem != null)
                    {
                        cmbItem.Selected = true;
                    }
                }
            }
        }

        
        protected void cmbAccountType_DataBound(object sender, EventArgs e)
        {
        }

        protected void cmbAccountType_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
        }

        protected void cmbAccountType_PreRender(object sender, EventArgs e)
        {
        }

        protected void cmbAccountType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (OnSelectedIndexChanged != null)
            {
                OnSelectedIndexChanged(sender, e);
            }
        }
    }
}