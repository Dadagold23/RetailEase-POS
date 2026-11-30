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
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate;
using System.Xml.Linq;
using System.Xml;
using NEXTEP.Gateway.Common.Utilities;
using System.Data.SqlClient;
using System.IO;
using Telerik.Web.UI;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Web.PromotionManagement
{
	public partial class AdvancedPublish : BasePage
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!Page.IsPostBack)
			{
                lblLocations.Text = RevenueCenterLabeltextPlural + ":";

                BindLocationGroupsAndLocations();

				HandlePanel(pnlEditor);


			}
		}

		protected void HandlePanel(Panel showPanel)
		{
			pnlEditor.Visible = false;
			pnlSuccess.Visible = false;

			showPanel.Visible = true;
		}

		protected void btnOK_Click(object sender, EventArgs e)
		{
            List<string> locationIds = new List<string>();
                    
			try
			{
                //get list of locations that will be published to
                BuilLocationListToPublish(locationIds);
               
				

				// Process each location.
                for (int i = 0; i < locationIds.Count; i++)
				{
					try
					{
                        Locations location = Locations.GetLocation(locationIds[i]);
						if (location == null)
						{
							continue;
						}

						Company company = Company.GetCompany(location.CompanyId);
						Themes theme = new Themes(location.ThemeId);
						Locations defaultLocation = Locations.GetLocation(Session["LocationId"].ToString());

						// Only publish this if the themes match.
						if (location.ThemeId == defaultLocation.ThemeId)
						{
							try
							{

                                try
                                {
                                    bool publish = true;

                                    //allow excluding some companies from publishes. this is used by dev.
                                    if (!Common.Utilities.LicensingUtility.IsCompanyOKToPublishTo(CurrentCompany.CompanyIdentifier))
                                    {
                                        publish = false;
                                    }

                                    if (publish)
                                    {
                                        //publish the update down to the kiosk.
                                        PublishToLocation(defaultLocation, location);
                                    }
                                    else
                                    {
                                        AddNotificationError(Resources.ErrorMessages.Publish_BadCompanyError);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    AddNotificationError(Resources.ErrorMessages.PageError_UnkownError);
                                    throw new Exception("Unable to publish promotions " + " " + i.ToString() + location.LocationIdentifier + ex.Message, ex);
                                }
							}
							catch (Exception ex)
							{
								AddNotificationError(Resources.ErrorMessages.PageError_UnkownError);
								throw new Exception(i.ToString() + location.LocationIdentifier + " " + ex.Message, ex);
							}
						}
					}
					catch (Exception ex)
					{
						AddNotificationError(Resources.ErrorMessages.PageError_UnkownError);
						throw new Exception(" 2 " + ex.Message, ex);
					}
				}

                if (locationIds.Count > 0)
				{
					// Close sessions.

					HandlePanel(pnlSuccess);
				}
				else
				{
					AddNotificationError(Resources.ErrorMessages.Publish_LocationMustBeSelected);
				}
			}
			catch (Exception ex)
			{
				AddNotificationError(Resources.ErrorMessages.PageError_UnkownError);
				Logger.Publish(ex);
			}
		}

        private void BuilLocationListToPublish(List<string> locationIds)
        {
            if (pnlAdvanced.Visible)
            {
                SortedList selectedLocations = (SortedList)ViewState["SelectedCheckBoxItems"];

                if (selectedLocations == null)
                {
                    selectedLocations = new SortedList();
                }

                if (rgLocationGroups != null)
                {
                    CheckBox oCheckBox = null;
                    foreach (GridDataItem gvr in rgLocationGroups.Items)
                    {
                        oCheckBox = (CheckBox)gvr.FindControl("chkSelected");

                        if (oCheckBox != null)
                        {
                            if (oCheckBox.Checked == true)
                            {
                                if (selectedLocations.Contains(gvr.Attributes["ID"].ToString()) == false)
                                {
                                    selectedLocations.Add(gvr.Attributes["ID"].ToString(), gvr.Attributes["ID"].ToString());
                                }
                            }
                        }
                    }
                }

                // Need to create a collection to store the location ids in.
                // Then add each item value to the collection if it is a location.
                // If it is a LocationGroup then get a list of locations for that
                // group and add each to the collection if it does not already exist.
                // Finally loop through each item in the collection and publish the menu.

                // Loop through all selected locations.
                foreach (string locationInfo in selectedLocations.Values)
                {
                    //oCheckBox = (CheckBox)gvr.FindControl("chkSelected");

                    try
                    {
                        Locations oLocations = new Locations(locationInfo);

                        string ID = locationInfo;
                        //Locations oLocations = new Locations(ID);

                        // Make sure the item is not allreay in the array
                        if (locationIds.Contains(ID) == false)
                        {
                            locationIds.Add(ID);
                        }
                    }
                    catch (Exception)
                    {
                        // This is not a locatioId it is a LocationGroupId so we need to
                        // get a list of all locations in the group and add each to the
                        // arraylist.

                        DataSet dsLocations;
                        string ID = locationInfo;

                        dsLocations = GetLocationsFromLocationGroup(ID);

                        if (dsLocations != null)
                        {
                            if (dsLocations.Tables.Contains("Table") == true)
                            {
                                foreach (DataRow dr in dsLocations.Tables["Table"].Rows)
                                {
                                    string locationId = dr["LocationId"].ToString();

                                    // Make sure the item is not allreay in the array
                                    if (locationIds.Contains(locationId) == false)
                                    {
                                        locationIds.Add(locationId);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                //using basic settings. always just use the defaut location
                locationIds.Add(CurrentLocation.LocationId);
            }
        }

		private void PublishToLocation(Locations defLocation, Locations location)
		{
            //JESSE HERE
            //no current audit logic for promotions?
            //Common.API.Audit audit = new Audit(Audit.AuditAction.Publish, "PromotionsXml", locationId, "Publish from " + defLocation.LocationIdentifier + " to " + location.LocationIdentifier + " with effective date: " + effectiveDate.ToShortDateString());
            //audit.AddDetail(Audit.AuditAction.Update, "PromotionsXML", null);
            //audit.Save();
            try
            {
                NEXTEP.Gateway.Common.API.Configuration config = null;
                if ((string)Session["Promotions_AdvancedPublishType"] == "Promotions")
                {
                    config = new NEXTEP.Gateway.Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.PromotionXML, location);
                    config.Update((XmlDocument)Session["promotionsXML"], "Saving Promotions from Advanced Publishing");
                }
                else
                {
                    config = new NEXTEP.Gateway.Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DiscountXML, location);
                    config.Update((XmlDocument)Session["discountsXML"], "Saving Discounts from Advanced Publishing");
                }
                
                if(config.Publish(null, Guid.NewGuid(), CurrentCompany) != Common.API.Configuration.ConfigurationPublishResults.Success)
                {
                    throw new Exception("publish failed for location " + location.ToString());
				}
				else
				{
                    Common.API.Configuration.CleanOldConfiguraitonBackups(location.CompanyId);
                }
            }
            catch( Exception ex)
            {
                Logger.Publish(ex);
            }
		}

		protected void btnCancelEdit_Click(object sender, EventArgs e)
		{

            if ((string)Session["Promotions_AdvancedPublishType"] == "Promotions")
            {
                Response.Redirect("~/Web/PromotionManagement/Promotions.aspx");
            }
            else
            {
                Response.Redirect("~/Web/PromotionManagement/Discounts.aspx");
            }
				
		}

		private void LoadSuccessText(string effectiveDate)
		{
			
			lblMessage.Text = "The changes made will be available within the next few minutes.";

		}

		protected void btnContinue_Click(object sender, EventArgs e)
		{
            if ((string)Session["Promotions_AdvancedPublishType"] == "Promotions")
            {
                Response.Redirect("~/Web/PromotionManagement/Promotions.aspx");
            }
            else
            {
                Response.Redirect("~/Web/PromotionManagement/Discounts.aspx");
            }
		}

		//private Boolean LocationHasMenus(string CompanyID, string LocationID)
		//{
		//	DataTable dt;
		//	Boolean menuFound;

		//	// Get all the locations for this company that have menues setup.
		//	dt = Common.API.MenuManagement.GetAllLocationsWithMenus(CompanyID, false);

		//	menuFound = false;

		//	// Make sure the table was returned before proceeding.
		//	if (dt != null)
		//	{
		//		foreach (DataRow dr in dt.Rows)
		//		{
		//			if (dr["LocationID"].ToString() == LocationID)
		//			{
		//				menuFound = true;
		//				break;
		//			}
		//		}

		//		return menuFound;
		//	}
		//	else
		//	{
		//		return menuFound;
		//	}
		//}

		protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
		{
			CheckBox oCheckBox;

			foreach (GridDataItem gvr in rgLocationGroups.Items)
			{
				oCheckBox = (CheckBox)gvr.FindControl("chkSelected");

				if (oCheckBox != null)
				{
					oCheckBox.Checked = chkSelectAll.Checked;
				}
			}

			SelectDefaultItem();
		}

		private void BindLocationGroupsAndLocations()
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
			DataSet ds;
			Locations oLocations = new Locations(Session["LocationId"].ToString());

			try
			{
				// Run the right stored proceedure based on mode.
				if (CurrentUser.HasCustomerMaintenanceAccess() == true)
				{

					if (chkShowAll.Checked == true)
					{
						SqlParameter[] prm = new SqlParameter[2];
						prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
						prm[0].Value = oLocations.CompanyId;
						prm[1] = new SqlParameter("@ThemeId", SqlDbType.VarChar, 256);
						prm[1].Value = oLocations.ThemeId;

						ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationGroupLocationsAndLocations", prm);
					}
					else
					{
						SqlParameter[] prm = new SqlParameter[3];
						prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
						prm[0].Value = oLocations.CompanyId;
						prm[1] = new SqlParameter("@LocationId", SqlDbType.VarChar, 256);
						prm[1].Value = Session["LocationId"].ToString();
						prm[2] = new SqlParameter("@ThemeId", SqlDbType.VarChar, 256);
						prm[2].Value = oLocations.ThemeId;

						ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationGroupsAndLocations", prm);
					}
				}
				else
				{
					if (chkShowAll.Checked == true)
					{
						SqlParameter[] prm = new SqlParameter[3];
						prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
						prm[0].Value = oLocations.CompanyId;
						prm[1] = new SqlParameter("@UserName", SqlDbType.NVarChar, 256);
						prm[1].Value = User.Identity.Name;
						prm[2] = new SqlParameter("@ThemeId", SqlDbType.VarChar, 256);
						prm[2].Value = oLocations.ThemeId;

						ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationGroupLocationsAndLocationsByUserAndTheme", prm);
					}
					else
					{
						SqlParameter[] prm = new SqlParameter[4];
						prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
						prm[0].Value = oLocations.CompanyId;
						prm[1] = new SqlParameter("@UserName", SqlDbType.NVarChar, 256);
						prm[1].Value = User.Identity.Name;
						prm[2] = new SqlParameter("@ThemeId", SqlDbType.VarChar, 256);
						prm[2].Value = oLocations.ThemeId;
						prm[3] = new SqlParameter("@LocationId", SqlDbType.VarChar, 256);
						prm[3].Value = Session["LocationId"].ToString();

						ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationGroupsAndLocationsByUserAndTheme", prm);
					}
				}

				if (rgLocationGroups != null)
				{
					foreach (DataRow dr in ds.Tables["Table"].Rows)
					{
						if (dr["Id"].ToString() == Session["LocationId"].ToString())
						{
							dr["Type"] = "Selected Location";
							break;
						}
					}

					ds.Tables["Table"].DefaultView.Sort = ("Type DESC, Name ASC");

					rgLocationGroups.DataSource = ds.Tables["Table"].DefaultView;
					rgLocationGroups.DataBind();
					//dgLocationGroups.Sort("Type", SortDirection.Descending);
				}

				SelectDefaultItem();
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		private DataSet GetLocationsFromLocationGroup(string LocationGroupId)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
			DataSet ds;
			Locations oLocations = new Locations(Session["LocationId"].ToString());

			try
			{
				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@LocationGroupId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(LocationGroupId);
				prm[1] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
				prm[1].Value = new Guid(CurrentUser.UserId);

				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetGroupLocations", prm);

				return ds;
			}
			catch (Exception)
			{
				return null;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		protected void chkSelected_CheckedChanged(object sender, EventArgs e)
		{
			// Put some code here.
		}

		private void SelectDefaultItem()
		{
			CheckBox oCheckBox;

			foreach (GridDataItem gvr in rgLocationGroups.Items)
			{
				if (gvr.Attributes["ID"].ToString() == Session["LocationId"].ToString())
				{

					oCheckBox = (CheckBox)gvr.FindControl("chkSelected");

					if (oCheckBox != null)
					{
						oCheckBox.Checked = true;
					}

					break;
				}
			}
		}

		private string ConvertSortDirectionToSql(GridSortOrder sortDireciton)
		{
			string newSortDirection = String.Empty;

			switch (sortDireciton)
			{
				case GridSortOrder.Ascending:
					newSortDirection = "ASC";
					break;

				case GridSortOrder.Descending:
					newSortDirection = "DESC";
					break;
			}

			return newSortDirection;
		}

		protected void chkShowAll_CheckedChanged(object sender, EventArgs e)
		{
			chkSelectAll.Checked = false;
			BindLocationGroupsAndLocations();
		}


		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
            get
            {
                return Common.Enumerations.Permissions.Promotions_AdvancedPublish;
            }
		}

        protected override Common.Enumerations.Permissions[] AllPermissionForView
        {
            get
            {
                Common.Enumerations.Permissions[] perms = new Common.Enumerations.Permissions[2];
                perms[0] = Common.Enumerations.Permissions.Promotions_AdvancedPublish;
                perms[1] = Common.Enumerations.Permissions.Promotions_AdvancedPublish;
                return perms;
            }
        }

		public override bool CanViewInReadyOnly
		{
			get
			{
				return false;
			}
		}

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{

		}

		protected void rgLocationGroups_SortCommand(object sender, GridSortCommandEventArgs e)
		{
			DataTable dataTable = rgLocationGroups.DataSource as DataTable;

			if (dataTable != null)
			{
				DataView dataView = new DataView(dataTable);
				dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.NewSortOrder);

				rgLocationGroups.DataSource = dataView;
				rgLocationGroups.DataBind();
			}
		}

		protected void rgLocationGroups_ItemDataBound(object sender, GridItemEventArgs e)
		{
			if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
			{
				DataRowView drv = e.Item.DataItem as DataRowView;

				e.Item.Attributes["ID"] = drv["Id"].ToString();
				e.Item.Attributes["Name"] = drv["Name"].ToString();
				e.Item.Attributes["LocationIdentifier"] = drv["LocationIdentifier"].ToString();
			}
		}

		protected void rgLocationGroups_PageIndexChanged(object sender, GridPageChangedEventArgs e)
		{
			SortedList sl;

			if (ViewState["SelectedCheckBoxItems"] != null)
			{
				sl = (SortedList)ViewState["SelectedCheckBoxItems"];
			}
			else
			{
				sl = new SortedList();
			}

			if (rgLocationGroups != null)
			{
				CheckBox oCheckBox;

				foreach (GridDataItem gvr in rgLocationGroups.Items)
				{
					oCheckBox = (CheckBox)gvr.FindControl("chkSelected");

					if (oCheckBox != null)
					{
						if (oCheckBox.Checked == true)
						{
							if (sl.Contains(gvr.Attributes["ID"].ToString()) == false)
							{
								sl.Add(gvr.Attributes["ID"].ToString(), gvr.Attributes["ID"].ToString());
							}
						}
					}
				}

				ViewState["SelectedCheckBoxItems"] = sl;

				rgLocationGroups.CurrentPageIndex = e.NewPageIndex;
				BindLocationGroupsAndLocations();
				//SelectDefaultItem();

				if (ViewState["SelectedCheckBoxItems"] != null)
				{
					sl = (SortedList)ViewState["SelectedCheckBoxItems"];

					foreach (GridDataItem gvr in rgLocationGroups.Items)
					{
						if (sl.Contains(gvr.Attributes["ID"].ToString()) == true)
						{
							oCheckBox = (CheckBox)gvr.FindControl("chkSelected");
							oCheckBox.Checked = true;
						}
					}
				}
			}
		}

	}
}
