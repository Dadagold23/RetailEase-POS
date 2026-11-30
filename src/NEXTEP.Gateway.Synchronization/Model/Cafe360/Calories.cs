using Newtonsoft.Json;

namespace NEXTEP.Gateway.Synchronization.Model.Cafe360
{
    public class Calories
    {
        [JsonProperty("amount")]
        public string Amount { get; set; }
    }
}