using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Xml;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
	public class LicenseKeyLocation
	{
		public int LicenseKeyId { get; set; }
		public string LocationId { get; set; }
		public bool Locked { get; set; }
		public bool AllLocations { get; set; }
        public bool Archived { get; set; }
	}

	public partial class LocationAPIKey : BaseCompanyMaintPage
    {
        private DataSet _locationDataSet;
        private List<LicenseKeyLocation> _locationList;

		private DataSet GetCustomerLocations()
		{
			string connString = GetConnectionString();

			using (SqlConnection conn = new SqlConnection(connString))
			using (SqlCommand cmd = new SqlCommand("OrderProcess_GetAvailableLocations", conn))
			{
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter[] prm = new SqlParameter[2];

				prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier)
				{
					Value = new Guid(Session["CustomerMaintenance_CompanyId"].ToString())
				};
				prm[1] = new SqlParameter("@ThemeId", SqlDbType.UniqueIdentifier)
				{
					Value = DBNull.Value
				};

				DataSet ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "OrderProcess_GetAvailableLocations", prm);

				if (ds.Tables[0].Rows.Count > 0)
				{
					return ds;
				}

				return null;
			}
		}
		private List<LicenseKeyLocation> GetLicenseKeyLocations()
		{
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			XmlWriter writer = XmlWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
			writer.WriteStartElement("GETLICENSEKEYLOCATIONS");
			writer.WriteAttributeString("licensekeyid", SqlHelper.CleanTextForDB(Request.QueryString["LicenseKeyId"]));
			writer.WriteEndElement();
			writer.Close();
			string message = sb.ToString();

			string response = string.Empty;
			// REMOVE
			//if (true)
			//{
			//	response = Common.API.Stubs.LicenseAdminStubs.GetLicenseKeyLocations();
			//}
			//else
			//{
				response = LicensingUtility.SendCommandToAdminService(Request.QueryString["CustomerId"], "LocationId", "ThemeId", "GetLicenseKeyLocations", message);
			//}

			if (response != null)
			{
				GenerateLocationsFromDB(response);

				Session["LicenseKeyLocations"] = _locationList;
				return _locationList;
			}

			return new List<LicenseKeyLocation>();
		}
		private void GenerateLocationsFromDB(string response)
		{
			XmlDocument xDoc = new XmlDocument();
			xDoc.LoadXml(response);

			XmlNodeList locationXmls = xDoc.DocumentElement.SelectNodes("/LICENSEADMIN/LOCATION");

			foreach (XmlElement xml in locationXmls)
			{
				LicenseKeyLocation loc = new LicenseKeyLocation()
				{
					LicenseKeyId = int.Parse(xml.Attributes["licensekeyid"].Value),
					LocationId = xml.Attributes["locationid"].Value,
					Locked = xml.Attributes["locked"].Value.ToLower() == "true",
					AllLocations = xml.Attributes["alllocations"].Value.ToLower() == "true",
					Archived = false
				};

				_locationList.Add(loc);
			}
		}
		private string GetConnectionString()
		{
			string connString = string.Empty;
			if (Session["CustomerMaintenance_CompanyId"] != null)
			{
				connString = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBConnectionString(Session["CustomerMaintenance_CompanyId"].ToString());
			}
			else
			{
				connString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();
			}

			return connString;
		}
		private void AddLocation(string locationId)
		{
			foreach (DataRow row in _locationDataSet.Tables[0].Rows)
			{
				if (row["LocationId"].ToString() == locationId)
				{
					LicenseKeyLocation loc = new LicenseKeyLocation()
					{
						LicenseKeyId = int.Parse(Request.QueryString["LicenseKeyId"]),
						LocationId = row["LocationId"].ToString(),
						Locked = false,
						AllLocations = chkAllRVCs.Checked,
						Archived = false
					};

					Add(loc);

					_locationList.Add(loc);
					Session["LicenseKeyLocations"] = _locationList;
					rgLocationAPIKeys.Rebind();
				}
			}
		}
		private List<LicenseKeyLocation> RemoveLocation(LicenseKeyLocation loc)
		{
			_locationList = Session["LicenseKeyLocations"] as List<LicenseKeyLocation>;

			foreach (LicenseKeyLocation lkl in _locationList)
			{
				if (loc.LicenseKeyId == lkl.LicenseKeyId && loc.LocationId == lkl.LocationId)
				{
					Remove(loc);

					lkl.Archived = true;
				}
			}
			return _locationList;
		}
		private List<LicenseKeyLocation> UpdateLocationLock(LicenseKeyLocation loc)
		{
			_locationList = Session["LicenseKeyLocations"] as List<LicenseKeyLocation>;
			foreach (LicenseKeyLocation lkl in _locationList)
			{
				if (loc.LicenseKeyId == lkl.LicenseKeyId && loc.LocationId == lkl.LocationId)
				{
					Update(loc);

					lkl.Locked = !loc.Locked;
				}
			}
			return _locationList;
		}
		private void RestoreLocation(string locationName)
		{
			foreach (LicenseKeyLocation loc in _locationList)
			{
				if (loc.LocationId == locationName)
				{
					loc.Archived = false;
				}
			}
			Session["LicenseKeyLocations"] = _locationList;
			rgLocationAPIKeys.Rebind();
		}
		private void Add(LicenseKeyLocation loc)
		{
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			XmlWriter writer = XmlWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
			writer.WriteStartElement("ADDLOCATIONTOLICENSEKEY");
			writer.WriteAttributeString("licensekeyid", SqlHelper.CleanTextForDB(loc.LicenseKeyId.ToString()));
			writer.WriteAttributeString("locationid", SqlHelper.CleanTextForDB(loc.LocationId.ToString()));
			writer.WriteAttributeString("locked", SqlHelper.CleanTextForDB(loc.Locked.ToString().ToLower()));
			writer.WriteAttributeString("alllocations", SqlHelper.CleanTextForDB(loc.AllLocations.ToString().ToLower()));
			writer.WriteEndElement();
			writer.Close();
			string message = sb.ToString();

			string response = LicensingUtility.SendCommandToAdminService(Request.QueryString["CustomerId"], "LocationId", "ThemeId", "AddLocationToLicenseKey", message);
		}
		private void Remove(LicenseKeyLocation loc)
		{
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			XmlWriter writer = XmlWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
			writer.WriteStartElement("REMOVELICENSEKEYLOCATION");
			writer.WriteAttributeString("licensekeyid", SqlHelper.CleanTextForDB(loc.LicenseKeyId.ToString()));
			writer.WriteAttributeString("locationid", SqlHelper.CleanTextForDB(loc.LocationId.ToString()));
			writer.WriteEndElement();
			writer.Close();
			string message = sb.ToString();

			string response = LicensingUtility.SendCommandToAdminService(Request.QueryString["CustomerId"], "LocationId", "ThemeId", "RemoveLicenseKeyLocation", message);
		}
		private void Update(LicenseKeyLocation loc)
		{
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			XmlWriter writer = XmlWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
			writer.WriteStartElement("UPDATELICENSEKEYLOCATIONLOCK");
			writer.WriteAttributeString("licensekeyid", SqlHelper.CleanTextForDB(loc.LicenseKeyId.ToString()));
			writer.WriteAttributeString("locationid", SqlHelper.CleanTextForDB(loc.LocationId.ToString()));
			writer.WriteAttributeString("locked", SqlHelper.CleanTextForDB((!loc.Locked).ToString().ToLower()));
			writer.WriteEndElement();
			writer.Close();
			string message = sb.ToString();

			string response = LicensingUtility.SendCommandToAdminService(Request.QueryString["CustomerId"], "LocationId", "ThemeId", "UpdateLicenseKeyLocationLock", message);
		}
		private LicenseKeyLocation ConvertGridItemToLicenseKeyLocation(GridDataItem selectedItem, string lockedVal)
		{
			LicenseKeyLocation loc = new LicenseKeyLocation
			{
				LicenseKeyId = int.Parse((selectedItem["LicenseKeyId"].FindControl("lblLicenseKeyId") as Label).Text),
				LocationId = (selectedItem["LocationId"].Text),
				Locked = lockedVal.ToLower() == "true",
				AllLocations = (selectedItem["AllLocations"].FindControl("lblAllLocations") as Label).Text.ToLower() == "true"
			};

			return loc;
		}

		protected override Permissions RequiredPermissionForView
        {
            get
            {
                return Permissions.LicenseKeyMaintenance;
            }
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {

        }

        protected void Page_Load(object sender, EventArgs e)
		{
			if (!Page.IsPostBack)
			{
				Session["LicenseKeyLocations"] = null;

				_locationDataSet = new DataSet();
				_locationList = new List<LicenseKeyLocation>();

				rgLocationAPIKeys.DataSource = new DataTable();

				InitControl();
			}
		}

		public void InitControl()
        {
            ddlRevCenters.DataSource = GetCustomerLocations().Tables[0];
            ddlRevCenters.DataBind();

			rgLocationAPIKeys.DataSource = GetLicenseKeyLocations();
			rgLocationAPIKeys.DataBind();
        }
        protected void btnAddRC_Click(object sender, EventArgs e)
		{
            string locationId = ddlRevCenters.SelectedValue;
            string locationName = ddlRevCenters.SelectedItem.Text;

            _locationList = Session["LicenseKeyLocations"] as List<LicenseKeyLocation>;
            _locationDataSet = GetCustomerLocations();

            if (!_locationList.Exists(x => x.LocationId == locationName))
			{
				AddLocation(locationId);
			}
			else if(_locationList.Exists(x => x.LocationId == locationName && x.Archived))
			{
				RestoreLocation(locationName);
			}
		}		

		protected void btnOK_Click(object sender, EventArgs e)
        { 
        }

        protected void ddlRevCenters_SelectedIndexChanged(object sender, EventArgs e)
		{
        }

        protected void chkAllRVCs_OnCheckChanged(object sender, EventArgs e)
        {
        }

        protected void rgLocationAPIKeys_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            _locationList = Session["LicenseKeyLocations"] as List<LicenseKeyLocation>;
            rgLocationAPIKeys.DataSource = _locationList.FindAll(x => x.Archived == false);
        }
        protected void rgLocationAPIKeys_PreRender(object sender, EventArgs e)
        {
            if (rgLocationAPIKeys.MasterTableView.Items.Count == 0)
            {
                rgLocationAPIKeys.CssClass = "hideGrid";
            }
            else
            {
                rgLocationAPIKeys.CssClass = "";
            }
        }
        protected void rgLocationAPIKeys_ItemCommand(object sender, GridCommandEventArgs e)
        {
            switch (e.CommandName)
            {
				case "Delete":		
					List<LicenseKeyLocation> newList = RemoveLocation(ConvertGridItemToLicenseKeyLocation(e.Item as GridDataItem, e.CommandArgument.ToString()));
                    Session["LicenseKeyLocations"] = newList;
                    rgLocationAPIKeys.Rebind();
					break;
				case "UpdateLock":
                    List<LicenseKeyLocation> updateLockList = UpdateLocationLock(ConvertGridItemToLicenseKeyLocation(e.Item as GridDataItem, e.CommandArgument.ToString()));
                    Session["LicenseKeyLocations"] = updateLockList;
                    rgLocationAPIKeys.Rebind();
                    break;
				case "Cancel":
                    break;
            }
        }
    }
}