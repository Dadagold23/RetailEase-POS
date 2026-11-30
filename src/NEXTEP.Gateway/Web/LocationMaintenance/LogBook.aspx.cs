using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Commands;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.Design;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.LocationMaintenance
{
	public partial class Default : BasePage
	{

		protected void Page_Load(object sender, EventArgs e)
		{
			Common.API.Users.SetLastModule(User.Identity.Name, "myLogBook");
			if (!Page.IsPostBack)
			{
				logbookGrid.Rebind();
			}

		}

		public override bool AllowCompanyChange
		{
			get
			{
				return true;
			}
		}

		public override bool AllowLocationChange
		{
			get
			{
				return true;
			}
		}
		/// <summary>
		/// This gets the logbook entries from SQL
		/// </summary>
		/// <returns>the dataset containing the logbook entries</returns>
		private DataSet GetDataSource()
		{
			try
			{
				using (SqlConnection myNextepDbConnection = new SqlConnection(Database.GetTransDBConnectionString(CurrentCompany.CompanyId)))
				{
					List<SqlParameter> parameters = new List<SqlParameter>();
					parameters.Add( new SqlParameter("@LocationId", Session["LocationId"].ToString()));
					parameters.Add(new SqlParameter("@NumberOfMessages", 1000));
					DataSet ds = SqlHelper.ExecuteDataset(myNextepDbConnection, CommandType.StoredProcedure, "LogbookGetEntriesByLocation",   parameters.ToArray());

					return ds;
				}
			}
			catch (Exception ex)
			{
				NEXTEP.Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Error in myLogBook GetDataSource :" + ex);
			}
			return null;
		}
		public void BindGrid()
		{
			try
			{
				DataSet logbookDS = GetDataSource();
				if (logbookDS != null && logbookDS.Tables.Count > 0)
				{

					logbookGrid.DataSource = logbookDS.Tables[0].DefaultView;
				}
			}
			catch (Exception ex)
			{
				NEXTEP.Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Error in myLogBook BindGrid :" + ex);
			}
		}

		public override void LocationChanged()
		{
			base.LocationChanged();
			logbookGrid.Rebind();
		}

		public override void CompanyChanged()
		{
			base.CompanyChanged();
			logbookGrid.Rebind();
		}

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.MyLogBook_Access; }
		}

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{

			if (rights == NEXTEP.Gateway.Common.Enumerations.PermissionRights.Full)
			{

				foreach (GridColumn col in logbookGrid.MasterTableView.Columns)
				{
					if (col.ColumnType == "GridButtonColumn")
					{
						col.Display = true;
					}
				}
			}
		}

		/// <summary>
		/// This is the myNextep side of things, basically it updates/inserts into SQL, then sends a
		/// SAVELOGBOOK command to the TM to update.  SAVELOGBOOK will send a PROCESSLOGBOOK back
		/// with a LogbookTransactionID if it is a new record.
		/// </summary>
		/// <param name="LogbookEntryID">The SQL key to update, if this is blank it is either from POS or a new record on web</param>
		/// <param name="LogbookEntryNote">The note text</param>
		/// <param name="supportFlag">Does it need email to support?</param>
		/// <param name="DateCreated"></param>
		/// <param name="LogbookTransactionID">The transaction ID if any from POS</param>
		/// <param name="Archive">Do we want to archive the record?</param>
		private void SendLogbookToPOS(string LogbookEntryID, string LogbookEntryNote, bool supportFlag, DateTime DateCreated, string LogbookTransactionID, bool Archive = false)
		{
			try
			{
				Locations loc = Locations.GetLocation(Session["LocationId"].ToString());
				System.Text.StringBuilder sb = new System.Text.StringBuilder();
				System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
				settings.OmitXmlDeclaration = true;
				using (System.Xml.XmlWriter writer = System.Xml.XmlTextWriter.Create(sb, settings))
				{
					writer.WriteStartElement("SAVELOGBOOK");
					writer.WriteStartElement("LOGBOOK");
					writer.WriteAttributeString("note", LogbookEntryNote);
					writer.WriteAttributeString("employeeid", CurrentUser.UserId);
					writer.WriteAttributeString("locationidentifier", loc.LocationIdentifier.ToString());
					writer.WriteAttributeString("createddate", DateCreated.ToString());
					writer.WriteAttributeString("supportneeded", supportFlag.ToString());
					writer.WriteAttributeString("lastmodifieddate", DateTime.Now.ToString());
					writer.WriteAttributeString("firstname", CurrentUser.FirstName);
					writer.WriteAttributeString("lastname", CurrentUser.LastName);
					writer.WriteAttributeString("email", CurrentUser.Email);
					writer.WriteAttributeString("archive", Archive.ToString());
					writer.WriteAttributeString("source", "1");
					//The "&nbsp;" is for an annoying Telerik behavior, keeps polluting my data
					if (LogbookTransactionID != null&& LogbookTransactionID!="&nbsp;")
					{
						writer.WriteAttributeString("logbooktransactionid", LogbookTransactionID.ToString());
					}
					//update the SQl, then get the LogbookEntryID from the stored proc an add to XML
					string resultOfCommand = NEXTEP.Gateway.Common.Commands.ProcessLogbook.AddOrUpdateLogBookEntry(loc.CompanyIdentifier, loc.CompanyId, loc.LocationIdentifier, LogbookTransactionID, LogbookEntryID, LogbookEntryNote, CurrentUser.UserId, CurrentUser.FirstName, CurrentUser.LastName, CurrentUser.Email, supportFlag.ToString(), DateCreated.ToString(), Archive, "1");
					if (!string.IsNullOrEmpty(resultOfCommand))
					{
						LogbookEntryID = resultOfCommand;
					}
					writer.WriteAttributeString("islogged", supportFlag.ToString());

					writer.WriteAttributeString("logbookentryid", LogbookEntryID);
					writer.WriteEndElement();
					writer.WriteEndElement();
					writer.Close();
				}
				//send via command processor
				System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
				doc.LoadXml(sb.ToString());

				if (NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(loc.CompanyIdentifier, loc.LocationIdentifier, doc.DocumentElement))
				{
					logbookGrid.Rebind();
					
				}
				else
				{
					NEXTEP.Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Error in SAVELOGBOOK Failing XML:" + doc.DocumentElement.OuterXml);
				}
			}
			catch(Exception ex)
			{
				NEXTEP.Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Error in SendLogbookToPOS :" + ex);
			}

		}
        protected void logbookGrid_InsertCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                LogBookEditForm userControl = (LogBookEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                if (userControl != null)
                {
                    SaveLogBookEntry(userControl);
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                base.AddNotificationError(ex.ToString());
            }
        }

        protected void logbookGrid_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                LogBookEditForm userControl = (LogBookEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                if (userControl != null)
                {
                    SaveLogBookEntry(userControl);
                }
            }
            catch (Exception ex)
            {
                {
                    e.Canceled = true;
                    base.AddNotificationError(ex.ToString());
                }
            }
        }

        protected void logbookGrid_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                GridDataItem item = (GridDataItem)e.Item;
                SendLogbookToPOS(item["LogbookEntryID"].Text, "", false, DateTime.Now, item["LogbookTransactionID"].Text, true);
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                Logger.Publish(ex);
            }
        }

        protected void logbookGrid_CancelCommand(object sender, GridCommandEventArgs e)
        {
        }

        protected void logbookGrid_ItemCommand(object sender, GridCommandEventArgs e)
		{
        }

		protected void logbookGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			BindGrid();
		}

		public bool ConvertFlagValtoBool(object myValue)
		{
			try
			{
				if (myValue == null)
				{
					return false;
				}

				return bool.Parse(myValue.ToString());
			}
			catch
			{

			}
			return false;
		}

		protected void logbookGrid_ItemDataBound(object sender, GridItemEventArgs e)
		{
			if (e.Item.GetType() == typeof(GridDataItem))
			{
				GridDataItem item = (GridDataItem)e.Item;
				CheckBox needsSupportBox = item.FindControl("CheckBoxSupportNeeded") as CheckBox;
				if (needsSupportBox.Checked)
				{
					item.Enabled = false;
					item.BackColor = System.Drawing.Color.DimGray;
				}

			}
		}

        private void SaveLogBookEntry(LogBookEditForm userControl)
        {
            bool bIsSupportNeeded = false;

            string sError = "";
            string sNotes = "";
            string sEntryId = "";
            string sTransactionId = "";

            DateTime dtCreateDate = DateTime.Now;

            if (userControl != null)
            {
                sError = userControl.GetValidationError();

                if (sError.Length > 0)
                {
                    base.AddNotificationError(sError);
                    return;
                }

                bIsSupportNeeded = userControl.IsSupportNeeded;

                sNotes = userControl.Notes;
                sEntryId = userControl.EntryId;
                sTransactionId = userControl.TransactionId;

                SendLogbookToPOS(sEntryId, sNotes, bIsSupportNeeded, dtCreateDate, sTransactionId, false);
            }
        }
    }
}