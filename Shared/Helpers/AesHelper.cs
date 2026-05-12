using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Shared
{
    public static class AesHelper
    {
        // Khóa bảo mật đối xứng 32 bytes (256-bit)
        private static readonly byte[] Key = Encoding.UTF8.GetBytes("LTM_LanChat_SecretKey_1234567890");
        // Vector khởi tạo 16 bytes
        private static readonly byte[] IV = Encoding.UTF8.GetBytes("LTM_LanChat_IV__");

        public static byte[] Encrypt(byte[] plainBytes)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = IV;
                using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        cs.Write(plainBytes, 0, plainBytes.Length);
                    }
                    return ms.ToArray();
                }
            }
        }

        public static byte[] Decrypt(byte[] cipherBytes)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = IV;
                using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                using (var ms = new MemoryStream(cipherBytes))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (var msOut = new MemoryStream())
                {
                    cs.CopyTo(msOut);
                    return msOut.ToArray();
                }
            }
        }
    }
}
