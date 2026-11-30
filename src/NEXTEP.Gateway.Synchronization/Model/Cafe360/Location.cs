using Newtonsoft.Json;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Synchronization.Model.Cafe360
{
    public class Location
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("meta")]
        public Meta Meta { get; set; }

        [JsonProperty("brands")]
        public List<Brand> Brands { get; set; }
    }
}