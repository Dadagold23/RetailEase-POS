using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Data;

namespace NEXTEP.Gateway.Common.Commands
{
    class MyNextepGetEmployee : BaseCommand
    {
        public override void Parse()
        {
            //parse out the send user name and password...
            string userName = CommandXml.DocumentElement.GetAttribute("username");
            string password = CommandXml.DocumentElement.GetAttribute("password");

            //Try to find a matching employee in Labor Management.
            DataSet employees = NEXTEP.Gateway.Common.API.Employee.GetEmployeesForLocation(this.Company.CompanyId, null, false, null);
            DataRow[] employeeRows = employees.Tables[0].Select("Email='" + userName + "' AND EmployeePIN ='" + password + "'");

            if (employeeRows.Length > 0)
            {
                DataRow employee = employeeRows[0];
                //send the employee back, role is always blank.
                this.ResultString = "<GETEMPLOYEE result='true' firstname='" + employee["FirstName"] + "' lastname='" + employee["LastName"] + "' role='' locationid='" + employee["LocationNumber"] + "' locationname='" + employee["LocationName"] + "' />";
            }
            else
            {
                this.ResultString = "<GETEMPLOYEE result='false' firstname='' lastname='' role='' location='' />";
            }
        }
    }
}