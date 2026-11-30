using NEXTEP.Gateway.API.Interfaces;
using NEXTEP.Gateway.API.Models.Customers;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.Data;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class for customers
    /// </summary>
    public class Customers : ICustomers
    {
        /// <summary>
        /// Gets an array of customers
        /// </summary>
        public CustomersArray GetCustomers(Users user, PermissionRights permissionRights)
        {
            CustomersArray customers = new CustomersArray();
            List<Customer> customerList = new List<Customer>();
            
            if (permissionRights != PermissionRights.None)
            {
                DataSet ds = Company.GetAllCompanies(false);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    customerList.Add(GetCustomer(dr));
                }
            }
            else
            {
                if (Guid.TryParse(user.UserId, out Guid userId))
                {
                    DataTable companies = Company.GetCompanyForUser(userId);
                    foreach (DataRow dr in companies?.Rows)
                    {
                        customerList.Add(GetCustomer(dr));
                    }
                }
            }

            customers.Customers = customerList.ToArray();
            return customers;
        }

        private Customer GetCustomer(DataRow companyRow)
        {
            Customer customer = new Customer();
            Company company = Company.GetCompany(companyRow["CompanyId"].ToString());
            customer.Code = company.CompanyIdentifier;
            customer.Name = company.Name;
            return customer;
        }
    }
}