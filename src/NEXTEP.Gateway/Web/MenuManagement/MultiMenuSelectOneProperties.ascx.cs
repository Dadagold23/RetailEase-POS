using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Text;
using System.IO;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Web.MenuManagement;


namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class MultiMenuSelectOneProperties : System.Web.UI.UserControl
    {
        private object _dataItem = null;
         
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            object buttonNumber = DataBinder.Eval(DataItem, "buttonnumber");
            object itemSelected = DataBinder.Eval(DataItem, "posid");
            object priceLevel = DataBinder.Eval(DataItem, "pricelevel");
            object showPriceSelected = DataBinder.Eval(DataItem, "showpriceflag");
            object nextMenuSelected = DataBinder.Eval(DataItem, "nextmenu");
			object modMenuSelected = null;

            if (Page is EOSMenus)
			{
				modMenuSelected = DataBinder.Eval(DataItem, "modifymenu");
			}

            string nullArgumentChecker;

            if (buttonNumber == null)
            {
                nullArgumentChecker = String.Empty;
            }
            else
            {
                nullArgumentChecker = buttonNumber.ToString();
            }
            if (nullArgumentChecker != String.Empty)
            {
                ddlItem.SelectedPOSID = itemSelected.ToString();
                if (priceLevel != null)
                {
                    CurrentMenuValues.PopulatePriceLevelsForItem(ddlItem.SelectedPOSID, ddlPriceLevel);
                    if (ddlPriceLevel.Items.Count > 0)
                    {
                        pricelevelrow.Visible = true;
                    }
                    else
                    {
                        pricelevelrow.Visible = false;
                    }
                    ddlPriceLevel.SelectedValue = priceLevel.ToString();

                }
                if (showPriceSelected.ToString() == "true")
                {
                    chkShowPrice.Checked = true;
                }
                ddlNextMenu.SelectedMenuId = nextMenuSelected.ToString();

				if (Page is EOSMenus)
				{
					ddlModMenu.SelectedMenuId = modMenuSelected.ToString();
                    modMenuRow.Visible = true;
                }
                else
                {
                    modMenuRow.Visible = false;
                }
            }
        }
    
        
        protected void MultiMenuSelectOneProperties_DataBinding(object sender, System.EventArgs e)
        {
            object buttonNumber = DataBinder.Eval(DataItem, "buttonnumber");
            object itemSelected = DataBinder.Eval(DataItem, "posid");
            object priceLevel = DataBinder.Eval(DataItem, "pricelevel");
            object showPriceSelected = DataBinder.Eval(DataItem, "showpriceflag");
            object nextMenuSelected = DataBinder.Eval(DataItem, "nextmenu");

			object modMenuSelected = null;

			if (Page is EOSMenus)
			{
				modMenuSelected = DataBinder.Eval(DataItem, "modifymenu");
			}

            if (buttonNumber != DBNull.Value)
            {
                ViewState["buttonnumber"] = buttonNumber.ToString();
                btnSave.CommandName = "Update";
            }
            else
            {
                btnSave.CommandName = "PerformInsert";
            }
        }


        protected void ddlItem_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            CurrentMenuValues.PopulatePriceLevelsForItem(ddlItem.SelectedPOSID, ddlPriceLevel);
            pricelevelrow.Visible = (ddlPriceLevel.Items.Count > 0);
        }

        private void InitializeControls()
        {
            XmlNode menuItemNode;

            if (Session["menuItemNode"] != null)
            {
                menuItemNode = (XmlNode)Session["menuItemNode"];
            }
        }

        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            this.DataBinding += new System.EventHandler(this.MultiMenuSelectOneProperties_DataBinding);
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

        public string ButtonNumber
        {
            get
            {
                return (string)ViewState["buttonnumber"];
            }
        }

        public string PriceLevel
        {
            get
            {
                return ddlPriceLevel.SelectedValue;
            }
        }

        public string SelectedItemPOSId
        {
            get
            {
                return ddlItem.SelectedPOSID;
            }
        }

        public string NextMenuId
        {
            get
            {
                return ddlNextMenu.SelectedMenuId;
            }
        }

		public string ModifierMenuId
		{
			get
			{
				if (Page is EOSMenus)
				{
                    return ddlModMenu.SelectedMenuId ?? string.Empty;
				}
				else
				{
					return string.Empty;
				}
			}
		}

        public string GetShowPriceValue
        {
            get
            {
                if (chkShowPrice.Checked)
                {
                    return "true";
                }
                else
                {
                    return "false";
                }
            }
        }

        public bool ShowPrice
        {
            get
            {
                return chkShowPrice.Checked;
            }
        }

        public void Initialize()
        {
            InitializeControls();
        }
    }
}