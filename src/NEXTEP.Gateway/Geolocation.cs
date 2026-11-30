using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RestSharp;
using NEXTEP.Log;

namespace NEXTEP.Gateway
{
    public class Geolocation
    {
        public string ip { get; set; }
        public string country_code { get; set; }
        public string country_name { get; set; }
        public string region_code { get; set; }
        public string region_name { get; set; }
        public string city { get; set; }
        public string zip_code { get; set; }
        public string time_zone { get; set; }
        public double latitude { get; set; }
        public double longitude { get; set; }
        public int metro_code { get; set; }

        public Geolocation()
        {
        }

        public static Geolocation GetGeolocation(string ipAddress)
        {
            Geolocation location = null;

            RestClient client = new RestClient("http://freegeoip.net/");

            RestRequest request = new RestRequest("json/{ip}", Method.GET);
            request.AddUrlSegment("ip", ipAddress);

            IRestResponse<Geolocation> response = client.Execute<Geolocation>(request);

            Logger.Publish(LogLevel.Informational, "Geolocation Info for IP address {0} and a response code of {1}", ipAddress, response.StatusCode);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                location = response.Data;
            }

            return location;
        }

        public override string ToString()
        {
            return "";
        }
    }
}