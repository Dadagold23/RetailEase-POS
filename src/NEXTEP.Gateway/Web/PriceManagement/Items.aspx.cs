using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using NEXTEP.Gateway.Web.MenuManagement;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.PriceManagement
{
	public partial class Items : BasePage
	{
        private bool canEditItems = false;
        private bool canEnableDisableItem = false;
        private bool canEditItemPrice = false;

        private Common.Enumerations.PermissionRights priceManRights_ChangePrice =Common.Enumerations.PermissionRights.None;
        public override bool AllowCompanyChange
		{
			get
			{
				return false;
			}
		}

		public override bool ShowWarningOnLocationChange
		{
			get
			{
				return true;
			}
		}

        protected void Page_Load(object sender, EventArgs e)
        {
            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = (ThirdPartyMenuSyncSettings)Session["ThirdPartySyncSettings"] ?? new ThirdPartyMenuSyncSettings(CompanyId, CurrentLocation.LocationId); 

            canEditItems = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EditItems) == Common.Enumerations.PermissionRights.Full;
            canEnableDisableItem = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EnableDisableItems) == Common.Enumerations.PermissionRights.Full;
            canEditItemPrice = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EditPrice) == Common.Enumerations.PermissionRights.Full;

            if (thirdPartyMenuSyncSettings.SyncIsEnabled)
            {
                if (thirdPartyMenuSyncSettings.SyncItemOnOff)
                {
                    canEnableDisableItem = false;
                }
                if (thirdPartyMenuSyncSettings.SyncPrices)
                {
                    canEditItemPrice = false;
                }
            }

            if (!Page.IsPostBack)
            {
                if (CurrentLocation.IsPreview)
                {
                    AddNotificationMsg(Resources.NotificationMessages.Location_NA_Title, Resources.NotificationMessages.Location_NA_LocationIsPreview);
                    pnlList.Visible = false;

                }
                else
                {
                    //if this location is not allowed then show error
                    Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();

                    if (status.IsWaiting)
                    {
                        AddNotificationMsg(Resources.NotificationMessages.Location_NA_Title, Resources.NotificationMessages.Location_NA_MenuPublishWaiting);
                        pnlList.Visible = false;
                    }
                    else
                    {
                        pnlList.Visible = true;

                        if (status.IsLocked)
                        {
                            NEXTEP.Gateway.Common.API.Locking menuLock = NEXTEP.Gateway.Common.API.Locking.GetLockByLocationId(LocationId);

                            if (menuLock != null)
                            {
                                if (menuLock.LockedByUser != new Guid(UserId)
                                    && DateTime.Now > menuLock.LockedDate)
                                {
                                    string message = String.Format(Resources.NotificationMessages.Location_NA_MenuLockedWaiting, menuLock.lockedByUserName);

                                    AddNotificationMsg(Resources.NotificationMessages.Location_NA_Title, message, status.IsLocked);

                                    pnlList.Visible = false;
                                }
                            }
                            else
                            {
                                AddNotificationError(Resources.ErrorMessages.Locking_FailedToGetLock);
                            }
                        }
                    }
                }
                currentMenu.Text = HttpContext.Current.Session["CurrentMenuName"].ToString();
                if (HttpContext.Current.Session["MM_LocationId"] != null)
                {
                    DataTable dt = Common.API.MenuManagement.GetLocationMenuIdsForLocation(CurrentCompany, HttpContext.Current.Session["MM_LocationId"].ToString());
                    if (dt.Rows.Count > 1)
                    {

                        savedMenus.Visible = true;
                        savedMenus.Text = "All saved menus";
                        areMoreMenus.Value = "true";
                    }
                    else
                    {
                        savedMenus.Visible = false;
                        areMoreMenus.Value = "false";
                    }
                }
                else
                {
                    savedMenus.Visible = false;
                    areMoreMenus.Value = "false";
                }
            }

            txtSearch.Attributes.Add("onkeypress", "return doClick(event,'" + btnSearch.ClientID + "')");
            btnSearch.Enabled = true;
            MasterPage.MasterScriptManager.EnablePageMethods = true;

            if (Session["ItemSortCol"] == null)
            {
                Session["ItemSortCol"] = "buttontext";
            }

            if (Session["ItemSortDirection"] == null)
            {
                Session["ItemSortDirection"] = "ASC";
            }


            // Add confirmations to breadcrumb.
            SiteMapPath oSiteMapPath = (SiteMapPath)this.Master.FindControl("SiteMapPath");
            int i = 0;
            while (i < 5)
            {
                SiteMapNodeItem oBreadCrumb = (SiteMapNodeItem)oSiteMapPath.Controls[i];
                oBreadCrumb.Attributes.Add("onclick", "return confirm('Are you sure you want to leave? If you leave any changes you have not saved will be lost.');");
                i += 2;
            }

            // Add confirmations to menu.
            System.Web.UI.WebControls.Menu oMenu = (System.Web.UI.WebControls.Menu)this.Master.FindControl("menu");
            if (oMenu != null)
            {
                oMenu.Attributes.Add("onclick", "return confirm('Are you sure you want to leave? If you leave any changes you have not saved will be lost.');");
            }

           if(!canEditItems && !canEnableDisableItem & !canEditItemPrice)
            {
                btnSave.Visible = false;
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
		{
			int pricePrecision = Common.API.Modules.GetPricePrecision(base.CompanyId);

			ClientScript.RegisterStartupScript(this.GetType(), "startup",
								@"<script language='javascript'> var _pricePrecision = " + pricePrecision + "; </script>");
		}

		protected void btnSearch_Click(object sender, EventArgs e)
		{
			dgItems.PageSize = 100;
			dgItems.CurrentPageIndex = 0;
			ViewState["SearchFor"] = txtSearch.Text.Replace("'", "''");
			dgItems.Rebind();
		}


		private string GetItemFilter()
		{
			System.Text.StringBuilder filterCriteria = new System.Text.StringBuilder();

			if (ViewState["SearchFor"] != null)
			{
				string searchFor = ViewState["SearchFor"].ToString();
				filterCriteria.Append("(buttontext Like '%" + searchFor + "%'");
				filterCriteria.Append(" OR posid Like '%" + searchFor + "%'");
				filterCriteria.Append(" OR Identifier Like '%" + searchFor + "%'");
				filterCriteria.Append(" OR ButtonText Like '%" + searchFor + "%'");
				filterCriteria.Append(" OR POSText Like '%" + searchFor + "%'");
				filterCriteria.Append(" OR ReceiptText Like '%" + searchFor + "%'");
				filterCriteria.Append(" OR KitchenText Like '%" + searchFor + "%'");
				filterCriteria.Append(" OR MenuBoardText Like '%" + searchFor + "%')");

			}
			return filterCriteria.ToString();
		}


		protected OrderProcess.OrderProcess PriceManOrderProcess
		{
			get
			{
				if (Session["PriceManagement_OP"] == null)
				{
                    string locationMenuId = Common.API.MenuManagement.GetCurrentLocationMenuId();
                    if (string.IsNullOrEmpty(locationMenuId))
                    {
                        locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(CurrentCompany, LocationId);
                    }

					OrderProcess.OrderProcess op = new NEXTEP.Gateway.OrderProcess.OrderProcess(CurrentCompany, new Guid(CurrentLocation.LocationId), locationMenuId, false, true);
					Session["PriceManagement_OP"] = op;
				}
				return ((OrderProcess.OrderProcess)Session["PriceManagement_OP"]);
			}
		}

		protected void btnCancel_Click(object sender, EventArgs e)
		{
			Session["PriceManagement_OP"] = null;
			Session["PriceManagement_ItemUpdates"] = null;
			Response.Redirect("~/Web/MenuManagement/Menu.aspx");
		}

        protected void btnSavePrice_Click(object sender, EventArgs e)
        {
            string activeLocationMenu = Common.API.MenuManagement.FindActiveLocationMenuId(CurrentCompany, LocationId);
            if (savedMenus.Checked)
            {
                // If publish to all saved menus is true, Get all the locationMenuids from LocationMenus table
                DataTable dt = Common.API.MenuManagement.GetLocationMenuIdsForLocation(CurrentCompany, CurrentLocation.LocationId);
                foreach (DataRow locationMenuId in dt.Rows)
                {
                    SaveAllChanges(locationMenuId["LocationMenuId"].ToString(), (activeLocationMenu == locationMenuId["LocationMenuId"].ToString()));
                }
            }
            else
            {
                SaveAllChanges(HttpContext.Current.Session["LocationMenuId"].ToString(), (activeLocationMenu == HttpContext.Current.Session["LocationMenuId"].ToString()));
            }

            Session["PriceManagement_ItemUpdates"] = null;
            Session["PriceManagement_OP"] = null;
            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            // saves the option in a boolean variable 
            SaveAllChanges(HttpContext.Current.Session["LocationMenuId"].ToString(), true);
            Session["PriceManagement_ItemUpdates"] = null;
            Session["PriceManagement_OP"] = null;
            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
        }
       
        /// <summary>
       /// Gets called when Pricemanagement is called only for publishing changes to all menus in current location
       /// </summary>
        private void SaveAllChanges(string locationMenuId, bool publishChanges)
		{
            try
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                XmlWriter writer = XmlWriter.Create(sb, settings);
                writer.WriteStartElement("PROCESSITEMUPDATES");
                writer.WriteAttributeString("locationmenuid", locationMenuId);
                writer.WriteAttributeString("audittext", "Price Management Item Update. " + TrackedItemsUpdates.Values.Count.ToString() + " item(s) changed");

                if (publishChanges)
                {
                    writer.WriteAttributeString("publish", "true");
                }
                else
                {
                    writer.WriteAttributeString("publish", "false");
                }

                int numChanges = 0;
                //for each tracked change send a messag
                foreach (ItemUpdateSetting ius in TrackedItemsUpdates.Values)
                {
                    if (ius.IsChanged)
                    {
                        numChanges++;
                        writer.WriteStartElement("ITEM");
                        writer.WriteAttributeString("posid", ius.POSID);
                        if (!string.IsNullOrWhiteSpace(ius.Identifier))
                        {
                            writer.WriteAttributeString("identifier", ius.Identifier);
                        }
                        writer.WriteAttributeString("enabled", ius.Enabled.ToString().ToLower());
                        writer.WriteAttributeString("price", ius.Price.ToString("0.00"));
                        writer.WriteEndElement();
                    }
                }

                writer.WriteEndElement();
                writer.Close();

                Common.API.Logger.Publish(Log.LogLevel.Informational,
                                string.Format("PriceManangement.SaveAllChanges() - company: {0}, Location: {1}, number of changes: {2}", CurrentLocation.CompanyIdentifier, CurrentLocation.LocationIdentifier, numChanges));

                if ((numChanges > 0) || !publishChanges) 
                {
					//shove directly into the command processor for mynextep commands
                    NEXTEP.Gateway.Common.Commands.CommandFactory.ExecuteCommand(CurrentCompany.CompanyIdentifier, CurrentLocation.LocationIdentifier, CurrentLocation.Theme.ThemeName, sb.ToString());
                }

                CurrentMenuValues.ClearCurrentMenus();
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}


		public class ItemUpdateSetting
		{
			OrderProcess.Item.Item _originalItem;
			bool _originalEnabled;
			decimal _originalPrice;
			public ItemUpdateSetting(OrderProcess.Item.Item originalItem)
			{
				_originalItem = originalItem;
				_enabled = _originalItem.IsEnabled.Value;
				if (_originalItem.GetFirstPrice().ItemPrice != null)
				{
					_price = _originalItem.GetFirstPrice().ItemPrice.Value;
				}
				else
				{
					_price = 0.0m;
				}

				_originalPrice = _price;
				_originalEnabled = _enabled;

				this.POSID = _originalItem.POSId;
                this.Identifier = _originalItem.Identifier;
			}

			public string POSID { get; set; }
            public string Identifier { get; set; }
			private bool _enabled;

			public bool Enabled
			{
				get { return _enabled; }
				set
				{
					_originalItem.IsEnabled = value;
					_enabled = value;
				}
			}

			private decimal _price;

			public decimal Price
			{
				get { return _price; }
				set
				{
					_originalItem.GetFirstPrice().ItemPrice = value;
					_price = value;
				}
			}

			/// <summary>
			/// will return true if the value are different than the original items values
			/// </summary>
			public bool IsChanged
			{
				get
				{
					return (_enabled != _originalEnabled ||
						_price != _originalPrice);
				}
			}
		}


		private ItemUpdateSetting GetItemUpdateSetting(string posid, bool trackUpdate)
		{
			if (TrackedItemsUpdates.ContainsKey(posid))
			{
				return TrackedItemsUpdates[posid];
			}

			OrderProcess.Item.Item item = this.PriceManOrderProcess.Items.FindItemRecursive(posid);
			ItemUpdateSetting ius = new ItemUpdateSetting(item);

			if (trackUpdate)
			{
				TrackedItemsUpdates.Add(posid, ius);
			}

			return ius;
		}


		public System.Collections.Generic.Dictionary<string, ItemUpdateSetting> TrackedItemsUpdates
		{
			get
			{
				if (Session["PriceManagement_ItemUpdates"] == null)
				{
					Session["PriceManagement_ItemUpdates"] = new System.Collections.Generic.Dictionary<string, ItemUpdateSetting>();
				}

				return (System.Collections.Generic.Dictionary<string, ItemUpdateSetting>)Session["PriceManagement_ItemUpdates"];
			}
		}

		private bool _priceChanged = false;
		public void dgtxtPrice_TextChanged(Object sender, EventArgs e)
		{
			TextBox txtPrice = (TextBox)sender;
			Label label = (Label)txtPrice.Parent.FindControl("lblid");
			ItemUpdateSetting us = GetItemUpdateSetting(label.Text, true);
			string price = txtPrice.Text.Replace('$', ' ').Trim();
			us.Price = decimal.Parse(price);
			_priceChanged = true;
		}

        protected void dgItems_PreRender(object sender, EventArgs e)
        {
            try
            {
                if (_priceChanged)
                {
                    dgItems.Rebind();
                }

                PopulateToggleImage();
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void EditItemEnabled(string identifier)
		{
			//get the item and flip the value. only work on the saved copy!
			ItemUpdateSetting us = GetItemUpdateSetting(identifier, true);
			us.Enabled = !us.Enabled;

			dgItems.Rebind();
			//TODO: BFM Never used? _priceChanged = true;
		}

		private void PopulateToggleImage()
		{
			ItemUpdateSetting item = null;

			foreach (GridDataItem row in dgItems.Items)
			{
				if (row.ItemType == GridItemType.Item || row.ItemType == GridItemType.AlternatingItem)
				{
					Label idLabel = (Label)row.Cells[3].FindControl("lblid");
					item = GetItemUpdateSetting(idLabel.Text, false);

					//set enabled button
					ImageButton imageButton = (ImageButton)row.Cells[0].FindControl("lnkEnable");
					if (item.Enabled)
					{
						imageButton.ImageUrl = "~/Images/enable.png";
                        imageButton.ToolTip = "On";
					}
					else
					{
						imageButton.ImageUrl = "~/Images/Disable.png";
                        imageButton.ToolTip = "Off";
					}

					//set price textbox
					TextBox textBox = (TextBox)row.Cells[3].FindControl("dgtxtPrice");
					textBox.Style["TEXT-ALIGN"] = "right";
					textBox.Attributes.Add("onchange", "PopulateCurrency(this.id, 'True');");
					textBox.Attributes.Add("onkeypress", "return DecimalOnly(event);");

					//       textBox.Text = item.Price.ToString("0.00");

                    if (!canEnableDisableItem)
                    {
                        imageButton.Enabled = false;
                        imageButton.ImageUrl = item.Enabled ? "~/Images/EnableDisabled.png" : "~/Images/DisableDisabled.png";
                        imageButton.Style.Add("cursor", "default");
                    }
                    if (!canEditItemPrice)
                    {
                        textBox.Enabled = false;
                        textBox.ReadOnly = true;
                        textBox.BackColor = System.Drawing.Color.LightGray;
                    }
                }
			}
		}

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
            get { return Common.Enumerations.Permissions.MenuManagement_PriceManagement; }
        }
   
        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
            //there is either full or none for 86'ing items
        }

		public override bool AllowLocationChange
		{
			get
			{
				return false;
			}
		}

		protected void ItemsIncreasePageSize_Click(object sender, EventArgs e)
		{
			dgItems.PageSize += 50;
			dgItems.Rebind();
		}

		protected void dgItems_SortCommand(object sender, GridSortCommandEventArgs e)
		{
			Session["ItemSortCol"] = e.SortExpression;

			if (e.NewSortOrder == GridSortOrder.Ascending)
			{
				Session["ItemSortDirection"] = "ASC";
			}
			else if (e.NewSortOrder == GridSortOrder.Descending)
			{
				Session["ItemSortDirection"] = "DESC";
			}
			else
			{
				Session["ItemSortCol"] = "buttontext";
				Session["ItemSortDirection"] = "ASC";
			}
		}

		protected void dgItems_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			DataTable dt = null;
            priceManRights_ChangePrice=CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_PriceManagement_ChangePrice);
            dt = PriceManOrderProcess.GetItemsDataTable(false, null, null, false);
			DataView dv = dt.DefaultView;
			dv.RowFilter = GetItemFilter();
			dgItems.DataSource = dv;
			TotalItems.Value = dv.Count.ToString();
		}

		protected void lnkEnable_Click(object sender, ImageClickEventArgs e)
		{
			EditItemEnabled(((ImageButton)sender).CommandArgument.ToString());
		}

        protected void dgItems_ItemDataBound(object sender, GridItemEventArgs e)
        {
            try
            {
                TextBox txt = (TextBox)e.Item.FindControl("dgtxtPrice");
                if (txt != null)
                {
                    switch (priceManRights_ChangePrice)
                    {
                        case Common.Enumerations.PermissionRights.Full:
                            dgItems.Columns[dgItems.Columns.Count - 1].Visible = true;
                            txt.Enabled = true;
                            txt.Visible = true;
                            break;
                        case Common.Enumerations.PermissionRights.ReadOnly:
                            dgItems.Columns[dgItems.Columns.Count - 1].Visible = true;
                            txt.Enabled = false;
                            txt.Visible = true;
                            break;
                        case Common.Enumerations.PermissionRights.None:
                            dgItems.Columns[dgItems.Columns.Count - 1].Visible = false;
                            txt.Enabled = false;
                            txt.Visible = false;
                            break;
                    }
                }
            }
            catch
            { }
        }
    }
}