using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.API.GuestAccountLocalVouchers;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Collections.Generic;
using Telerik.Web.UI;
using Telerik.Web.UI.Calendar;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway.Web.AccountManagement
{
	public partial class ViewVouchers : BasePage
	{
        private void GetVoucherData()
        {
            GuestAccountLocalVoucherRepo repo = new GuestAccountLocalVoucherRepo();
            grdVouchers.DataSource = repo.SearchForVouchers(CurrentCompany.CompanyIdentifier, 
                                                            txtAccountEmailSearch.Text, 
                                                            atpSearch.LocalTypeId, 
                                                            ddlVoucherStatus.SelectedIndex, 
                                                            ddlReasonCode.SelectedValue, 
                                                            (DateTime)txtStartDate.SelectedDate, 
                                                            (DateTime)txtEndDate.SelectedDate);
            Session["VoucherSearchResult"] = grdVouchers.DataSource;
        }

        private void InitializeBillingCodeDropDown()
        {
            ddlReasonCode.Items.Clear();
            ddlReasonCode.DataSource = new List<GuestAccountLocalTypeReasonCode>() { CreateAllCodesOption() };
            ddlReasonCode.DataBind();
        }

        public override bool ShowLocationChange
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
                bool loadDefaults = true;
                if (Session["VoucherSearchInfo"] != null)
                {
                    SearchInfo searchInfo = (SearchInfo)Session["VoucherSearchInfo"];
                    if (CurrentCompany.CompanyIdentifier == searchInfo.CompanyIdentifier)
                    {
                        txtAccountEmailSearch.Text = searchInfo.txtAccountEmailSearch;
                        atpSearch.LocalTypeId = searchInfo.LocalTypeId;
                        LoadReasonCodes();
                        ddlVoucherStatus.SelectedIndex = searchInfo.VoucherStatus;
                        ddlReasonCode.SelectedValue = searchInfo.ddlReasonCode;
                        txtStartDate.SelectedDate = searchInfo.StartDate;
                        txtEndDate.SelectedDate = searchInfo.EndDate;

                        loadDefaults = false;
                    }
                }

                if(loadDefaults)
                {
                    ddlVoucherStatus.SelectedIndex = 0;

                    txtStartDate.SelectedDate = DateTime.Today;
                    txtEndDate.SelectedDate = DateTime.Today.AddDays(1);

                    txtStartDate.Attributes.Add("readonly", "true");

                    Session["VoucherSearchResult"] = null;
                }
            }
            else
            {
                grdVouchers.DataSource = (System.Data.DataSet)Session["VoucherSearchResult"];
                grdVouchers.DataBind();
            }


        }       

        protected void BindVoucherData()
        {
            GetVoucherData();
            grdVouchers.DataBind();
        }

        public override void CompanyChanged()
        {
            base.CompanyChanged();
        }

        protected override Permissions RequiredPermissionForView
        {
            get { return Permissions.Accounts_Access; }
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {
        }

        protected void btnSearch_Click(object sender ,EventArgs e)
        {
            GetVoucherData();
            SaveSearchData();
            grdVouchers.DataBind();
        }

        private void SaveSearchData()
        {
            SearchInfo searchInfo = new SearchInfo();
            searchInfo.CompanyIdentifier = CurrentCompany.CompanyIdentifier;
            searchInfo.txtAccountEmailSearch = txtAccountEmailSearch.Text;
            searchInfo.LocalTypeId = atpSearch.LocalTypeId;
            searchInfo.VoucherStatus = ddlVoucherStatus.SelectedIndex;
            searchInfo.ddlReasonCode = ddlReasonCode.SelectedValue;
            searchInfo.StartDate = (DateTime)txtStartDate.SelectedDate;
            searchInfo.EndDate = (DateTime)txtEndDate.SelectedDate;

            Session["VoucherSearchInfo"] = searchInfo;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Response.Redirect("CreateVoucher.aspx");
        }
        
        protected void btnImport_Click(object sender, EventArgs e)
        {
            Response.Redirect("VouchersImport.aspx");
        }

        protected void grdVouchers_PageIndexChanged(object sender, Telerik.Web.UI.GridPageChangedEventArgs e)
        {

        }

        protected void grdVouchers_PageSizeChanged(object sender, Telerik.Web.UI.GridPageSizeChangedEventArgs e)
        {

        }

        protected void ValidateDates(object sender, SelectedDateChangedEventArgs e)
        {
            string errorText = string.Empty;
            lblError.Visible = false;
            btnSearch.Enabled = true;

            if (txtStartDate.SelectedDate > txtEndDate.SelectedDate)
            {
                errorText = "Please Make expiration date after start date.";
            }

            if (string.IsNullOrWhiteSpace(errorText))
            {
                var span = txtEndDate.SelectedDate - txtStartDate.SelectedDate;
                if(span.Value.TotalMinutes > 44640)
                {
                    errorText = "Date range cannot exceed 31 days";
                }
            }

            if (!string.IsNullOrWhiteSpace(errorText))
            {
                lblError.Text = errorText;
                lblError.Visible = true;
                btnSearch.Enabled = false;
            }


        }

        protected void atpSearch_OnSelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            LoadReasonCodes();
        }

        private void LoadReasonCodes()
        {
            if (atpSearch.LocalTypeId != null)
            {
                GuestAccountLocalType type = new GuestAccountLocalType();
                List<GuestAccountLocalTypeReasonCode> reasonCodes = new List<GuestAccountLocalTypeReasonCode>();
                reasonCodes.Add(CreateAllCodesOption());
                reasonCodes.AddRange(type.GetLocalTypeReasonCodes(CurrentCompany.CompanyIdentifier, (int)atpSearch.LocalTypeId));
                ddlReasonCode.DataSource = reasonCodes;
                ddlReasonCode.DataBind();
            }
            else
            {
                InitializeBillingCodeDropDown();
            }
        }

        private GuestAccountLocalTypeReasonCode CreateAllCodesOption()
        {
            var reasonCode = new GuestAccountLocalTypeReasonCode()
            {
                Code = "All Codes"
            };
            return reasonCode;
        }

        protected void atpSearch_IsLoaded(object sender, EventArgs e)
        {
            LoadReasonCodes();
        }

        private void PopulateRowControls(GridDataItem row)
        {
            if (row is GridDataItem)
            {
                GridDataItem dataItem = row as GridDataItem; 
                TableCell cellID = dataItem["Redeemd"]; 
                string show  = cellID.Text; 
                if(show == "0")
                {
                    Image lnkEnable = (Image)row["RedeemdImg"].FindControl("imgRedeem");
                    lnkEnable.Visible = false;
                }
            }

        }

        protected void grdVouchers_PreRender(object sender, EventArgs e)
        {
            foreach (GridColumn col in grdVouchers.MasterTableView.Columns)
            {
                if (col.UniqueName == "RedeemdImg")
                {
                    grdVouchers.MasterTableView.GetColumn("RedeemdImg").ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                }
            }
            foreach (GridDataItem row in grdVouchers.Items)
            {
                PopulateRowControls(row);
            }            
        }
    }

    public class SearchInfo
    {
        public string CompanyIdentifier { get; set; }
        public string txtAccountEmailSearch { get; set; }
        public int? LocalTypeId { get; set; }
        public int VoucherStatus { get; set; }
        public string ddlReasonCode { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}