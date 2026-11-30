using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using NEXTEP.Gateway.Common.Licensing.SoftwareLicensing;

namespace NEXTEP.Gateway.Web.WebDashboard
{
	public partial class RetrieveLogs : BasePage
	{
		protected void Page_Load(object sender, EventArgs e)
		{
            // Fail safe. Only NEXTEP users should be able to get to this page.
            if (!CurrentUser.IsNEXTEPUser)
            {
                Log.Logger.Publish(new Exception("User tried to access the RetrieveLogs page but is not a NEXTEP user!"));
                return;
            }

            if (!Page.IsPostBack)
            {

                Common.API.Configuration cs = new Common.API.Configuration(ConfigurationFileType.TMProfile, this.CurrentLocation);
				string results = cs.GetConfiguration();
				if (!string.IsNullOrEmpty(results))
				{
					try
					{
						XDocument tmprofile = XDocument.Parse(results);

						XElement kiosksFile = tmprofile.Element("PROFILE").Elements("FILE").Where(x => x.Attribute("name").Value == "kiosk.xml").First();

						if (kiosksFile != null)
						{
							foreach (XElement kiosk in kiosksFile.Element("kiosks").Elements("kiosk"))
							{
								string pcid = kiosk.Attribute("pcid").Value;

								if (kiosk.Elements("location").Count() > 0)
								{

									if (kiosk.Elements("location").Where(x => (x.Attribute("id") == null ? "" : x.Attribute("id").Value) == CurrentLocation.LocationIdentifier).Count() > 0)
									{
										logsCBL.Items.Add(pcid);
										screenshotCBL.Items.Add(pcid);
										procInfoCBL.Items.Add(pcid);
										fileInfoCBL.Items.Add(pcid);
									}
								}
							}

						}

						mobileLogs.Visible = true;
                    }
					catch (Exception ex)
					{
						HandleException(ex);
					}
					
				} else {
					Log.Logger.Publish(Log.LogLevel.Informational, "Unable to find TM Profile for Customer: {0}, Location: {1}", CurrentCompany.CompanyIdentifier, CurrentLocation.LocationIdentifier);
					AddNotificationError("Unable to load the TM Profile. Individual Kiosks may not be selected.");
				}

				newEmailddl.DataSource = Common.API.Users.GetAllUsers(new Guid(CurrentUser.CompanyId), "", true, false, null);
				newEmailddl.DataValueField = "Email";
				newEmailddl.DataTextField = "Email";
				newEmailddl.DataBind();

				emailsLB.Items.Add(CurrentUser.UserName);

				startDate.SelectedDate = DateTime.Today;
				endDate.SelectedDate = DateTime.Today.AddDays(1).AddSeconds(-1);

				SUStartDate.SelectedDate = DateTime.Today;
				SUEndDate.SelectedDate = DateTime.Today.AddDays(1).AddSeconds(-1);

				ProxyStartDate.SelectedDate = DateTime.Today;
				ProxyEndDate.SelectedDate = DateTime.Today.AddDays(1).AddSeconds(-1);

            
            }
		}

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.Dashboard_Access; }
		}

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{
			
		}

		protected void allCLientLogs_CheckedChanged(object sender, EventArgs e)
		{
			logsCBLcontainer.Visible = !allCLientLogs.Checked;
		}

		protected void allClientScreenshots_CheckedChanged(object sender, EventArgs e)
		{
			screenCBLcontainer.Visible = !allClientScreenshots.Checked;
		}

		protected void allClientProcInfo_CheckedChanged(object sender, EventArgs e)
		{
			procCBLcontainer.Visible = !allClientProcInfo.Checked;
		}

		protected void allClientFileInfo_CheckedChanged(object sender, EventArgs e)
		{
			fileCBLcontainer.Visible = !allClientFileInfo.Checked;
		}

		protected void addEmailBtn_Click(object sender, EventArgs e)
		{
			emailsLB.Items.Add(newEmailddl.SelectedValue);
		}

		protected void removeEmailBtn_Click(object sender, EventArgs e)
		{
			emailsLB.Items.Remove(emailsLB.SelectedItem);
		}

		protected void GetLogsBtn_Click(object sender, EventArgs e)
		{
			if (!IsValid)
			{
				AddNotificationError("Page Not Valid! Check values and try again.");
				return;
			}

			XDocument commandDoc = new XDocument();
			XElement rootelement = new XElement("REQUESTSYSTEMDIAGNOSTICS");

			Guid requestId = Guid.NewGuid();

			rootelement.SetAttributeValue("id", requestId);
            rootelement.SetAttributeValue("location",base.CurrentLocation.LocationIdentifier);
            commandDoc.Add(rootelement);

			string Emails = "";

			foreach (ListItem email in emailsLB.Items)
			{
				Emails += email.Text + ",";
			}

			if (string.IsNullOrEmpty(Emails))
			{
				AddNotificationError("You must have at least one email address!");
				return;
			}

			if (Emails.Last() == ',')
			{
				Emails = Emails.Remove(Emails.Length - 1);
			}

			
			// logs
			XElement logs = new XElement("LOGS");
			logs.SetAttributeValue("startdate", startDate.SelectedDate.Value.AddMinutes(-10));
			logs.SetAttributeValue("enddate", endDate.SelectedDate.Value.AddMinutes(10));
			logs.SetAttributeValue("tm", tmLogs.Checked);

			if (allCLientLogs.Checked)
			{
				logs.SetAttributeValue("clients", "*");
			}
			else
			{
				string logClients = "";
				foreach (ListItem cli in logsCBL.Items)
				{
					if (cli.Selected) logClients += cli.Text + ",";

				}

				if (!string.IsNullOrEmpty(logClients) && logClients.Last() == ',')
				{
					logClients = logClients.Remove(logClients.Length - 1);
				}

				logs.SetAttributeValue("clients", logClients);
			}

            if (mobileLogs.Checked)
            {
                logs.SetAttributeValue("mobilelogs", "true");
            }

			rootelement.Add(logs);

			// screen
			XElement screen = new XElement("SCREENSHOT");
			screen.SetAttributeValue("tm", tmScreenshot.Checked);

			if (allClientScreenshots.Checked)
			{
				screen.SetAttributeValue("clients", "*");
			}
			else
			{
				string screenClients = "";
				foreach (ListItem cli in screenshotCBL.Items)
				{
					if (cli.Selected) screenClients += cli.Text + ",";
				}

				if (!string.IsNullOrEmpty(screenClients) && screenClients.Last() == ',')
				{
					screenClients = screenClients.Remove(screenClients.Length - 1);
				}

				screen.SetAttributeValue("clients", screenClients);
			}
			rootelement.Add(screen);

			// proc
			XElement proc = new XElement("PROCINFO");
			proc.SetAttributeValue("tm", tmProcInfo.Checked);

			if (allClientProcInfo.Checked)
			{
				proc.SetAttributeValue("clients", "*");
			}
			else
			{
				string procClients = "";
				foreach (ListItem cli in procInfoCBL.Items)
				{
					if (cli.Selected) procClients += cli.Text + ",";
				}

				if (!string.IsNullOrEmpty(procClients) && procClients.Last() == ',')
				{
					procClients = procClients.Remove(procClients.Length - 1);
				}

				proc.SetAttributeValue("clients", procClients);
			}
			rootelement.Add(proc);

			// files
			XElement files = new XElement("FILES");
			files.SetAttributeValue("tm", tmFileInfo.Checked);

			if (allClientFileInfo.Checked)
			{
				files.SetAttributeValue("clients", "*");
			}
			else
			{
				string filesclients = "";
				foreach (ListItem cli in fileInfoCBL.Items)
				{
					if (cli.Selected) filesclients += cli.Text + ",";
				}

				if (!string.IsNullOrEmpty(filesclients) && filesclients.Last() == ',')
				{
					filesclients = filesclients.Remove(filesclients.Length - 1);
				}

				files.SetAttributeValue("clients", filesclients);
			}
			rootelement.Add(files);

			// software updates
			XElement softwareUpdateLogs = new XElement("SOFTWAREUPDATES");
			softwareUpdateLogs.SetAttributeValue("send", SULogsEnabled.Checked);
			softwareUpdateLogs.SetAttributeValue("startdate", SUStartDate.SelectedDate.Value.AddMinutes(-10));
			softwareUpdateLogs.SetAttributeValue("enddate", SUEndDate.SelectedDate.Value.AddMinutes(10));
			rootelement.Add(softwareUpdateLogs);

			// software proxy updates
			XElement proxyUpdateLogs = new XElement("PROXYUPDATES");
			proxyUpdateLogs.SetAttributeValue("send", ProxyLogsEnabled.Checked);
			proxyUpdateLogs.SetAttributeValue("startdate", ProxyStartDate.SelectedDate.Value.AddMinutes(-10));
			proxyUpdateLogs.SetAttributeValue("enddate", ProxyEndDate.SelectedDate.Value.AddMinutes(10));
			rootelement.Add(proxyUpdateLogs);

            // Order Xml
            XElement orderXml = new XElement("ORDERXML");
            orderXml.SetAttributeValue("send", OrderXmlEnabled.Checked);
            orderXml.SetAttributeValue("orderid", OrderXmlTB.Text);          
            rootelement.Add(orderXml);

            
            try
			{

				SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection();
				SqlParameter[] prm = new SqlParameter[8];
				prm[0] = new SqlParameter("@RequestId", SqlDbType.UniqueIdentifier);
				prm[0].Value = requestId;

				prm[1] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[1].Value = new Guid(CurrentCompany.CompanyId);

				prm[2] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[2].Value = new Guid(CurrentLocation.LocationId);

				prm[3] = new SqlParameter("@Emails", SqlDbType.VarChar);
				prm[3].Value = Emails;

				prm[4] = new SqlParameter("@CommandText", SqlDbType.Xml);
				prm[4].Value = commandDoc.ToString();

				prm[5] = new SqlParameter("@DateTime", SqlDbType.DateTime);
				prm[5].Value = DateTime.Now;

				prm[6] = new SqlParameter("@Requester", SqlDbType.UniqueIdentifier);
				prm[6].Value = new Guid(CurrentUser.UserId);

				prm[7] = new SqlParameter("@Notes", SqlDbType.VarChar);
				prm[7].Value = NotesTB.Text;

                
				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "SystemDiagnostics_InsertRecord", prm);

                Common.Utilities.LicensingUtility.SendCommand(CurrentCompany.CompanyIdentifier, CurrentLocation.LocationIdentifier, CurrentLocation.Theme.ThemeName, commandDoc.ToString());
				
				Response.Redirect("~/Web/WebDashboard/Default.aspx", false);
			}
			catch (Exception ex)
			{
				AddNotificationError(ex.Message);
				Log.Logger.Publish(ex);
			}



		}

	}
}