using System;
using System.Security.Cryptography;
using System.Text;

namespace RotfReborn.Protocol
{
    /// <summary>RSA (PKCS#1 v1.5) for Hello's guid and password, with the public key the AIR client ships (Parameters.RSA_PUBLIC_KEY).</summary>
    public static class LoginCipher
    {
        // Modulus and exponent of that key's DER.
        private const string Spki =
            "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQDTa2VXtjKzQ8HO2hCRuXZPhezl0HcWdO0QxUhz1b+N5xJIXjvPGYpawLnJHgVgjcTI4dqDW9sthI3hEActKdKV6Zm/" +
            "dpPMuCvgEXq1ajOcr8WEX+pDji5kr9ELH0iZjjlvgfzUiOBI6q4ba3SRYiAJFgOoe1TCC1sDk+rDZEPcMwIDAQAB";

        public static string Encrypt(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            byte[] der = Convert.FromBase64String(Spki);
            // SEQ { SEQ{oid,null} BITSTRING { SEQ { INTEGER 00||n(128), INTEGER e(3) } } }: fixed offsets for a 1024-bit key.
            var n = new byte[128]; Buffer.BlockCopy(der, der.Length - 5 - 128, n, 0, 128);
            var e = new byte[3]; Buffer.BlockCopy(der, der.Length - 3, e, 0, 3);
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.PersistKeyInCsp = false;
                rsa.ImportParameters(new RSAParameters { Modulus = n, Exponent = e });
                return Convert.ToBase64String(rsa.Encrypt(Encoding.UTF8.GetBytes(text), false));
            }
        }
    }
}
