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
    public partial class GuestAccountRegistrationPrompt : WebControls.BaseUserControl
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
        public int GuestAccountId
        {
            get
            {
                return ((GuestAccounts)this.Page).SelectedGuestAccountId;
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
        protected void Page_Load(object sender, EventArgs e)
        {
            cmbRegistrationCode.SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbCat_SelectedIndexChanged);

            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSaveNew);

            if (Page.IsPostBack)
            {

                //check the postback args for the savedelete or saveedit
                if (Request.Form["__EVENTTARGET"] != null)
                {
                    string[] arg = Request.Form["__EVENTARGUMENT"].Split(',');
                    if (Request.Form["__EVENTTARGET"] == btnSaveNew.ClientID)
                    {
                        AddAccountType(arg[0]);
                    }
                }
            }
        }

        private void AddAccountType(string typeName)
        {
            if (ReadOnly)
                return;

            try
            {
                if (!GuestAccountRegistration.Insert(CurrentCompany.CompanyIdentifier, GuestAccountId, typeName))
                {
                    BasePage.AddNotificationError("Unable to add registration code.");
                }
                else
                {
                    IsLoaded = false;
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
                if (this.Visible && !IsLoaded)
                {
                    LoadItems();
                }

                ibNewArea.Visible = !ReadOnly;
            }
            catch (Exception ex)
            {
                NEXTEP.Gateway.Common.API.Logger.Publish(ex);
            }
        }

        private void LoadItems()
        {

            System.Data.DataTable dt = NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountRegistration.GetRegistrationCode(CurrentCompany.CompanyIdentifier, GuestAccountId);
            if (dt.Rows.Count == 0 || LoadEmptyRow)
            {
                System.Data.DataRow dr = dt.NewRow();
                dr["RegCode"] = -1;
                dr["RegCode"] = string.Empty;
                dt.Rows.InsertAt(dr, 0);
            }

            string preSelectedAccountTypeId = LocalTypeId;

            cmbRegistrationCode.DataSource = dt;
            cmbRegistrationCode.DataBind();
            cmbRegistrationCode.ClearSelection();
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
            set { ViewState["IsLoaded"] = value; }
        }

        /// <summary>
        /// get/set the selected AccountTypeId. will be -1 if none is selected
        /// </summary>
        public string LocalTypeId
        {
            get
            {
                if (cmbRegistrationCode.SelectedValue != null && cmbRegistrationCode.SelectedValue.Length > 0 && cmbRegistrationCode.SelectedValue != "-1")
                {
                    return cmbRegistrationCode.SelectedValue;
                }
                else
                {
                    return null;
                }
            }
            set
            {
                if (!IsLoaded)
                {
                    LoadItems();
                }

                //if resetting to empty/null then hide sub and clear cat
                cmbRegistrationCode.SelectedIndex = -1;
                if (value != null)
                {
                    RadComboBoxItem cmbItem;

                    cmbRegistrationCode.ClearSelection();
                    cmbItem = cmbRegistrationCode.FindItemByValue(value.ToString());
                    if (cmbItem != null)
                    {
                        cmbItem.Selected = true;
                    }
                }
            }
        }

        protected void cmbRegCode_ItemDataBound(object sender, RadComboBoxItemEventArgs e)
        {
            try
            {
                ImageButton ibEdit = (ImageButton)e.Item.FindControl("ibEdit");

                if (!ReadOnly)
                {
                    string id = ((System.Data.DataRowView)e.Item.DataItem)["RegCode"].ToString();
                    if (id == string.Empty)
                    {
                        ibEdit.Visible = false;
                    }
                    else
                    {
                        e.Item.Enabled = true;
                    }
                }
                else
                {
                    ibEdit.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }


    }
}