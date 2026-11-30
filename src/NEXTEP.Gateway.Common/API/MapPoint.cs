using System;
using System.Net.Http;
using System.Net.Http.Headers;
using NEXTEP.Gateway.Common.net.virtualearth.dev;

using System.Xml.Linq;

namespace NEXTEP.Gateway.Common.API
{
	public class MapPoint
	{

		public MapPoint(double lat, double lon)
		{
			_lat = lat;
			_lon = lon;
		}
		
	   
		//TODO: default with troy's lat/long
		private double _lat = 42.605;

		public double Lat
		{
			get { return _lat; }
			set { _lat = value; }
		}

		private double _lon = -83.15;

		public double Lon
		{
			get { return _lon; }
			set { _lon = value; }
		}

		public static MapPoint GetMapPointFromAddress(string address)
		{
			if (!string.IsNullOrEmpty(address))
			{
				try
				{
					string key = NEXTEP.Gateway.Common.Properties.Settings.Default.Maps_API_Key;
					MapPoint mapPoint = null;

					GeocodeRequest geocodeRequest = new GeocodeRequest();

					// Set the credentials using a valid Bing Maps key

					geocodeRequest.Credentials = new Credentials();
					geocodeRequest.Credentials.ApplicationId = key;

					// Set the full address query
					geocodeRequest.Query = address;

					// Set the options to only return high confidence results 
					ConfidenceFilter[] filters = new ConfidenceFilter[1];
					filters[0] = new ConfidenceFilter();
					filters[0].MinimumConfidence = Confidence.Low;

					// Add the filters to the options
					GeocodeOptions geocodeOptions = new GeocodeOptions();
					geocodeOptions.Filters = filters;
					geocodeRequest.Options = geocodeOptions;

					// Make the geocode request

					GeocodeService geocodeService = new GeocodeService();

					GeocodeResponse geocodeResponse = geocodeService.Geocode(geocodeRequest);

					if (geocodeResponse.Results.Length > 0)
					{
						mapPoint = new MapPoint(geocodeResponse.Results[0].Locations[0].Latitude, geocodeResponse.Results[0].Locations[0].Longitude);
					}

					return mapPoint;
				}
				catch (Exception ex)
				{
					Logger.Publish(ex);
				}
			}

			return null;
		}

		public static MapPoint GetMapPointFromAddressNew(string address)
		{
			if (!string.IsNullOrEmpty(address))
			{
				try
				{
					//string key = NEXTEP.Gateway.Common.Properties.Settings.Default.Maps_API_Key;
					string key = "1eJBN_cXp-huAr-4uFRPeimlPPCxWe2XKgOga5onqZA";
					string clientKey = "aa2b67ac-f064-4b4b-8255-06035e3e21ef";
					string baseUri = "https://atlas.microsoft.com/search/address/xml";
					string parameters = $"?subscription-key={key}&api-version=1.0&language=en-US&query={address}";

					string lat = string.Empty;
					string lon = string.Empty;

					using (HttpClient client = new HttpClient())
					{
						string getUri = baseUri + parameters;
						client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("x-ms-client-id", clientKey);
						HttpResponseMessage resp = client.GetAsync(getUri).Result;
						if (resp != null && resp.StatusCode == System.Net.HttpStatusCode.OK)
						{
							var xmlTask = resp.Content.ReadAsStringAsync();
							XDocument doc = new XDocument();
							string xmlStr = xmlTask.Result;
							doc = XDocument.Parse(xmlStr);
							XElement itemElement = doc?.Element("response")?.Element("results")?.Element("item")?.Element("position");
							if (itemElement != null)
							{
								lat = itemElement.Element("lat")?.Value;
								lon = itemElement.Element("lon")?.Value;
							}
						}
					}

					MapPoint mapPoint;

					if (!string.IsNullOrWhiteSpace(lat) && !string.IsNullOrWhiteSpace(lon))
					{
						double latitude;
						double longitude;

						bool latParse = Double.TryParse(lat, out latitude);
						bool lonParse = Double.TryParse(lon, out longitude);

						if (latParse && lonParse)
						{
							mapPoint = new MapPoint(latitude, longitude);
							return mapPoint;
						}						
					}

					return null;
					
				}
				catch (Exception ex)
				{
					Logger.Publish(ex);
				}
			}

			return null;
		}

		public override string ToString()
		{
			return _lat.ToString() + " " + _lon.ToString();
		}
	}
}
