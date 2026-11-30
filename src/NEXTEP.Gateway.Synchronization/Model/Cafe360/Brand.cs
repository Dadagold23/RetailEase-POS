using Newtonsoft.Json;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Synchronization.Model.Cafe360
{
    public class Brand
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("menus")]
        public List<Menu> Menus { get; set; }
    }
}