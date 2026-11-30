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
    public partial class GuestAccountLocalTypeGroupPrompt : WebControls.BaseUserControl
    {
        #region properties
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

        public GuestAccountLocalUsageType UsageType
        {
            get
            {
                if (ViewState["UsageType"] == null)
                {
                    ViewState["UsageType"] = GuestAccountLocalUsageType.Open;
                }

                return (GuestAccountLocalUsageType)ViewState["UsageType"];
            }
            set
            {
                ViewState["UsageType"] = value;
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            cmbAccountType.SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbCat_SelectedIndexChanged);

            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSaveEdit);
            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSaveNew);

            if (Page.IsPostBack)
            {
                //check the postback args for the savedelete or saveedit
                if (Request.Form["__EVENTTARGET"] != null)
                {
                    string[] arg = Request.Form["__EVENTARGUMENT"].Split(',');
                   
                    if (Request.Form["__EVENTTARGET"] == btnSaveEdit.ClientID)
                    {
                        int id = int.Parse(arg[0]);
                        EditAccountType(id, arg[1]);
                    }
                    else if (Request.Form["__EVENTTARGET"] == btnSaveNew.ClientID)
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
                if (!GuestAccountLocalTypeGroup.Insert(CurrentCompany.CompanyIdentifier, typeName))
                {
                    BasePage.AddNotificationError("Unable to add group. Ensure that the group name doesn't already exist.");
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

        private void EditAccountType(int typeId, string typeName)
        {
            if (ReadOnly)
                return;
            try
            {
                if (!GuestAccountLocalTypeGroup.Update(CurrentCompany.CompanyIdentifier, typeId, typeName))
                {
                    BasePage.AddNotificationError("Unable to update the group name. Ensure that the group name doesn't already exist.");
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

        private void DeleteAccountType(int typeId)
        {
            if (ReadOnly)
                return;
            try
            {
                if (!GuestAccountLocalTypeGroup.Delete(CurrentCompany.CompanyIdentifier, typeId))
                {
                    BasePage.AddNotificationError("Unable to delete the group. The group is in use.");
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
            System.Data.DataTable dt = GuestAccountLocalTypeGroup.Search(CurrentCompany.CompanyIdentifier, UsageType).Tables[0];
            if (dt.Rows.Count == 0 || LoadEmptyRow)
            {
                System.Data.DataRow dr = dt.NewRow();
                dr["GuestAccountLocalTypeGroupId"] = 1;
                dr["Name"] = string.Empty;
                dt.Rows.InsertAt(dr, 0);
            }

          
            cmbAccountType.DataSource = dt;
            cmbAccountType.DataBind();
            IsLoaded = true;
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
        public int? GuestAccountLocalTypeGroupId
        {
            get
            {
                if (cmbAccountType.SelectedValue != null && cmbAccountType.SelectedValue.Length > 0 && cmbAccountType.SelectedValue != "1")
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

        protected void cmbAccountType_ItemDataBound(object sender, RadComboBoxItemEventArgs e)
        {
            try
            {
                ImageButton ibEdit = (ImageButton)e.Item.FindControl("ibEdit");

                if (!ReadOnly)
                {
                    string id = ((System.Data.DataRowView)e.Item.DataItem)["GuestAccountLocalTypeGroupId"].ToString();
                    if (id == string.Empty)
                    {
                        ibEdit.Visible = false;
                    }
                    else
                    {
                        string name = ((System.Data.DataRowView)e.Item.DataItem)["Name"].ToString();
                        ibEdit.OnClientClick = "return ga_typegroup_edit('" + id + "','" + name + "');";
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


        protected void cmbAccountType_DataBound(object sender, EventArgs e)
        {
        }

        protected void cmbAccountType_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
        }

        protected void cmbAccountType_PreRender(object sender, EventArgs e)
        {
        }

        public void Reload()
        {
            IsLoaded = false;
            cmbAccountType.Items.Clear();
        }
    }
}