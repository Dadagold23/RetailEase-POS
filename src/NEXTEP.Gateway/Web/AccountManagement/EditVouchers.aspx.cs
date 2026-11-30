using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace NEXTEP.Gateway.Web.AccountManagement
{
    public partial class EditVouchers : BasePage
    {
        private static readonly string VOUCHER_ADDED = "Voucher Added";
        public class Voucher
        {
            public string VoucherAccountType { get; set; }
            public int LocalTypeId { get; set; }
            public int GuestAccountLocalId { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string AccountNumber { get; set; }
            public decimal Value { get; set; }
            public string ReasonCode { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime ExpirationDate { get; set; }
            public TimeSpan? ValidFromTime { get; set; }
            public TimeSpan? ValidToTime { get; set; }
            public string Usage { get; set; }
            public string Notes { get; set; }
            public int Status { get; set; }
            public bool IsForAnonymousGuest { get; set; }
            public decimal CurrentValue { get; set; }
            public string EmailSubject { get; set; }
            public string EmailBody { get; set; }

            public Voucher() { }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["PreviousPage"] = Request.UrlReferrer;
            }
            int voucherId = int.TryParse(Request["id"], out voucherId) ? voucherId : -1;
            Voucher voucherForEdit = GetVoucherForEdit(voucherId);            
            BindvoucherDataToControls(voucherForEdit);

            DataTable dt = GetEditHistory(voucherId);
            grdVouchers.DataSource = dt;

            RenderButtonControls(voucherForEdit, dt);
        }

        private void RenderButtonControls(Voucher voucherForEdit, DataTable historyData)
        {
            string currentActivityType = string.Empty;
            if ((voucherForEdit.CurrentValue != voucherForEdit.Value && voucherForEdit.Usage == "Single") || (voucherForEdit.CurrentValue <= 0.00m && voucherForEdit.Usage == "Multi"))
            {
                DeactivateButton.Visible = false;
            }
            else
            {
                DeactivateButton.Visible = voucherForEdit.Status == (int)VoucherStatus.Active ? true : false;
            }
            //Check activity type is "Voucher Added"
            currentActivityType = (from row in historyData.AsEnumerable()
                                   orderby row.Field<DateTime>("InsertDate") descending
                                   select row.Field<string>("ActivityType")
                                    ).FirstOrDefault();

            ResendEmailButton.Visible = currentActivityType == VOUCHER_ADDED || voucherForEdit.IsForAnonymousGuest;
        }

        private void BindvoucherDataToControls(Voucher voucherForEdit)
        {
            VoucherAccountType.Text = voucherForEdit.VoucherAccountType;
            Name.Text = voucherForEdit.Name;
            Email.Text = voucherForEdit.Email;
            AccountNumber.Text = voucherForEdit.AccountNumber;
            Value.Text = $"{voucherForEdit.Value:C}";
            CurrentValue.Text = $"{voucherForEdit.CurrentValue:C}";
            ReasonCode.Text = voucherForEdit.ReasonCode;
            StartDate.Text = $"{voucherForEdit.StartDate}";
            ExpirationDate.Text = $"{voucherForEdit.ExpirationDate}";
            if (voucherForEdit.ValidFromTime != null
                && voucherForEdit.ValidToTime != null)
            {
                divValidTime.Visible = true;
                ValidTime.Text = $"{ DateTime.Today.Add((TimeSpan)voucherForEdit.ValidFromTime).ToString("h:mm tt") } to { DateTime.Today.Add((TimeSpan)voucherForEdit.ValidToTime).ToString("h:mm tt") }";
            }
            else
            {
                divValidTime.Visible = false;
            }
            Usage.Text = voucherForEdit.Usage;
            Notes.Text = voucherForEdit.Notes;
            Status.Text = Enum.GetName(typeof(VoucherStatus), voucherForEdit.Status);
            ViewState["EditVoucherLocalTypeId"] = voucherForEdit.LocalTypeId;
            ViewState["EditVoucherGuestAccountLocalId"] = voucherForEdit.GuestAccountLocalId;
        }

        private Voucher GetVoucherForEdit(int voucherId)
        {
            List<Voucher> v = new List<Voucher>();
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = GuestAccount.GuestAccountController.GetDBConnection(CurrentCompany.CompanyIdentifier))
                using (SqlCommand command = new SqlCommand("GetGuestAccountLocalVouchers_Edit", conn))
                using (SqlDataAdapter da = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@VoucherId", voucherId);
                    command.CommandType = CommandType.StoredProcedure;
                    da.Fill(dt);
                }

                v = (from row in dt.AsEnumerable()
                     select new Voucher
                     {
                         VoucherAccountType = row.Field<string>("VoucherAccountType"),
                         LocalTypeId = row.Field<int>("LocalTypeId"),
                         GuestAccountLocalId = row.Field<int>("GuestAccountLocalId"),
                         Name = row.Field<string>("Name"),
                         Email = row.Field<string>("Email"),
                         AccountNumber = row.Field<string>("AccountNumber"),
                         Value = row.Field<decimal>("Value"),
                         ReasonCode = row.Field<string>("ReasonCode"),
                         StartDate = row.Field<DateTime>("StartDate"),
                         ExpirationDate = row.Field<DateTime>("ExpirationDate"),
                         ValidFromTime = row.Field<TimeSpan?>("ValidFromTime"),
                         ValidToTime = row.Field<TimeSpan?>("ValidToTime"),
                         Usage = row.Field<string>("Usage"),
                         Notes = row.Field<string>("Notes"),
                         Status = row.Field<int>("Status"),
                         IsForAnonymousGuest = row.Field<bool?>("IsForAnonymousGuest") == null ? false : row.Field<bool>("IsForAnonymousGuest"),
                         CurrentValue = row.Field<decimal>("CurrentValue"),
                         EmailSubject = row.Field<string>("EmailSubject"),
                         EmailBody = row.Field<string>("EmailBody")
                     }).ToList();
            }
            catch (Exception ex)
            {
                LogException(ex);
            }
            return v.First<Voucher>();
        }

        private DataTable GetEditHistory(int voucherId)
        {
            List<Voucher> v = new List<Voucher>();
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = GuestAccount.GuestAccountController.GetDBConnection(CurrentCompany.CompanyIdentifier))
                using (SqlCommand command = new SqlCommand("GuestAccountLocalVouchers_GetEditHistory", conn))
                using (SqlDataAdapter da = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@VoucherId", voucherId);
                    command.CommandType = CommandType.StoredProcedure;
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                LogException(ex);
            }
            return dt;
        }

        public void BackButton_OnClick(object sender, EventArgs e)
        {
            var prevPage = ViewState["PreviousPage"] != null ? ViewState["PreviousPage"].ToString() : "~/Menu.aspx";
            if (ViewState["PreviousPage"] != null && !ViewState["PreviousPage"].ToString().Contains("EditVouchers"))
            {
                Response.Redirect(ViewState["PreviousPage"].ToString());
            }
            else
            {
                Response.Redirect("~/Web/AccountManagement/ViewVouchers.aspx");
            }
        }

        public void DeactivateButton_Click(object sender, EventArgs e)
        {
            int voucherId = int.TryParse(Request["id"], out voucherId) ? voucherId : -1;            
            GuestAccountLocalVoucher.DeactivateGuestAccountLocalVoucher(voucherId, CurrentCompany.CompanyIdentifier);

            GuestAccountLocalVoucher voucher = new GuestAccountLocalVoucher
            {
                VoucherId = voucherId,
                LocalTypeId = Convert.ToInt32(ViewState["EditVoucherLocalTypeId"]),
                Status = VoucherStatus.Expired
            };
            GuestAccountLocalVoucher.PublishVoucher(voucher, CurrentCompany.CompanyIdentifier);
            GuestAccountLocalActivity.AddActivity(CurrentCompany.CompanyIdentifier, Convert.ToInt32(ViewState["EditVoucherGuestAccountLocalId"]), GuestAccountLocalActivityType.VoucherDeactivated, null, string.Empty, ActivitySourceType.UserInterface, null, null, null, false, null, voucherId);
            Response.Redirect("ViewVouchers.aspx");
        }

        public void ResendEmailButton_Click(object sender, EventArgs e)
        {
            int voucherId = int.TryParse(Request["id"], out voucherId) ? voucherId : -1;
            Voucher v = GetVoucherForEdit(voucherId);

            GuestAccountLocalVoucher voucher = new GuestAccountLocalVoucher
            {
                StartDate = v.StartDate,
                ExpirationDate = v.ExpirationDate,
                ValidFromTime = v.ValidFromTime,
                ValidToTime = v.ValidToTime,
                EmailSubject = v.EmailSubject,
                EmailBody = v.EmailBody
            };

            GuestAccountLocalVoucher.SendBarcodeAsEmail(v.AccountNumber, v.Email, voucher);
        }

        protected override Permissions RequiredPermissionForView
        {
            get { return Permissions.Accounts_Access; }
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {
        }

        public override bool ShowLocationChange
        {
            get
            {
                return false;
            }
        }

        private void LogException(Exception ex)
        {
            Log.Logger.Publish(Log.LogLevel.Informational, $"Exception type: {ex.GetType().Name}; Message: {ex.Message}; Stack Trace: {ex.StackTrace}");
        }
    }
}