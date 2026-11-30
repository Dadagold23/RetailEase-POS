
using System;
using System.IO;
using System.Numerics;
using Org.BouncyCastle.Bcpg;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Math;
using NEXTEP.Gateway.Common.API;
using Org.BouncyCastle.Utilities.IO;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class PGP
    {
        private const string PgpPassPhrase = "5bf8e1bf6cb33ed8";
        private const string PgpIdentity = "pgp@xenial.com";
        private const string PgpPrivateKeyFile = @"NextepPrivateKey.asc";
        private const string PgpPublicKeyFile = @"NextepPublicKey.asc";
        private const string keyFileFolder = @"E:\Encryption";

        public PGP()
        {

        }
        public void GenerateKeyPair(string publicKeyFullPath, string privateKeyFullPath)
        {
            if (!File.Exists(publicKeyFullPath) && !File.Exists(privateKeyFullPath))
            {
                IAsymmetricCipherKeyPairGenerator kpg = GeneratorUtilities.GetKeyPairGenerator("RSA");
                kpg.Init(new RsaKeyGenerationParameters(
                    Org.BouncyCastle.Math.BigInteger.ValueOf(0x10001), new SecureRandom(), 1024, 25));

                AsymmetricCipherKeyPair kp = kpg.GenerateKeyPair();
                if (!Directory.Exists(keyFileFolder))
                {
                    Directory.CreateDirectory(keyFileFolder);
                }
                Stream publicOut, privateOut;
                publicOut = File.Create(publicKeyFullPath);
                privateOut = File.Create(privateKeyFullPath);
                ExportKeyPair(privateOut, publicOut, kp.Public, kp.Private, PgpIdentity, PgpPassPhrase.ToCharArray());
                publicOut.Close();
                privateOut.Close();
            }
        }

        private void ExportKeyPair(Stream privateOut, Stream publicOut, AsymmetricKeyParameter publicKey, AsymmetricKeyParameter privateKey, string identity, char[] passPhrase)
        {
            privateOut = CreateArmoredStream(privateOut);
            PgpSecretKey secretKey = new PgpSecretKey(
                PgpSignature.DefaultCertification,
                PublicKeyAlgorithmTag.RsaGeneral,
                publicKey,
                privateKey,
                DateTime.UtcNow,
                identity,
                SymmetricKeyAlgorithmTag.Cast5,
                passPhrase,
                null,
                null,
                new SecureRandom()
                );
            secretKey.Encode(privateOut);
            privateOut.Close();
            publicOut = CreateArmoredStream(publicOut);

            PgpPublicKey key = secretKey.PublicKey;
            key.Encode(publicOut);
            publicOut.Close();
        }

        
        public void EncryptFile(string inputFileName, string outputFileName, string publicKeyFileName)
        {
            EncryptedPgpFile encryptedFile = new EncryptedPgpFile()
            {
                PublicKey = ReadPublicKey(publicKeyFileName),
                CompressedFile = CompressFile(inputFileName, CompressionAlgorithmTag.Zip),
                DataGeneratorObject = new PgpEncryptedDataGenerator(SymmetricKeyAlgorithmTag.Cast5, true, new SecureRandom())
            };
            encryptedFile.DataGeneratorObject.AddMethod(encryptedFile.PublicKey);
            SaveEncryptedFile(outputFileName, encryptedFile);
        }

        private void SaveEncryptedFile(string outputFileName, EncryptedPgpFile pgpFile)
        {
            using (Stream outputStream = File.Create(outputFileName))
            using (ArmoredOutputStream aost = CreateArmoredStream(outputStream))
            {
                try
                {
                    WriteToOutputStream(pgpFile.DataGeneratorObject, pgpFile.CompressedFile, aost);
                }
                catch (PgpException ex)
                {
                    Logger.Publish(Log.LogLevel.Informational, ex.Message);
                }
            }
        }

        private ArmoredOutputStream CreateArmoredStream(Stream outStream)
        {
            return new ArmoredOutputStream(outStream);
        }

        private static void WriteToOutputStream(PgpEncryptedDataGenerator encGen, byte[] bytes, Stream outputStream)
        {
            Stream cOut = encGen.Open(outputStream, bytes.Length);
            cOut.Write(bytes, 0, bytes.Length);
            cOut.Close();
        }
        
        internal PgpPublicKey ReadPublicKey(string keyFile)
        {
            using (Stream keyIn = File.OpenRead(keyFile))
            {
                return ReadPublicKey(keyIn);
            }
        }

        internal PgpPublicKey ReadPublicKey(Stream keyStream)
        {
            PgpPublicKeyRingBundle pgpPub = new PgpPublicKeyRingBundle(
                PgpUtilities.GetDecoderStream(keyStream));

            foreach (PgpPublicKeyRing keyRing in pgpPub.GetKeyRings())
            {
                foreach (PgpPublicKey key in keyRing.GetPublicKeys())
                {
                    if (key.IsEncryptionKey)
                    {
                        return key;
                    }
                }
            }

            throw new ArgumentException("Can't find encryption key in key ring.");
        }

        internal byte[] CompressFile(string fileName, CompressionAlgorithmTag algorithm)
        {
            MemoryStream bOut = new MemoryStream();
            PgpCompressedDataGenerator comData = new PgpCompressedDataGenerator(algorithm);
            PgpUtilities.WriteFileToLiteralData(comData.Open(bOut), PgpLiteralData.Binary,
                new FileInfo(fileName));
            comData.Close();
            return bOut.ToArray();
        }

        public void DecryptFile(string encFileName, string keyFileName, char[] passPhrase, string decFileName)
        {
            using (Stream input = File.OpenRead(encFileName))
            using (Stream keyIn = File.OpenRead(keyFileName))
            {
                DecryptFile(input, keyIn, decFileName);
            }
        }

        public void DecryptFile(Stream inputStream, Stream keyIn, string decFileName)
        {
            inputStream = PgpUtilities.GetDecoderStream(inputStream);
            try
            {
                PgpObjectFactory pgpFactory = new PgpObjectFactory(inputStream);
                PgpEncryptedDataList enc;
                PgpObject pgpObject = pgpFactory.NextPgpObject();
                if (pgpObject is PgpEncryptedDataList)
                {
                    enc = (PgpEncryptedDataList)pgpObject;
                }
                else
                {
                    enc = (PgpEncryptedDataList)pgpFactory.NextPgpObject();
                }

                PgpPrivateKey privateKey = null;
                PgpPublicKeyEncryptedData publicEncData = null;
                PgpSecretKeyRingBundle pgpSec = new PgpSecretKeyRingBundle(PgpUtilities.GetDecoderStream(keyIn));

                foreach (PgpPublicKeyEncryptedData pked in enc.GetEncryptedDataObjects())
                {
                    privateKey = FindSecretKey(pgpSec, pked.KeyId, PgpPassPhrase.ToCharArray());
                    if (privateKey != null)
                    {
                        publicEncData = pked;
                        break;
                    }
                }
                if (privateKey == null)
                {
                    throw new ArgumentException("Private key for message not found.");
                }

                Stream clear = publicEncData.GetDataStream(privateKey);
                PgpObjectFactory plainFact = new PgpObjectFactory(clear);
                PgpObject message = plainFact.NextPgpObject();

                if (message is PgpCompressedData)
                {
                    PgpCompressedData cData = (PgpCompressedData)message;
                    PgpObjectFactory pgpFact = new PgpObjectFactory(cData.GetDataStream());
                    message = pgpFact.NextPgpObject();
                }

                if (message is PgpLiteralData)
                {
                    PgpLiteralData ld = (PgpLiteralData)message;
                    SaveDecryptedStreamToFile(ld.GetInputStream(), decFileName);
                }
                else if (message is PgpOnePassSignatureList)
                {
                    throw new PgpException("encrypted message contains a signed message - not literal data.");
                }
                else
                {
                    throw new PgpException("message is not a simple encrypted file - type unknown.");
                }


            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "File decryption failed.");
                Logger.Publish(ex);
            }
        }

        private void SaveDecryptedStreamToFile(Stream decryptedFileStream, string outFileName)
        {
            Stream fileOut = File.Create(outFileName);
            Streams.PipeAll(decryptedFileStream, fileOut);
            fileOut.Close();
        }

        private PgpPrivateKey FindSecretKey(PgpSecretKeyRingBundle pgpSec, long keyId, char[] passPhrase)
        {
            PgpSecretKey pgpSecKey = pgpSec.GetSecretKey(keyId);
            if (pgpSecKey == null)
            {
                return null;
            }
            return pgpSecKey.ExtractPrivateKey(passPhrase);
        }

        private class EncryptedPgpFile
        {
            public PgpPublicKey PublicKey { get; set; }
            public byte[] CompressedFile { get; set; }
            public PgpEncryptedDataGenerator DataGeneratorObject { get; set; }
        }
    }
}