using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Common.Provider.Radius
{
    /// <summary>
    /// Joe Maslanka: 
    /// I took all this code from here: http://www.freeradius.org
    /// I modified is quite a bit to make the code fit our standards and cleaned it. 
    /// </summary>
    public class RadiusClient
    {
        public enum AuthenticationResponseType
        {
            UnableToConnect,
            Success,
            Failure
        }

        private const int UDP_TTL = 20;

        public List<RadiusAttribute> AttributeList { get; private set; }

        private byte[] _requestAuthorization = new byte[16];
        private int _clientIdentifier;

        public string SharedSecret { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Server { get; set; }
        public int Port { get; set; }
        public int ResponseTimeout { get; set; }


        public RadiusClient(string server, string sharedSecret, string username, string password, int responseTimeout)
        {
            Server = server;
            SharedSecret = sharedSecret;
            UserName = username;
            Password = password;

            ResponseTimeout = responseTimeout;
            Port = 1812;
            AttributeList = new List<RadiusAttribute>();
        }

        public AuthenticationResponseType Authenticate()
        {
            /*
             * 0                   1                   2                   3
             * 0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0 1
             * +-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+
             * |     Code      |  Identifier   |            Length             |
             * +-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+
             * |                                                               |
             * |                         Authenticator                         |
             * |                                                               |
             * |                                                               |
             * +-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+
             * |  Attributes ...
             * +-+-+-+-+-+-+-+-+-+-+-+-+-
             * 
             * 
             * CODE (1 byte): 
             *  The type of the Radius packet.
             *  packets with an invalid code will be discarded.
             *    1 = Access-Request
             *    2 = Access-Accept
             *    3 = Access-Reject
             *   11 = Access-Challenge
             *   12 = Status-Server (exp.)
             *   13 = Status-Client (exp.)
             *  255 = reserved
             * 
             * IDENTIFIER (1 byte):
             *  Is the same in Request and Reply.
             *  (Random Number from 1..254)
             * 
             * LENGTH (2 byte):
             *  Length of the packet in BYTE over:
             *  Code, Identifier, Length, Authenticator and Attribute(s)
             *  - Bytes which excess the length, will be cut.
             *  - packets smaller then the length will be discarded by the server.
             * 
             * AUTHENTICATOR (16 byte):
             *  16-byte random number 
             *  Used for the encryption of the user-password
             * 
             * ATTRIBUTES (dynamic length):
             *  0                   1                   2
             *  0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0
             * +-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-
             * |      Type     |    Length     |  Value ...
             * +-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-
             * 
             *  - User Password = Type 2 (String)
             *  A complete Attribute-List: http://www.freeradius.org/rfc/attributes.html
             * 
             * */

            AuthenticationResponseType response = AuthenticationResponseType.Failure;

            try
            {
                Logger.Publish(Log.LogLevel.Informational, "Radius authentication request for user: " + UserName);
                byte code = 1; // Access-Request
                
                Random ranNumber = new Random();
                byte identifier = Convert.ToByte(ranNumber.Next(0, 32000) % 256);
                _clientIdentifier = identifier;
                GenerateRA(); //Should be a random number!!!
                
                // Assemble Attribute User-Name (Type = 1) and put it in the list
                SetAttribute(1, UserName);

                // Assemble Attribute User-Password (Type = 2) and put it in the list
                SetAttribute(2, RadiusCrypto.GeneratePAP_PW(Password, SharedSecret, _requestAuthorization));

                // Assemble complete Radius packet:
                // 1.) Determine the length of the packet (in bytes)
                //     Code, ID & length = 4 Bytes
                //******************************************************************************
                int pAttrLength = 0;
                foreach (RadiusAttribute pCurrAttr in AttributeList)
                {
                    pAttrLength += pCurrAttr.Packet.Length;
                }

                int pLength = 4 + _requestAuthorization.Length + pAttrLength;
                //******************************************************************************
                int pOffset = 0;
                // 2.) Creating empty byte Array with the calculated length
                byte[] radiusPacket = new byte[pLength];

                // 3.) Copy the packet-parts to the packet
                // 3.1) the Code from pCode
                radiusPacket[0] = code;

                // 3.2) The identifier from pIdentifier
                radiusPacket[1] = identifier;
                pOffset = 1;

                // 3.3) The packet length (2 Byte)
                // ENDIANESS PROBLEM !!! CAUTION
                byte[] packetLen = RadiusUtility.IntToByteArray(pLength);
                Array.Copy(packetLen, 0, radiusPacket, pOffset + 1, 2);
                pOffset = pOffset + 2;

                // 3.4) The RA from _rA            
                //Array.Copy(System.Text.Encoding.ASCII.GetBytes(_rA), 0, _rAdiuspacket, pOffset + 1, _rA.Length);
                Array.Copy(_requestAuthorization, 0, radiusPacket, pOffset + 1, _requestAuthorization.Length);
                pOffset = pOffset + _requestAuthorization.Length;

                // 3.5) Add Radius Attributes to packet
                foreach (RadiusAttribute pCurrAttr in AttributeList)
                {
                    Array.Copy(pCurrAttr.Packet, 0, radiusPacket, pOffset + 1, pCurrAttr.Packet.Length);
                    pOffset += pCurrAttr.Packet.Length;
                }


                System.Net.Sockets.UdpClient client = new System.Net.Sockets.UdpClient();
                client.Client.SendTimeout = ResponseTimeout;
                client.Client.ReceiveTimeout = ResponseTimeout;

                client.Ttl = UDP_TTL;
                try
                {
                    client.Connect(Server, Port);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                    return AuthenticationResponseType.UnableToConnect;
                }

                client.Send(radiusPacket, radiusPacket.Length);

                System.Net.IPEndPoint RemoteIpEndPoint = new System.Net.IPEndPoint(System.Net.IPAddress.Any, 0);
                Byte[] receiveBytes = client.Receive(ref RemoteIpEndPoint);

                client.Close();

                return ProcessServerResponse(receiveBytes);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            Logger.Publish(Log.LogLevel.Informational, "Radius authentication response for user: " + UserName + ", response: " + response.ToString());
                
            return response;
        }

        private void GenerateRA()
        {
            Random randonNumber = new Random();
            for (int i = 0; i < 15; i++)
            {
                _requestAuthorization[i] = Convert.ToByte(1 + randonNumber.Next() % 255);
                randonNumber.Next();
            }
        }

        public void SetAttribute(byte type, string val)
        {
            if (AttributeExists(type) != -1)
            {
                RemoveAttribute(type);
            }

            RadiusAttribute attribute = new RadiusAttribute(type, val);
            if (attribute.Index != 0)
            {
                AttributeList.Add(attribute);
            }
        }

        private void SetAttribute(byte type, byte[] val)
        {
            if (AttributeExists(type) != -1)
            {
                RemoveAttribute(type);
            }

            RadiusAttribute attribute = new RadiusAttribute(type, val);
            AttributeList.Add(attribute);
        }

        public bool RemoveAttribute(byte type)
        {
            bool removed = false;
            // DebugOutput("Trying to remove Attribute " + Type + " from Attribute list ... ");
            int attrPos = AttributeExists(type);

            if (attrPos != -1)
            {
                AttributeList.RemoveAt(attrPos);
                removed = true;
            }

            return removed;
        }

        public int AttributeExists(byte type)
        {
            int foundPos = -1;
            int x = 0;

            while (x != AttributeList.Count && foundPos == -1)
            {
                if (((RadiusAttribute)AttributeList[x]).Index == type)
                {
                    foundPos = x;
                }
                x++;
            }

            return foundPos;
        }

        private AuthenticationResponseType ProcessServerResponse(byte[] receivedBytes)
        {
            AuthenticationResponseType response = AuthenticationResponseType.Failure;
            int actualResponseCode = 0;

            // Processing of received Radius packet
            int packetLen = receivedBytes.Length;
            int code = 0; ;
            int identifier = 0;
            int length = 0;
            bool errorOccured = false;


            // 1. Case: No packet data (no received data) --> Communication error
            if (packetLen == 0)
            {
                response = AuthenticationResponseType.Failure;
            }
            else // there is packet data
            {
                // Checking the Radius Code (first Bit) and the minimum packet length of 20 bytes
                if (packetLen >= 20)
                {
                    code = receivedBytes[0];
                    // DebugOutput("Code (Radius-Response): " + pCode.ToString());
                    switch (code)
                    {
                        case 2:
                            response = AuthenticationResponseType.Success;
                            break;
                        case 3:
                            actualResponseCode = -4;
                            break;
                    }
                }
                else
                {
                    actualResponseCode = -3;
                    errorOccured = true;
                }

                // Checking Radius identifier. The request identifier (_clientIdentifier) must be equal to
                // the response identifier of the radius server.
                if (packetLen >= 20 && !errorOccured)
                {
                    identifier = receivedBytes[1];
                    // DebugOutput("Identifier (Radius-Response): " + pIdentifier.ToString());
                    if (identifier != _clientIdentifier)
                    {
                        actualResponseCode = -5;
                        errorOccured = true;
                    }
                }
                else
                {
                    actualResponseCode = -3;
                    errorOccured = true;
                }

                // Checking the length field of the packet. This value must be equal to the byteArray length
                // "receivedBytes.Length"
                if (packetLen >= 20 && !errorOccured)
                {
                    length = receivedBytes[2] + receivedBytes[3];
                    //  DebugOutput("packet Length (Radius-Response): " + pLen.ToString());
                    if (length != packetLen)
                    {
                        actualResponseCode = -6;
                        errorOccured = true;
                    }
                }
                else
                {
                    actualResponseCode = -3;
                    errorOccured = true;
                }

                // Checking the Response Authenticator (bytes 4-20)
                // The Response Authenticator must be equal to the following:
                // MD5(Code+ID+Length+RequestAuth+Attributes+Secret)
                // NOT WORKING YET !!!!

                if (packetLen >= 20 && !errorOccured)
                {
                    //TODO: get code to put here to validate authenticator
                    // Calculating Response Authenticator
                    /*
                    string pRespAuthString_Calculated = 2 + pIdentifier.ToString() + "60" +
                                                        Encoding.Default.GetString(_rA) +
                                                        Encoding.Default.GetString(GetAttr_Username()) +
                                                        Encoding.Default.GetString(GetAttr_Password()) +
                                                        Encoding.Default.GetString(GetAttr_NASIP()) +
                                                        pSSecret;
                 

                    // Creating the MD5Sum of the calculated Response Authenticator
                    MD5 md5 = new MD5CryptoServiceProvider();
                    byte[] pMD5RespAuth_Calc = md5.ComputeHash(System.Text.Encoding.Default.GetBytes(pRespAuthString_Calculated));
                    DebugOutput("Calculated Response Authenticator (Radius-Response): " + ToHexString(pMD5RespAuth_Calc));
                    string temp1 = ToHexString(pMD5RespAuth_Calc);

                    // Getting the Response Authenticator from the received packet
                    byte[] temp = new byte[16];
                    Array.Copy(receivedBytes, 4, temp, 0, 16);

                    byte[] pMD5RespAuth_Data = md5.ComputeHash(temp);
                    DebugOutput("Received Response Authenticator (Radius-Response): " + ToHexString(pMD5RespAuth_Data));
                    string temp2 = ToHexString(pMD5RespAuth_Data);
                     */

                }
                else
                {
                    actualResponseCode = -3;
                    errorOccured = true;
                }
            }

            if (errorOccured)
            {
                Logger.Publish(Log.LogLevel.Informational, "Radius error response code: " + actualResponseCode.ToString());
            }

            return response;
        }
    }
}
