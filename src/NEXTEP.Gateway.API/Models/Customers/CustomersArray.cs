using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NEXTEP.Gateway.API.Models.Customers
{
    /// <summary>
    /// Customers Array
    /// </summary>
    public class CustomersArray
    {
        public Customer[] Customers { get; set; }
    }

    /// <summary>
    /// Customer
    /// </summary>
    public class Customer
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}