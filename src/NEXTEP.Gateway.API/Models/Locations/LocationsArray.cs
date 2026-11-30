using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NEXTEP.Gateway.API.Models.Locations
{
    /// <summary>
    /// Locations Array
    /// </summary>
    public class LocationsArray
    {
        public Location[] Locations { get; set; }
    }

    /// <summary>
    /// Location
    /// </summary>
    public class Location
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
    }
}