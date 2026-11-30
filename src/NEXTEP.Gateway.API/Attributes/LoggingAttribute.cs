using NEXTEP.Gateway.Common.API;
using System;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Threading;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace NEXTEP.Gateway.API.Attributes
{
    /// <summary>
    /// Attribute used to log message times and details.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class LoggingAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// Timer used to track message times.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static Stopwatch GetTimer(HttpRequestMessage request)
        {
            const string key = "__timer__";
            if (request.Properties.ContainsKey(key))
            {
                return (Stopwatch)request.Properties[key];
            }
            Stopwatch result = new Stopwatch();
            request.Properties[key] = result;
            return result;
        }

        /// <summary>
        /// When action starts to execute, start the timer. Then, call the main action executing.
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            Logger.Publish(Log.LogLevel.Informational, $"Executing: {actionContext.Request.RequestUri} User:{User()}");
            Stopwatch timer = GetTimer(actionContext.Request);
            timer.Start();
            base.OnActionExecuting(actionContext);
        }

        /// <summary>
        /// After action is finished, log the elapsed time and other details.
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {
            base.OnActionExecuted(actionExecutedContext);
            Stopwatch timer = GetTimer(actionExecutedContext.Request);
            timer.Stop();
            Logger.Publish(Log.LogLevel.Informational, $"Executed: {actionExecutedContext.Request.RequestUri} User:{User()} elapsed time(ms):{timer.ElapsedMilliseconds}");
        }

        private string User()
        {
            try
            {
                ClaimsPrincipal principal = (ClaimsPrincipal)Thread.CurrentPrincipal;
                Claim userClaim = principal.Claims.Where(x => x.Type == ClaimTypes.UserData).FirstOrDefault();
                if (userClaim != null)
                {
                    return userClaim.Value;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            return "Unable to determine user.";
        }
    }
}