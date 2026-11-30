using System;

namespace NEXTEP.Gateway.Common.Repository.DataTransferObjects
{
    public class LogbookDto
    {
        public string LogbookEntryNote { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
