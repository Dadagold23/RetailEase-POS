using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using Telerik.Web.UI; 

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
	public partial class Notifications : BasePage
	{

        public override bool IsPageTracked
        {
            get
            {
                return false;
            }
        }

        public override bool AllowCompanyChange
        {
            get
            {
                return false;
            }
        }

        public override bool AllowLocationChange
        {
            get
            {
                return false;
            }
        }


        public override bool ShowLocationChange
        {
            get
            {
                return false;
            }
        }


        public override bool ShowCompanyChange
        {
            get
            {
                return false;
            }
        }

		protected void Page_Load(object sender, EventArgs e)
		{
			if (!Page.IsPostBack)
			{
				Session["EditingNotification"] = null;
				pnlList.Visible = true;
				bindGrids();

				notCompany.DataSource = Company.GetAllCompanies();
				notCompany.DataTextField = "Name";
				notCompany.DataValueField = "CompanyId";
				notCompany.DataBind();
				notCompany.Items.Insert(0, "");

            }
		}
		
		public void bindGrids()
		{
			if (ddlFutureOrPast.SelectedValue == "CurrentAndFuture")
			{
				rgNotifications.DataSource = Common.API.Notifications.GetCurrentAndFutureNotifications();
				rgNotifications.Columns.FindByUniqueName("CopyNotification").Visible = true;
				rgNotifications.Columns.FindByUniqueName("ExpireNotification").Visible = true;
				rgNotifications.Columns.FindByUniqueName("ActivateNotification").Visible = false;
			}
			else
			{
				rgNotifications.DataSource = Common.API.Notifications.GetPastNotifications();
				rgNotifications.Columns.FindByUniqueName("CopyNotification").Visible = false;
				rgNotifications.Columns.FindByUniqueName("ExpireNotification").Visible = false;
				rgNotifications.Columns.FindByUniqueName("ActivateNotification").Visible = true;
			}

			rgNotifications.DataBind();
		}
		
		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
            newNotificationBtn.Visible = (rights == Common.Enumerations.PermissionRights.Full);
		}

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.CustomerMaintenance_Notifications; }
        }


		protected void Notifications_ItemCommand(object sender, GridCommandEventArgs e)
		{
			GridDataItem item = (GridDataItem)e.Item;
			Guid id = (Guid)item.GetDataKeyValue("NotificationId");

			Common.API.Notifications notification = Common.API.Notifications.getNotification(id);

			if (notification != null)
			{
				switch (e.CommandName)
				{
					case "Edit":
						Session["EditingNotification"] = notification;
						pnlEdit.Visible = true;
						pnlList.Visible = false;
						ViewState["EditOrAdd"] = "Edit";
						FillEditPanel();
						e.Canceled = true;
						break;
					case "CopyNotification":
						notification.Title = "Copy - " + notification.Title;
						Common.API.Notifications.SaveNewNotification(notification,CurrentUser.UserId);
						bindGrids();
						e.Canceled = true;
						break;
					case "ExpireNotification":
						notification.EndDate = DateTime.Now.ToShortDateString();
						Common.API.Notifications.UpdateNotification(notification,CurrentUser.UserId);
						bindGrids();
						e.Canceled = true;
                        if (notification.BroadcastToCompany == true)
                        {
                            ClearNotifications();
                        }                     
						break;
					case "ActivateNotification":
						notification.Title = "Copy - " + notification.Title;
						notification.StartDate = DateTime.Now.ToShortDateString();
						notification.EndDate = DateTime.Now.AddDays(1).ToShortDateString();
						Common.API.Notifications.SaveNewNotification(notification,CurrentUser.UserId);
						ddlFutureOrPast.SelectedIndex = 0;
						bindGrids();
						e.Canceled = true;
						break;
				}
			}
		}

		public void FillEditPanel()
		{
			Common.API.Notifications notification = (Common.API.Notifications)Session["EditingNotification"];

			if (!string.IsNullOrEmpty(notification.StartDate))
			{
				notStartDate.SelectedDate = DateTime.Parse(notification.StartDate);
			}
			else
			{
				notStartDate.SelectedDate = null;
			}

			if (!string.IsNullOrEmpty(notification.EndDate))
			{
				notEndDate.SelectedDate = DateTime.Parse(notification.EndDate);
			}
			else
			{
				notEndDate.SelectedDate = null;
			}

			notTitle.Text = notification.Title;
			notText.Text = notification.Text;

			notPlacement.SelectedIndex = notification.Placement;

			fillType();

			foreach (ListItem x in notType.Items)
			{
				if (x.Value == notification.Type)
				{
					notType.SelectedIndex = notType.Items.IndexOf(x);
				}
			}

            string selectedCompany = "";
            if (notification.CompanyId == null)
            {
                selectedCompany = CurrentCompany.CompanyId;
            }
            else
            {
                selectedCompany = notification.CompanyId;
            }

            foreach (ListItem x in notCompany.Items)
            {
                if (x.Value == selectedCompany)
                {
                    notCompany.SelectedIndex = notCompany.Items.IndexOf(x);
                }
            }

            notDismissible.Checked = notification.Dismissible;
            notBroadcast.Checked = notification.BroadcastToCompany;
		}

		protected void Save_Click(object sender, EventArgs e)
		{
			if (Page.IsValid)
			{
				Common.API.Notifications notification = (Common.API.Notifications)Session["EditingNotification"];
				FillNotificationForSave(notification);

				bool save = false;

				if (ViewState["EditOrAdd"].ToString() == "Edit")
				{               
                    save = Common.API.Notifications.UpdateNotification(notification,CurrentUser.UserId);                   				
                }
				else
				{
					save = Common.API.Notifications.SaveNewNotification(notification, CurrentUser.UserId);
				}

				if (save)
				{
                    if (notBroadcast.Checked == true)
                    {
                        string selectedCompanyId = notCompany.SelectedValue;
                        if (selectedCompanyId.Length > 0)
                        {
                            System.Collections.Generic.List<Common.API.Locations> locList = Common.API.Locations.GetAllLocationsForCompany(CurrentCompany);

                            DateTime? broadcastStart = null;
                            if (notStartDate.SelectedDate > DateTime.Now)
                            {
                                broadcastStart = notStartDate.SelectedDate;
                            }
                            DateTime? broadcastClear = null;
                            if (notEndDate.SelectedDate > DateTime.Now)
                            {
                                broadcastClear = notEndDate.SelectedDate;
                            }
                            foreach (Common.API.Locations loc in locList)
                            {
                                //if this is a future broadcast, then set the available data on the command
                                BroadcastNotification("POST", loc, notText.Text, broadcastStart);

                                //if this is a future broadcast, then set the clear data on the command
                                BroadcastNotification("CLEAR", loc, string.Empty, broadcastClear);
                            }
                        }
                    }
                    bindGrids();
					pnlEdit.Visible = false;
					pnlList.Visible = true;
                   	Session["EditingNotification"] = null;
				}
				else
				{
					AddNotificationError("Error while saving notification!");
				}
			}
		}

        private void BroadcastNotification(string notificationAction, Common.API.Locations loc, string notificationMessage, DateTime? broadcastDate)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            System.Xml.XmlWriter writer = System.Xml.XmlTextWriter.Create(sb, settings);

            writer.WriteStartElement("POSNOTIFICATION");
            writer.WriteAttributeString("action", notificationAction);
            writer.WriteAttributeString("locationidentifier", loc.LocationIdentifier);
            writer.WriteAttributeString("message", notificationMessage);
            writer.WriteEndElement();
            writer.Close();
            
            //send via command processor
            if (broadcastDate == null)
            {
                Common.Utilities.LicensingUtility.SendCommand(loc, "POSNOTIFICATION", sb.ToString());
            }
            else
            {
                Common.Utilities.LicensingUtility.SendCommand(loc, "POSNOTIFICATION", sb.ToString(), broadcastDate);
            }
            
        }

        private void ClearNotifications()
        {
            System.Collections.Generic.List<Common.API.Locations> locList = Common.API.Locations.GetAllLocationsForCompany(CurrentCompany);
            foreach (Common.API.Locations loc in locList)
            {
                BroadcastNotification("CLEAR", loc, string.Empty, null);
            }
        }

		public Common.API.Notifications FillNotificationForSave(Common.API.Notifications notification)
		{
			notification.StartDate = notStartDate.SelectedDate.ToString();
			notification.EndDate = notEndDate.SelectedDate.ToString();
            notification.Title = notTitle.Text;
			notification.Text = notText.Text;
			notification.Placement = int.Parse(notPlacement.SelectedValue);
			notification.Type = notType.SelectedValue;  
			notification.CompanyId = notCompany.SelectedValue == string.Empty ? null : notCompany.SelectedValue;
			notification.Dismissible = notDismissible.Checked;
            notification.BroadcastToCompany = notBroadcast.Checked;

            if (notification.BroadcastToCompany == true)
            {
                notification.Type = "warning";
            }
            
			return notification;  
		}

		protected void Cancel_Click(object sender, EventArgs e)
		{
			bindGrids();
			pnlEdit.Visible = false;
			pnlList.Visible = true;
			Session["EditingNotification"] = null;
		}

        protected void notPlacement_SelectedIndexChanged(object sender, EventArgs e)
		{
			fillType();
		}

		public void fillType()
		{
			if (notPlacement.SelectedValue == "0")
			{
				notDismissible.Enabled = true;
				if (Session["EditingNotification"] != null){
					Common.API.Notifications notification = (Common.API.Notifications)Session["EditingNotification"];
					notDismissible.Checked = notification.Dismissible;
				}
			}
			else
			{
				notDismissible.Checked = true;
				notDismissible.Enabled = false;
			}
		}

		protected void newNotificationBtn_Click(object sender, EventArgs e)
		{
			Common.API.Notifications notification = new Common.API.Notifications();
			Session["EditingNotification"] = notification;
			ViewState["EditOrAdd"] = "Add";
			FillEditPanel();
			pnlEdit.Visible = true;
			pnlList.Visible = false;
		}

		protected void rgNotifications_ItemDataBound(object sender, GridItemEventArgs e)
		{
			if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
			{
				GridDataItem item = (GridDataItem)e.Item;
				item["Placement"].CssClass = item["Type"].Text;
				if (item["Placement"].Text == "0")
				{
					item["Placement"].Text = "Top";
				}
				else
				{
					item["Placement"].Text = "Overlay";
				}
				
			}
		}

		protected void ddlFutureOrPast_SelectedIndexChanged(object sender, EventArgs e)
		{
			bindGrids();
		}
    }
}
