using Newtonsoft.Json;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Synchronization.Model.Cafe360
{
    public class SiteData
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("locations")]
        public List<Location> Locations { get; set; }

        public static SiteData FromJson(string json) => JsonConvert.DeserializeObject<SiteData>(json);
    }
}