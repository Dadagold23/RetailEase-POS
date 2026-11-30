using Newtonsoft.Json;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Synchronization.Model.Cafe360
{
    public class Option
    {
        [JsonProperty("label")]
        public Label Label { get; set; }

        [JsonProperty("items")]
        public List<Item> Items { get; set; }
    }
}