using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Repository.DataTransferObjects
{
    public class UrlDataDto
    {
        public int UrlShortenerId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid LocationId { get; set; }
        public NEXTEP.Gateway.Common.Access.UrlShorten.UrlShortenUsageType Usage { get; set; }
        public int ReferenceId { get; set; }
        public string ReferenceValue { get; set; }
    }
}
