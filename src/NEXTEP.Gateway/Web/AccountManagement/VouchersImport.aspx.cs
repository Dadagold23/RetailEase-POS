using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Import;
using NEXTEP.Import.Exceptions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI;

namespace NEXTEP.Gateway.Web.AccountManagement
{
    public partial class VouchersImport : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_VoucherEmailSettings) == Common.Enumerations.PermissionRights.Full)
                {
                    divEmailDetails.Visible = true;
                    txtEmailSubject.Text = GuestAccountLocalVoucher.DEFAULT_EMAIL_SUBJECT;
                    txtEmailBody.Text = GuestAccountLocalVoucher.DEFAULT_EMAIL_BODY;
                }
                else
                {
                    divEmailDetails.Visible = false;
                }
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Accounts_ViewVouchers; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {

        }
        protected void btnPreviewEmail_Click(object sender, EventArgs e)
        {
            GuestAccountLocalVoucher voucher = new GuestAccountLocalVoucher
            {
                StartDate = DateTime.Today,
                ExpirationDate = DateTime.Today.AddDays(1).AddSeconds(-1),
                Value = 10.00m,
                Type = (VoucherType)1,
                ReasonCodeId = 0,
                LocalTypeId = 0,
                Status = VoucherStatus.Active,
                Notes = string.Empty
            };

            voucher.ValidFromTime = DateTime.Today.TimeOfDay;
            voucher.ValidToTime = DateTime.Today.AddDays(1).AddSeconds(-1).TimeOfDay;

            if (divEmailDetails.Visible)
            {
                // Only add the custom email info if it's been changed, null will prevent the default from being saved
                if (!string.IsNullOrWhiteSpace(txtEmailSubject.Text)
                    && txtEmailSubject.Text != GuestAccountLocalVoucher.DEFAULT_EMAIL_SUBJECT)
                {
                    voucher.EmailSubject = txtEmailSubject.Text;
                }

                if (!string.IsNullOrWhiteSpace(txtEmailBody.Text)
                    && txtEmailBody.Text != GuestAccountLocalVoucher.DEFAULT_EMAIL_BODY)
                {
                    voucher.EmailBody = txtEmailBody.Text;
                }
            }

            GuestAccountLocalVoucher.SendBarcodeAsEmail("ImportSampleEmail" , Users.GetCurrentLoggedInUser().Email ?? Users.GetCurrentLoggedInUser().UserName, voucher);
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            if (IsReadOnly) return;
            if (!Page.IsValid) return;

            lblImportProgress.Text = string.Empty;
            lblImportErrors.Text = string.Empty;
            blImportErrors.Items.Clear();

            try
            {
                string formatName = ddlFormat.SelectedValue.ToString();

                if (fileUpload.HasFile)
                {
                    string fileName = fileUpload.FileName;
                    Common.API.Logger.Publish(Log.LogLevel.Informational, "importing vouchers from file: " + fileName);
                    GuestAccountLocalType guestAccountLocalType = atpType.GetAccountType();

                    string tempFileName = Common.Utilities.WebFilePathUtility.GetTempFileName(Session.SessionID, fileName, false);
                    fileUpload.SaveAs(tempFileName);
                    SourceFileType sourceFileType = SourceFileType.CSV;
                    char delimiterToPass = ',';

                    switch (ddlFormat.SelectedValue)
                    {
                        case "0":
                            sourceFileType = SourceFileType.CSV;
                            delimiterToPass = ',';
                            break;
                        case "1":
                            sourceFileType = SourceFileType.Tab;
                            delimiterToPass = '\t';
                            break;
                    }

                    string emailSubject = string.Empty;
                    string emailBody = string.Empty;
                    if (divEmailDetails.Visible)
                    {
                        // Only add the custom email info if it's been changed, null will prevent the default from being saved
                        if (!string.IsNullOrWhiteSpace(txtEmailSubject.Text)
                            && txtEmailSubject.Text != GuestAccountLocalVoucher.DEFAULT_EMAIL_SUBJECT)
                        {
                            emailSubject = txtEmailSubject.Text;
                        }

                        if (!string.IsNullOrWhiteSpace(txtEmailBody.Text)
                            && txtEmailBody.Text != GuestAccountLocalVoucher.DEFAULT_EMAIL_BODY)
                        {
                            emailBody = txtEmailBody.Text;
                        }
                    }

                    GuestAccountLocalVoucherImportResult importResult = GuestAccountLocalVoucher.ProcessImport(tempFileName, CurrentCompany.CompanyIdentifier, CurrentLocation.LocationId, atpType.LocalTypeId ?? 0, sourceFileType, Path.Combine(Server.MapPath("~"), "voucher-fields.xml"), guestAccountLocalType, CurrentUser, delimiterToPass, chkEmailOnCreation.Checked, chkEmailMe.Checked, emailSubject, emailBody);
                    foreach (KeyValuePair<int, string> kvp in importResult.ImportErrors)
                    {
                        LogImportError(kvp.Value, kvp.Key);
                    }

                    foreach (string error in importResult.NotificationErrors)
                    {
                        AddNotificationError(error);
                    }

                    lblImportProgress.Text = string.Format("Import complete. {0} vouchers have been imported.", importResult.SuccessCount);

                    pnlResults.Visible = true;
                    pnlImport.Visible = false;
                }
            }
            catch (ValidationException ex)
            {
                //show errors
                for (int i = 0; i < ex.Errors.Length; i++)
                {
                    blImportErrors.Items.Add(ex.Errors[i]);
                }

            }
            catch (System.Threading.ThreadAbortException)
            {
                //no biggie....
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);

                //show errors
                blImportErrors.Items.Add(ex.Message);

                if (ex.InnerException != null)
                {
                    blImportErrors.Items.Add(ex.InnerException.Message);
                }
            }

            if (blImportErrors.Items.Count > 0)
            {

                lblImportErrors.Text = "The following error(s) occurred:";
                pnlResults.Visible = true;
                pnlImport.Visible = false;
            }
        }

        private void LogImportError(string errorMsg, int line)
        {
            string msg = string.Format("Skipping import for row {0} - {1}", line, errorMsg);
            blImportErrors.Items.Add(msg);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewVouchers.aspx"); //go back...
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewVouchers.aspx"); //go back...
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            string csv = "AccountNumber,Email,VoucherStartDate,VoucherExpirationDate,VoucherType,Value,ReasonCode,ValidFromTime,ValidToTime,Notes";
            string sampleCsv = "nxt-sample1,Sample@Email.org,01/01/2100,01/05/2100,MultiUse,50.00,Visitor Pass,08:00,14:00,SampleRow";
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=VoucherImportTemplate.csv");
            Response.Charset = "";
            Response.ContentType = "application/text";
            Response.Output.WriteLine(csv);
            Response.Output.WriteLine(sampleCsv);
            Response.Flush();
            Response.End();
        }
    }
}