using NEXTEP.Gateway.API.Models.FactorModels;
using System.Collections.Generic;

namespace NEXTEP.Gateway.API.Models.Users
{
    public class UserDetail
    {
        /// <summary>
        /// First name of user
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Last name of user
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Address line 1 for user
        /// </summary>
        public string AddressLine1 { get; set; }
        /// <summary>
        /// Address line 2 for user
        /// </summary>
        public string AddressLine2 { get; set; }
        /// <summary>
        /// City for user
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// State for user
        /// </summary>
        public string State { get; set; }
        /// <summary>
        /// Postal code for user
        /// </summary>
        public string PostalCode { get; set; }
        /// <summary>
        /// Phone for user
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// Email for user
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// List of MFA factors for user
        /// </summary>
        public List<FactorModel> FactorModels { get; set; }
    }
}