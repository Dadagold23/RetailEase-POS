using Newtonsoft.Json;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Synchronization.Model.Cafe360
{
    public class MenuData
    {
        [JsonProperty("label")]
        public Label Label { get; set; }

        [JsonProperty("groups")]
        public List<Group> Groups { get; set; }

        public static MenuData FromJson(string json) => JsonConvert.DeserializeObject<MenuData>(json);
    }
}