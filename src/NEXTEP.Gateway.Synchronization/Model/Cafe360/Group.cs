using Newtonsoft.Json;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Synchronization.Model.Cafe360
{
    public class Group
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("items")]
        public List<Item> Items { get; set; }
    }
}