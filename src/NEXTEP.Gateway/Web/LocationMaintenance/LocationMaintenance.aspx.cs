using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Licensing.SoftwareLicensing;
using NEXTEP.Gateway.Common.Utilities;
using Telerik.Web.UI;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Web.LocationMaintenance
{
	public partial class LocationMaintenance : BasePage
	{
		public override bool AllowCompanyChange
		{
			get
			{
				 return true;
			}
		}

		protected void Page_Load(object sender, EventArgs e)
		{
            StateProvinceDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

            if (!Page.IsPostBack)
			{
                btnLocation.Text = RevenueCenterLabeltext.ToUpper();
                lblLocIdentifier.Text = RevenueCenterLabeltext + " Id";
				txtLocGuestInformation.Attributes.Add("maxlength", "200");
				ddlLocSupport.Items.Add(new ListItem("Gold", SupportLevelEnum.Gold.ToString()));
				ddlLocSupport.Items.Add(new ListItem("Platinum", SupportLevelEnum.Platinum.ToString()));
				ddlLocSupport.Items.Add(new ListItem("Diamond", SupportLevelEnum.Diamond.ToString()));
				ddlLocSupport.Items.Add(new ListItem("CBORD", SupportLevelEnum.CBORD.ToString()));
				ddlLocSupport.SelectedIndex = 0;

				Common.API.Users.SetLastModule(User.Identity.Name, "LocationMaintenance");

				ViewState["locationId"] = CurrentLocation.LocationId;
				LoadForm();
			}
		   

			// Link the Key Press and Key up events to the java script
			txtLocPhoneAreaCode.Attributes.Add("onKeyPress", "NumericOnly()");
			txtLocPhoneAreaCode.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

			// Link the Key Press and Key up events to the java script
			txtLocPhonePrefix.Attributes.Add("onKeyPress", "NumericOnly()");
			txtLocPhonePrefix.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

			// Link the Key Press and Key up events to the java script
			txtLocPhoneNumber.Attributes.Add("onKeyPress", "NumericOnly()");
			txtLocPhoneNumber.Attributes.Add("onKeyUp", "return autoTab(this, 4, event)");

			// Link the Key Press and Key up events to the java script
			txtLocFaxAreaCode.Attributes.Add("onKeyPress", "NumericOnly()");
			txtLocFaxAreaCode.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

			// Link the Key Press and Key up events to the java script
			txtLocFaxPrefix.Attributes.Add("onKeyPress", "NumericOnly()");
			txtLocFaxPrefix.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

			// Link the Key Press and Key up events to the java script
			txtLocFaxNumber.Attributes.Add("onKeyPress", "NumericOnly()");
			txtLocFaxNumber.Attributes.Add("onKeyUp", "return autoTab(this, 4, event)");

			// Link the Key Press and Key up events to the java script
			txtLocFax2AreaCode.Attributes.Add("onKeyPress", "NumericOnly()");
			txtLocFax2AreaCode.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

			// Link the Key Press and Key up events to the java script
			txtLocFax2Prefix.Attributes.Add("onKeyPress", "NumericOnly()");
			txtLocFax2Prefix.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

			// Link the Key Press and Key up events to the java script
			txtLocFax2Number.Attributes.Add("onKeyPress", "NumericOnly()");
			txtLocFax2Number.Attributes.Add("onKeyUp", "return autoTab(this, 4, event)");
        }

		public override void CompanyChanged()
		{
		   
		}

		public override void LocationChanged()
		{
			ViewState["locationId"] = CurrentLocation.LocationId;
			LoadForm();
		}

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.LocationMaintenance_Access; }
		}

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
			btnAddAlertLevel.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnLocationSave.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			chkLocationEventsOK.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
		}

		#region PanelTabsHandles

		protected void btnLocationSave_Click(object sender, EventArgs e)
		{
			try
			{
				if (Page.IsValid)
				{
					SaveLocation();
				}
			}
			catch (Exception ex)
			{
				base.HandleException(ex);
			}
		}

		protected void btnLocation_Click(object sender, EventArgs e)
		{
			HandleTab(tabLocation);
			txtLocAddressLine1.Focus();
		}

		protected void HandleTab(Panel showTab)
		{
			string titleText;
			if (showTab.ClientID == tabLocationEventAlertsEdit.ClientID)
			{
				titleText = "Alert Levels for {0}";
			}
			else
			{
				titleText = "Location";
			}


			string locationName = "";

			Common.API.Locations loc = Common.API.Locations.GetLocation(ViewState["locationId"].ToString());
			locationName = string.Format("Edit {0}", loc.Name);

			lblTitle.Text = string.Format("{0} - {1}", locationName, titleText);

			tabLocation.Visible = false;
			tabLocationEventAlerts.Visible = false;
			tabLocationEventAlertsEdit.Visible = false;
			tabAttributes.Visible = false;

			tdLocationSaveCancelButtons.Visible = true;

			showTab.Visible = true;
		}

		protected void btnCancel_Click(object sender, EventArgs e)
		{
			//jsut refresh
			LoadForm();
		}

		protected void btnLocationEventAlerts_Click(object sender, EventArgs e)
		{
			HandleTab(tabLocationEventAlerts);
			tdLocationSaveCancelButtons.Visible = false;
		}

		protected void btnAttributes_Click(object sender, EventArgs e)
		{
			HandleTab(tabAttributes);
			tdLocationSaveCancelButtons.Visible = false;
		}

		#endregion

		#region Form
		protected void LoadForm()
        {
            HandleTab(tabLocation);

            txtAttributeNAme.Text = string.Empty;
            txtAttributeValue.Text = string.Empty;

            btnAttributes.Visible = true;
            btnLocationEventAlerts.Visible = true;
            BindEvents();
            BindAttributes();

            Common.API.Locations location = new Common.API.Locations(ViewState["locationId"].ToString());
            lblTitle.Text = "Edit " + location.Name;
            txtLocName.Text = location.Name;
            txtLocIdentifier.Text = location.LocationIdentifier;

            ddlLocSupport.SelectedIndex = (int)location.SupportLevel;

            txtLocAddressLine1.Text = location.AddressLine1;
            txtLocAddressLine2.Text = location.AddressLine2;
            txtLocCity.Text = location.City;
            ddlLocStateProvince.DataBind();

            // Insert the default item
            ddlLocStateProvince.Items.Insert(0, new ListItem("Select a state", "Select a state"));
            ddlLocStateProvince.SelectedValue = "Select a state";
            
            ListItem stateProvince = ddlLocStateProvince.Items.FindByValue(location.State);
            if (stateProvince != null)
                ddlLocStateProvince.SelectedValue = stateProvince.Value;
            txtLocPostalCode.Text = location.PostalCode;
            txtLocCountry.Text = location.Country;
			txtLocGuestInformation.Text = location.GuestInformation;

            // Parse out the phone number parts if there is enough data
            if (location.Phone.Length >= 3)
            {
                txtLocPhoneAreaCode.Text = location.Phone.Substring(0, 3);
            }
            else
            {
                txtLocPhoneAreaCode.Text = string.Empty;
            }

            if (location.Phone.Length >= 6)
            {
                txtLocPhonePrefix.Text = location.Phone.Substring(3, 3);
            }
            else
            {
                txtLocPhonePrefix.Text = string.Empty;
            }

            if (location.Phone.Length >= 10)
            {
                txtLocPhoneNumber.Text = location.Phone.Substring(6);
            }
            else
            {
                txtLocPhoneNumber.Text = string.Empty;
            }

            // Parse out the Fax number parts if there is enough data
            if (location.Fax.Length >= 3)
            {
                txtLocFaxAreaCode.Text = location.Fax.Substring(0, 3);
            }
            else
            {
                txtLocFaxAreaCode.Text = string.Empty;
            }

            if (location.Fax.Length >= 6)
            {
                txtLocFaxPrefix.Text = location.Fax.Substring(3, 3);
            }
            else
            {
                txtLocFaxPrefix.Text = string.Empty;
            }

            if (location.Fax.Length >= 10)
            {
                txtLocFaxNumber.Text = location.Fax.Substring(6);
            }
            else
            {
                txtLocFaxNumber.Text = string.Empty;
            }

            // Parse out the Fax number parts if there is enough data
            if (location.Fax2.Length >= 3)
            {
                txtLocFax2AreaCode.Text = location.Fax2.Substring(0, 3);
            }
            else
            {
                txtLocFax2AreaCode.Text = string.Empty;
            }

            if (location.Fax2.Length >= 6)
            {
                txtLocFax2Prefix.Text = location.Fax2.Substring(3, 3);
            }
            else
            {
                txtLocFax2Prefix.Text = string.Empty;
            }

            if (location.Fax2.Length >= 10)
            {
                txtLocFax2Number.Text = location.Fax2.Substring(6);
            }
            else
            {
                txtLocFax2Number.Text = string.Empty;
            }

            /*
			if (location.SupportExpiration != null && location.SupportExpiration < DateTime.MaxValue)
			{
				txtLocSupportExpiration.Text = location.SupportExpiration.ToShortDateString();
			}
			else
			{
				txtLocSupportExpiration.Text = string.Empty;
			}
             * */

            ViewState["apptype"] = null;

            // order delivery
            Common.API.Company company = Company.GetCompany(location.CompanyId);

            if (location.ThemeId != string.Empty)
            {
                Common.API.Themes locationTheme = new Themes(location.ThemeId);
                NEXTEP.Gateway.Common.Licensing.SoftwareLicensing.Licensing licensing = new NEXTEP.Gateway.Common.Licensing.SoftwareLicensing.Licensing();
                ApplicationType appType = licensing.GetApplicationType(NEXTEP.Gateway.Common.Utilities.LicensingUtility.LicenseKey, company.CompanyIdentifier, locationTheme.ThemeName);
                ViewState["apptype"] = (int)appType;
            }

            Common.API.MapPoint mp = location.GeoLocation;
            if (mp != null)
            {
                txtLocLat.Text = mp.Lat.ToString("0.######");
                txtLocLon.Text = mp.Lon.ToString("0.######");
            }
            else
            {
                txtLocLat.Text = string.Empty;
                txtLocLon.Text = string.Empty;
            }


            txtLocDirections.Text = location.Directions;
            txtLocEmail.Text = location.Email;
            chkLocFranchise.Checked = location.IsFranchise;

            chkHardwareSupport.Checked = location.OnHardwareSupport;
            chkSoftwareSupport.Checked = location.OnSoftwareSupport;

            location.Dispose();

        }

		private DataRowView GetTask(DataTable deliveryTask, int seqeunce)
		{
			DataView dv = deliveryTask.DefaultView;
			dv.RowFilter = string.Format("Sequence = {0}", seqeunce);
			return (dv.Count == 1) ? dv[0] : null;
		}

		protected void SaveLocation()
		{
			//save
			Common.API.Locations location = Common.API.Locations.GetLocation(ViewState["locationId"].ToString());

			location.AddressLine1 = txtLocAddressLine1.Text;
			location.AddressLine2 = txtLocAddressLine2.Text;
			location.City = txtLocCity.Text;
			location.State = ddlLocStateProvince.SelectedValue;
			location.Country = txtLocCountry.Text;
			location.PostalCode = txtLocPostalCode.Text;
			location.Phone = txtLocPhoneAreaCode.Text + txtLocPhonePrefix.Text + txtLocPhoneNumber.Text;
			location.Fax = txtLocFaxAreaCode.Text + txtLocFaxPrefix.Text + txtLocFaxNumber.Text;
			location.Fax2 = txtLocFax2AreaCode.Text + txtLocFax2Prefix.Text + txtLocFax2Number.Text;
			//location.IsOrderDeliveryEnabled = chkEnableOrderDelivery.Checked;
			location.Directions = txtLocDirections.Text;
			location.Email = txtLocEmail.Text;
			location.IsFranchise = chkLocFranchise.Checked;
			location.GuestInformation = txtLocGuestInformation.Text;

			bool saved = false;

			// Check to see if they selected a valid state
			if (ddlLocStateProvince.SelectedValue == "Select a state")
			{
				AddNotificationError("You must select a state.");
				ddlLocStateProvince.Focus();
			}
			else
			{
				// if order delivery is enabled then validate the delivery tasks
				bool valid = true;

				if (valid)
				{
					location.LocationId = ViewState["locationId"].ToString();

					//only set lat/lon on update
					double lat = double.MinValue;
					double lon = double.MinValue;

					double.TryParse(txtLocLat.Text, out lat);
					double.TryParse(txtLocLon.Text, out lon);

					if (lat != double.MinValue && lon != double.MinValue)
					{
						location.GeoLocation = new MapPoint(lat, lon);
					}
					else
					{
						location.GeoLocation = null;
					}

					switch (location.Update())
					{
						case 0:
							AddNotificationMsg(null, Resources.NotificationMessages.LocationMaintenance_LocationSaved);
							saved = true;
							break;
						case 1:
							AddNotificationError(Resources.ErrorMessages.LocationMaintenance_UnableToSave);
							break;
					}
				}

			}

			//always update the app type when a location is saved. this keeps it in sync with licensing...
			if (saved && ViewState["apptype"] != null)
			{
				Common.API.Themes.UpdateCompanyThemeSetting(location.CompanyId, location.Theme.ThemeName, Themes.CompanyThemeSettings.ApplicationType, ViewState["apptype"].ToString());
			}

			if (saved)
			{
				btnAttributes.Visible = true;
				btnLocationEventAlerts.Visible = true;
				BindAttributes();
				BindEvents();
			}
		}

		private string PrependCountryCode(string number)
		{
			if (!number.StartsWith("1"))
			{
				number = string.Format("1{0}", number);
			}
			return number;
		}


		#endregion

		#region Events

		private void BindEvents()
		{
			if (ViewState["locationId"] != null && ViewState["locationId"].ToString().Length > 0)
			{
				Guid locationid = new Guid(ViewState["locationId"].ToString());
				DataSet ds = Common.API.Locations.GetAllLocationEvents(locationid);
				dgEvents2.DataSource = ds;
				dgEvents2.DataBind();
			}
		}

		protected void chkLocationEventsOK_Click(object sender, EventArgs e)
		{
			try
			{
				if (SaveLocationEventAlerts())
				{
					HandleTab(tabLocationEventAlerts);
					tdLocationSaveCancelButtons.Visible = false;
					BindEvents();
				}
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

		protected void chkLocationEventCancel_Click(object sender, EventArgs e)
		{
			HandleTab(tabLocationEventAlerts);
			BindEvents();
			tdLocationSaveCancelButtons.Visible = false;
		}

		protected void btnSetupEvent_Click(object sender, EventArgs e)
		{
			try
			{
				//if not checked then don't show... button should be disabled anyways
				CheckBox checkbox = (CheckBox)((Button)sender).Parent.FindControl("chkEnabled");

				if (checkbox.Checked)
				{
					Guid eventId = new Guid(((Button)sender).CommandArgument);
					HandleTab(tabLocationEventAlertsEdit);
					LoadEventAlerts(eventId, ((Button)sender).CommandName);
					tdLocationSaveCancelButtons.Visible = false;
				}
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

		protected void chkEventEnabled_CheckedChanged(object sender, EventArgs e)
		{
			try
			{

				CheckBox chk = (CheckBox)sender;

				Guid locationId = new Guid(ViewState["locationId"].ToString());
				Button button = (Button)((CheckBox)sender).Parent.FindControl("btnSetup");
				Guid eventId = new Guid(button.CommandArgument);

				if (chk.Checked)
				{
					//going from unchecked to checked... load up the alerts and display them
					HandleTab(tabLocationEventAlertsEdit);
					LoadEventAlerts(eventId, button.CommandName);
					tdLocationSaveCancelButtons.Visible = false;
				}
				else
				{
					try
					{
						//going from checked to unchecked, disable the alerts if they are setup.
						Common.API.LocationEventAlertLevel.DisableLocationEventAlertLevels(locationId, eventId);
					}
					catch (Exception ex)
					{
						Common.API.Logger.Publish(ex);
						chk.Checked = true;
					}
				}

				button.Enabled = false;

			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}


		protected void dgEvents2_ItemDataBound(object sender, GridItemEventArgs e)
		{
			if (e.Item.ItemType == GridItemType.AlternatingItem || e.Item.ItemType == GridItemType.Item)
			{
				DataRowView drv = e.Item.DataItem as DataRowView;

				CheckBox chk = (CheckBox)e.Item.FindControl("chkEnabled");
				Button but = (Button)e.Item.FindControl("btnSetup");

				int count = Convert.ToInt32(drv["count"]);

				chk.Checked = (count > 0);
				but.Enabled = (count > 0);
				chk.Enabled = !IsReadOnly;
			}
		}

		#endregion

		#region EventAlerts

		private bool SaveLocationEventAlerts()
		{

			if (IsReadOnly) return true;

			//first remove all the existing alert levels...
			Guid locationId = new Guid(ViewState["locationId"].ToString());
			Guid eventId = new Guid(ViewState["eventId"].ToString());
			Common.API.LocationEventAlertLevel.DeleteLevels(locationId, eventId);

			//now add them all back
			for (int i = 0; i < dgEventAlertLevels2.Items.Count; i++)
			{
				DataRow dr = LocationEventAlertLevelTable.Rows[i];
				GridDataItem gvr = dgEventAlertLevels2.Items[i];

				CheckBox cb = (CheckBox)gvr.FindControl("chkEnabled");
				DropDownList ddlUser = (DropDownList)gvr.FindControl("ddlUser");
				DropDownList ddlTime = (DropDownList)gvr.FindControl("ddlTime");
				DropDownList ddlDelivery = (DropDownList)gvr.FindControl("ddlDelivery");

				Common.API.LocationEventAlertLevel leal = new LocationEventAlertLevel();
				leal.IsEnabled = cb.Checked;
				leal.IsNextep = Convert.ToBoolean(dr["IsNextep"]);
				leal.Level = (i + 1);
				leal.LocationId = locationId;
				leal.EventId = eventId;
				leal.Minutes = int.Parse(ddlTime.SelectedValue);

				if (leal.IsNextep)
				{
					leal.DeliveryType = LocationEventAlertLevel.AlertDeliveryType.Email;
				}
				else
				{
					leal.UserId = new Guid(ddlUser.SelectedValue);
					leal.DeliveryType = (LocationEventAlertLevel.AlertDeliveryType)Enum.Parse(typeof(LocationEventAlertLevel.AlertDeliveryType), ddlDelivery.SelectedValue);
				}

				leal.Save();
			}

			return true;
		}

		private void DeleteLocationEventAlert(string locationEventAlertLevelId)
		{
			//remove it from the list and delete on OK.
			DataTable dt = LocationEventAlertLevelTable;

			if (dt != null)
			{
				DataRow[] rows = dt.Select("LocationEventAlertLevelId = '" + locationEventAlertLevelId + "'");
				dt.Rows.Remove(rows[0]);
			}

			//rebind now that the row is deleted.
			dgEventAlertLevels2.DataSource = LocationEventAlertLevelTable;
			dgEventAlertLevels2.DataBind();

		}

		protected void btnAddAlertLevel_Click(object sender, EventArgs e)
		{
			//add a row to the grid.
			try
			{
				//first save off all the values in case there were changes before this post back...
				for (int i = 0; i < dgEventAlertLevels2.Items.Count; i++)
				{
					DataRow dr = LocationEventAlertLevelTable.Rows[i];
					GridDataItem gvr = dgEventAlertLevels2.Items[i];

					if (!Convert.ToBoolean(dr["IsNextep"]))
					{
						DropDownList ddlUser = (DropDownList)gvr.FindControl("ddlUser");
						DropDownList ddlDelivery = (DropDownList)gvr.FindControl("ddlDelivery");

						dr["UserId"] = new Guid(ddlUser.SelectedValue);
						dr["Type"] = int.Parse(ddlDelivery.SelectedValue);
					}

					CheckBox cb = (CheckBox)gvr.FindControl("chkEnabled");
					DropDownList ddlTime = (DropDownList)gvr.FindControl("ddlTime");
					dr["Minutes"] = int.Parse(ddlTime.SelectedValue);
					dr["IsEnabled"] = cb.Checked;
				}


				//add new empty row
				AddEmptyLocationEventAlertLevelRow(false, LocationEventAlertLevelTable.Rows.Count);

				//move nextep row to the bottom.
				DataTable dt = LocationEventAlertLevelTable;
				DataRow[] rows = dt.Select("IsNextep = 1");
				rows[0]["Level"] = LocationEventAlertLevelTable.Rows.Count;

				//rebind now that the row is deleted.
				dgEventAlertLevels2.DataSource = LocationEventAlertLevelTable;
				dgEventAlertLevels2.DataBind();
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

		private void AddEmptyLocationEventAlertLevelRow(bool isNextep, int level)
		{
			DataTable dt = LocationEventAlertLevelTable;
			DataRow dr = dt.NewRow();

			//new one. default to Email and 5 minutes (0 for level 1), and IsEnabled = true

			int minutes = 5;
			if (level == 1)
			{
				minutes = 0;
			}

			Object[] items = { new Guid(), level, new Guid(), 0, minutes, new Guid(ViewState["locationId"].ToString()), new Guid(ViewState["eventId"].ToString()), 1, isNextep };

			dr.ItemArray = items;

			LocationEventAlertLevelTable.Rows.InsertAt(dr, level - 1);
		}

		private void LoadEventAlerts(Guid eventId, string eventName)
		{
			lblTitle.Text = string.Format(lblTitle.Text, eventName);

			//load the grid with event alert levels
			Guid locationId = new Guid(ViewState["locationId"].ToString());
			ViewState["eventId"] = eventId;
			DataSet ds = Common.API.LocationEventAlertLevel.GetAllLocationEventAlertLevels(locationId, eventId);
			LocationEventAlertLevelTable = ds.Tables[0];

			if (LocationEventAlertLevelTable.Rows.Count == 0)
			{
				//no rows, prepopulate with two (NEXTEP is always on the bottom.
				AddEmptyLocationEventAlertLevelRow(false, 1);
				AddEmptyLocationEventAlertLevelRow(true, 2);
			}

			dgEventAlertLevels2.DataSource = LocationEventAlertLevelTable;
			dgEventAlertLevels2.DataBind();
		}

		private void SetAlertLevelControlValues(Common.API.LocationEventAlertLevel alertLevel, DropDownList ddlDeliver, DropDownList ddlUser, DropDownList ddlMinutes)
		{
			ListItem li = null;

			if (ddlDeliver != null)
			{
				li = ddlDeliver.Items.FindByValue(alertLevel.DeliveryType.ToString());
				if (li != null)
				{
					ddlDeliver.SelectedIndex = ddlDeliver.Items.IndexOf(li);
				}
			}

			if (ddlUser != null)
			{
				li = ddlUser.Items.FindByValue(alertLevel.UserId.ToString());
				if (li != null)
				{
					ddlUser.SelectedIndex = ddlUser.Items.IndexOf(li);
				}
			}

			li = ddlMinutes.Items.FindByValue(alertLevel.Minutes.ToString());
			if (li != null)
			{
				ddlMinutes.SelectedIndex = ddlMinutes.Items.IndexOf(li);
			}
		}

		private void LoadUsers(DropDownList ddlUser)
		{
			DataSet ds = Common.API.Locations.GetAllUsers(new Guid(ViewState["locationId"].ToString()));

			ddlUser.DataSource = ds;
			ddlUser.DataValueField = "UserId";
			ddlUser.DataTextField = "UserName";
			ddlUser.DataBind();
		}

		private void LoadTime(DropDownList ddlTime, bool showImmediate)
		{
			ddlTime.Items.Clear();
			for (int i = 0; i <= 120; i += 5)
			{
				if (i == 0 && showImmediate)
				{
					ddlTime.Items.Add(new ListItem("Immediate", i.ToString()));
				}
				else if (i > 0)
				{
					ddlTime.Items.Add(i.ToString());
				}
			}
		}

		private DataTable LocationEventAlertLevelTable
		{
			get
			{
				return (DataTable)ViewState["LocationEventAlertLevelTable"];
			}
			set
			{
				ViewState["LocationEventAlertLevelTable"] = value;
			}
		}

		protected void dgEventAlertLevels2_ItemCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				switch (e.CommandName)
				{
					case "Delete":
						DeleteLocationEventAlert(e.CommandArgument.ToString());
						break;
				}
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

		protected void dgEventAlertLevels2_ItemDataBound(object sender, GridItemEventArgs e)
		{
			try
			{
				if (e.Item.ItemType == GridItemType.AlternatingItem || e.Item.ItemType == GridItemType.Item)
				{
					DataRowView drv = e.Item.DataItem as DataRowView;

					CheckBox cb = (CheckBox)e.Item.FindControl("chkEnabled");

					if (cb != null)
					{
						cb.Attributes["ID"] = Convert.ToString(drv["LocationEventAlertLevelId"]);
						cb.Checked = Convert.ToBoolean(drv["IsEnabled"]);
					}

					DropDownList ddlUser = (DropDownList)e.Item.FindControl("ddlUser");
					DropDownList ddlTime = (DropDownList)e.Item.FindControl("ddlTime");
					DropDownList ddlDelivery = (DropDownList)e.Item.FindControl("ddlDelivery");
					Label lblNextep = (Label)e.Item.FindControl("lblNextep");
					ImageButton lnkDelete = (ImageButton)e.Item.FindControl("lnkDelete");

					bool isNextep = Convert.ToBoolean(drv["IsNextep"]);

					lblNextep.Visible = isNextep;

					ddlUser.Visible = !isNextep;
					lnkDelete.Visible = !isNextep && !IsReadOnly;
					ddlDelivery.Visible = !isNextep;

					LoadTime(ddlTime, (e.Item.ItemIndex == 0));

					ListItem li = ddlTime.Items.FindByValue(drv["Minutes"].ToString());
					if (li != null)
					{
						ddlTime.SelectedValue = li.Value;
					}

					if (!isNextep)
					{
						LoadUsers(ddlUser);

						li = ddlUser.Items.FindByValue(drv["UserId"].ToString());
						if (li != null)
						{
							ddlUser.SelectedValue = li.Value;
						}

						li = ddlDelivery.Items.FindByValue(drv["Type"].ToString());
						if (li != null)
						{
							ddlDelivery.SelectedValue = li.Value;
						}
					}
				}
			}
			catch (Exception ex)
			{
				string x = ex.Message;
				Common.API.Logger.Publish(ex);
			}

		}



		#endregion

		#region attributes

		protected void dgAttributes2_ItemCommand(object sender, GridCommandEventArgs e)
		{
			if (e.CommandName == "DeleteAttribute")
			{
				string name = e.CommandArgument.ToString().ToLower();

				if (ViewState["locationId"] == null)
				{
					return;
				}

				NEXTEP.Gateway.Common.API.Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(ViewState["locationId"].ToString());
				loc.DeleteAttribute(name);
				BindAttributes();
			}
		}

		private void BindAttributes()
		{
			if (ViewState["locationId"] != null)
			{
				NEXTEP.Gateway.Common.API.Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(ViewState["locationId"].ToString());
				DataSet ds = loc.GetAllAttributes();
				dgAttributes2.DataSource = ds;
				dgAttributes2.DataBind();
			}
		}

		protected void btnAddAttribute_Click(object sender, EventArgs e)
		{
			if (ViewState["locationId"] == null)
			{
				return;
			}

			string name = txtAttributeNAme.Text;
			string value = txtAttributeValue.Text;

			// Make sure an item was selected from the dropdown list
			if (name != string.Empty && value != string.Empty)
			{
				NEXTEP.Gateway.Common.API.Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(ViewState["locationId"].ToString());
				loc.CreateAttribute(name, value);
			}

			txtAttributeValue.Text = string.Empty;
			txtAttributeNAme.Text = string.Empty;

			//refresh the grid.
			BindAttributes();
		}

		#endregion

	}
}
