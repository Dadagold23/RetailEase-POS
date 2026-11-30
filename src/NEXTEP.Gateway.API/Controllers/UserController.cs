using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Models.Users;
using NEXTEP.Gateway.Common.API;
using System;
using System.Web.Http;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Controller for User information
    /// </summary>
    public class UserController : BaseController
    {
        /// <summary>
        /// </summary>
        /// <returns></returns>
        public IHttpActionResult Get()
        {
            try
            {
                Users user = GetUser();
                UserInformation userInformation = new UserInformation();
                UserDetail userDetail = userInformation.Get(user);
                return Ok(userDetail);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return InternalServerError();
            }
        }
    }
}