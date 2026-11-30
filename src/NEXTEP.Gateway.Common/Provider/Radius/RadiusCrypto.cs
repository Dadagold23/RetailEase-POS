using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Security.Cryptography;


namespace NEXTEP.Gateway.Common.Provider.Radius
{
    public class RadiusCrypto
    {
        public static byte[] GeneratePAP_PW(string clearTextPW, string sharedSecret, byte[] requestAuthenticator)
        {
            /* Generates the Encrypted Password (c) for the data paket 
             * 1.) Split the userpassword (P) in 128 bit / 16 byte blocks (p1 .. pn)
             *     if the last block is not devidable by 16, pad it with "0"
             * 2.) XOR these Blocks with the MD5 of the SharedSecret (S) and the Request Authenticator (RA)
             *     c1 = p1 XOR MD5(S + RA)
             *     c2 = p2 XOR MD5(S + c1)
             *     cn = pn XOR MD5(S + cn-1)
             *     
             *     c  = c1 + c2 + ... + cn (Concat)
             * 
             */

            // Initially the MD5 is taken over the Shared Secret and the Request Authenticator
            string keyRA = sharedSecret + Encoding.Default.GetString(requestAuthenticator);
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] md5Sum = md5.ComputeHash(System.Text.Encoding.Default.GetBytes(keyRA));
            string md5String = RadiusUtility.ToHexString(md5Sum);

            // Determine how many rounds are needed for authentication
            int crounds = clearTextPW.Length / 16;
            if (clearTextPW.Length % 16 != 0) { crounds++; }


            byte[] result = new byte[crounds * 16];
            for (int j = 0; j < crounds; j++)
            {
                int pm;
                int pp;

                //Split the password in 16byte chunks
                string roundPW = "";
                if (clearTextPW.Length < (j + 1) * 16) { roundPW = clearTextPW.Substring(j * 16, clearTextPW.Length - j * 16); }
                else { roundPW = clearTextPW.Substring(j * 16, 16); }

                for (int i = 0; i <= 15; i++)
                {
                    if (2 * i > md5String.Length) { pm = 0; } else { pm = System.Convert.ToInt32(md5String.Substring(2 * i, 2), 16); }
                    if (i >= roundPW.Length) { pp = 0; } else { pp = (int)roundPW[i]; }
                    int pc = pm ^ pp;
                    result[(j * 16) + i] = (byte)pc;
                } //for (int i = 0; i <= 15; i++)


                //Determine the next MD5 Sum MD5(S + cn-1)
                byte[] cn1 = new byte[16];
                Array.Copy(result, j * 16, cn1, 0, 16);
                string keyCN1 = sharedSecret + Encoding.Default.GetString(cn1);
                md5 = new MD5CryptoServiceProvider();
                md5Sum = md5.ComputeHash(System.Text.Encoding.Default.GetBytes(keyCN1));
                md5String = RadiusUtility.ToHexString(md5Sum);
            }

            return result;
        }

        public static byte[] CalcResponseAuth(byte[] ReceivedBytes)
        {
            byte[] temp = new byte[3];
            return temp;
        }
    }
}
