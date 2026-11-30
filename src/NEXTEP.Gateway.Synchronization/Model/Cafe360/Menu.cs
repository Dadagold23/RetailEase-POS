using Newtonsoft.Json;

namespace NEXTEP.Gateway.Synchronization.Model.Cafe360
{
    public class Menu
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("label")]
        public Label Label { get; set; }
    }
}