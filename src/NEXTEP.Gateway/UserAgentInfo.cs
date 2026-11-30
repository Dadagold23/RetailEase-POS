using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway
{
    public class UserAgentInfo
    {
        public Users User;
        public string UserAgent;
        public string IP;

        public UserAgentInfo(Users uUser, string sUserAgent, string sIP)
        {
            IP = sIP;
            User = uUser;
            UserAgent = sUserAgent;
        }
    }
}