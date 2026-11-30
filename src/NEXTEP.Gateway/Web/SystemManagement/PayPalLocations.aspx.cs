using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


namespace NEXTEP.Gateway.Web.SystemManagement
{
    public partial class PayPalLocations : BasePage
    {

        private const string ENDPOINT_OAUTH2_TOKEN = "v1/oauth2/token";
        private const string ENDPOINT_LOCATIONS = "v1/retail/locations";
        private const string METHOD_POST = "POST";

        private string ApiEndPoint = string.Empty;
        private string ApiKey = string.Empty;
        private string ApiSecret = string.Empty;
        private string BNCode = string.Empty;
        private string MerchantId = string.Empty;

        private int RequestTimeout = 10000;
        private OAuth2 OAuth2 = null;

        protected void Page_Load(object sender, EventArgs e)
        {

            StateProvinceDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

            if (!this.IsPostBack)
            {

                //Use these for debugging if you need some valid values.
                //ApiEndPoint = "https://api.sandbox.PayPal.com";
                //ApiKey = "AQYIog67z0GLcrfOa8ZmkUtelk-WcIHOrU1gr67vp335jM5thUs-9NAAbRWX3Jfq5Xuk3oAnK37gnMOV";
                //ApiSecret = "EIjDurloTxunHYXMM6ynYJ8D5FGLQSvtsi9YApcq_zEIarvdszHNRm3qRac5ptm_l6X0Y8KdF8Orrb3O";
                //BNCode = "XenialInc_POS_QRC";
                //MerchantId = "PFQAUDQWLU4QA";

                //Set the main authentication variables from query string data if available

                ViewState["ApiEndPoint"] = Request.QueryString["ApiEndPoint"] != null ? Request.QueryString["ApiEndPoint"] : "";
                ViewState["ApiKey"] = Request.QueryString["ApiKey"] != null ? Request.QueryString["ApiKey"] : "";
                ViewState["ApiSecret"] = Request.QueryString["ApiSecret"] != null ? Request.QueryString["ApiSecret"] : "";
                ViewState["BNCode"] = Request.QueryString["BNCode"] != null ? Request.QueryString["BNCode"] : "";
                ViewState["MerchantId"] = Request.QueryString["MerchantId"] != null ? Request.QueryString["MerchantId"] : "";

                ApiEndPoint = (string)ViewState["ApiEndPoint"];
                ApiKey = (string)ViewState["ApiKey"];
                ApiSecret = (string)ViewState["ApiSecret"];
                BNCode = (string)ViewState["BNCode"];
                MerchantId = (string)ViewState["MerchantId"];

                this.txtAPIEndpoint.Text = ApiEndPoint;
                this.txtAPIKey.Text = ApiKey;
                this.txtAPISecret.Text = ApiSecret;
                this.txtMerchantId.Text = MerchantId;
                this.txtBNCode.Text = BNCode;
                this.pnlOAuth.Visible = true;
                this.pnlLocation.Visible = false;
                ddlLocationStateProvince.DataBind();
            }
            else
            {
                ApiEndPoint = this.txtAPIEndpoint.Text;
                ApiKey = this.txtAPIKey.Text;
                ApiSecret = this.txtAPISecret.Text;
                MerchantId = this.txtMerchantId.Text;
                BNCode = this.txtBNCode.Text;

                ViewState["ApiEndPoint"] = ApiEndPoint;
                ViewState["ApiKey"] = ApiKey;
                ViewState["ApiSecret"] = ApiSecret;
                ViewState["BNCode"] = BNCode;
                ViewState["MerchantId"] = MerchantId;

                if (Session["PAYPALOAUTH2"] != null)
                {
                    OAuth2 = (OAuth2)Session["PAYPALOAUTH2"];
                }

            }

        }

        private void GetOAuth2Token()
        {

            try
            {
                Random random = new Random();
                string chargeKey = $"charge-{DateTime.Now.Ticks}-{random.Next(1, 1000)}";

                NameValueCollection captureHeaders = new NameValueCollection();
                captureHeaders.Add("PayPal-Request-Id", chargeKey);
                captureHeaders.Add("PayPal-Partner-Attribution-Id", BNCode);
                captureHeaders.Add("PayPal-Client-Metadata-Id", "NEXTEP-FOUNDATION");
                captureHeaders.Add(PayPalAssertionHeader);

                Object apiResult = CallAPI<OAuth2>($"{ApiEndPoint}/{ENDPOINT_OAUTH2_TOKEN}", METHOD_POST, null, "grant_type=client_credentials");
                if (apiResult.GetType() == typeof(OAuth2))
                {
                    OAuth2 = (OAuth2)apiResult;
                    Session["PAYPALOAUTH2"] = OAuth2;

                    pnlOAuth.Visible = false;
                    pnlLocation.Visible = true;

                    Common.API.Locations loc = new NEXTEP.Gateway.Common.API.Locations(base.LocationId);
                    Common.API.MapPoint mp = loc.GeoLocation;

                    //Set default input default values for new location from the location object
                    this.txtStoreName.Text = loc.Name;
                    this.txtStreet.Text = loc.AddressLine1;
                    this.txtCity.Text = loc.City;
                    this.ddlLocationStateProvince.SelectedValue = loc.State;
                    this.txtPostalCode.Text = loc.PostalCode;
                    this.txtCountryCode.Text = loc.Country;
                    this.txtLongitude.Text = mp.Lon.ToString();
                    this.txtLatitude.Text = mp.Lat.ToString();

                    Common.API.Logger.Publish(Log.LogLevel.Informational, $"PayPalLocations: Got OAuth2 token");
                }
                else if (apiResult.GetType() == typeof(ErrorResult))
                {
                    ErrorDetail errorDetail = ((ErrorResult)apiResult).ErrorDetail;
                    string msg = $"Error: {errorDetail.error} Description: {errorDetail.error_description}";
                    Common.API.Logger.Publish(Log.LogLevel.Informational, $"PayPalLocations: {msg}");
                    base.AddNotificationError(msg);
                }
                else
                {
                    Common.API.Logger.Publish(Log.LogLevel.Informational, "PayPalLocations: unable to get OAuth2 token");
                    base.AddNotificationError("Unable to obtain an OAuth2 token from PayPal");
                }
            }
            catch (Exception ex)
            {               
                base.HandleError(ex);
            }
        }

        private void GetLocations()
        {

            try
            {
                btnBack.Visible = false;
                btnLocationSubmit.Visible = true;

                decimal lon = decimal.Parse(this.txtLongitude.Text);
                decimal lat = decimal.Parse(this.txtLatitude.Text);

                LocationsRequest lreq = new LocationsRequest(this.txtStreet.Text, this.txtCity.Text,
                                            this.ddlLocationStateProvince.SelectedValue, this.txtPostalCode.Text,
                                            this.txtCountryCode.Text, this.txtStoreName.Text,
                                            this.txtStoreId.Text, lon, lat);
                string data = JsonConvert.SerializeObject(lreq);

                Random random = new Random();
                string chargeKey = $"charge-{DateTime.Now.Ticks}-{random.Next(1, 1000)}";

                NameValueCollection captureHeaders = new NameValueCollection();
                captureHeaders.Add("PayPal-Request-Id", chargeKey);
                captureHeaders.Add("PayPal-Partner-Attribution-Id", BNCode);
                captureHeaders.Add("PayPal-Client-Metadata-Id", "NEXTEP-FOUNDATION");
                captureHeaders.Add(PayPalAssertionHeader);

                Object apiResult = CallAPI<LocationsResult>($"{ApiEndPoint}/{ENDPOINT_LOCATIONS}", METHOD_POST, captureHeaders, data);

                if (apiResult.GetType() == typeof(LocationsResult))
                {
                    LocationsResult lres = (LocationsResult)apiResult;
                    string msg = $"Store ID: {this.txtStoreId.Text}, Internal ID: {lres.id}, Status: {lres.status}, Result: {lres.httpStatusCode.ToString()}";
                    Common.API.Logger.Publish(Log.LogLevel.Informational, $"PayPalLocations: Success: {msg}");
                    MasterPage.NotificationPrompt.AddNotificationMsg("PayPal Location Was Created", msg);

                    //User is done at this point.  Disable further page interaction.
                    pnlOAuth.Visible = false;
                    pnlLocation.Visible = false;
                }
                else if (apiResult.GetType() == typeof(ErrorResult))
                {
                    string msg = string.Empty;
                    ErrorDetail errorDetail = ((ErrorResult)apiResult).ErrorDetail;
                    if (errorDetail.errorCode != null && errorDetail.message != null)
                    {
                        msg = $"Error Code: {errorDetail.errorCode} Error Message: {errorDetail.message}";
                    }
                    else if (errorDetail.message != null)
                    {
                        if (errorDetail.message.ToLower().Equals("invalid request - see details"))
                        {
                            msg = "PayPal returned an unknown error.  Please carefully check the values you have entered.";
                        }
                        else
                        {
                            msg = $"Error Message: {errorDetail.message}";
                        }
                    }
                    else if (errorDetail.error != null && errorDetail.error_description != null)
                    {
                        msg = $"Error Code: {errorDetail.error} Error Description: {errorDetail.error_description}";
                    }
                    else
                    {
                        msg = "PayPal returned an unknown error.  Please carefully check the values you have entered.";
                    }
                    Common.API.Logger.Publish(Log.LogLevel.Informational, $"PayPal: {msg}");
                    base.AddNotificationError(msg);

                    //PayPal will produce a valid oauth2 token even if the Merchant ID is wrong.
                    //This will cause a location create to fail with the below error, so add 
                    //an additional message to the errors for clarity.
                    if (msg.ToLower().Contains("subject authentication failed"))
                    {
                        btnBack.Visible = true;
                        btnLocationSubmit.Visible = false;
                        Common.API.Logger.Publish(Log.LogLevel.Informational, $"PayPal: previous error is probably due to bad merchant id value");
                        base.AddNotificationError("Please double-check Merchant ID on previous screen!");
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("?ApiEndPoint=" + (ViewState["ApiEndPoint"] ?? "").ToString()
                            + "&ApiKey=" + (ViewState["ApiKey"] ?? "").ToString()
                            + "&ApiSecret=" + (ViewState["ApiSecret"] ?? "").ToString()
                            + "&MerchantId=" + (ViewState["MerchantId"] ?? "").ToString()
                            + "&BNCode=" + (ViewState["BNCode"] ?? "").ToString());
        }

        protected void btnOAuth2Submit_Click(object sender, EventArgs e)
        {
            try
            {
                Validate("OAuth2");

                if (!Page.IsValid)
                {
                    return;
                }

                GetOAuth2Token();

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void btnLocationSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                Validate("Location");

                if (!Page.IsValid)
                {
                    return;
                }

                GetLocations();

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private NameValueCollection PayPalAssertionHeader
        {
            get
            {
                try
                {
                    //Build Auth Assertion header
                    string auth1 = "{\"alg\":\"none\"}";
                    string auth2 = $"{{\"payer_id\":\"{MerchantId}\",\"iss\":\"{ApiKey}\"}}";
                    string encryptedAuth1 = Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes(auth1));
                    string encryptedAuth2 = Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes(auth2));
                    Common.API.Logger.Publish(Log.LogLevel.Informational, $"PayPalLocations: PayPalAssertionHeader created from MerchantId {MerchantId} and ApiKey {ApiKey}");

                    return new NameValueCollection
                    {
                        { "PayPal-Auth-Assertion", encryptedAuth1 + "." + encryptedAuth2 + "." }
                    };
                }
                catch (Exception ex)
                {
                    Common.API.Logger.Publish(ex);
                    return null;
                }

            }
        }

        private Object CallAPI<T>(string url, string method, NameValueCollection headers = null, string data = null)
        {

            string content = string.Empty;

            try
            {
                Type returnType = typeof(T);

                //if not a recursive call to get OAuth token AND 
                //the OAuth token requires an update, then get an OAuth token 
                if (returnType != typeof(OAuth2) &&
                    (OAuth2 == null || OAuth2.expiration_time < DateTime.Now.AddSeconds(-60)))
                {
                    Object apiResult = CallAPI<OAuth2>($"{ApiEndPoint}/{ENDPOINT_OAUTH2_TOKEN}", METHOD_POST, null, "grant_type=client_credentials");
                    if (apiResult.GetType() == typeof(OAuth2))
                    {
                        Common.API.Logger.Publish(Log.LogLevel.Informational, $"PayPalLocations: Got OAuth2 token");
                    }
                    else
                    {
                        Common.API.Logger.Publish(Log.LogLevel.Informational, "PayPalLocations: unable to get OAuth2 token");
                        throw new Exception("Unable to obtain an OAuth2 token from PayPal");
                    }
                }

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);

                if (returnType == typeof(OAuth2))
                {
                    byte[] encBytes = ASCIIEncoding.ASCII.GetBytes(ApiKey + ":" + ApiSecret);
                    string accessToken = Convert.ToBase64String(encBytes);
                    request.ContentType = "application/x-www-form-urlencoded";
                    request.Headers.Add("Authorization", $"Basic {accessToken}");
                }
                else
                {
                    request.Headers.Add("Cache-Control", "no-cache");
                    request.Headers.Add("Accept-Language", "en-us");
                    request.ContentType = "application/json";
                    request.Headers.Add("Authorization", $"{OAuth2.token_type} {OAuth2.access_token}");
                }

                //Stuff in call-specific headers
                if (headers != null)
                {
                    request.Headers.Add(headers);
                }

                request.Timeout = RequestTimeout;
                request.Method = method.ToUpper();
                request.UserAgent = "NEXTEP.Gateway.Web.SystemManagement.PayPalLocations";
                request.AutomaticDecompression = DecompressionMethods.Deflate | DecompressionMethods.GZip;

                if (request.Method.Equals(METHOD_POST) && data != null)
                {
                    ASCIIEncoding encoder = new ASCIIEncoding();
                    byte[] bdata = encoder.GetBytes(data);
                    request.ContentLength = bdata.Length;
                    request.GetRequestStream().Write(bdata, 0, bdata.Length);
                }

                HttpStatusCode respStatusCode = HttpStatusCode.OK;
                using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
                {
                    respStatusCode = response.StatusCode;
                    using (Stream stream = response.GetResponseStream())
                    {
                        using (StreamReader sr = new StreamReader(stream))
                        {
                            content = sr.ReadToEnd();
                            Common.API.Logger.Publish(Log.LogLevel.Debug, $"PayPalLocations: Web Response Raw Data Received={content}");
                        }
                    }
                }

                JObject jsonResult = JObject.Parse(content);

                if (returnType == typeof(LocationsResult))
                {
                    return new LocationsResult(jsonResult, respStatusCode);
                }
                else if (returnType == typeof(OAuth2))
                {
                    return new OAuth2(jsonResult);
                }

                return jsonResult;

            }
            catch (WebException wex)
            {
                try
                {
                    using (StreamReader sr = new StreamReader(wex.Response.GetResponseStream()))
                    {
                        content = sr.ReadToEnd();
                        Common.API.Logger.Publish(Log.LogLevel.Informational, $"PayPalLocations: Web Exception Raw Data Received={content}");
                    }

                    JObject errObject = JObject.Parse(content);
                    ErrorResult err = new ErrorResult
                    {
                        HttpStatusCode = (wex.Response as HttpWebResponse)?.StatusCode,
                        ErrorDetail = JsonConvert.DeserializeObject<ErrorDetail>(content)
                    };

                    Common.API.Logger.Publish(Log.LogLevel.Informational, $"PayPalLocations: Web Exception StatusCode={err.HttpStatusCode}");
                    return err;
                }
                catch
                {
                    HttpWebResponse webResponse = wex.Response as HttpWebResponse;
                    Common.API.Logger.Publish(Log.LogLevel.Informational, $"PayPalLocations: Web Exception StatusCode='{webResponse.StatusCode}', Descr='{webResponse.StatusDescription}'");
                }
                throw;
            }
            catch (Exception ex)
            {                         
                ErrorResult err = new ErrorResult
                {
                    HttpStatusCode = HttpStatusCode.BadRequest,
                    ErrorDetail = new ErrorDetail
                    {
                        message = ex.Message,
                        error_description = ex.Message,
                        error = "Exception in API Call",
                        errorCode = "",
                        errorType = "",
                    }
                };

                Common.API.Logger.Publish(ex);
                return err;
            }

        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.SystemManagement_Access; }
        }
        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {

        }

    }

    /* Data classes */

    public class ErrorResult
    {
        public HttpStatusCode? HttpStatusCode { get; set; }
        public ErrorDetail ErrorDetail { get; set; }
    };

    public class ErrorDetail
    {
        public string correlationId { get; set; }
        public string errorCode { get; set; }

        public string message { get; set; }
        public string developerMessage { get; set; }
        public string errorType { get; set; }
        public string error { get; set; }
        public string error_description { get; set; }
    }

    public class OAuth2
    {
        public string scope { get; set; }
        public string access_token { get; set; }
        public string token_type { get; set; }
        public string app_id { get; set; }
        public double expires_in { get; set; }
        public string nonce { get; set; }
        public DateTime expiration_time { get; set; }

        public OAuth2(JObject jobj)
        {
            string expriresin = jobj["expires_in"].ToString();
            double expSecs = double.Parse(expriresin);

            DateTime expTime = DateTime.Now.AddSeconds(expSecs);

            scope = jobj["scope"].ToString();
            access_token = jobj["access_token"].ToString();
            token_type = jobj["token_type"].ToString();
            app_id = jobj["app_id"].ToString();
            expires_in = expSecs;
            nonce = jobj["nonce"].ToString();
            expiration_time = expTime;
        }
    }

    [DataContract]
    public class address
    {
        [DataMember]
        public string line1 { get; set; }
        [DataMember]
        public string city { get; set; }
        [DataMember]
        public string state { get; set; }
        [DataMember]
        public string postalCode { get; set; }
        [DataMember]
        public string country { get; set; }
    }

    [DataContract]
    public class LocationsRequest
    {
        [DataMember]
        public string name { get; set; }
        [DataMember]
        public string internalName { get; set; }
        [DataMember]
        public string mobility { get; set; }
        [DataMember]
        public address address { get; set; }
        [DataMember]
        decimal latitude { get; set; }
        [DataMember]
        decimal longitude { get; set; }
        [DataMember]
        public string tabType { get; set; }
        [DataMember]
        public string availability { get; set; }
        [DataMember]
        public string gratuityType { get; set; }

        public LocationsRequest(string addr1, string city, string state, string postalCode, string countryCode, string name, string internalName, decimal longitude, decimal latitude)
        {

            this.name = name;
            this.internalName = internalName;
            mobility = "fixed";
            address = new address()
            {
                line1 = addr1,
                city = city,
                state = state,
                postalCode = postalCode,
                country = countryCode
            };
            this.latitude = latitude;
            this.longitude = longitude;
            tabType = "none";
            availability = "open";
            gratuityType = "STANDARD";

        }

    }

    [DataContract]
    public class LocationsResult
    {

        [DataMember]
        public string id { get; set; }
        [DataMember]
        public string status { get; set; }
        public HttpStatusCode httpStatusCode;

        public LocationsResult(JObject jobj, HttpStatusCode statusCode)
        {
            httpStatusCode = statusCode;
            if (httpStatusCode == HttpStatusCode.Created)
            {
                id = jobj["id"].ToString();
                status = jobj["status"].ToString();
            }
        }
    }

}