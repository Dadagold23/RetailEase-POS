using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.Commands
{
	public class RequestEmployeeData : BaseCommand
    {
        public override void Parse()
        {
			string lastPublish = string.Empty;
            try
            {
                //Employee Schedule
                lastPublish = "Employee Schedule";
                NEXTEP.Gateway.Common.API.EmployeeSchedule.PublishToServer(Location.CompanyId, LocationIdentifier);
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Error during employee data publishing for location" + LocationIdentifier + " attempted to publish " + lastPublish);
                Log.Logger.Publish(ex);
                //logged the failure, don't let it bother the next publish
            }

            try
            {
                //Employees
                lastPublish = "Employees";
                NEXTEP.Gateway.Common.API.Employee.PublishEmployees(Location.CompanyId, LocationIdentifier);
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Error during employee data publishing for location" + LocationIdentifier + " attempted to publish " + lastPublish);
                Log.Logger.Publish(ex);
                //logged the failure, don't let it bother the next publish
            }

            try
            {
                //Employee Security
                lastPublish = "Employee Security";
                NEXTEP.Gateway.Common.API.EmployeeRole.PublishRoles(Location);
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Error during employee data publishing for location" + LocationIdentifier + " attempted to publish " + lastPublish);
                Log.Logger.Publish(ex);
                //logged the failure, don't let it bother the next publish
            }
        }
    }
}
