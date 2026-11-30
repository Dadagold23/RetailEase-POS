using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using NEXTEP.Import;
using NEXTEP.Import.Exceptions;
using System.Xml;
using System.Data;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Common.Utilities;
using NEXTEP.Gateway.Common.API.Scheduling.Jobs;
using NEXTEP.Common.Extensions;

namespace NEXTEP.Gateway.Web.AccountManagement
{
    public partial class GuestAccountsImport : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Accounts_Import; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {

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

                if (!chkLocal.Checked && !chkLogin.Checked)
                {
                    AddNotificationError("Select how to import guests. All guests must be imported as a registered guest, a guest with a chargeable account, or both");
                    return;
                }

                if (chkLocal.Checked && atpType.LocalTypeId == null)
                {
                    AddNotificationError("Account type is required when importing chargeable accounts");
                    return;
                }

                int rulesId = 0;
                string formatName = "";
                if (ddlFormat.SelectedValue == null || ddlFormat.SelectedValue == "")
                {
                    AddNotificationError("An import format must be selected");
                    return;
                }
                else
                {
                    string[] splitValue = ddlFormat.SelectedValue.Split(new[] { '#' }, 2);
                    rulesId = int.Parse(splitValue[0]);
                    formatName = splitValue[1];
                    if (ddlFormat.Items.FindByText(formatName) == null)
                    {
                        AddNotificationError("Please select a valid import format");
                        return;
                    }
                }


                if (fileUpload.HasFile)
                {
                    string fileName = fileUpload.FileName;
                    NEXTEP.Gateway.Common.API.Logger.Publish(Log.LogLevel.Informational, "importing guest accounts from file: " + fileName);
                    GuestAccountLocalType guestAccountLocalType = atpType.GetAccountType();

                    List<GuestAccountLocalType> guestAccountLocalTypes = null;

                    if (guestAccountLocalType != null) {
                        guestAccountLocalTypes = new List<GuestAccountLocalType>() { guestAccountLocalType };
                    }

                    string tempFileName = Common.Utilities.WebFilePathUtility.GetTempFileName(Session.SessionID, fileName, false);
                    fileUpload.SaveAs(tempFileName);
                    SourceFileType sourceFileType = SourceFileType.CSV;

                    string delimiter = ",";
                    char delimiterToPass = ',';
                    bool quotedColumns = false;
                    switch (formatName)
                    {
                        case "Comma Delimited":
                            sourceFileType = SourceFileType.CSV;
                            break;
                        case "Tab Delimited":
                            sourceFileType = SourceFileType.Tab;
                            break;
                        default:
                            XmlDocument fileRulesDocument = GuestAccountLocalTypeFileRule.GetRulesById(CurrentCompany.CompanyIdentifier, rulesId).RulesXml;
                            XmlElement fileRules = fileRulesDocument.SelectSingleNode($"./RULES/FORMAT[@name='" + formatName + "']") as XmlElement;
                            byte[] originalFileBytes = File.ReadAllBytes(tempFileName);
                            DataTable dt = null;
                            quotedColumns = fileRules?.GetAttribute("allowquotedcolumns")?.ToLower() == "true";
                            if (fileRules.GetAttribute("type") == "delimited")
                            {
                                dt = originalFileBytes.DelimitedFileToDataTable(fileRules, Convert.ToBoolean(fileRules.GetAttribute("containsheader")), true);
                            }
                            else
                            {
                                dt = originalFileBytes.FixedWidthToDataTable(fileRules, true);
                            }

                            delimiter = string.IsNullOrEmpty(fileRules.GetAttribute("altdelimiter")) ? fileRules.GetAttribute("delimiter") : fileRules.GetAttribute("altdelimiter");

                            switch (delimiter)
                            {
                                case ",":
                                    sourceFileType = SourceFileType.CSV;
                                    break;
                                case "\t":
                                    sourceFileType = SourceFileType.Tab;
                                    break;
                                case "|":
                                    sourceFileType = SourceFileType.Delimited;
                                    delimiterToPass = delimiter[0];
                                    break;
                                default:
                                    sourceFileType = SourceFileType.Delimited;
                                    delimiterToPass = delimiter[0];
                                    break;
                            }

                            byte[] newFileBytes = dt.DataTableToDelimitedFile(delimiter, null, false, false);
                            tempFileName = Common.Utilities.WebFilePathUtility.GetTempFileName(Session.SessionID, fileName, false);
                            File.WriteAllBytes(tempFileName, newFileBytes);
                            break;
                    }

                    GuestAccountLocalTypeImportResult importResult = GuestAccountLocalType.ProcessImport(
                        tempFileName,
                        CurrentCompany.CompanyIdentifier,
                        CurrentLocation.LocationId,
                        chkLocal.Checked,
                        chkLogin.Checked,
                        sourceFileType,
                        Path.Combine(Server.MapPath("~"), "guestaccount-fields.xml"),
                        guestAccountLocalTypes,
                        CurrentUser,
                        delimiterToPass,
                        quotedColumns);

                    foreach(KeyValuePair<int, string> kvp in importResult.ImportErrors)
                    {
                        LogImportError(kvp.Value, kvp.Key);
                    }

                    foreach(string error in importResult.NotificationErrors)
                    {
                        AddNotificationError(error);
                    }

                    lblImportProgress.Text = string.Format("Import complete. {0} accounts have been imported", importResult.SuccessCount);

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

        private void LogImportError(Common.Exceptions.BusinessRuleException bex, int line)
        {
            foreach (string error in bex.RuleErrors)
            {
                LogImportError(error, line);
            }
        }

        private void LogImportError(string errorMsg, int line)
        {
            string msg = string.Format("Skipping import for row {0} - {1}", line, errorMsg);
            blImportErrors.Items.Add(msg);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Menu.aspx"); //go back...
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            Response.Redirect("Menu.aspx"); //go back...
        }

        protected void typeVal_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (chkLocal.Checked)
            {
                if (atpType.LocalTypeId == null)
                {
                    args.IsValid = false;
                }
            }
        }

        protected void chkLogin_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void chkLocal_CheckedChanged(object sender, EventArgs e)
        {
            pnlHouseAccount.Visible = chkLocal.Checked;
            if (!chkLocal.Checked)
            {
                ddlFormat.Visible = true;
                if (atpType.LocalTypeId != null)
                {
                    LoadCustomFormats(atpType.GetAccountType());
                }                
            }
        }

        private void LoadCustomFormats(GuestAccountLocalType localType)
        {
            if (localType != null)
            {
                ddlFormat.Items.Clear();
                // Add Default types
                ddlFormat.Items.Add(new ListItem("Comma Delimited", "0#Comma Delimited"));
                ddlFormat.Items.Add(new ListItem("Tab Delimited", "1#Tab Delimited"));

                // Find all custom rule types and add them
                foreach (GuestAccountLocalTypeFileRule rule in GuestAccountLocalTypeFileRule.GetRulesByAction(CurrentCompany.CompanyIdentifier, FileActionType.Import))
                {
                    foreach (XmlElement format in rule.RulesXml.DocumentElement.ChildNodes)
                    {
                        ddlFormat.Items.Add(new ListItem(format.GetAttribute("name"), $"{rule.GuestAccountLocalTypeFileRulesId}#{format.GetAttribute("name")}"));
                    }
                }
            }
        }

        protected void atpType_OnSelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            LoadCustomFormats(atpType.GetAccountType());
            ddlFormat.Visible = true;
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            string csv = "Email,UserName,Password,FirstName,LastName,DateOfBirth,Gender,Address1,Address2,City,State,Zip,Phone,Status,Company,CompanyEmployeeId,Notes,AssociatedId,AssociatedIdType,AccountNumber,Pin,ExpirationDate,IncliningCredit,DecliningMax,DecliningReset,RewardPointsReset,attr1,attrvalue1,attr2,attrvalue2,attr3,attrvalue3,attr4,attrvalue4,attr5,attrvalue5,attr6,attrvalue6,attr7,attrvalue7,attr8,attrvalue8,attr9,attrvalue9,attr10,attrvalue10";
            string sampleCsv = "Sample@Email.org,jdoe,Passw0rd.,John,Doe,07/01/1980,Male,123 Main St,Suite 2400,Troy,MI,48084,5555550123,active,Acme Co,johndoe,Available Statuses: active locked archived. DecliningMax can be changed to IncliningLimit for inclining accounts.,Demo ID,Demo ID Type,555-0001,1234,02/01/2021,20,100,20,20,Test Attr,testvalue,Test Attr2,testvalue2,Test Attr3,testvalue3,Test Attr4,testvalue4,Test Attr5,testvalue5,Test Attr6,testvalue6,Test Attr7,testvalue7,Test Attr8,testvalue8,Test Att9r,testvalue9,Test Attr10,testvalue10";
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=GuestAccountImportTemplate.csv");
            Response.Charset = "";
            Response.ContentType = "application/text";
            Response.Output.WriteLine(csv);
            Response.Output.WriteLine(sampleCsv);
            Response.Flush();
            Response.End();
        }
    }
}