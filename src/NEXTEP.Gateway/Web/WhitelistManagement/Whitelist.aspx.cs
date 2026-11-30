using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using NEXTEP.Gateway.Common.API;
using Telerik.Web.UI;
using NEXTEP.Common.Enumerations;
using System.Xml;
using NEXTEP.Gateway.WebTemplates;
using System.Data;

namespace NEXTEP.Gateway.Web.WhitelistManagement
{
	public partial class Whitelist : BasePage
	{
		private GridSortCommandEventArgs _sort = null;
        //private static List<string> _bakedURLS = new List<string>(){"support.mynextep.net",
        //                                                            "license.mynextep.net",
        //                                                            "www.mynextep.net",
        //                                                            "dev.mynextep.net"};

		#region Event Handlers

		protected void Page_Load(object sender, EventArgs e)
		{
            
			try
			{
				// Load employee list.
				if (!IsPostBack)
				{
					BindRules();
				}
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				HandleException(ex);
			}
		}

		protected void btnSearch_Click(object sender, EventArgs e)
		{
            BindRules();
		}

		protected void dgRules_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			string ruleId = e.CommandArgument.ToString();

			switch (e.CommandName)
			{
				case "ShowRule":
                    ShowEditor(ruleId);
					break;
				case "DeleteRule":
                    Delete(ruleId);
					break;
			}
		}

        protected void dgRules_PreRender(object sender, EventArgs e)
		{
            //foreach (GridDataItem row in ((RadGrid)sender).Items)
            //{
            //    if (row.ItemType == GridItemType.AlternatingItem || row.ItemType == GridItemType.Item)
            //    {
            //        ImageButton oImageButton = (ImageButton)row.Cells[0].FindControl("ibnEnable");
					
            //        if (oImageButton.AlternateText == "True")
            //        {
            //            oImageButton.ImageUrl = "~/Images/enable.png";
            //        }
            //        else
            //        {
            //            oImageButton.ImageUrl = "~/Images/Disable.png";
            //        }
            //    }
            //}
		}

        protected void btnSaveRule_Click(object sender, EventArgs e)
		{
			if (SaveRule())
			{
                //send command SAVEWHITELIST
                ShowList();
                //PublishWhitelistRules();
				
			}
		}

        protected void PublishWhitelistRules()
        {
            // Insert those roles that were not there at the beginning.
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			XmlWriter writer = XmlTextWriter.Create(sb);
			writer.WriteStartElement("SAVEWHITELIST");
            Dictionary<string, List<string>> whitelistRules = new Dictionary<string, List<string>>();

			writer.WriteStartElement("WHITELIST");
            DataSet rules = WhitelistRule.GetWhitelistRules(string.Empty, true, false);
			foreach (DataRow rule in rules.Tables[0].Rows)
			{
                string tempUrl = rule["RuleUrl"].ToString();
                string tempIp = rule["RuleIp"].ToString();
                
                  
                writer.WriteStartElement("ADDRESS");
                if(String.IsNullOrEmpty(tempUrl))
                {
                    writer.WriteAttributeString("url", string.Empty);
                }
                else
                {
                    writer.WriteAttributeString("url", tempUrl);
                }

                writer.WriteAttributeString("ip", tempIp);   
                writer.WriteEndElement();
            }
        

			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.Close();

            try
            {
                System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                doc.LoadXml(sb.ToString());
                Logger.Publish(Log.LogLevel.Informational, "Dispatching White List to all locations in a new thread, this may take a while.");
                AddNotificationMsg("Whitelist Publish", "Dispatching White List to all locations in a new thread, this may take a while.");
                System.Threading.ThreadPool.QueueUserWorkItem(DispatchWhitelist, doc);
                
            }
            catch (HttpException)
            {
                // Do not log since System.Web.HttpException is risen as designed.
            }
            catch (Exception ex)
            {
                AddNotificationError("Save Whitelist Rules publishing failed.");
                Logger.Publish(ex);
                HandleException(ex);
            }
        }

        private void DispatchWhitelist(object state)
        {
            XmlDocument doc = (XmlDocument)state;
            foreach (Company company in Company.GetAllCompaniesAsObjects().Values)
            {
                foreach (Locations location in Locations.GetAllLocationsForCompany(company))
                {
                    doc.DocumentElement.SetAttribute("locationid", location.LocationIdentifier);
                    NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(company.CompanyIdentifier, location.LocationIdentifier, doc.DocumentElement);
                }
            }
        }

        protected void btnCancelRule_Click(object sender, EventArgs e)
		{
			ShowList();
            //PublishWhitelistRules();
		}

		#endregion

		#region BasePage Methods Implementation

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
            get { return Common.Enumerations.Permissions.WhitelistManagement_Access; }
		}

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{
			if (rights == Common.Enumerations.PermissionRights.ReadOnly)
			{
                btnAddRule.Visible = false;
				btnSaveRule.Visible = false;
			}
		}

		#endregion

        private void BindRules()
		{
            WhitelistDataSource.DataBind();
			dgRules.DataBind();
		}

		private void EditRuleEnabled(string ruleId)
		{
            NEXTEP.Gateway.Common.API.WhitelistRule rule = new NEXTEP.Gateway.Common.API.WhitelistRule(new Guid(ruleId));
            if (rule.Save() == Common.API.WhitelistRule.SQLResults.Success)
			{
                BindRules();
			}
		}

		private void ShowEditor(string ruleId)
		{
			pnlList.Visible = false;
			pnlEdit.Visible = true;

			// Start fresh.
			ClearEditor();

            if (ruleId == null)
			{
				lblTitle.Text = "Add Whitelist Rule";
			}
			else
			{
                ViewState["RuleId"] = ruleId;
				lblTitle.Text = "Edit WhitelistRule";

				// Load the rule data.
                NEXTEP.Gateway.Common.API.WhitelistRule rule = new NEXTEP.Gateway.Common.API.WhitelistRule(new Guid(ruleId));
				txtRoleUrl.Text = rule.RuleUrl;
				txtRoleIP.Text = rule.RuleIP;
			}
		}

		private void ClearEditor()
		{
            txtRoleUrl.Text = string.Empty;
            txtRoleIP.Text = string.Empty;

		}

		private void Delete(string positionId)
		{
			if (IsReadOnly)
			{
				return;
			}
			try
			{
				NEXTEP.Gateway.Common.API.WhitelistRule.SQLResults result =
					NEXTEP.Gateway.Common.API.WhitelistRule.Delete(new Guid(positionId));
				if (result == NEXTEP.Gateway.Common.API.WhitelistRule.SQLResults.DeleteFail)
				{
					AddNotificationError("Unable to delete whitelist rule.");
				}
                BindRules();
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				HandleException(ex);
			}
		}

		private bool SaveRule()
		{
			// Sanity check to prevent inappropriate save.
			if (IsReadOnly)
			{
				return false;
			}

			try
			{
				Page.Validate();
				if (!Page.IsValid)
				{
					return false;
				}
                IPAddress[] ips;
                if (string.IsNullOrEmpty(txtRoleUrl.Text))
                {
                    ips = new IPAddress[1];
                    if (IPAddress.TryParse(txtRoleIP.Text, out ips[0]))
                    {
                        return SaveSingleRule(ips, string.Empty);
                    }
                    else
                    {
                        AddNotificationError(String.Format("The IP Address {0} is invalid", txtRoleIP.Text));
                        return false;
                    }
                }
                else
                {
                    ips = Dns.GetHostAddresses(txtRoleUrl.Text);
                    return SaveSingleRule(ips, txtRoleUrl.Text);
                }


			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				AddNotificationError("Error On Save");
				HandleException(ex);
			}
			return false;
		}

        private bool SaveSingleRule(IPAddress[] ips, string url)
        {
            try
            {
                NEXTEP.Gateway.Common.API.WhitelistRule rule = null;
                if (ViewState["RuleId"] == null)
                {
                    // Add.
                    rule = new NEXTEP.Gateway.Common.API.WhitelistRule();
                }
                else
                {
                    // Update.
                    rule = new NEXTEP.Gateway.Common.API.WhitelistRule(new Guid(ViewState["RuleId"].ToString()));
                }

                rule.RuleUrl = txtRoleUrl.Text;
                string tempIPString = string.Empty;
                foreach (IPAddress ip in ips)
                {
                    if (tempIPString == string.Empty)
                    {
                        tempIPString = ip.ToString();
                    }
                    else
                    {
                        tempIPString = tempIPString + "," + ip.ToString();
                    }
                }
                rule.RuleIP = tempIPString;

                NEXTEP.Gateway.Common.API.WhitelistRule.SQLResults result = rule.Save();

                if (result == NEXTEP.Gateway.Common.API.WhitelistRule.SQLResults.SaveFail_DuplicateWhitelistRule)
                {
                    AddNotificationError(String.Format("The IP Address {0} is already registered", rule.RuleIP));
                    return false;
                }
                else if (result == NEXTEP.Gateway.Common.API.WhitelistRule.SQLResults.Fail_Other)
                {
                    AddNotificationError("Error On Save");
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                AddNotificationError("Error On Save");
                HandleException(ex);
            }
            return false;
        }

		private void ShowList()
		{
			ViewState["RuleId"] = null;
			pnlList.Visible = true;
			pnlEdit.Visible = false;

            BindRules();
		}

        protected void btnAddRule_Click(object sender, EventArgs e)
        {
            ShowEditor(null);
        }

        protected void dgRules_SortCommand(object sender, GridSortCommandEventArgs e)
        {
            _sort = e;
        }

        protected void dgRules_ItemCommand(object sender, GridCommandEventArgs e)
        {
            string ruleId = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "ShowRule":
                    ShowEditor(ruleId);
                    break;
                case "DeleteRule":
                    Delete(ruleId);
                    break;
            }
        }

        protected void btnPublish_Click(object sender, EventArgs e)
        {
            PublishWhitelistRules();
        }

        protected void dgRules_ItemDataBound(object sender, GridItemEventArgs e)
        {
            
            if (e.Item is GridDataItem)
            {
                bool isBakedURL = false;
                string currentUrl = ((LinkButton)(((GridDataItem)e.Item)["RuleUrl"].FindControl("lnkSelect"))).Text;
                isBakedURL = WhitelistRule.GetBakedURLS.Contains(currentUrl);
                if (isBakedURL)
                {
                    e.Item.Enabled = false;
                    ((GridDataItem)e.Item).FindControl("lnkDelete").Visible = false;
                }
            }
        }
	}
}
