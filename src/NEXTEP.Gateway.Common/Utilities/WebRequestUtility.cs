using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.Utilities
{
    public static class WebRequestUtility
    {
        public static string WriteRequest(this HttpWebRequest request)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                sb.AppendLine("Request:");
                sb.Append($"Method: { request.Method }, ");
                sb.Append($"RequestUri: {request.RequestUri.AbsoluteUri}, ");
                sb.Append($"Version: {request.ProtocolVersion}, ");
                sb.Append($"Content: {request.ContentType}, ");
                sb.Append(Environment.NewLine);
                sb.Append($"Headers:");
                sb.Append(request.Headers);
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(ex);
            }

            return sb.ToString();
        }

        public static string WriteResponse(this HttpWebResponse response)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                sb.AppendLine("Response:");
                sb.Append($"StatusCode: {response.StatusCode}, ");
                sb.Append($"ReasonPhrase: {response.StatusDescription}, ");
                sb.Append($"Version: {response.ProtocolVersion}, ");
                sb.Append($"Content: {response.ContentType}, ");
                sb.Append(Environment.NewLine);
                sb.Append($"Headers:");
                sb.Append(response.Headers);
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }

            return sb.ToString();
        }
    }
}
