using NEXTEP.Gateway.Common.API.GuestAccountLocalVouchers;
using NEXTEP.Import;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public enum VoucherStatus
    {
        Active = 0,
        Inactive = 1,
        Expired = 2,
        Redeemed = 3
    }

    public enum VoucherType
    {
        Single = 0,
        Multi = 1
    }
    [Serializable]
    public class GuestAccountLocalVoucher
    {
        public const string DEFAULT_EMAIL_SUBJECT = "Meal Voucher";
        public const string DEFAULT_EMAIL_BODY = "Scan the barcode or enter the number to redeem your voucher.";

        private static readonly Object _getAnonAccountNumberLock = new object();

        public int VoucherId { get; set; }
        public int LocalTypeId { get; set; }
        public int GuestAccountLocalId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public TimeSpan? ValidFromTime { get; set; }
        public TimeSpan? ValidToTime { get; set; }
        public decimal Value { get; set; }
        public VoucherStatus Status { get; set; }
        public VoucherType Type { get; set; }
        public int ReasonCodeId { get; set; }
        public string Notes { get; set; }

        public string EmailSubject { get; set; }
        public string EmailBody { get; set; }

        public static List<GuestAccountLocalVoucher> CreateVouchers(string companyIdentifier, GuestAccountLocalVoucher voucher, DataTable accounts, string accountPrefix, bool emailOnCreate, bool emailMe, bool publishNewAccounts, int source)
        {
            List<GuestAccountLocalVoucher> vouchers = new List<GuestAccountLocalVoucher>();
            List<string> trackedAccoutNumbers = new List<string>();
            foreach (DataRow account in accounts.Rows)
            {
                try
                {
                    string accountNumber = account["AccountNumber"].ToString();
                    voucher.GuestAccountLocalId = Convert.ToInt32(account["GuestAccountLocalId"]);

                    if (accountNumber == "[New]")
                    {
                        accountNumber = null;
                        Tuple<int, int, bool, string> accountIds = GuestAccount.CreateAccount(account["Email"].ToString(), account["FirstName"].ToString(), account["LastName"].ToString(), account["Phone"].ToString(), voucher.LocalTypeId, companyIdentifier, accountNumber);
                        voucher.GuestAccountLocalId = accountIds.Item2;
                        accountNumber = accountIds.Item4;
                        if (accountIds.Item3 && publishNewAccounts)
                        {
                            GuestAccount ga = GuestAccount.GetById(companyIdentifier, accountIds.Item1.ToString(), 0, false, true, true, null, null);
                            GuestAccountLocal.PublishAccount(ga, null, companyIdentifier);
                        }
                    }
                    else
                    {
                        GuestAccountLocal gal = GuestAccountLocal.GetById(companyIdentifier, voucher.GuestAccountLocalId);
                        GuestAccount ga = GuestAccount.GetById(companyIdentifier, gal.GuestAccountId.ToString(), 0, false, true, true, account["Email"].ToString(), null);
                        bool gaUpdated = false;

                        if (ga.FirstName != account["FirstName"].ToString())
                        {
                            gaUpdated = true;
                            ga.FirstName = account["FirstName"].ToString();
                        }

                        if (ga.LastName != account["LastName"].ToString())
                        {
                            gaUpdated = true;
                            ga.LastName = account["LastName"].ToString();
                        }

                        if (gaUpdated) { ga.Save(null, true); }
                    }

                    voucher.VoucherId = GuestAccountLocalVoucherRepo.SaveVoucherToDB(companyIdentifier, voucher, source);
                    vouchers.Add(voucher);

                    Logger.Publish(Log.LogLevel.Informational, $"Voucher Added - Account Number: {accountNumber}");
                    if (emailOnCreate)
                    {
                        SendBarcodeAsEmail(accountNumber, account["Email"].ToString(), voucher);
                    }
                    if (emailMe)
                    {
                        SendBarcodeAsEmail(accountNumber, Users.GetCurrentLoggedInUser().Email ?? Users.GetCurrentLoggedInUser().UserName, voucher);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return vouchers;
        }

        public static void SendBarcodeAsEmail(string barcodeData, string toAddress, GuestAccountLocalVoucher voucher)
        {
            try
            {
             
                string[] elements = toAddress.Split(new[]
                                    { ';' }, System.StringSplitOptions.RemoveEmptyEntries);

                LinkedResource barcode = EncodeBarcodeAsResource(barcodeData);
                string emailSubject = string.IsNullOrEmpty(voucher.EmailSubject) ? DEFAULT_EMAIL_SUBJECT : voucher.EmailSubject;
                string emailBody = string.IsNullOrEmpty(voucher.EmailBody) ? DEFAULT_EMAIL_BODY : voucher.EmailBody;

                emailBody += $"<BR/>";
                emailBody += $"<img src='cid:{barcode.ContentId}' alt='Your Voucher Barcode'>";
                emailBody += $"<BR/>";
                emailBody += $"Account#: {barcodeData}";
                emailBody += $"<BR/>";
                emailBody += $"Valid: { voucher.StartDate.ToShortDateString() } to { voucher.ExpirationDate.ToShortDateString() }";

                // Append voucher validity info
                if (voucher.ValidFromTime != null && voucher.ValidToTime != null)
                {
                    emailBody += $"<BR/>";
                    emailBody += $"Between: { DateTime.Today.Add((TimeSpan)voucher.ValidFromTime).ToString("h:mm tt") } to { DateTime.Today.Add((TimeSpan)voucher.ValidToTime).ToString("h:mm tt") }";
                }
                foreach (string items in elements)
                {
                   
                    MailMessage message = new MailMessage(
                        Common.Utilities.Email.DefaultFromEmail,
                        items,
                        emailSubject,
                        emailBody
                    );
                    message.IsBodyHtml = true;

                    AlternateView alternativeView = AlternateView.CreateAlternateViewFromString(emailBody, null, MediaTypeNames.Text.Html);
                    alternativeView.LinkedResources.Add(barcode);
                    message.AlternateViews.Add(alternativeView);

                    SmtpClient sc = new SmtpClient();
                    sc.Send(message);
                    sc.Dispose();
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }

        public static void DeactivateGuestAccountLocalVoucher(int voucherId, string companyIdentifier)
        {
            try
            {
                using (SqlConnection conn = GuestAccount.GuestAccountController.GetDBConnection(companyIdentifier))
                using (SqlCommand command = new SqlCommand("GetGuestAccountLocalVouchers_Deactivate", conn))
                using (SqlDataAdapter da = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@VoucherId", voucherId);
                    command.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                LogException(ex);
            }
        }

        private static void LogException(Exception ex)
        {
            Log.Logger.Publish(Log.LogLevel.Informational, $"Exception type: {ex.GetType().Name}; Message: {ex.Message}; Stack Trace: {ex.StackTrace}");
        }

        private static string CreateBarcodeMessageHtml(string barcodeImageTag, string accountNumber)
        {
            string htmlMessage = $"<!DOCTYPE html><html><head><style>.content-container{{width: 500px; margin: auto; margin-top:55px;}}.header-content{{font-weight: 600;}}</style></head><body><div class=\"content-container\"><div class=\"header-container\"><span class=\"header-content\">Scan this barcode to redeem your meal voucher.</span><br/><span>Account#: {accountNumber}</span></div><br/><br/><br/><div class=\"barcode-container\">{barcodeImageTag}</div></div></body></html>";

            return htmlMessage;
        }

        private static LinkedResource EncodeBarcodeAsResource(string barcodeValue)
        {
            barcodeValue = $"*{barcodeValue}*";
            LinkedResource barcode;
            Bitmap b = new Bitmap(1, 1);
            Graphics g = Graphics.FromImage(b);
            Font font = new Font("C39_80HB", 80);

            int width = (int)g.MeasureString(barcodeValue, font).Width;
            int height = (int)g.MeasureString(barcodeValue, font).Height;

            b = new Bitmap(width, height);
            g = Graphics.FromImage(b);

            g.Clear(Color.White);
            g.DrawString(barcodeValue, font, Brushes.Black, new PointF(2, 2));

            MemoryStream ms = new MemoryStream();
            b.Save(ms, ImageFormat.Png);
            ms.Position = 0; // Required to reset position for reusing
            barcode = new LinkedResource(ms, MediaTypeNames.Image.Jpeg);
            barcode.ContentId = "Barcode";

            return barcode;
        }

        private static string EncodeBarcodeAsImgTag(string barcodeValue)
        {
            barcodeValue = $"*{barcodeValue}*";
            string barcodeBase64 = string.Empty;
            Bitmap b = new Bitmap(1, 1);
            Graphics g = Graphics.FromImage(b);
            Font font = new Font("C39_80HB", 80);

            int width = (int)g.MeasureString(barcodeValue, font).Width;
            int height = (int)g.MeasureString(barcodeValue, font).Height;

            b = new Bitmap(width, height);
            g = Graphics.FromImage(b);

            g.Clear(Color.White);
            g.DrawString(barcodeValue, font, Brushes.Black, new PointF(2, 2));

            using (MemoryStream ms = new MemoryStream())
            {
                b.Save(ms, ImageFormat.Png);
                barcodeBase64 = Convert.ToBase64String(ms.ToArray());
            }

            return $"<img src='data:image/png;base64,{barcodeBase64}'></img>";
        }

        #region Voucher XML Publishing

        public static void PublishVoucher(GuestAccountLocalVoucher voucher, string companyCode)
        {
            List<GuestAccountLocalVoucher> vouchers = new List<GuestAccountLocalVoucher> { voucher };
            PublishVouchers(vouchers, null, companyCode);
        }

        public static void PublishVouchers(List<GuestAccountLocalVoucher> vouchers, string locationId, string companyIdentifier)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                XmlWriter writer = XmlWriter.Create(sb, settings);

                List<String> locationsToUpdate = new List<string>();

                writer.WriteStartElement("SAVEVOUCHERS");
                if (vouchers == null)
                {
                    writer.WriteAttributeString("updateall", "true");
                }
                WriteVouchersXml(writer, companyIdentifier, vouchers, locationId, locationsToUpdate);
                writer.WriteEndElement();
                writer.Close();

                System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                Logger.Publish(Log.LogLevel.Informational, $"SAVEVOUCHERS Command. Locations: {string.Join(",", locationsToUpdate)} xml: {sb.ToString()}");
                doc.LoadXml(sb.ToString());

                foreach (string locId in locationsToUpdate)
                {
                    Locations loc = Locations.GetLocation(locId);
                    doc.DocumentElement.SetAttribute("locationid", loc.LocationIdentifier);
                    NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(loc.CompanyIdentifier, loc.LocationIdentifier, doc.DocumentElement);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        public static void PublishAllVouchers(string companyIdentifier)
        {
            List<Common.API.Locations> locs = Common.API.Locations.GetAllLocationsForCompany(Company.GetCompanyFromCompanyIdentifier(companyIdentifier));
            foreach (Common.API.Locations loc in locs)
            {
                PublishVouchers(null, loc.LocationId, companyIdentifier);
            }
        }

        public static void WriteVouchersXml(XmlWriter writer, string companyCode, List<GuestAccountLocalVoucher> vouchers, string locationId, List<string> locationsToUpdate)
        {
            try
            {
                writer.WriteStartElement("VOUCHERS");

                if (vouchers == null)
                {
                    if (locationsToUpdate != null)
                    {
                        locationsToUpdate.Add(locationId);
                        writer.WriteAttributeString("updateall", "true");

                        GuestAccountLocalVoucherRepo repo = new GuestAccountLocalVoucherRepo();
                        vouchers = repo.GetGuestAccountLocalVouchersByGuestAccountLocal(null, null, locationId, companyCode, true);

                        foreach (GuestAccountLocalVoucher voucher in vouchers)
                        {
                            writer.WriteStartElement("V");

                            writer.WriteAttributeString("id", voucher.VoucherId.ToString());
                            writer.WriteAttributeString("gid", voucher.GuestAccountLocalId.ToString());
                            writer.WriteAttributeString("s", voucher.StartDate.ToString());
                            writer.WriteAttributeString("e", voucher.ExpirationDate.ToString());
                            writer.WriteAttributeString("a", voucher.Value.ToString());
                            writer.WriteAttributeString("t", ((int)voucher.Type).ToString());
                            writer.WriteAttributeString("status", ((int)voucher.Status).ToString());
                            writer.WriteAttributeString("rc", voucher.ReasonCodeId.ToString());

                            // if timespan is correct and greater
                            if (voucher.ValidFromTime != null && voucher.ValidToTime != null)
                            {
                                writer.WriteAttributeString("vf", voucher.ValidFromTime.ToString());
                                writer.WriteAttributeString("vt", voucher.ValidToTime.ToString());
                            }

                            writer.WriteEndElement();
                        }
                    }
                }
                else
                {
                    writer.WriteAttributeString("updateall", "false");

                    foreach (GuestAccountLocalVoucher voucher in vouchers)
                    {
                        writer.WriteStartElement("V");

                        writer.WriteAttributeString("id", voucher.VoucherId.ToString());
                        writer.WriteAttributeString("gid", voucher.GuestAccountLocalId.ToString());
                        writer.WriteAttributeString("s", voucher.StartDate.ToString());
                        writer.WriteAttributeString("e", voucher.ExpirationDate.ToString());
                        writer.WriteAttributeString("a", voucher.Value.ToString());
                        writer.WriteAttributeString("t", ((int)voucher.Type).ToString());
                        writer.WriteAttributeString("status", ((int)voucher.Status).ToString());
                        writer.WriteAttributeString("rc", voucher.ReasonCodeId.ToString());

                        if (voucher.ValidFromTime != null && voucher.ValidToTime != null)
                        {
                            writer.WriteAttributeString("vf", voucher.ValidFromTime.ToString());
                            writer.WriteAttributeString("vt", voucher.ValidToTime.ToString());
                        }

                        writer.WriteEndElement();

                        List<string> locationIds = GuestAccountLocalType.GetRelatedLocations(companyCode, voucher.LocalTypeId);

                        foreach (string locId in locationIds)
                        {
                            locationsToUpdate.Add(locId.ToUpper());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                writer.WriteEndElement();
            }
        }

        #endregion

        public static GuestAccountLocalVoucherImportResult ProcessImport(string tempFileName, string companyCode, string currentLocationId, int localTypeId, SourceFileType sourceFileType, string fieldMappingsFile, GuestAccountLocalType guestAccountLocalType, Common.API.Users currentUser = null, char delimiter = ',', bool emailOnCreation = false, bool emailMe = false, string emailSubject = "", string emailBody = "")
        {
            Logger.Publish(Log.LogLevel.Debug, string.Format("Initiated Importing Voucher File: {0} - {1}", tempFileName, companyCode));
            GuestAccountLocalVoucherImportResult result = new GuestAccountLocalVoucherImportResult();

            int successCount = 0;
            int importErrorCount = 0;
            try
            {
                //create empty vouchers xml, that way everything is added to it.
                XmlDocument vouchersXml = new XmlDocument();
                vouchersXml.LoadXml("<VOUCHERS/>");

                ConflictResolution conflictRes = ConflictResolution.AddOnly;
                Importer import = new Importer(ImportType.Vouchers, sourceFileType, tempFileName, null, fieldMappingsFile, null, delimiter);

                import.Convert();
                import.Validate();
                import.Merge(conflictRes, vouchersXml);

                DataTable accounts = new DataTable();
                accounts.Columns.Add(new DataColumn("AccountNumber", typeof(string)));
                accounts.Columns.Add(new DataColumn("Email", typeof(string)));
                accounts.Columns.Add(new DataColumn("Name", typeof(string)));
                accounts.Columns.Add(new DataColumn("FirstName", typeof(string)));
                accounts.Columns.Add(new DataColumn("LastName", typeof(string)));
                accounts.Columns.Add(new DataColumn("Phone", typeof(string)));
                accounts.Columns.Add(new DataColumn("GuestAccountLocalId", typeof(string)));

                List<GuestAccountLocalVoucher> vouchers = new List<GuestAccountLocalVoucher>();
                GuestAccountLocalType type = GuestAccountLocalType.GetById(companyCode, localTypeId);
                string accountPrefix = null;
                if (!string.IsNullOrWhiteSpace(type.AccountPrefix))
                {
                    accountPrefix = type.AccountPrefix;
                }

                foreach (XmlElement voucherXml in vouchersXml.DocumentElement.ChildNodes)
                {
                    try
                    {
                        if (voucherXml.GetAttribute("account").ToLower() == "nxt-sample1")
                        {
                            Logger.Publish(Log.LogLevel.Informational, $"Sample row found, skipping to next row");
                            continue;
                        }

                        Logger.Publish(Log.LogLevel.Informational, $"Adding voucher xml from import: {voucherXml.OuterXml}");

                        string voucherValue = voucherXml.GetAttribute("value").Trim();
                        if (voucherValue.StartsWith("$")) { voucherXml.SetAttribute("value", voucherValue.Substring(1)); }

                        // get reason code id
                        int reasonCodeId = 0;
                        GuestAccountLocalType galt = new GuestAccountLocalType();
                        if (!string.IsNullOrWhiteSpace(voucherXml.GetAttribute("reasoncode")))
                        {
                            List<GuestAccountLocalTypeReasonCode> reasonCodes = galt.GetLocalTypeReasonCodes(companyCode, localTypeId, voucherXml.GetAttribute("reasoncode"));
                            if (reasonCodes.Count > 0)
                            {
                                reasonCodeId = reasonCodes[0].GuestAccountLocalTypeLocationReasonCodeId;
                            }
                            else if (!string.IsNullOrWhiteSpace(voucherXml.GetAttribute("reasoncode")))
                            {
                                result.NotificationErrors.Add($"Reason code could not be found: {voucherXml.GetAttribute("reasoncode")}.");
                            }
                        }

                        DateTime voucherStartDate = DateTime.Parse(voucherXml.GetAttribute("startdate"));
                        DateTime voucherExpirationDate = DateTime.Parse(voucherXml.GetAttribute("expirationdate"));
                        // if no time was put in for expiration date, default to ending at the end of that date
                        if (voucherExpirationDate.TimeOfDay == TimeSpan.Zero)
                        {
                            if (!(voucherXml.GetAttribute("expirationdate").Contains("T") || voucherXml.GetAttribute("expirationdate").Contains(":")))
                            {
                                voucherExpirationDate = voucherExpirationDate.AddDays(1).AddSeconds(-1);
                            }
                        }

                        TimeSpan? voucherValidFromTime = null;
                        TimeSpan? voucherValidToTime = null;
                        if (!string.IsNullOrEmpty(voucherXml.GetAttribute("validfromtime")) && !string.IsNullOrEmpty(voucherXml.GetAttribute("validtotime")))
                        {
                            bool valid = true;
                            TimeSpan tsValidFromTime;
                            DateTime dtValidFromTime;
                            if (TimeSpan.TryParse(voucherXml.GetAttribute("validfromtime"), out tsValidFromTime))
                            {
                                voucherValidFromTime = tsValidFromTime;
                            }
                            else if (DateTime.TryParse(voucherXml.GetAttribute("validfromtime"), out dtValidFromTime))
                            {
                                voucherValidFromTime = dtValidFromTime.TimeOfDay;
                            }
                            else
                            {
                                result.NotificationErrors.Add($"Failed to parse valid from time: {voucherXml.GetAttribute("validfromtime")}.");
                                valid = false;
                            }

                            TimeSpan tsValidToTime;
                            DateTime dtValidToTime;
                            if (TimeSpan.TryParse(voucherXml.GetAttribute("validtotime"), out tsValidToTime))
                            {
                                voucherValidToTime = tsValidToTime;
                            }
                            else if (DateTime.TryParse(voucherXml.GetAttribute("validtotime"), out dtValidToTime))
                            {
                                voucherValidToTime = dtValidToTime.TimeOfDay;
                            }
                            else
                            {
                                result.NotificationErrors.Add($"Failed to parse valid to time: {voucherXml.GetAttribute("validtotime")}.");
                                valid = false;
                            }

                            if (!valid)
                            {
                                continue;
                            }
                        }

                        string notes = voucherXml.GetAttribute("notes");
                        if (notes.Length > 300)
                        {
                            notes = notes.Substring(0, 300);
                            result.NotificationErrors.Add("Notes have been automatically trimmed to 300 characters.");
                        }

                        //setup the voucher details
                        GuestAccountLocalVoucher voucher = new GuestAccountLocalVoucher
                        {
                            StartDate = voucherStartDate,
                            ExpirationDate = voucherExpirationDate,
                            ValidFromTime = voucherValidFromTime,
                            ValidToTime = voucherValidToTime,
                            Value = decimal.Parse(voucherXml.GetAttribute("value")),
                            Type = voucherXml.GetAttribute("vouchertype").ToLower() == "singleuse" ? VoucherType.Single : VoucherType.Multi,
                            ReasonCodeId = reasonCodeId,
                            LocalTypeId = localTypeId,
                            Status = VoucherStatus.Active,
                            Notes = notes
                        };

                        if (!string.IsNullOrWhiteSpace(emailSubject) && !string.IsNullOrWhiteSpace(emailBody))
                        {
                            voucher.EmailSubject = emailSubject;
                            voucher.EmailBody = emailBody;
                        }

                        // create the account data and figure out if they passed in an email or an account number.
                        DataRow account = accounts.NewRow();
                        GuestAccountLocal guestAccount = GuestAccountLocal.GetbyAccountNumber(companyCode, voucherXml.GetAttribute("account"), localTypeId);
                        if (guestAccount != null)
                        {
                            account["AccountNumber"] = guestAccount.AccountNumber;
                            account["GuestAccountLocalId"] = guestAccount.GuestAccountLocalId.ToString();
                            account["Email"] = string.Empty;
                        }
                        else
                        {
                            if (NEXTEP.Common.Utilities.Email.ValidateEmailAddress(voucherXml.GetAttribute("email")))
                            {
                                account["AccountNumber"] = "[New]";
                                account["GuestAccountLocalId"] = "-1";
                                account["Email"] = voucherXml.GetAttribute("email");
                            }
                            else
                            {
                                result.ImportErrors.Add(importErrorCount, $"Account Number could not be found or email is invalid Account Number: {voucherXml.GetAttribute("account")}   Email: {voucherXml.GetAttribute("email")}.");
                                importErrorCount++;
                                continue;
                            }
                        }

                        account["Name"] = string.Empty;
                        account["FirstName"] = string.Empty;
                        account["LastName"] = string.Empty;
                        account["Phone"] = string.Empty;
                        accounts.Rows.Add(account);

                        List<GuestAccountLocalVoucher> addedVouchers = CreateVouchers(companyCode, voucher, accounts, accountPrefix, emailOnCreation, emailMe, false, 1);
                        accounts.Rows.Clear();
                        successCount += addedVouchers.Count;

                        // add vouchers to a list so they can all be published at the end
                        vouchers.AddRange(addedVouchers);
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                }

                List<string> locations = GuestAccountLocalType.GetRelatedLocations(companyCode, localTypeId);
                foreach (string location in locations)
                {
                    GuestAccountLocal.PublishAccount(null, location, companyCode);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                throw; //let error fall through for the UI to manage.
            }
            finally
            {
                //delete temp directory and file 
                try
                {
                    File.Delete(tempFileName);
                }
                catch { }
            }

            result.SuccessCount = successCount;
            return result;
        }
    }
}
