using Newtonsoft.Json;

namespace NEXTEP.Gateway.Synchronization.Model.Cafe360
{
    public class Price
    {
        [JsonProperty("amount")]
        public decimal Amount { get; set; }
    }
}