using Newtonsoft.Json;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Synchronization.Model.Cafe360
{
    public class Item
    {
        [JsonProperty("label")]
        public Label Label { get; set; }

        [JsonProperty("description")]
        public Label Description { get; set; }

        [JsonProperty("is")]
        public Is Is { get; set; }

        [JsonProperty("nutrition")]
        public Nutrition Nutrition { get; set; }

        [JsonProperty("meta")]
        public Meta Meta { get; set; }

        [JsonProperty("price")]
        public Price Price { get; set; }

        [JsonProperty("options")]
        public List<Option> Options { get; set; }
    }
}