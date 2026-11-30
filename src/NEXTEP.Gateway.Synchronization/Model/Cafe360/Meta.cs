using Newtonsoft.Json;

namespace NEXTEP.Gateway.Synchronization.Model.Cafe360
{
    public class Meta
    {
        [JsonProperty("plu")]
        public string Plu { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }
    }
}