using Newtonsoft.Json;
using System.Collections;

namespace NEXTEP.Gateway.Synchronization.Model.Cafe360
{
    public class Nutrition 
    {
        [JsonProperty("calories")]
        public Calories Calories { get; set; }
    }   
}