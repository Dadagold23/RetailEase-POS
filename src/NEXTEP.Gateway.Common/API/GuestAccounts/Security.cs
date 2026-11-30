using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class Security
    {

        public static string LockPassword(string password, bool isSHA1)
        {
            int saltLength = (isSHA1 ? 16 : 32);
            byte[] salt = new byte[saltLength];
            RNGCryptoServiceProvider.Create().GetBytes(salt);
            return LockPasswordWithSalt(password, salt, isSHA1);
        }

        public static string LockPasswordWithSalt(string password, byte[] salt, bool isSHA1)
        {
            // Convert the plain string password into bytes
            byte[] plainTextBytes = System.Text.UnicodeEncoding.Unicode.GetBytes(password);

            // Append salt to password before hashing
            byte[] combinedBytes = new byte[plainTextBytes.Length + salt.Length];
            if (isSHA1)
            {
                //for asp.net default sha1 the salt is packed in first then the result is hashed
                Buffer.BlockCopy(salt, 0, combinedBytes, 0, salt.Length);
                Buffer.BlockCopy(plainTextBytes, 0, combinedBytes, salt.Length, plainTextBytes.Length);
            }
            else
            {
                //for our more secure default the salt is packed on the end then the result is hashed
                Buffer.BlockCopy(plainTextBytes, 0, combinedBytes, 0, plainTextBytes.Length);
                Buffer.BlockCopy(salt, 0, combinedBytes, plainTextBytes.Length, salt.Length);
            }

            HashAlgorithm hashAlgo = null;

            // Create hash for the password+salt (or salt+password if sha1)           
            if (isSHA1)
            {
                hashAlgo = new SHA1Managed();
            }
            else
            {
                hashAlgo = new SHA256Managed();
            }

            byte[] hash = hashAlgo.ComputeHash(combinedBytes);

            // Append the salt to the hash of hte password and salt
            byte[] hashPlusSalt = new byte[hash.Length + salt.Length];
            System.Buffer.BlockCopy(hash, 0, hashPlusSalt, 0, hash.Length);
            System.Buffer.BlockCopy(salt, 0, hashPlusSalt, hash.Length, salt.Length);

            return Convert.ToBase64String(hashPlusSalt);
        }

        /// <summary>
        /// returns true if the clear text password matches the hashed password
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        public static bool CompareClearToHashed(string password, string hashedPassword, bool isSHA1)
        {
            byte[] hashedWithSalt = Convert.FromBase64String(hashedPassword);
            //pull out salt (last 16 bytes if sha1 else it is 32 bytes)
            int saltLength = (isSHA1 ? 16 : 32);
            byte[] salt = new byte[saltLength];
            System.Buffer.BlockCopy(hashedWithSalt, hashedWithSalt.Length - saltLength, salt, 0, saltLength);

            string lockedPassword = LockPasswordWithSalt(password, salt, isSHA1);

            //Log.Logger.Publish(NEXTEP.Log.LogLevel.Debug, "compare. password: " + password + ", hashed: " + hashedPassword + ", locked: " + lockedPassword);

            return (lockedPassword == hashedPassword);
        }


        private const string PWD_ALLOWED_CHARS = "abcdefghijkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ0123456789";
        private const string PWD_ALLOWED_CHARS_NUMERIC = "0123456789";

        public static string GenerateNewPassword(int length, bool numericOnly)
        {
            System.Text.ASCIIEncoding encoder = new System.Text.ASCIIEncoding();

            byte[] allowed;
            if (numericOnly)
            {
                allowed = encoder.GetBytes(PWD_ALLOWED_CHARS_NUMERIC);
            }
            else
            {
                allowed = encoder.GetBytes(PWD_ALLOWED_CHARS);
            }
            int chars;
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            byte[] rand = new byte[length];

            rng.GetBytes(rand);
            chars = allowed.Length;

            byte[] output = new byte[length];
            for (int i = 0; i < length; i++)
            {
                output[i] = allowed[rand[i] % chars];
            }

            return encoder.GetString(output);
        }
    }
}
