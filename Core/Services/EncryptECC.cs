using System.Security.Cryptography;
using System.Text;

namespace GSUPAXRADARCatalogs.Core.Services
{
    public class EncryptECC
    {
        public string Encrypt(string keyECC, string ivECC, string secretMessage)
        {
            try
            {
                byte[] key = Convert.FromBase64String(keyECC);
                byte[] iv = Convert.FromBase64String(ivECC);

                using (Aes aes = new AesCryptoServiceProvider())
                {
                    aes.Key = key;
                    aes.IV = iv;

                    // Encrypt the message
                    using (MemoryStream ciphertext = new MemoryStream())
                    using (CryptoStream cs = new CryptoStream(ciphertext, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        byte[] plaintextMessage = Encoding.UTF8.GetBytes(secretMessage);
                        cs.Write(plaintextMessage, 0, plaintextMessage.Length);
                        cs.Close();
                        var encryptedMessage = ciphertext.ToArray();
                        return Convert.ToBase64String(encryptedMessage);
                    }
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
    }
}
