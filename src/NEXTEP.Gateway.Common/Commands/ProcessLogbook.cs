using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Xml;
using System.Collections.Generic;
using NEXTEP.Gateway.Common.API;
using System.Configuration;

namespace NEXTEP.Gateway.Common.Commands
{
    public class ProcessLogbook : BaseCommand
    {

		public override void Parse()
		{
			string emailFrom = string.Empty;
			string logbookEntryId = string.Empty;
			string firstName = string.Empty;
			string lastName = string.Empty;
			string employeeId = string.Empty;
			string createdDate = string.Empty;
			string note = string.Empty;
			string source = string.Empty;
			string locationIdentifier = null;
			string logbookTransactionID = string.Empty;
			bool archiveLog = false;
			bool isLogged = false;
			try
			{
				XmlDocument logbookDoc = new XmlDocument();
				logbookDoc.InnerXml = CommandXmlString;
				XmlElement xe = (XmlElement)logbookDoc.DocumentElement.SelectSingleNode("/PROCESSLOGBOOK/LOGBOOK");
				string supportNeeded = xe.GetAttribute("supportneeded");
				locationIdentifier = xe.GetAttribute("locationidentifier");
				if (xe.HasAttribute("employeeid"))
				{
					employeeId = xe.GetAttribute("employeeid");
				}
				if (xe.HasAttribute("email"))
				{
					emailFrom = xe.GetAttribute("email");
				}
				if (xe.HasAttribute("firstname"))
				{
					firstName = xe.GetAttribute("firstname");
				}
				if (xe.HasAttribute("lastname"))
				{
					lastName = xe.GetAttribute("lastname");
				}
				if (xe.HasAttribute("note"))
				{
					note = xe.GetAttribute("note");
				}
				if (xe.HasAttribute("logbooktransactionid"))
				{
					logbookTransactionID = xe.GetAttribute("logbooktransactionid");
				}
				if (xe.HasAttribute("archive"))
				{
					bool.TryParse(xe.GetAttribute("archive"), out archiveLog);
				}
				if (xe.HasAttribute("createddate"))
				{
					createdDate = xe.GetAttribute("createddate");
				}
				if (xe.HasAttribute("source"))
				{
					source = xe.GetAttribute("source");
				}
				if (xe.HasAttribute("logbookentryid"))
				{
					logbookEntryId = xe.GetAttribute("logbookentryid");
				}
				if (xe.HasAttribute("islogged"))
				{
					bool.TryParse(xe.GetAttribute("islogged"),out isLogged);
				}
				//I know this is a LOT of params, but I did it so I could ake the add or update static 
				//so the user does not have to wait for a sync
				logbookEntryId =AddOrUpdateLogBookEntry(CompanyIdentifier, Company.CompanyId, locationIdentifier,
					logbookTransactionID, logbookEntryId, note, employeeId, firstName, lastName, emailFrom, supportNeeded, 
					createdDate, archiveLog, source, isLogged);

			}
			catch (SqlException ex)
			{
				Log.Logger.Publish(ex);
				Log.Logger.Publish(Log.LogLevel.Debug, CommandXmlString);
			}


		}


		/// <summary>
		/// This is the main update method that will:
		/// Archive: This really just flags it as archived on the SQL side.
		///     On the TM, it will archive the actual transaction based off the LogbookTransactionID
		/// Insert: It will return the  LogbookEntryID from the inserted record.  This will be added to the XML
		/// Update:  Will use either the LogbookTransactionID or LogbookEntryID to update the SQL record and the TM transaction
		/// 
		/// </summary>
		/// <param name="CompanyIdentifier">The company identifier like XYZPOS1</param>
		/// <param name="CompanyId"></param>
		/// <param name="LocationIdentifier"></param>
		/// <param name="LogbookTransactionID">The Transaction ID from the TM</param>
		/// <param name="LogbookEntryID">SQL ID column value</param>
		/// <param name="LogbookEntryNote">The actual note's text value.</param>
		/// <param name="employeeId"></param>
		/// <param name="Firstname"></param>
		/// <param name="LastName"></param>
		/// <param name="Email"></param>
		/// <param name="supportFlag">Do they need support to get an email from them? NOTE: will only fire if logged is false </param>
		/// <param name="DateCreated"></param>
		/// <param name="archiveLog">The archive flag.  Basically the delete</param>
		/// <param name="source">POS, WEB</param>
		/// <param name="logged">Has an email already been sent for this?</param>
		/// <returns></returns>
		public static string AddOrUpdateLogBookEntry(string CompanyIdentifier, string CompanyId, string LocationIdentifier, string LogbookTransactionID, string LogbookEntryID, string LogbookEntryNote, string employeeId, string Firstname, string LastName, string Email, string supportFlag, string DateCreated, bool archiveLog = false, string source = "POS",bool logged=false)
		{
			try
			{
				if (!string.IsNullOrEmpty(LocationIdentifier))
				{
					using (SqlConnection sqlConn = Database.GetTransDBSqlConnectionByIdentifier(CompanyIdentifier))
					{
						//Check to see if they need support, if so send support email.  
						//Note, if it is already logged do NOT send another email
						if (!string.IsNullOrEmpty(supportFlag) && logged ==false && string.Equals(supportFlag, "true", StringComparison.CurrentCultureIgnoreCase))
						{
							if (string.IsNullOrEmpty(Email))
							{
								SqlParameter employeeparam = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
								employeeparam.Value = new Guid(employeeId);

								DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Employee_GetEmployee", employeeparam);
								if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
								{
									DataRow dr = ds.Tables[0].Rows[0];
									Firstname = dr["FirstName"].ToString();
									LastName = dr["LastName"].ToString();
									Email = dr["Email"].ToString();
								}

							}
							if (string.IsNullOrEmpty(Email))
							{
								Email = LocationIdentifier;
							}
							Utilities.Email.SendEmail(Email, ConfigurationManager.AppSettings["nextepAlertEmail"],
							LocationIdentifier, "From:  " + Firstname + " " + LastName + "\n" +
							"Description: " + LogbookEntryNote, DateCreated + " ");
							NEXTEP.Log.Logger.Publish(Log.LogLevel.Debug, "This is an email from: " + Email);
						}

						List<SqlParameter> parameters = new List<SqlParameter>();
						Locations loc = Common.API.Locations.GetLocation(CompanyId, LocationIdentifier);
						Guid locId = Guid.Empty;
						Guid.TryParse(loc.LocationId, out locId);
						if (locId != Guid.Empty)
						{

							parameters.Add(new SqlParameter("@LocationID", locId));
							//check if we have a valid transactionid from the TM yet.  
							//There are TWO keys one the SQL and one the TM transaction
							if (string.IsNullOrEmpty(LogbookTransactionID) || LogbookTransactionID == "&nbsp;")
							{
								parameters.Add(new SqlParameter("@LogbookTransactionID", DBNull.Value));
							}
							else
							{
								parameters.Add(new SqlParameter("@LogbookTransactionID", Guid.Parse(LogbookTransactionID)));
							}
							
							//SQL primary key/ID
							parameters.Add(new SqlParameter("@LogbookEntryID", LogbookEntryID));
							parameters.Add(new SqlParameter("@NoteText", LogbookEntryNote));
							parameters.Add(new SqlParameter("@NeedSupport", supportFlag));
							parameters.Add(new SqlParameter("@EmployeeID", employeeId));
							parameters.Add(new SqlParameter("@Source", source));
							parameters.Add(new SqlParameter("@LastName", LastName));
							parameters.Add(new SqlParameter("@FirstName", Firstname));
							parameters.Add(new SqlParameter("@Email", Email));
							parameters.Add(new SqlParameter("@Archive", archiveLog));//whether to "delete"
							object oResults = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "LogbookEntry_maintenance", parameters.ToArray());
							if (oResults != null)
							{
								return oResults.ToString();
							}
						}


					}
				}
			}
			catch (Exception ex)
			{
				NEXTEP.Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Error in processlogbook AddOrUpdateLogBookEntry :" + ex);
			}
			return "";
		}

	}
}
