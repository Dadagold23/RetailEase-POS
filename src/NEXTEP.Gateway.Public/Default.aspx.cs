using System;
using System.Linq;
using System.Web;
using NEXTEP.Gateway.Common.Access;
using System.Xml;
using NEXTEP.Common.Print;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Repository.DataTransferObjects;

namespace NEXTEP.Gateway.Public
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Uri currentUri = new Uri(HttpContext.Current.Request.Url.AbsoluteUri);
            Logger.Publish(Log.LogLevel.Informational, $"Look up URI is {currentUri}");

            try
            {                
                string encodedId = currentUri.Segments.LastOrDefault();
                HttpContext context = HttpContext.Current;

                //updated to reduce log messages. Currently there is a redirect happening for things outside of the URL. So to reduce log clutter. We are removing and encoded id that contains a period. 
                if (!string.IsNullOrWhiteSpace(encodedId) && encodedId != "Default.aspx" && !encodedId.Contains("."))
                {
                    UrlDataDto urlData = UrlShorten.GetUrlData(encodedId);

                    //take action based on usage of the data
                    if (urlData != null)
                    {
                        UrlShorten.UrlTracking(urlData.UrlShortenerId, context.Request.UserHostAddress, context.Request.UserAgent);
                        Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"URL shortener viewed. UrlShortenerId: {urlData.UrlShortenerId}, usage: {urlData.Usage}, ref id: {urlData.ReferenceId}, UserHost:{context.Request.UserHostAddress}, UserAgent:{context.Request.UserAgent}");

                        switch(urlData.Usage)
                        {
                            case UrlShorten.UrlShortenUsageType.RewardsActivation:
                                TakeRewardsAction(urlData);
                                break;
                            case UrlShorten.UrlShortenUsageType.Orders:
                                TakeOrderReceiptAction(urlData);
                                break;
                            case UrlShorten.UrlShortenUsageType.Locker:
                                TakeLockerReceiptAction(urlData);
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"URL shortener invalid URL. usage: {currentUri}, UserHost:{context.Request.UserHostAddress}, UserAgent:{context.Request.UserAgent}");
                    }
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, $"Encoded ID not found for {encodedId}");
                    receiptDiv.InnerHtml = "Not Found";
                }
            }
            catch(Exception ex)
            {
                Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"Receipt Attempted Viewed from shortened url. Process Failure. URL:{currentUri}");
                Logger.Publish(ex);
            }
        }

        private void TakeOrderReceiptAction(UrlDataDto urlData)
        {
            XmlDocument receiptData = UrlShorten.GetReceipt(urlData.ReferenceId, urlData.CompanyId);
            XmlElement receiptElement = receiptData.DocumentElement;
            string receipt = receiptElement?.GetAttribute("receipttext");
            Logger.Publish(Log.LogLevel.Informational, $"Receipt Data: {receipt}");

            if (!string.IsNullOrWhiteSpace(receipt))
            {
                receipt = ReceiptUtility.GetRawReceiptText(receipt, "<BR />", "&nbsp;");
                receiptDiv.InnerHtml = receipt;
            }
            else
            {
                Logger.Publish(Log.LogLevel.Informational, $"Receipt Not Found.");
                receiptDiv.InnerHtml = "Not Found";
            }
        }

        private void TakeLockerReceiptAction(UrlDataDto urlData)
        {
            XmlDocument receiptData = UrlShorten.GetReceipt(urlData.ReferenceId, urlData.CompanyId);
            
            if (receiptData.DocumentElement != null)
            {
                XmlElement lockerReceipt = (XmlElement) receiptData.DocumentElement.SelectSingleNode("./LOCKERRECEIPT");
                string receipt = lockerReceipt?.GetAttribute("receipttext");
                Logger.Publish(Log.LogLevel.Informational, $"Receipt Data: {receipt}");

                if (!string.IsNullOrWhiteSpace(receipt))
                {
                    //receipt = ReceiptUtility.GetRawReceiptText(receipt, "<BR />", "&nbsp;");
                    receiptDiv.InnerHtml = receipt;
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, $"Receipt Not Found.");
                    receiptDiv.InnerHtml = "Not Found";
                }
            }
        }

        private void TakeRewardsAction(UrlDataDto urlData)
        {
            int urlShortenerId = urlData.UrlShortenerId;
            Guid companyId = urlData.CompanyId;

            // Lookup up a guest account local record based on the reference id (which is the guest account local id).
            string companyIdentifier = Company.GetCompany(urlData.CompanyId.ToString()).CompanyIdentifier;
            GuestAccountLocal guestAccountLocal = GuestAccountLocal.GetById(companyIdentifier, urlData.ReferenceId);            
            Locations loc = Locations.GetLocation(urlData.LocationId.ToString());
            string themeName = loc.Theme.ThemeName;
            string url = Themes.GetCompanyThemeSetting(urlData.CompanyId.ToString(), themeName, Themes.CompanyThemeSettings.OnlineOrderingUrl);

            string urlOverride = GetOverrideUrl(loc);
            if (!string.IsNullOrWhiteSpace(urlOverride))
            {
                url = urlOverride;
            }

            url += $"?storeid={loc.LocationIdentifier.ToUpper()}";
            string originationPhone = GuestAccountLocal.GetOriginatingPhone(companyIdentifier, urlData.ReferenceId);
            if (guestAccountLocal.Status == StatusType.PendingActivation)
            { 
                url += $"&galid={guestAccountLocal.GuestAccountLocalId}";
                url += $"&phone={originationPhone}"; // for phone number verification
            }
            else
            {
                //Do Nothing just send them the Log in page. 

                //url += $"&galid={guestAccountLocal.GuestAccountLocalId}";
                //url += $"&phone={originationPhone}"; // for phone number verification
                //url += $"&activated=true"; // return back to the UI that it is already activated.
            }
            Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"Redirecting user to URL {url}");
            Response.Redirect(url);
        }

        public static string GetLast(string source, int tail_length)
        {
            if (tail_length >= source.Length)
                return source;
            return source.Substring(source.Length - tail_length);
        }

        public string GetOverrideUrl(Locations loc)
        {
            string url = string.Empty;
            try
            {
                //get the system xml for the location and look for the override URL. If that exists and the following information is not null then assign that URL instead of the theme URL. 
                Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.SystemXml, loc);
                if (config != null)
                {
                    XmlDocument locationSystemXml = config.Get();
                    if (locationSystemXml != null)
                    {
                        XmlElement onlineOrderingXML = (XmlElement)locationSystemXml.SelectSingleNode("//ONLINEORDERING");
                        if (onlineOrderingXML != null)
                        {
                            string nextepmMobileUrl = onlineOrderingXML.GetAttribute("nextepmobileurl");
                            if (!string.IsNullOrWhiteSpace(nextepmMobileUrl))
                            {
                                url = nextepmMobileUrl;
                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(ex);
                url = string.Empty;
            }

            return url;
        }
        
    }
}