using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
	public partial class CorporateItems : BaseCompanyMaintPage 
	{
		protected void Page_Load(object sender, EventArgs e)
		{
            dsThemes.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

            lblCorpError.Visible = false;


                BindCorpItems( dgCorporateItemsLists2, null);
          
		}
		
		protected void ShowPanel(Panel panel)
		{
			pnlEdit.Visible = false;
			pnlList.Visible = false;
			pnlPopups.Visible = false;
			pnlPublishChanges.Visible = false;

			if (panel != null)
			{
				panel.Visible = true;
			}
		}

		protected void ddlThemes_SelectedIndexChanged(object sender, EventArgs e)
		{
			//reset the search on postback
			Session["MM_ThemeId"] = ddlThemes.SelectedValue;
            BindCorpItems(dgCorporateItemsLists2, null);
		}



		protected void dllParent_OnDataBound(object sender, EventArgs e)
		{
			ddlParent.Items.Insert(0, "");
		}

		protected void ddlEditTheme_SelectedIndexChanged(object sender, EventArgs e)
		{
			ddlThemes.SelectedValue = ddlEditTheme.SelectedValue;
			Session["MM_ThemeId"] = ddlEditTheme.SelectedValue;
            BindCorpItems(null, ddlParent);
		}


		protected void ddlThemes_OnDataBound(object sender, EventArgs e)
		{
			if (ddlThemes.Items.Count > 0 && Session["MM_ThemeId"] != null && Session["MM_ThemeId"].ToString().Length > 0)
			{
				ListItem item = ddlThemes.Items.FindByValue(Session["MM_ThemeId"].ToString());
				if (item != null)
				{
					ddlThemes.SelectedValue = item.Value;
				}
			}
		}


		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
			btnAddCorporateItems.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnAddLocation.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnPopupOK.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnPublishChanges.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnPublishOK.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnSave.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnUndoChanges.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
		}

		protected void btnAddCorporateItems_Click(object sender, EventArgs e)
		{
			if (IsReadOnly) return;

			txtName.Text = "";
			txtOrderProcessId.Text = "";   
			EnableControls(true);

			ShowPanel(pnlEdit);
			lblTitle.Text = "Add Corporate Item List";
			CurrentOrderProcess = new NEXTEP.Gateway.OrderProcess.OrderProcess(SelectedCompany, string.Empty);

			ddlEditTheme.DataBind();
			ddlEditTheme.SelectedValue = ddlThemes.SelectedValue;
            BindCorpItems(null, ddlParent);
        }


		public string GetChangeToolTipText(object val)
		{
			if (val == null || val == DBNull.Value)
			{
				return "";
			}

			OrderProcess.OrderProcess.LocationPendingStatus status = (OrderProcess.OrderProcess.LocationPendingStatus)int.Parse(val.ToString());
			string ret = "";
			switch (status)
			{
				case NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Add_MoveAllItemsToCorporateLevel:
					ret = $"Add {this.RevenueCenterLabeltext} - On add, move all items to the corporate level";
					break;
				case NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Add_RemoveAllExistingItems:
					ret = $"Add {this.RevenueCenterLabeltext} - On add, remove all existing items at this {this.RevenueCenterLabeltext}";
					break;
				case NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Add_RemoveAllItemsWherePOSIDExists:
					ret = $"Add {this.RevenueCenterLabeltext} - On add, remove items where POSID exists at the corporate level";
					break;
				case NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Remove_CopyAllCorporateItemsToLocationLevel:
					ret = $"Remove {this.RevenueCenterLabeltext} - On remove, copy all corporate items to {this.RevenueCenterLabeltext} level";
					break;
				case NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Remove_DisconnectAndRemoveCorporateItems:
					ret = $"Remove {this.RevenueCenterLabeltext} - On remove, disconnect all corporate items";
					break;
			}


			return ret;
		}

		public string GetChangeText(object val)
		{
			if (val == null || val == DBNull.Value)
			{
				return "";
			}

			OrderProcess.OrderProcess.LocationPendingStatus status = (OrderProcess.OrderProcess.LocationPendingStatus)int.Parse(val.ToString());
			string ret = "";
			switch (status)
			{
				case NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Add_MoveAllItemsToCorporateLevel:
					ret = "Add";
					break;
				case NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Add_RemoveAllExistingItems :
					ret = "Add";
					break;
				case NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Add_RemoveAllItemsWherePOSIDExists:
					ret = "Add";
					break;
				case NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Remove_CopyAllCorporateItemsToLocationLevel :
					ret = "Remove";
					break;
				case NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Remove_DisconnectAndRemoveCorporateItems :
					ret = "Remove";
					break;
			}


			return ret;
		}
		private void EnableControls(bool enable)
		{
            BindLocations();

			ddlEditTheme.Enabled = enable;
			ddlParent.Enabled = enable;
		}

		private void LoadCorporateItems(string OrderProcessId)
		{
			txtOrderProcessId.Text = OrderProcessId;

			EnableControls(false);
			
            BindCorpItems(null, ddlParent);
            
			ShowPanel(pnlEdit);
			CurrentOrderProcess = new NEXTEP.Gateway.OrderProcess.OrderProcess(SelectedCompany, new Guid(OrderProcessId), false);
			
			lblTitle.Text = "Edit Corporate Item List";

			ddlEditTheme.SelectedValue = CurrentOrderProcess.ThemeId.ToString();
			txtName.Text = CurrentOrderProcess.Name;
			if (CurrentOrderProcess.ParentOrderProcessId != Guid.Empty)
			{
				ddlParent.Items.Clear();
				ddlParent.Items.Add(new ListItem(CurrentOrderProcess.ParentOrderProcess.Name, CurrentOrderProcess.ParentOrderProcessId.ToString()));
			}
			else
			{
				ddlParent.SelectedIndex = 0;
			}

            BindLocations();
		}


		private void DeleteCorporateItems(string OrderProcessId)
		{
			if (IsReadOnly) return;

			try
			{
				CurrentOrderProcess = new NEXTEP.Gateway.OrderProcess.OrderProcess(SelectedCompany, new Guid(OrderProcessId), false);
			   
				if (OrderProcess.OrderProcess.GetOrderProcessLocations(SelectedCompany, CurrentOrderProcess.OrderProcessId).Rows.Count > 0)
				{
					lblCorpError.Text = "Unable to delete corporate item list. This list is tied to locations and cannot be deleted.";
					lblCorpError.Visible = true;
					CurrentOrderProcess.Dispose();
					CurrentOrderProcess = null;
					return;
				}


				CurrentOrderProcess.Delete();
				CurrentOrderProcess.Dispose();
				CurrentOrderProcess = null;

				
                BindCorpItems(dgCorporateItemsLists2, null);
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

		
		private bool SaveCorporateItems()
		{
			if (IsReadOnly) return true;

			try
			{
				CurrentOrderProcess.Name = txtName.Text;
				CurrentOrderProcess.ThemeId = new Guid(ddlEditTheme.SelectedValue);
				CurrentOrderProcess.LocationId = Guid.Empty;
				CurrentOrderProcess.IsSavedCopy = false;
				CurrentOrderProcess.IsAbstract = true;

				if (ddlParent.SelectedIndex > 0)
				{
					CurrentOrderProcess.ParentOrderProcessId = new Guid(ddlParent.SelectedValue);

					OrderProcess.OrderProcess parentProcess = new OrderProcess.OrderProcess(SelectedCompany, string.Empty)
					{
						OrderProcessId = CurrentOrderProcess.ParentOrderProcessId
					};
					parentProcess.LoadAbstractOrderProcess(false, false);

					CurrentOrderProcess.CombosXml = Combo.MergeCombosXml(Combo.GetCombosXmlFromString(CurrentOrderProcess.CombosXml), Combo.GetCombosXmlFromString(parentProcess.CombosXml), false);
				}				

				bool ret = CurrentOrderProcess.SaveOrderProcessRecord();
				
				if (ret)
				{
					txtOrderProcessId.Text = CurrentOrderProcess.OrderProcessId.ToString();

					//refresh the grids
                    BindLocations();
                    BindCorpItems(dgCorporateItemsLists2, null);
				}

				return ret;
			   
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
				ShowPanel(pnlList);
				return false;
			}
		}

		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (IsReadOnly) return;

            foreach (GridDataItem item in dgCorporateItemsLists2.Items)
            {
                string itemName = item.GetDataKeyValue("Name")?.ToString();
                string orderProcessId = item.GetDataKeyValue("OrderProcessId")?.ToString();

                if (!string.IsNullOrEmpty(itemName) && itemName == txtName.Text && orderProcessId != CurrentOrderProcess.OrderProcessId.ToString())
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "Save Cancelled", "alert('There is already a Corporate Item List with that name.  Save Cancelled.');", true);
                    return;
                }
            }

			if (SaveCorporateItems())
			{
				if (CurrentOrderProcess.SaveOrderProcessRecord())
				{
					ShowPanel(pnlList);
				}
			}

		}
	   
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			CurrentOrderProcess = null;
			ShowPanel(pnlList);

            BindCorpItems(dgCorporateItemsLists2, null);
		}


		protected void btnAddLocation_Click(object sender, EventArgs e)
		{
			if (IsReadOnly) return;

			if (SaveCorporateItems())
			{
				ViewState["AddLocation"] = "true";

                lblPopupTitle.Text = $"Add {this.RevenueCenterLabeltext}";
                //show the add location popup control
                addLocation.Visible = true;
				removeLocation.Visible = false;            
				addLocation.InitControl();
				pnlPopups.Visible = true;
				mpePopup.TargetControlID = "btnAddLocation";
				mpePopup.Show();
			}
		}

		private void RemoveLocation(Guid locationId)
		{
			if (IsReadOnly) return;

			ViewState["AddLocation"] = "false";

            lblPopupTitle.Text = $"Remove {this.RevenueCenterLabeltext}";
			//show the add location popup control
			removeLocation.Visible = true;
			addLocation.Visible = false;
			removeLocation.InitControl(locationId);
			pnlPopups.Visible = true;
			mpePopup.TargetControlID = "btnAddLocation";
			mpePopup.Show();
		}

		private OrderProcess.OrderProcess CurrentOrderProcess
		{
			get
			{
				return (OrderProcess.OrderProcess)Session["CI_CurrentOrderProcess"];
			}
			set
			{
				Session["CI_CurrentOrderProcess"] = value;
			}
		}

		
		protected void btnPopupOK_Click(object sender, EventArgs e)
		{
			if (IsReadOnly) return;

			pnlPopups.Visible = false;

			if (ViewState["AddLocation"] != null && ViewState["AddLocation"].ToString() == "true")
			{
				ViewState["AddLocation"] = "";

				//add location logic
				CurrentOrderProcess.AddLocation(addLocation.LocationId, addLocation.AddStatus);
			}
			else
			{
				//remove location logic
				CurrentOrderProcess.UpdateLocation(removeLocation.LocationId, removeLocation.RemoveStatus);
			}

            BindLocations();
		}

		protected void btnPopupCancel_Click(object sender, EventArgs e)
		{
			pnlPopups.Visible = false;
		}


		System.Text.StringBuilder _publishData;
        protected void btnPublishChanges_Click(object sender, EventArgs e)
        {
            if (IsReadOnly) return;

            litPublish.Text = "";
            //need to go through the list of updated locations and make the appropriate change to each. show messages as changes are taking place
            try
            {
                _publishData = new System.Text.StringBuilder();

                ShowPanel(pnlPublishChanges);
                LogPublishData("Start publishing changes to all locations", Guid.Empty);

                CurrentOrderProcess.LocationPublishStatus += new NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPublishStatusDelegate(CurrentOrderProcess_ReportLocationPublishStatus);
                //first have the orderprocess update the database based on the changes
                System.Collections.Generic.List<OrderProcess.OrderProcess> affectedLocations = CurrentOrderProcess.CommitLocationChanges(SelectedCompanyId.ToString());

                if (affectedLocations.Count == 0)
                {
                    LogPublishData("No locations have been updated. There is nothing to publish", Guid.Empty);
                }
                else
                {
                    //reload incase anything changed
                    CurrentOrderProcess.Items.Load(true);

                    //now publish to the locations that had changes
                    foreach (OrderProcess.OrderProcess opSaved in affectedLocations)
                    {
                        LogPublishData("Start Publishing items", opSaved.LocationId);


                        //reload location's item collection in memory in case anything changed.
                        opSaved.Items.Load(false);
                        Common.API.Locations loc = Common.API.Locations.GetLocation(opSaved.LocationId.ToString());
                        Common.API.Company comp = Common.API.Company.GetCompany(loc.CompanyId);

                        string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(loc.Company, loc.LocationId);
                        string itemsxml = opSaved.Items.Serialize();

                        //create saved copy of xml files...
                        string systemXml = "<SYSTEM />"; // We no longer want to use the systemXML stored in the table. So just store <SYSTEM /> as the XML.
                        Common.API.MenuManagement menu = new NEXTEP.Gateway.Common.API.MenuManagement(loc.Company, opSaved.LocationId.ToString(), locationMenuId, NEXTEP.Gateway.Common.API.MenuManagement.MenuManagementSource.LastPublished);
                        Common.API.MenuManagement.SaveToSavedCopy(loc.Company, locationMenuId, opSaved.LocationId.ToString(), menu.MenusXml,
                                                                     itemsxml, menu.DayPartsXml,
                                                                     menu.UDFXml, systemXml, menu.PriceLevelsXml, menu.MenuBoardsXml, menu.EOSMenusXml, menu.DDMDXml, null);

                        //call the web service to publish out the menu changes...
                        Common.Licensing.PublishSoftwareUpdate.PublishSoftwareUpdate webService = new Common.Licensing.PublishSoftwareUpdate.PublishSoftwareUpdate();
                        webService.PublishItems(comp.CompanyIdentifier, loc.LocationIdentifier, loc.Theme.ThemeName, itemsxml, DateTime.Now);


                        //send the command
                        System.Text.StringBuilder sb = new System.Text.StringBuilder();
                        System.Xml.XmlWriter writer = System.Xml.XmlTextWriter.Create(sb);
                        writer.WriteStartElement("SAVEADMIN");
                        writer.WriteAttributeString("locationid", loc.LocationIdentifier);
                        writer.WriteAttributeString("locationmenuid", locationMenuId);
                        writer.WriteAttributeString("source", "0");
                        writer.WriteAttributeString("sourcetext", "Corp Item Maintenance Publish: " + (CurrentOrderProcess.Name ?? "") + ", by user: " + CurrentUser.UserName);
                        writer.WriteRaw(itemsxml);

                        // only publish down other xmls if the xml changes based on the items (using filtering that is processed in mynextep)
                        string tempMenuBoards = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenuBoardXML(loc.LocationId, null, itemsxml, locationMenuId);
                        if (!string.IsNullOrWhiteSpace(tempMenuBoards))
                        {
                            writer.WriteRaw(tempMenuBoards);
                        }

                        string menuXml = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(loc.LocationId, null, itemsxml, locationMenuId);
                        if (!string.IsNullOrWhiteSpace(menuXml))
                        {
                            writer.WriteRaw("<EOSMENUS>" + menuXml + "</EOSMENUS>");
                        }
                        menuXml = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(loc.LocationId, null, itemsxml, locationMenuId);
                        if (!string.IsNullOrWhiteSpace(menuXml))
                        {
                            writer.WriteRaw(menuXml);
                        }

                        writer.WriteEndElement();
                        writer.Close();
                        System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                        doc.LoadXml(sb.ToString());

                        NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(comp.CompanyIdentifier, loc.LocationIdentifier, doc.DocumentElement);


                        Common.API.Audit audit = new Common.API.Audit(loc.CompanyId, Common.API.Audit.AuditAction.Publish, "LocationMenus", new Guid(loc.LocationId), "Corporate item change for: " + CurrentOrderProcess.Name);
                        audit.AddDetail(NEXTEP.Gateway.Common.API.Audit.AuditAction.Publish, "itemsxml", opSaved.ChangeDescription);
                        audit.Save();

                        LogPublishData("Finished Publishing items", opSaved.LocationId);

                    }
                }

                LogPublishData("Finished publishing changes to all locations", Guid.Empty);

                litPublish.Text = _publishData.ToString();
            }
            catch (Exception ex)
            {
                LogPublishData("An Error Occurred While Publishing: " + ex.Message, Guid.Empty);
                litPublish.Text = _publishData.ToString();
                Common.API.Logger.Publish(ex);
            }
        }

		void CurrentOrderProcess_ReportLocationPublishStatus(NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPublishStatusEventArgs args)
		{
			LogPublishData(args.StatusMessage, args.LocationId);
		}

		private void LogPublishData(string text, Guid locationId)
		{
		   Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, text);

			System.Text.StringBuilder sbData = new System.Text.StringBuilder();

			_publishData.Append("<TR>");
			_publishData.Append("<TD>");
			_publishData.Append(DateTime.Now.ToString("hh:mm:ss.ffff"));
			_publishData.Append("</TD>");
			_publishData.Append("<TD nowrap='nowrap'>");
			_publishData.Append("&nbsp;");
			_publishData.Append("&nbsp;");
			if (locationId != Guid.Empty)
			{
				_publishData.Append(Common.API.Locations.GetLocation(locationId.ToString()).Name);
				_publishData.Append("&nbsp;");
				_publishData.Append("&nbsp;");
				_publishData.Append("&nbsp;");
			}
			_publishData.Append("</TD>");
			_publishData.Append("<TD>");
			_publishData.Append(text);
			_publishData.Append("</TD>");
			_publishData.Append("</TR>");
			
		}

		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
		}

		protected void btnPublishOK_Click(object sender, EventArgs e)
		{
			if (IsReadOnly) return;

            BindCorpItems(dgCorporateItemsLists2, null);
			ShowPanel(pnlList);
		}

		protected void btnUndoChanges_Click(object sender, EventArgs e)
		{
			if (IsReadOnly) return;

			try
			{
				CurrentOrderProcess.UndoPendingLocationChanges();
                BindLocations();
                BindCorpItems(dgCorporateItemsLists2, null);
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
				ShowPanel(pnlList);
			}
		}

		protected void dgCorporateItemsLists2_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
		{
			switch (e.CommandName)
			{
				case "EditCorporateItem":
					LoadCorporateItems(e.CommandArgument.ToString());
					break;
				case "DeleteCorporateItem":
					DeleteCorporateItems(e.CommandArgument.ToString());
					break;
			}
		}

		protected void dgLocations2_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
		{
			switch (e.CommandName)
			{
				case "RemoveLocation":
					RemoveLocation(new Guid(e.CommandArgument.ToString()));
					break;
			}
		}

        private void BindLocations()
        {
            Guid id = Guid.Empty;
            if (txtOrderProcessId.Text.Length > 0)
            {
                id = new Guid(txtOrderProcessId.Text);
            }
            dgLocations2.DataSource = NEXTEP.Gateway.OrderProcess.OrderProcess.GetOrderProcessLocations(SelectedCompany, id);
            dgLocations2.DataBind();
        }

        private void BindCorpItems(RadGrid grid, DropDownList dropDown)
        {
            Guid? themeId = null;
            DataTable dt = NEXTEP.Gateway.OrderProcess.OrderProcess.GetOrderProcessByCompany(SelectedCompany, themeId);
            if (grid != null)
            {
                grid.DataSource = dt;
                grid.DataBind();
            }

            if (dropDown != null)
            {
                dropDown.DataSource = dt;
                dropDown.DataBind();
            }
        }

	}
}