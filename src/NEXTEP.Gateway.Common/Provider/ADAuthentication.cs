using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Common.Provider
{
    public class ADAuthentication
    {
        public static UserPrincipal ValidateCredentials(string usernName, string password, string domainServer)
        {
            bool isValid = false;
            try
            {
                Logger.Publish(Log.LogLevel.Informational, "Active Directory authentication request for user: " + usernName + ", server: " + domainServer);
                
                using (PrincipalContext ctx = new PrincipalContext(ContextType.Domain, domainServer))
                {
                    
                    isValid = ctx.ValidateCredentials(usernName, password);
                    if (isValid)
                    {
                        UserPrincipal user = UserPrincipal.FindByIdentity(ctx, usernName);
                        return user;
                    }
                }
            }
            catch(Exception ex)
            {
                API.Logger.Publish(ex);
            }

            Logger.Publish(Log.LogLevel.Informational, "Active Directory authentication response for user: " + usernName + ", success: " + isValid.ToString());
                
            return null;
        }

        public static UserPrincipal GetUser(string userName, string domainServer)
        {
            try
            {
                using (PrincipalContext ctx = new PrincipalContext(ContextType.Domain, domainServer))
                {
                    UserPrincipal user = UserPrincipal.FindByIdentity(ctx, userName);
                    return user;
                }
            }
            catch (Exception ex)
            {
                API.Logger.Publish(ex);
            }

            return null;
        }
    }
}
