using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Profile;
using System.Web.Management;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.Universe;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using Telerik.Web.UI;
using NEXTEP.Gateway.WebServices;
 
namespace NEXTEP.Gateway.Web.Universe
{
     public partial class Dashboard : BasePage
    {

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

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Universal_Dashboard_Access; }
        }


        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }
       

        private void Page_Load(object sender, EventArgs e)
        {
            try
            {
                bool refreshFromExport = false;

                if (Session["UniverseExportFile"] != null)
                {
                    string file = Session["UniverseExportFile"].ToString();
                    if (System.IO.File.Exists(file))
                    {
                        Session.Remove("UniverseExportFile");
                        Common.Utilities.HttpUtility.SendFileToClient(Response, "Universal-Dashboard-Export.txt", "text/plain", file);
                        refreshFromExport = true;
                    }
                }

                if (!Page.IsPostBack || refreshFromExport)
                {
                    Common.API.Users.SetLastModule(User.Identity.Name, "Universe");
                    Session.Remove("UniverseExportFile");
                    BindCompanyGrid();
                    BindFilterSelects();
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

        }  // Page_Load


        // Bind all of the Select Dropdowns in the Filter area to their data vales, which are retrieved all at once from the database
        private void BindFilterSelects()
        {
            DataSet selectData = new DataSet("SelectData");
            DataTable selectValues = UniverseData.GetSelectValues();

            DataTable selectTable = new DataTable();  // This DataTable will be reused for each dropdown
            selectTable.Columns.Add("TableName", typeof(String));
            selectTable.Columns.Add("ColumName", typeof(String));
            selectTable.Columns.Add("EntryType", typeof(String));
            selectTable.Columns.Add("ColumnValue", typeof(String));
            selectTable.Columns.Add("DisplayValue", typeof(String));

            List<Control> controls = GetSearchControls();
            foreach (Control control in controls)
            {
                if (control.GetType() == typeof(DropDownList))
                {
                    DropDownList ddl = (DropDownList)control;

                    if (! ddl.CssClass.Contains("singleOperator") && ! ddl.CssClass.Contains("trueFalseSelect"))
                    {
                        selectTable.Rows.Clear();
                        DataRow[] selectRows = selectValues.Select("ColumnName='" + control.ID + "'", "ColumnValue ASC");  // Get just the values for this dropdown
                        DataRow defaultRow = selectTable.NewRow();  // Default empty row
                        selectTable.Rows.Add(defaultRow);

                        foreach (DataRow row in selectRows)
                        {
                            selectTable.ImportRow(row);
                        }
                        ddl.DataSource = selectTable;
                        ddl.DataBind();
                    }
                }
                else if (control.GetType() == typeof(ListBox))
                {
                    ListBox lb = (ListBox)control;

                    selectTable.Rows.Clear();
                    DataRow[] selectRows = selectValues.Select("ColumnName='" + control.ID + "'", "ColumnValue ASC");  // Get just the values for this dropdown
                    DataRow defaultRow = selectTable.NewRow();  // Default empty row
                    selectTable.Rows.Add(defaultRow);

                    foreach (DataRow row in selectRows)
                    {
                        selectTable.ImportRow(row);
                    }
                    lb.DataSource = selectTable;
                    lb.DataBind();
                }
            }
        }  // BindFilterSelects


        private void BindCompanyGrid()
        {
            CompanyGrid.DataSource = GetCompanyData();
            CompanyGrid.DataBind();
            btnShowAll.Enabled = true;
            btnSearch.Enabled = true;
        }


        // Retrieve Universe Company data; when null is passed then all companies are returned
        private DataTable GetCompanyData(string companyId = null)
        {
            DataTable searchTable = null;
            if (ViewState["UniverseFilter"] != null)
            {
                searchTable = (DataTable)ViewState["UniverseFilter"];
            }

            UniverseData universeData = new UniverseData();
            DataTable table = universeData.GetCompanyData(companyId, searchTable);
            return table;
        }

 
         // Retrieve Universe Location data; when null locationId is passed then all locations are returned for the companyId
        private DataTable GetLocationData(string companyId = null, string locationId = null)
        {
            DataTable searchTable = null;
            if (ViewState["UniverseFilter"] != null)
            {
                searchTable = (DataTable)ViewState["UniverseFilter"];
            }

            UniverseData universeData = new UniverseData();
            DataTable table = universeData.GetLocationData(companyId, locationId, searchTable);
            return table;
        }


        // Retrieve Universe Device data; when null is passed for deviceId then all devices are returned for the locationId
        private DataTable GetDeviceData(string locationId, string deviceId = null)
        {
            DataTable searchTable = null;
            if (ViewState["UniverseFilter"] != null)
            {
                searchTable = (DataTable)ViewState["UniverseFilter"];
            }

            UniverseData universeData = new UniverseData();
            DataTable table = universeData.GetDeviceData(locationId, deviceId, searchTable);
            return table;
        }



        // Fired when user expands a Company to see its Locations; also fired on page load for current CompanyId
        protected void RadGridCompany_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.ExpandCollapseCommandName && e.Item is GridDataItem)
            {
                GridDataItem gdi = (GridDataItem)e.Item;

                bool wasExpanded = gdi.Expanded;
                gdi.ChildItem.FindControl("CompanyPanel").Visible = !wasExpanded;

                // If it's expanding, populate the Location grid for this Company
                RadGrid locationGrid = (RadGrid)gdi.ChildItem.FindControl("LocationGrid");
                if (locationGrid != null && locationGrid.DataSource == null && !wasExpanded)
                {
                    TableCell companyColumn = gdi["CompanyId"];
                    string companyId = companyColumn.Text;

                    locationGrid.MasterTableView.DataSource = GetLocationData(companyId);
                    locationGrid.MasterTableView.DataBind();
                }
            }

            btnShowAll.Enabled = true;
            btnSearch.Enabled = true;
        }  // RadGridCompany_ItemCommand


        protected void LocationGrid_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.ExpandCollapseCommandName && e.Item is GridDataItem)
            {
                GridDataItem gdi = (GridDataItem)e.Item;

                bool wasExpanded = gdi.Expanded;
                gdi.ChildItem.FindControl("LocationPanel").Visible = !wasExpanded;

                // If it's expanding, populate the Client grid for this Location
                RadGrid clientGrid = (RadGrid)gdi.ChildItem.FindControl("ClientGrid");
                if (clientGrid != null && ! wasExpanded && String.IsNullOrEmpty(clientGrid.DataSourceID))
                {
                    TableCell locationColumn = gdi["LocationId"];
                    string locationId = locationColumn.Text;

                    clientGrid.MasterTableView.DataSource = GetDeviceData(locationId);
                    clientGrid.MasterTableView.DataBind();
                    
                    // Bind details display area (above Client Device list)
                    FormView locationView = (FormView)gdi.ChildItem.FindControl("FormViewLocation");
                    if (locationView != null)
                    {
                        locationView.DataSource = GetLocationData(null, locationId);
                        locationView.DataBind();
                    }
                }
            }
            btnShowAll.Enabled = true;
            btnSearch.Enabled = true;
        }  // LocationGrid_ItemCommand


        protected void ClientGrid_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.ExpandCollapseCommandName && e.Item is GridDataItem)
            {
                GridDataItem gdi = (GridDataItem)e.Item;

                bool wasExpanded = gdi.Expanded;
                gdi.ChildItem.FindControl("ClientPanel").Visible = !wasExpanded;

                // If it's expanding for the first time, populate the client device details
                if (! wasExpanded)
                {
                    FormView deviceView = (FormView)gdi.ChildItem.FindControl("FormViewDevice");
                    if (deviceView != null && String.IsNullOrEmpty(deviceView.DataSourceID))
                    {
                        string locationId = gdi["LocationId"].Text;
                        string deviceId =   gdi["DeviceId"].Text;
                        
                        deviceView.DataSource = GetDeviceData(locationId, deviceId);
                        deviceView.DataBind();
                    }
                }
            }
            btnShowAll.Enabled = true;
            btnSearch.Enabled = true;
        }  // ClientGrid_ItemCommand


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            ProcessFilter();
        }


        protected void ProcessFilter()
        {
            DataTable searchTable = UniverseData.ColumnValueParameterTable();
            Dictionary<string, string> compareTables = new Dictionary<string, string>();
            Dictionary<string, string> compareValues = new Dictionary<string, string>();
            Dictionary<string, string> compareOperators = new Dictionary<string, string>();
            SearchFilter.Text = "";

            List<Control> controls = GetSearchControls();
            foreach (Control control in controls)
            {
                if (control.GetType() == typeof(DropDownList))
                {
                    DropDownList ddl = (DropDownList)control;

                    if (ddl.SelectedItem != null && !String.IsNullOrEmpty(ddl.SelectedItem.Text))
                    {
                        // The dropdowns are either an operator or value
                        if (ddl.CssClass.Contains("singleOperator"))
                        {
                            compareOperators.Add(ddl.ID, ddl.SelectedItem.Text);
                        }
                        else
                        {
                            if (ddl.ID.StartsWith("CustomSearch"))
                            {
                                DataRow searchRow = searchTable.NewRow();
                                searchRow["TableAlias"] = ddl.Parent.ID;
                                searchRow["ColumnName"] = ddl.ID;
                                searchRow["ColumnValue"] = ddl.SelectedItem.Value;
                                searchRow["ColumnType"] = ddl.SelectedItem.Value;
                                searchRow["ColumnOperator"] = "";
                                searchTable.Rows.Add(searchRow);
                            }
                            else
                            {
                                DataRow searchRow = searchTable.NewRow();
                                searchRow["TableAlias"] = ddl.Parent.ID;
                                searchRow["ColumnName"] = (ddl.ID.StartsWith("Company") && ddl.ID != "CompanyIdentifier" ? ddl.ID.Substring(7, ddl.ID.Length - 7) : ddl.ID);
                                searchRow["ColumnValue"] = ddl.SelectedItem.Value;
                                searchRow["ColumnType"] = "Select";
                                searchRow["ColumnOperator"] = "=";
                                searchTable.Rows.Add(searchRow);
                            }
                        }
                    }
                }
                else if (control.GetType() == typeof(TextBox))
                {
                    TextBox tb = (TextBox)control;
                    string value = "";
                    DateTime dt;
                    if (tb.ID.Contains("Date") || tb.ID.Contains("Time"))
                    {
                        if (DateTime.TryParse(tb.Text, out dt))
                        {
                            value = dt.ToString("yyyy-MM-dd");
                        }
                    }
                    else
                    {
                        value = tb.Text;
                    }
                    if (! String.IsNullOrEmpty(value))
                    {
                        compareTables.Add(tb.ID, tb.Parent.ID);
                        compareValues.Add(tb.ID, value);
                    }
                }
                else if (control.GetType() == typeof(ListBox))
                {
                    string value = "";
                    ListBox lb = (ListBox)control;
                    int[] selected = lb.GetSelectedIndices();
                    foreach (int selectedIndex in selected)
                    {
                        if (! String.IsNullOrEmpty(lb.Items[selectedIndex].Value))
                        {
                            value += lb.Items[selectedIndex].Value + "','";
                        }
                    }
                    if (! String.IsNullOrEmpty(value))
                    {
                        value = "'" + value.Substring(0, value.Length - 2);
                        compareOperators.Add(lb.ID + "Op", "IN");
                        compareTables.Add(lb.ID, lb.Parent.ID);
                        compareValues.Add(lb.ID, value);
                    }
                }
                else
                {
                    //Logger.Publish(Log.LogLevel.Informational, "btnSearch_Click: " + control.ID + " type [" + control.GetType().ToString() + "]");
                }
            }  // foreach of FilterControls

            foreach (KeyValuePair<string, string> compareValue in compareValues)
            {
                string operatorKey = compareValue.Key + "Op";
                DataRow searchRow = searchTable.NewRow();
                searchRow["TableAlias"] = compareTables[compareValue.Key];
                searchRow["ColumnName"] = (compareValue.Key.StartsWith("Company") && compareValue.Key != "CompanyIdentifier" ? compareValue.Key.Substring(7, compareValue.Key.Length - 7) : compareValue.Key);
                searchRow["ColumnValue"] = compareValue.Value;
                searchRow["ColumnType"] = (compareValue.Key.Contains("Date") || compareValue.Key.Contains("Time") ? "Date" : (compareValue.Key.Contains("Number") ? "Number" : "Text"));

                if (compareOperators.ContainsKey(operatorKey))
                {
                    searchRow["ColumnOperator"] = compareOperators[operatorKey];
                }
                else
                {
                    if (compareValue.Key.Contains("Date") || compareValue.Key.Contains("Time") || compareValue.Key.Contains("Number"))
                    {
                        searchRow["ColumnOperator"] = "=";
                    }
                    else
                    {
                        searchRow["ColumnOperator"] = "LIKE";
                    }
                }
                searchTable.Rows.Add(searchRow);
            }

            ViewState.Remove("UniverseFilter");
            if (searchTable.Rows.Count > 0)
            {
                foreach (DataRow row in searchTable.Rows)
                {
                    if (row["ColumnName"].ToString().StartsWith("CustomSearch"))
                    {
                        SearchFilter.Text += (row["ColumnName"].ToString().Substring(12, row["ColumnName"].ToString().Length - 12) + ": '" + row["ColumnValue"].ToString() + "'; ");
                    }
                    else
                    {
                        string quote = (row["ColumnType"].ToString() == "Text" || row["ColumnType"].ToString() == "Select" ? "'" : "");
                        SearchFilter.Text += (row["ColumnName"].ToString() + " " + row["ColumnOperator"].ToString() + " " + quote + row["ColumnValue"].ToString() + quote + "; ");
                    }
                }
                if (SearchFilter.Text.Length > 2)
                {
                    SearchFilter.Text = SearchFilter.Text.Substring(0, SearchFilter.Text.Length - 2);
                }
                ViewState.Add("UniverseFilter", searchTable);
            }
            else
            {
                SearchFilter.Text = "Show All";
            }
            BindCompanyGrid();

        }  // ProcessFilter


        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            List<Control> controls = GetSearchControls();
            foreach (Control control in controls)
            {
                if (control.GetType() == typeof(DropDownList))
                {
                    DropDownList ddl = (DropDownList)control;
                    ddl.ClearSelection();
                }
                else if (control.GetType() == typeof(TextBox))
                {
                    TextBox tb = (TextBox)control;
                    tb.Text = "";
                }
                else if (control.GetType() == typeof(ListBox))
                {
                    ListBox lb = (ListBox)control;
                    lb.ClearSelection();
                }
            }  // foreach of FilterControls

            SearchFilter.Text = "Show All";
            ViewState.Remove("UniverseFilter");
            BindCompanyGrid();

        }  // btnShowAll_Click
        

        protected List<Control> GetSearchControls()
        {
            List<Control> controls = new List<Control>();
            foreach (Control control in FilterControls.Controls)
            {
                foreach (Control childControl in control.Controls)
                {
                    if (childControl.GetType() != typeof(LiteralControl))
                    {
                        controls.Add(childControl);
                    }
                }
            }
            return controls;
        }  // GetSearchControls


        // Save Search - not implemented
        protected void btnSave_Click(object sender, EventArgs e)
        {
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (! String.IsNullOrEmpty(exportType.Value))
            {
                ProcessExport(exportType.Value);
            }
        }

        protected void ProcessExport(string exportType)
        {
            ProcessFilter();
            string reportName = "Universal Dashboard Export_" + exportType;

            Reports report = new Reports(null, reportName);
            ReportSettings settings = new ReportSettings(report);
            settings.ReportName = reportName;
            settings.CompanyIdentifier = "NEX";
            //settings.ReportFileName = "Universal-Dashboard-Export.txt";

            string tempFilePath = Common.Process.TempFileCleanUp.GetProcess().CreateTempFileForSession(Session.SessionID, "export.tmp");
            settings.TempFileName = tempFilePath;

            Common.API.ReportClasses.Export.ExportReport exportReport = new Common.API.ReportClasses.Export.ExportReport();
            exportReport.Settings = settings;

            string connectionString = settings.GetConnectionString();
            SqlConnection sqlConn = new SqlConnection(connectionString);

            DataTable searchTable = null;
            if (ViewState["UniverseFilter"] != null)
            {
                searchTable = (DataTable)ViewState["UniverseFilter"];
            }

            bool company = false;
            bool location = false;
            bool device = false;
            if (exportType == "Company" || exportType == "CL" || exportType == "CLD")
            {
                company = true;
            }
            if (exportType == "Location" || exportType == "CL" || exportType == "LD" || exportType == "CLD")
            {
                location = true;
            }
            if (exportType == "Device" || exportType == "LD" || exportType == "CLD")
            {
                device = true;
            }

            UniverseData universeData = new UniverseData();
            DataTable exportTable = universeData.GetExportData(searchTable, company, location, device);
            if (exportTable != null)
            {
                exportTable.DataSet.Tables.Remove(exportTable);  // need to remove it from the dataset that it was put into by the sql helper
                DataSet exportData = new DataSet();
                exportData.Tables.Add(exportTable);

                Common.API.ReportClasses.Export.ExportResults exportResults = (Common.API.ReportClasses.Export.ExportResults)exportReport.Init(exportData);
                exportReport.Dispose();
           
                Session.Add("UniverseExportFile", tempFilePath);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "UniverseExport", "__doPostBack();", true);
            }
            
            //Page.Response.ClearHeaders();
            //Page.Response.ClearContent();
        }  // btnExport_Click

    }  // Dashboard
}
