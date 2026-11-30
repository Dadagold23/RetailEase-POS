using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.IO;

namespace NEXTEP.Gateway.Common.Utilities
{

    public enum EmailTemplate
    {
        InlineReport,
        UserApprovalAlert, //email sent to approval users to alert them that a user has requested access to a location
        LocationApprovalDenied, //email sent to NEXTEP when someone denies a user approval request
        UserWelcomeEmail,
        LocationEventEmail, //email sent to users for location events
        LocationEventEmailWithAction,
		WorkAuthorizationForm,
        DuoBypassCode,
        ResetGuestAccountPassword,
        UserEmailDomainConfirmation,
		ReportOnDemand,
        SendFutureArchiveEmailDays,
        SendFutureArchiveEmailFinalNotice,
        UserNewDevice,
        UserLocked,
        AutoFunding,
		AutoRefund,
        SupportRequest,
        TrainingRequest,
        YourTrainingRequest
    }

    public class EmailTemplateManager
    {
        private const string HEADER_IMAGE = "{HEADER_IMAGE_URL}";
        private const string HEADER_IMAGE_URL = "https://www.mynextep.net";

        /// <summary>
        /// return the full HTML string of the passed in template type. 
        /// </summary>
        public static string GetTemplate(EmailTemplate template)
        {
            
            string fileContents = null;

            //pull the html file from disk based on the template type...
            switch (template)
            {
                case EmailTemplate.InlineReport:
                    fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "inlinereport.html");
                    break;
                case EmailTemplate.UserApprovalAlert:
                    fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "UserApprovalAlert.html");
                    break;
                case EmailTemplate.LocationApprovalDenied:
                    fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "LocationApprovalDenied.html");
                    break;
				case EmailTemplate.WorkAuthorizationForm:
					fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "WorkAuthorizationForm.html");
					break;
                case EmailTemplate.UserEmailDomainConfirmation:
                    fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "UserEmailDomainConfirmation.html");
                    break;
				case EmailTemplate.ReportOnDemand:
					fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "ReportOnDemand.html");
		            break;
                case EmailTemplate.SendFutureArchiveEmailDays:
                    fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "SendFutureArchiveEmailDays.txt");
                    break;
                case EmailTemplate.SendFutureArchiveEmailFinalNotice:
                    fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "SendFutureArchiveEmailFinalNotice.txt");
                    break;
                case EmailTemplate.UserNewDevice:
                    fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "UserNewDevice.html");
                    break;
                case EmailTemplate.UserLocked:
                    fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "UserLocked.html");
                    break;
                case EmailTemplate.AutoFunding:
                    fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "AutoFunding.html");
                    break;
                case EmailTemplate.AutoRefund:
                    fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "AutoRefund.html");
                    break;
                case EmailTemplate.SupportRequest:
                    fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "SupportRequestForm.html");
                    break;
                case EmailTemplate.TrainingRequest:
                    fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "TrainingRequestForm.html");
                    break;
                case EmailTemplate.YourTrainingRequest:
                    fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", "YourTrainingRequestForm.html");
                    break;
                default:
                    fileContents = NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.GetFileContents("EmailTemplates", template.ToString() + ".html");
                    break;
            }

            if (fileContents.Contains(HEADER_IMAGE))
            {
                fileContents = fileContents.Replace(HEADER_IMAGE, HEADER_IMAGE_URL);
            }

            return fileContents;
        }
    }
}