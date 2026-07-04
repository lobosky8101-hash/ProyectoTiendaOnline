using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using TiendaOnlineBackend.Config;

namespace TiendaOnlineBackend.Helpers
{
    public class EncryptionHelper
    {
        private readonly byte[] _key;
        private readonly byte[] _iv;

        public EncryptionHelper(IOptions<EncryptionSettings_> encryptionSettings)
        {
            if (encryptionSettings == null || encryptionSettings.Value == null)
                throw new ArgumentNullException(nameof(encryptionSettings));

            _key = Encoding.ASCII.GetBytes(encryptionSettings.Value.Key);
            _iv = Encoding.ASCII.GetBytes(encryptionSettings.Value.InitializationVector);

            if (_key.Length != 24)
                throw new ArgumentException("La clave debe tener 24 caracteres.");
            if (_iv.Length != 16)
                throw new ArgumentException("El vector de inicialización debe tener 16 caracteres.");
        }

        public string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentNullException(nameof(plainText));

            using var rijndael = new RijndaelManaged();
            rijndael.Key = _key;
            rijndael.IV = _iv;
            rijndael.Mode = CipherMode.CBC;
            rijndael.Padding = PaddingMode.PKCS7;

            var encryptor = rijndael.CreateEncryptor(rijndael.Key, rijndael.IV);

            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            {
                using var sw = new StreamWriter(cs);
                sw.Write(plainText);
            }
            return Convert.ToBase64String(ms.ToArray());
        }

        public string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                throw new ArgumentNullException(nameof(cipherText));

            var cipherBytes = Convert.FromBase64String(cipherText);

            using var rijndael = new RijndaelManaged();
            rijndael.Key = _key;
            rijndael.IV = _iv;
            rijndael.Mode = CipherMode.CBC;
            rijndael.Padding = PaddingMode.PKCS7;

            var decryptor = rijndael.CreateDecryptor(rijndael.Key, rijndael.IV);

            using var ms = new MemoryStream(cipherBytes);
            using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var sr = new StreamReader(cs);
            return sr.ReadToEnd();
        }
    }
}
