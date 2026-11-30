using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ProductType ProductType { get; set; }
        public string LastChangeUserEmail { get; set; }        

        public Product()
        {
            Id = 0;
            Name = string.Empty;
            ProductType = ProductType.NotSet;
        }
    }
}