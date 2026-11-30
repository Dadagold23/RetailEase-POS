using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;

namespace NEXTEP.Gateway.Common.Provider.Radius
{

    public class RadiusUtility
    {
        public static IPAddress GetCurrentIP()
        {
            byte[] ipBytes = new byte[4];
            string HostName = System.Net.Dns.GetHostEntry("127.0.0.1").HostName;
            IPHostEntry local = System.Net.Dns.GetHostEntry(HostName);

            if (local.AddressList.Length > 0)
            {
                ipBytes = local.AddressList[0].GetAddressBytes();
            }
            else
            {
                ipBytes = IPAddress.Loopback.GetAddressBytes();
            }

            IPAddress returnIP = new IPAddress(ipBytes);
            return returnIP;
        }

        public static string ToHexString(byte[] bytes)
        {
            char[] hexDigits = { '0', '1', '2', '3', '4', '5', '6', '7',
                                 '8', '9', 'A', 'B', 'C', 'D', 'E', 'F'};


            char[] chars = new char[bytes.Length * 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                int b = bytes[i];
                chars[i * 2] = hexDigits[b >> 4];
                chars[i * 2 + 1] = hexDigits[b & 0xF];
            }
            return new string(chars);
        }

        public static byte[] IntToByteArray(int value)
        {
            byte[] littleendian = BitConverter.GetBytes((short)value);
            return new byte[] { littleendian[1], littleendian[0] };
        }

        public static string Code2Message(int messageCode)
        {
            switch (messageCode)
            {
                case 0: return "Authentication successful";
                case -1: return "Communication trouble. Is the server reachable? Maybe the shared secret is wrong";
                case -2: return "Communication trouble. The remote host refused the connection (maybe a timeout)";
                case -3: return "Packet length from the server is too small. Minimum is 20 bytes";
                case -4: return "The server rejected you authentication request";
                case -5: return "The response identifier does not match the request identifier";
                case -6: return "The packet length from the server is incorrect";
            }

            return messageCode.ToString();
        }

        public static string TypeToString(byte type)
        {
            switch (type)
            {
                case 1: return "User-Name";
                case 2: return "User-Password";
                case 3: return "CHAP-Password";
                case 4: return "NAS-IP-Address";
                case 5: return "NAS-Port";
                case 6: return "Service-Type";
                case 8: return "Framed-IP-Address";
                case 11: return "Filter-Id";
                case 20: return "Callback-Id";
                case 31: return "Calling-Station-Id";
                case 32: return "NAS-Identifier";
                case 87: return "NAS-Port-ID";
            }
            return "unknown error: " + type.ToString(); ;
        }
    } 
}
