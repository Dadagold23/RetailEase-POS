using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;

namespace NEXTEP.Gateway.Areas.SoftwareUpdates.Models
{
    public class ProductModel : BaseSoftwareUpdatesModel
    {
        public Product Product { get; set; }        
    }
}