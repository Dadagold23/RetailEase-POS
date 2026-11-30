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

namespace NEXTEP.Gateway.Web.AccountManagement
{
    public partial class AccountsImport : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label3.Text = $"First select the account type and locations to tie the imported accounts to:";
                locVal.ErrorMessage = $"At least one {RevenueCenterLabeltext} must be selected";
            }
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


            string tempFileName = string.Empty;

            try
            {

                if (fileUpload.HasFile)
                {
                    string fileName = fileUpload.FileName;
                    NEXTEP.Gateway.Common.API.Logger.Publish(Log.LogLevel.Informational, "importing accounts file: " + fileName);
                    
                    tempFileName = Common.Utilities.WebFilePathUtility.GetTempFileName(Session.SessionID, fileName, false);
                    fileUpload.SaveAs(tempFileName);

                    SourceFileType sourceFileType = SourceFileType.CSV;
                    switch (ddlFormat.SelectedValue)
                    {
                        case "0":
                            sourceFileType = SourceFileType.CSV;
                            break;
                        case "1":
                            sourceFileType = SourceFileType.Tab;
                            break;
                    }

                    //create empty account xml, that way everything is added to it.
                    XmlDocument accountsXml = new XmlDocument();
                    accountsXml.LoadXml("<ACCOUNTS />");

                    ConflictResolution conflictRes = ConflictResolution.AddAndUpdate;
                    Importer import = new Importer(ImportType.Account, sourceFileType, tempFileName, null, Path.Combine(Server.MapPath("~"), "account-fields.xml"), null);

                    import.Convert();
                    import.Validate();
                    import.Merge(conflictRes, accountsXml);

                    List<string> affectedLocations = new List<string>();
                    List<string> selectedLocations = new List<string>();
                    foreach (string locId in mlpLocs.SelectedLocationIds)
                    {
                        selectedLocations.Add(locId);
                        affectedLocations.Add(locId);
                    }

                    //get available locations to th user
                    DataSet ds = Common.API.UserLocations.GetLocationsForCurrentUserAndCompany();
                    
                    //after import is complete, burn through the newly generated xml and do actual adds/updates as needed against the database
                    foreach(XmlElement accountXml in accountsXml.DocumentElement.ChildNodes)
                    {
                        string num = accountXml.GetAttribute("num");

                        //check if the account exists...
                        Common.API.Account account = Common.API.Account.Get(null, num, CompanyId);
                        if (account == null)
                        {
                            //new account to add
                            account = new Common.API.Account();
                            account.Number = num;
                        }
                        else
                        {
                            //remove all locations the user has access to from the currently selected list
                            foreach (DataRow dr in ds.Tables[0].Rows)
                            {
                                string locId = dr["LocationId"].ToString();
                                if (account.LocationIds.Contains(locId))
                                {
                                    account.LocationIds.Remove(locId);
                                }
                            }

                            //loop through any locations that the user may not have access to, but are still affected when this account changes
                            foreach (string locId in account.LocationIds)
                            {
                                if (!affectedLocations.Contains(locId))
                                {
                                    affectedLocations.Add(locId);
                                }
                            }
                        }

                        //add back in the selected locations
                        foreach (string locId in selectedLocations)
                        {
                            if (!account.LocationIds.Contains(locId))
                            {
                                account.LocationIds.Add(locId);
                            }
                        }

                        if (accountXml.Attributes["name"] != null)
                        {
                            account.Name = accountXml.GetAttribute("name");
                        }
                        
                        account.AccountTypeId = atpType.AccountTypeId.Value;

                        if (accountXml.Attributes["pin"] != null)
                        {
                            account.Pin = accountXml.GetAttribute("pin");
                        }

                        if (accountXml.Attributes["notes"] != null)
                        {
                            account.Notes = accountXml.GetAttribute("notes");
                        }

                        if (accountXml.Attributes["email"] != null)
                        {
                            account.Email = accountXml.GetAttribute("email");
                        }

                        if (accountXml.GetAttribute("status").Length > 0)
                        {
                            int statusInt = 0;
                            if (int.TryParse(accountXml.GetAttribute("status"), out statusInt))
                            {
                                account.Status = (NEXTEP.Common.Enumerations.AccountStatusType)statusInt;
                            }
                        }

                        account.Save(CompanyId, false);
                    }

                    //now publish the account updates to all locations affected
                    foreach(string locId in affectedLocations)
                    {
                        Common.API.Account.PublishAccounts(CompanyId, locId, null);
                    }
                }

                pnlResults.Visible = true;
                pnlImport.Visible = false;
            }
            catch (ValidationException ex)
            {
                //show errors
                lblImportProgress.Text = "The following error(s) occurred:";
                blImportErrors.Items.Clear();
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
                lblImportProgress.Text = "The following error(s) occurred:";
                blImportErrors.Items.Clear();
                blImportErrors.Items.Add(ex.Message);

                if (ex.InnerException != null)
                {
                    blImportErrors.Items.Add(ex.InnerException.Message);
                }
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
        }


        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Accounts.aspx"); //go back...
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            Response.Redirect("Accounts.aspx"); //go back...
        }

        protected void locVal_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (mlpLocs.SelectedLocationIds.Count == 0)
            {
                args.IsValid = false;
            }
        }

        protected void typeVal_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (atpType.AccountTypeId == null)
            {
                args.IsValid = false;
            }
        }
    }
}