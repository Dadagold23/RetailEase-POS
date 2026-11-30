using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.API;
using System.Data;
using System.Data.SqlClient;
using System.Xml;
using System.IO;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class LicenseKeyMaintenance : BaseCompanyMaintPage
    {
        private string _tmSearchCriteria;
        private string _clientSearchCriteria;
        private string _apiSearchCriteria;
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!Page.IsPostBack)
			{
                tabAPI.Visible = false;
			}

            Common.API.Company comp = new Company(Session["CustomerMaintenance_CompanyId"].ToString());
            CompanyIdentifier = comp.CompanyIdentifier;

            BindClientRepeater();
            BindTMRepeater();
            BindAPIRepeater();
        }
        #region Base Class Overrides
        protected override Permissions RequiredPermissionForView
        {
            get
            {
#if !DEBUG
                return Permissions.LicenseKeyMaintenance;
#else
                return Permissions.None;
#endif
            }
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {

        }
        #endregion Base Class Overrides
        #region Tabbing
        protected void HandleTab(Panel showTab)
        {
            tabTM.Visible = false;
            tabClient.Visible = false;
            tabAPI.Visible = false;

            showTab.Visible = true;
        }

        protected void btnClientKeys_Click(object sender, EventArgs e)
        {
            HandleTab(tabClient);
        }

        protected void btnTMKeys_Click(object sender, EventArgs e)
        {
            HandleTab(tabTM);
        }

        protected void btnAPIKeys_Click(object sender, EventArgs e)
		{
            HandleTab(tabAPI);
        }
        #endregion Tabbing
        #region Search
        protected void btnClientKeySearch_Click(object sender, EventArgs e)
        {
            _clientSearchCriteria = NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(txtClientSearch.Text);
            ClientPageNumber = 1;

            BindClientRepeater();
            rdpClientPaging.FireCommand(RadDataPager.PageSizeChangeCommandName, ClientRecordsPerPage.ToString());
        }

        protected void btnTMKeySearch_Click(object sender, EventArgs e)
        {
            _tmSearchCriteria = NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(txtTMSearch.Text);
            TMPageNumber = 1;

            BindTMRepeater();
            rdpTMPaging.FireCommand(RadDataPager.PageSizeChangeCommandName, TMRecordsPerPage.ToString());
        }

        protected void btnAPIKeySearch_Click(object sender, EventArgs e)
		{
            _apiSearchCriteria = NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(txtAPISearch.Text);
            APIPageNumber = 1;

            BindAPIRepeater();
            rdpAPIPaging.FireCommand(RadDataPager.PageSizeChangeCommandName, APIRecordsPerPage.ToString());
        }

        #endregion Search
        #region Grid Binding
        protected void BindTMRepeater()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriter writer = XmlTextWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
            writer.WriteStartElement("GETSERVERLICENSEKEYS");
            writer.WriteAttributeString("pageindex", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(TMPageNumber.ToString()));
            writer.WriteAttributeString("recordsperpage", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(TMRecordsPerPage.ToString()));
            writer.WriteAttributeString("sortbyfield", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(TMSortField));
            writer.WriteAttributeString("issortedascending", (Convert.ToInt32(TMIsSortedAscending)).ToString());
            writer.WriteAttributeString("isprimary", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(TMIsPrimary.ToString()));
            writer.WriteAttributeString("searchcriteria", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(_tmSearchCriteria));
            writer.WriteEndElement();
            writer.Close();
            string message = sb.ToString();

            string response = NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(CompanyIdentifier, "LocationId", "ThemeId", "GetServerLicenseKeys", message);

            if (response != null)
            {
                XmlDocument xDoc = new XmlDocument();
                xDoc.LoadXml(response);

                XmlNodeReader reader = new XmlNodeReader(xDoc);
                DataSet ds = new DataSet();
                ds.ReadXml(reader);
                reader.Close();
                tmRadGrid.DataSource = ds.Tables["LICENSE"];
                tmRadGrid.DataBind();


                XmlElement licenseAdminElement = xDoc["LICENSEADMIN"];
                XmlElement queryResponseElement = licenseAdminElement["QUERYSTATS"];

                Dictionary<int, bool> tmPageDictionary = new Dictionary<int, bool>();
                int resultPages = Convert.ToInt32(queryResponseElement.Attributes["PageCount"].Value);
                int filteredPages = Convert.ToInt32(queryResponseElement.Attributes["FilteredPageCount"].Value);
                int filteredRecordCount = Convert.ToInt32(queryResponseElement.Attributes["FilteredRecordCount"].Value);
                int totalRecords = Convert.ToInt32(queryResponseElement.Attributes["RecordCount"].Value);
                for (int x = 1; x <= resultPages; x++)
                {
                    if (_tmSearchCriteria != "" || filteredRecordCount != totalRecords)
                    {
                        tmPageDictionary.Add(x, (x <= filteredPages && filteredPages != 1));
                    }
                    else
                    {
                        tmPageDictionary.Add(x, resultPages != 1);
                    }
                }

                tmFilterLabel.Text = GetFilterLabelText(TMRecordsPerPage, TMPageNumber, filteredRecordCount, totalRecords);

                if (filteredRecordCount > 0) { pnlTMPaging.Visible = true; } else { pnlTMPaging.Visible = false; }
                if (filteredPages < 2 && filteredRecordCount < 20) { rdpTMPaging.Visible = false; } else { rdpTMPaging.Visible = true; }
                TMTotalRowCount = filteredRecordCount;
            }
            else
            {
                //error contacting Web Services
                ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('Unable to access Web Services');", true);
            }
        }

        protected void BindAPIRepeater()
		{
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriter writer = XmlTextWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
            writer.WriteStartElement("GETSERVERLICENSEKEYS");
            writer.WriteAttributeString("pageindex", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(APIPageNumber.ToString()));
            writer.WriteAttributeString("recordsperpage", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(APIRecordsPerPage.ToString()));
            writer.WriteAttributeString("sortbyfield", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(APISortField));
            writer.WriteAttributeString("issortedascending", (Convert.ToInt32(APIIsSortedAscending)).ToString());
            writer.WriteAttributeString("searchcriteria", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(_apiSearchCriteria));
            writer.WriteAttributeString("isapikey", "true");
            writer.WriteEndElement();
            writer.Close();
            string message = sb.ToString();

            string response  = NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(CompanyIdentifier, "LocationId", "ThemeId", "GetServerLicenseKeys", message);

			if (response != null)
            {
                XmlDocument xDoc = new XmlDocument();
                xDoc.LoadXml(response);

                XmlNodeReader reader = new XmlNodeReader(xDoc);
                DataSet ds = new DataSet();
                ds.ReadXml(reader);
                reader.Close();
                apiRadGrid.DataSource = ds.Tables["LICENSE"];
                apiRadGrid.DataBind();


                XmlElement licenseAdminElement = xDoc["LICENSEADMIN"];
                XmlElement queryResponseElement = licenseAdminElement["QUERYSTATS"];

                Dictionary<int, bool> apiPageDictionary = new Dictionary<int, bool>();
                int resultPages = Convert.ToInt32(queryResponseElement.Attributes["PageCount"].Value);
                int filteredPages = Convert.ToInt32(queryResponseElement.Attributes["FilteredPageCount"].Value);
                int filteredRecordCount = Convert.ToInt32(queryResponseElement.Attributes["FilteredRecordCount"].Value);
                int totalRecords = Convert.ToInt32(queryResponseElement.Attributes["RecordCount"].Value);
                for (int x = 1; x <= resultPages; x++)
                {
                    if (_apiSearchCriteria != "" || filteredRecordCount != totalRecords)
                    {
                        apiPageDictionary.Add(x, (x <= filteredPages && filteredPages != 1));
                    }
                    else
                    {
                        apiPageDictionary.Add(x, resultPages != 1);
                    }
                }

                apiFilterLabel.Text = GetFilterLabelText(APIRecordsPerPage, APIPageNumber, filteredRecordCount, totalRecords);

                if (filteredRecordCount > 0)
                { pnlAPIPaging.Visible = true; }
                else
                { pnlAPIPaging.Visible = false; }
                if (filteredPages < 2 && filteredRecordCount < 20)
                { pnlAPIPaging.Visible = false; }
                else
                { rdpAPIPaging.Visible = true; }
                APITotalRowCount = filteredRecordCount;
            }
            else
            {
                //error contacting Web Services
                ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('Unable to access Web Services');", true);
            }
        }

        protected void BindClientRepeater()
        {
            _clientSearchCriteria = txtClientSearch.Text;
            _tmSearchCriteria = txtTMSearch.Text;

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriter writer = XmlTextWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
            writer.WriteStartElement("GETSOFTWARELICENSEKEYS");
            writer.WriteAttributeString("pageindex", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(ClientPageNumber.ToString()));
            writer.WriteAttributeString("recordsperpage", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(ClientRecordsPerPage.ToString()));
            writer.WriteAttributeString("sortbyfield", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(ClientSortField));
            writer.WriteAttributeString("issortedascending", (Convert.ToInt32(ClientIsSortedAscending)).ToString());
            writer.WriteAttributeString("isavailable", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(ClientIsAvailable.ToString()));
            writer.WriteAttributeString("searchcriteria", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(_clientSearchCriteria));
            writer.WriteEndElement();
            writer.Close();
            string message = sb.ToString();

            string response = NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(CompanyIdentifier, "LocationId", "ThemeId", "GetSoftwareLicenseKeys", message);

            if (response != null)
            {
                XmlDocument xDoc = new XmlDocument();
                xDoc.LoadXml(response);

                XmlNodeReader reader = new XmlNodeReader(xDoc);
                DataSet ds = new DataSet();
                ds.ReadXml(reader);
                reader.Close();
                clientRadGrid.DataSource = ds.Tables["LICENSE"];
                clientRadGrid.DataBind();

                XmlElement licenseAdminElement = xDoc["LICENSEADMIN"];
                XmlElement queryResponseElement = licenseAdminElement["QUERYSTATS"];

                Dictionary<int, bool> clientPageDictionary = new Dictionary<int, bool>();
                int resultPages = Convert.ToInt32(queryResponseElement.Attributes["PageCount"].Value);
                int filteredPages = Convert.ToInt32(queryResponseElement.Attributes["FilteredPageCount"].Value);
                int filteredRecordCount = Convert.ToInt32(queryResponseElement.Attributes["FilteredRecordCount"].Value);
                int totalRecords = Convert.ToInt32(queryResponseElement.Attributes["RecordCount"].Value);
                for (int x = 1; x <= resultPages; x++)
                {
                    if (_clientSearchCriteria != "" || filteredRecordCount != totalRecords)
                    {
                        clientPageDictionary.Add(x, (x <= filteredPages && filteredPages != 1));
                    }
                    else
                    {
                        clientPageDictionary.Add(x, resultPages != 1);
                    }
                }

                clientFilterLabel.Text = GetFilterLabelText(ClientRecordsPerPage, ClientPageNumber, filteredRecordCount, totalRecords);

                if (filteredRecordCount > 0) { pnlClientPaging.Visible = true; } else { pnlClientPaging.Visible = false; }
                if (filteredPages < 2 && filteredRecordCount < 20) { rdpClientPaging.Visible = false; } else { rdpClientPaging.Visible = true; }
                ClientTotalRowCount = filteredRecordCount;
            }
            else
            {
                //error contacting Web Services
                ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('Unable to access Web Services');", true);
            }
        }
        #endregion Grid Binding
        #region Properties
        private int TMTotalRowCount
        {
            get
            {
                if (ViewState["TMTotalRowCount"] != null)
                    return Convert.ToInt32(ViewState["TMTotalRowCount"]);
                else
                    return -1;
            }
            set
            {
                ViewState["TMTotalRowCount"] = value;
            }
        }
        private int ClientTotalRowCount
        {
            get
            {
                if (ViewState["ClientTotalRowCount"] != null)
                {
                    return Convert.ToInt32(ViewState["ClientTotalRowCount"]);
                }
                else
                {
                    return -1;
                }
            }
            set
            {
                ViewState["ClientTotalRowCount"] = value;
            }
        }

        private int APITotalRowCount
        {
            get
            {
                if (ViewState["APITotalRowCount"] != null)
                    return Convert.ToInt32(ViewState["APITotalRowCount"]);
                else
                    return -1;
            }
            set
            {
                ViewState["APITotalRowCount"] = value;
            }
        }

        private int ClientIsAvailable
        {
            get
            {
                if (ViewState["ClientIsAvailable"] != null)
                    return Convert.ToInt32(ViewState["ClientIsAvailable"]);
                else
                    return -1;
            }
            set
            {
                ViewState["ClientIsAvailable"] = value;
            }
        }

        private int TMIsPrimary
        {
            get
            {
                if (ViewState["IsPrimary"] != null)
                    return Convert.ToInt32(ViewState["IsPrimary"]);
                else
                    return -1;
            }
            set
            {
                ViewState["IsPrimary"] = value;
            }
        }

        private int TMRecordsPerPage
        {
            get
            {
                if (ViewState["TMRecordsPerPage"] != null)
                    return Convert.ToInt32(ViewState["TMRecordsPerPage"]);
                else
                    return 20;
            }
            set
            {
                ViewState["TMRecordsPerPage"] = value;
            }
        }

        private int APIRecordsPerPage
		{
            get
			{
                if(ViewState["APIRecordsPerPage"] != null)
				{
                    return Convert.ToInt32(ViewState["APIRecordsPerPage"]);
				}
                else
				{
                    return 20;
				}
			}
			set
			{
                ViewState["APIRecordsPerPage"] = value;
            }
		}

        private int ClientRecordsPerPage
        {
            get
            {
                if (ViewState["ClientRecordsPerPage"] != null)
                    return Convert.ToInt32(ViewState["ClientRecordsPerPage"]);
                else
                    return 20;
            }
            set
            {
                ViewState["ClientRecordsPerPage"] = value;
            }
        }

        private int TMPageNumber
        {
            get
            {
                if (ViewState["TMPageNumber"] != null)
                    return Convert.ToInt32(ViewState["TMPageNumber"]);
                else
                    return 1;
            }
            set
            {
                ViewState["TMPageNumber"] = value;
            }
        }

        private int ClientPageNumber
        {
            get
            {
                if (ViewState["ClientPageNumber"] != null)
                    return Convert.ToInt32(ViewState["ClientPageNumber"]);
                else
                    return 1;
            }
            set
            {
                ViewState["ClientPageNumber"] = value;
            }
        }
        private int APIPageNumber
        {
            get
            {
                if (ViewState["APIPageNumber"] != null)
                    return Convert.ToInt32(ViewState["APIPageNumber"]);
                else
                    return 1;
            }
            set
            {
                ViewState["APIPageNumber"] = value;
            }
        }

        private bool ClientIsSortedAscending
        {
            get
            {
                if (ViewState["ClientIsSortedAscending"] != null)
                    return Convert.ToBoolean(ViewState["ClientIsSortedAscending"]);
                else
                    return true;
            }
            set
            {
                ViewState["ClientIsSortedAscending"] = value;
            }
        }

        private bool TMIsSortedAscending
        {
            get
            {
                if (ViewState["TMIsSortedAscending"] != null)
                    return Convert.ToBoolean(ViewState["TMIsSortedAscending"]);
                else
                    return true;
            }
            set
            {
                ViewState["TMIsSortedAscending"] = value;
            }
        }

        private bool APIIsSortedAscending
        {
            get
            {
                if (ViewState["APIIsSortedAscending"] != null)
                    return Convert.ToBoolean(ViewState["APIIsSortedAscending"]);
                else
                    return true;
            }
            set
            {
                ViewState["APIIsSortedAscending"] = value;
            }
        }

        private string ClientSortField
        {
            get
            {
                if (ViewState["ClientSortField"] != null)
                    return ViewState["ClientSortField"].ToString();
                else
                    return "LicenseDate";
            }
            set
            {
                ViewState["ClientSortField"] = value;
            }
        }

        private string TMSortField
        {
            get
            {
                if (ViewState["TMSortField"] != null)
                    return ViewState["TMSortField"].ToString();
                else
                    return "CreateDate";
            }
            set
            {
                ViewState["TMSortField"] = value;
            }
        }


        private string APISortField
        {
            get
            {
                if (ViewState["APISortField"] != null)
                    return ViewState["APISortField"].ToString();
                else
                    return "CreateDate";
            }
            set
            {
                ViewState["APISortField"] = value;
            }
        }

        public string CompanyIdentifier
        {
            get
            {
                if (ViewState["CompanyIdentifier"] != null)
                    return ViewState["CompanyIdentifier"].ToString();
                else
                    return "";
            }
            set
            {
                ViewState["CompanyIdentifier"] = value;
            }
        }
        #endregion Properties
        #region Paging
        protected void rdpClientPaging_Command(object sender, RadDataPagerCommandEventArgs e)
        {
            if (e.CommandName == RadDataPager.PageSizeChangeCommandName)
            {
                ClientRecordsPerPage = Convert.ToInt32(e.CommandArgument);
                ClientPageNumber = 1;
                BindClientRepeater();
            }
        }

        protected void rdpTMPaging_Command(object sender, RadDataPagerCommandEventArgs e)
        {
            if (e.CommandName == RadDataPager.PageSizeChangeCommandName)
            {
                TMRecordsPerPage = Convert.ToInt32(e.CommandArgument);
                TMPageNumber = 1;
                BindTMRepeater();
            }
        }

        protected void rdpAPIPaging_Command(object sender, RadDataPagerCommandEventArgs e)
		{
            try
            {
                if (e.CommandName == RadDataPager.PageSizeChangeCommandName)
                {
                    APIRecordsPerPage = Convert.ToInt32(e.CommandArgument);
                    APIPageNumber = 1;
                    BindAPIRepeater();
                }
            }
            catch(Exception ex)
			{
                base.HandleError(ex);
			}
        }

        protected void rdpClientPaging_PageIndexChanged(object sender, RadDataPagerPageIndexChangeEventArgs e)
        {
            ClientPageNumber = Convert.ToInt32(e.NewPageIndex + 1);
            BindClientRepeater();
        }
        protected void rdpClientPaging_TotalRowCountRequest(object sender, RadDataPagerTotalRowCountRequestEventArgs e)
        {
            e.TotalRowCount = ClientTotalRowCount;
        }
        protected void rdpTMPaging_PageIndexChanged(object sender, RadDataPagerPageIndexChangeEventArgs e)
        {
            TMPageNumber = Convert.ToInt32(e.NewPageIndex + 1);
            BindTMRepeater();
        }
        protected void rdpTMPaging_TotalRowCountRequest(object sender, RadDataPagerTotalRowCountRequestEventArgs e)
        {
            e.TotalRowCount = TMTotalRowCount;
        }

        protected void rdpAPIPaging_PageIndexChanged(object sender, RadDataPagerPageIndexChangeEventArgs e)
		{
            try
            {
                APIPageNumber = Convert.ToInt32(e.NewPageIndex + 1);
                BindAPIRepeater();
            }
            catch(Exception ex)
			{
                base.HandleError(ex);
			}
        }
        protected void rdpAPIPaging_TotalRowCountRequest(object sender, RadDataPagerTotalRowCountRequestEventArgs e)
		{
            e.TotalRowCount = APITotalRowCount;
        }

        #endregion Paging
        #region Private Formatting Methods
        private string GetFilterLabelText(int recordsPerPage, int currentPage, int filteredRecordCount, int recordCount)
        {
            string result = "";

            int firstRecord = (recordsPerPage * (currentPage-1)) + 1;
            int lastRecord = currentPage * recordsPerPage;
            if (lastRecord > filteredRecordCount) { lastRecord = filteredRecordCount; }

            string filteredString = "";
            if (filteredRecordCount != recordCount) { filteredString = string.Format("(filtered)({0} Total)", recordCount); }

            result = string.Format("Showing records {0}-{1} of {2} records {3}", filteredRecordCount > 0 ? firstRecord : 0, lastRecord, filteredRecordCount, filteredString);

            return result;
        }
        #endregion Private Formatting Methods
        #region Hiding Unavailable In-Line Commands
        protected void tmRadGrid_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //used to hide Reset/Remove buttons when specific criteria is met.     
            if (e.Item is GridDataItem)
            {
                GridDataItem dataItem = (GridDataItem)e.Item;
                if (dataItem["LicenseeType"].Text.Equals("API", StringComparison.OrdinalIgnoreCase) || dataItem["LicenseeType"].Text.Equals("Mobile", StringComparison.OrdinalIgnoreCase))
                {
                    dataItem["TMReset"].Controls[1].Visible = false;
                    dataItem["TMDelete"].Controls[1].Visible = false;
                }
                else
                {
                    dataItem["TMReset"].Controls[1].Visible = true;
                    dataItem["TMDelete"].Controls[1].Visible = true;
                }
            }
        }

        protected void clientRadGrid_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem dataItem = (GridDataItem)e.Item;
                if (dataItem["State"].Text.Equals("Registered", StringComparison.OrdinalIgnoreCase))
                {
                    dataItem["ClientReset"].Controls[1].Visible = true;
                }
                else
                {
                    dataItem["ClientReset"].Controls[1].Visible = false;
                }
            }
        }

        protected void apiRadGrid_ItemDataBound(object sender, GridItemEventArgs e)
		{
            if (e.Item is GridDataItem)
            {
                GridDataItem dataItem = (GridDataItem)e.Item;
                if (dataItem["LicenseeType"].Text.Equals("APIKey", StringComparison.OrdinalIgnoreCase))
                {
                    dataItem["APIReset"].Controls[1].Visible = false;
                    dataItem["APIDelete"].Controls[1].Visible = false;
                }
                else
                {
                    dataItem["APIReset"].Controls[1].Visible = true;
                    dataItem["APIDelete"].Controls[1].Visible = true;
                }
            }
        }
        #endregion Hiding Unavailable In-Line Commands
        #region In-Line Commands
        protected void tmRadGrid_RowCommand(object sender, GridCommandEventArgs e)
        {
            int licenseKeyId = -1;
            int.TryParse(e.CommandArgument.ToString(), out licenseKeyId);

            switch (e.CommandName)
            {
                case "ResetTM":
                    if (licenseKeyId != -1) { ResetTMLicenseKey(licenseKeyId); }
                    BindTMRepeater();
                    break;
                case "RemoveTM":
                    if (licenseKeyId != -1) { RemoveTMLicenseKey(licenseKeyId); }
                    BindTMRepeater();
                    break;
            }
        }

        protected void clientRadGrid_RowCommand(object sender, GridCommandEventArgs e)
        {
            int softwareLicenseKeyId = -1;
            int.TryParse(e.CommandArgument.ToString(), out softwareLicenseKeyId);

            switch (e.CommandName)
            {
                case "ResetClient":
                    if (softwareLicenseKeyId != -1) { ResetSoftwareLicenseKey(softwareLicenseKeyId); }
                    BindClientRepeater();
                    break;
                case "RemoveClient":
                    if (softwareLicenseKeyId != -1) { RemoveSoftwareLicenseKey(softwareLicenseKeyId); }
                    BindClientRepeater();
                    break;
            }
        }

        protected void apiRadGrid_RowCommand(object sender, GridCommandEventArgs e)
		{
            int softwareLicenseKeyId = -1;
            int.TryParse(e.CommandArgument.ToString(), out softwareLicenseKeyId);

            switch (e.CommandName)
            {
                case "ResetAPI":
                    if (softwareLicenseKeyId != -1)
                    { ResetAPILicenseKey(softwareLicenseKeyId); }
                    BindAPIRepeater();
                    break;
                case "RemoveAPI":
                    if (softwareLicenseKeyId != -1)
                    { RemoveAPILicenseKey(softwareLicenseKeyId); }
                    BindAPIRepeater();
                    break;
            }
        }

        #endregion In-Line Commands
        #region Issuing Commands
            #region Remove Commands
        private bool RemoveTMLicenseKey(int licenseKeyID)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriter writer = XmlTextWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
            writer.WriteStartElement("REMOVETMLICENSEKEY");
            writer.WriteAttributeString("licensekeyid", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(licenseKeyID.ToString()));
            writer.WriteEndElement();
            writer.Close();
            string message = sb.ToString();

            string commandResponse = NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(CompanyIdentifier, "LocationId", "ThemeId", "RemoveTMLicenseKey", message);

            return true;
        }

        private bool RemoveSoftwareLicenseKey(int licenseKeyID)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriter writer = XmlTextWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
            writer.WriteStartElement("REMOVESOFTWARELICENSEKEY");
            writer.WriteAttributeString("softwarelicensekeyid", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(licenseKeyID.ToString()));
            writer.WriteEndElement();
            writer.Close();
            string message = sb.ToString();

            string commandResponse = NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(CompanyIdentifier, "LocationId", "ThemeId", "RemoveSoftwareLicenseKey", message);

            return true;
        }

        private bool RemoveAPILicenseKey(int licenseKeyID)
		{
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriter writer = XmlTextWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
            writer.WriteStartElement("REMOVELICENSEKEY");
            writer.WriteAttributeString("licensekeyid", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(licenseKeyID.ToString()));
            writer.WriteEndElement();
            writer.Close();
            string message = sb.ToString();

            string commandResponse = NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(CompanyIdentifier, "LocationId", "ThemeId", "RemoveLicenseKey", message);

            return true;
        }

        #endregion Remove Commands
            #region Reset Commands
        private bool ResetTMLicenseKey(int licenseKeyID)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriter writer = XmlTextWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
            writer.WriteStartElement("RESETTMLICENSEKEY");
            writer.WriteAttributeString("licensekeyid", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(licenseKeyID.ToString()));
            writer.WriteAttributeString("useremail", NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUser().Email);
            writer.WriteEndElement();
            writer.Close();
            string message = sb.ToString();

            string commandResponse = NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(CompanyIdentifier, "LocationId", "ThemeId", "ResetTMLicenseKey", message);

            return true;
        } 

        private bool ResetSoftwareLicenseKey(int licenseKeyID)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriter writer = XmlTextWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
            writer.WriteStartElement("RESETSOFTWARELICENSEKEY");
            writer.WriteAttributeString("softwarelicensekeyid", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(licenseKeyID.ToString()));
            writer.WriteAttributeString("useremail", NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUser().Email);
            writer.WriteEndElement();
            writer.Close();
            string message = sb.ToString();

            string commandResponse = NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(CompanyIdentifier, "LocationId", "ThemeId", "ResetSoftwareLicenseKey", message);

            return true;
        }

        private bool ResetAPILicenseKey(int licenseKeyID)
		{
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriter writer = XmlTextWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
            writer.WriteStartElement("RESETLICENSEKEY");
            writer.WriteAttributeString("licensekeyid", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(licenseKeyID.ToString()));
            writer.WriteAttributeString("useremail", NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUser().Email);
            writer.WriteEndElement();
            writer.Close();
            string message = sb.ToString();

            string commandResponse = NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(CompanyIdentifier, "LocationId", "ThemeId", "ResetLicenseKey", message);

            return true;
		}

        #endregion Reset Commands
        #endregion Issuing Commands
        #region Sorting

        protected void tmRadGrid_OnSort(object source, GridSortCommandEventArgs e)
        {
            switch (e.NewSortOrder)
            {
                case GridSortOrder.Ascending:
                    TMIsSortedAscending = true;
                    break;
                case GridSortOrder.Descending:
                    TMIsSortedAscending = false;
                    break;
            }

            TMSortField = e.CommandArgument.ToString();
            
            BindTMRepeater();
        }

        protected void clientRadGrid_OnSort(object source, GridSortCommandEventArgs e)
        {
            switch (e.NewSortOrder)
            {
                case GridSortOrder.Ascending:
                    ClientIsSortedAscending = true;
                    break;
                case GridSortOrder.Descending:
                    ClientIsSortedAscending = false;
                    break;
            }

            ClientSortField = e.CommandArgument.ToString();
            
            BindClientRepeater();
        }

        protected void apiRadGrid_OnSort(object source, GridSortCommandEventArgs e)
		{
            switch (e.NewSortOrder)
            {
                case GridSortOrder.Ascending:
                    APIIsSortedAscending = true;
                    break;
                case GridSortOrder.Descending:
                    APIIsSortedAscending = false;
                    break;
            }

            APISortField = e.CommandArgument.ToString();

            BindAPIRepeater();
        }

        #endregion Sorting
        #region Filtering

        protected void ddClientFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            int clientIsAvailable = -99;
            int.TryParse(ddClientFilter.SelectedValue, out clientIsAvailable);
            if (clientIsAvailable != -99) { ClientIsAvailable = clientIsAvailable; } else { ClientIsAvailable = -1; };
            ClientPageNumber = 1;
            rdpClientPaging.PageSize = ClientRecordsPerPage;
            BindClientRepeater();
            rdpClientPaging.FireCommand(RadDataPager.PageSizeChangeCommandName, ClientRecordsPerPage.ToString());
        }

        protected void ddTMFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            int tmIsPrimary = -99;
            int.TryParse(ddTMFilter.SelectedValue, out tmIsPrimary);
            if (tmIsPrimary != -99) { TMIsPrimary = tmIsPrimary; } else { TMIsPrimary = -1; };
            TMPageNumber = 1;
            rdpTMPaging.PageSize = TMRecordsPerPage;
            BindTMRepeater();
            rdpTMPaging.FireCommand(RadDataPager.PageSizeChangeCommandName, TMRecordsPerPage.ToString());
        }

        protected void ddAPIFilter_SelectedIndexChanged(object sender, EventArgs e)
		{
            APIPageNumber = 1;
            rdpAPIPaging.PageSize = APIRecordsPerPage;
            BindAPIRepeater();
            rdpAPIPaging.FireCommand(RadDataPager.PageSizeChangeCommandName, APIRecordsPerPage.ToString());
        }
        #endregion Filtering

    }
}