using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Common.Extensions;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.ReportClasses.Export
{
    class ChargeableAccountCustomRulesExport : ExportReport
    {
        private byte[] data { get; set; }
        private string errorString { get; set; }

        protected override DataSet GetData(SqlConnection sqlConnection, string[] prms)
        {
            DateTime fromDate = Convert.ToDateTime(prms[0]);
            DateTime toDate = Convert.ToDateTime(prms[1]);
            string locationIdentifier = prms[2];
            string companyIdentifier = prms[3];
            string guestAccountLocalTypeId = prms[4];

            byte[] fileToExport = new byte[0];

            int guestAccountLocalTypeIdInt;
            int.TryParse(guestAccountLocalTypeId, out guestAccountLocalTypeIdInt);           

            Company comp = Company.GetCompanyFromCompanyIdentifier(companyIdentifier);

            Locations loc = Locations.GetLocation(comp.CompanyId, locationIdentifier);

            GuestAccountLocalTypeLocation guestAccountLocalTypeLocation = GuestAccountLocalTypeLocation.GetByLocationAndType(guestAccountLocalTypeIdInt, new Guid(loc.LocationId), comp.CompanyIdentifier);

            if (guestAccountLocalTypeLocation != null)
            {
                XmlDocument rulesDoc = guestAccountLocalTypeLocation.RulesByLocalTypeId(comp.CompanyIdentifier, guestAccountLocalTypeIdInt, FileActionType.Export);

                GuestAccountLocalTypeLocationAutomationSetting guestAccountSettings = new GuestAccountLocalTypeLocationAutomationSetting(null, "", "");
                guestAccountSettings.Rules = rulesDoc;
                guestAccountSettings.GuestAccountLocalTypeLocationId = guestAccountLocalTypeLocation.GuestAccountLocalTypeLocationId;
                guestAccountSettings.CompanyCode = comp.CompanyIdentifier;
                guestAccountSettings.CompanyId = new Guid(comp.CompanyId);
                guestAccountSettings.FileActionType = FileActionType.Export;
                //force override of file format 
                string overrideFormat = guestAccountSettings?.GetImportExportFormatOverride(comp.CompanyIdentifier, guestAccountLocalTypeLocation.GuestAccountLocalTypeLocationId, FileActionType.Export);
                if (!string.IsNullOrWhiteSpace(overrideFormat))
                {
                    guestAccountSettings.GuestAccountLocalType.ExportFormat = overrideFormat;
                }

                try
                {
                    string fileExt = guestAccountSettings?.EffectiveRules?.GetAttribute("fileextension") ?? ".csv";
                    _results.FileName = $"ChargeableOrderAccounts{DateTime.Now.ToString("MMddyyyy")}{fileExt}";

                    DataTable exportData = guestAccountSettings.GetExportData(comp.CompanyIdentifier, fromDate, toDate);

                    if (exportData != null)
                    {
                        switch (guestAccountSettings.EffectiveRules.GetAttribute("type"))
                        {
                            case "delimited":
                                string delimiter = guestAccountSettings.EffectiveRules.GetAttribute("delimiter");
                                if (delimiter.Length > 1)
                                {
                                    if (delimiter.Substring(0, 2) == "//")
                                    {
                                        delimiter = delimiter.Substring(1);
                                    }
                                }

                                fileToExport = exportData.DataTableToDelimitedFile(delimiter, guestAccountSettings.EffectiveRules, true, false);
                                break;
                            case "fixed":
                                fileToExport = exportData.DataTableToFixedWidth(guestAccountSettings.EffectiveRules, false);
                                break;
                            default:
                                fileToExport = new byte[0];
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, $"Error Exporting Chargeable Account Rules Export for {loc.Name} on {comp.Name}");
                    Log.Logger.Publish(ex);
                    errorString = "Error Processing Report. Please Contact Support";
                }
            }
            else
            {
                errorString = "Setup Incomplete. Please Review Settings.";
            }
            data = fileToExport;

            DataSet ds = new DataSet();
            
            return ds;
        }

        protected override void CreateExportFile(System.IO.StreamWriter writer, System.Data.DataSet ds)
        {
            string fileToWrite;
            if (!String.IsNullOrWhiteSpace(errorString))
            {
                fileToWrite = errorString;
                _results.FileName = $"ChargeableOrderAccounts{DateTime.Now.ToString("MMddyyyy")}.txt";
            }
            else if (data != null && data.Length > 0)
            {
                fileToWrite = System.Text.Encoding.Default.GetString(data);
            }else
            {
                fileToWrite = "No Data Found.";
                _results.FileName = $"ChargeableOrderAccounts{DateTime.Now.ToString("MMddyyyy")}.txt";
            }

            writer.Write(fileToWrite);
        }
    }
}
