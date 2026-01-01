using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace MoneyManager.Services
{
    // Simple AES-GCM encrypt/decrypt with key stored in SecureStorage.
    // Keeps ciphertext as base64 of: [nonce (12)] + [tag (16)] + [ciphertext]
    public static class SecurityService
    {
        const string KeyStorageKey = "moneymanager_aes_key";

        static async Task<byte[]> GetOrCreateKeyAsync()
        {
            var existing = await SecureStorage.GetAsync(KeyStorageKey);
            if (!string.IsNullOrEmpty(existing))
                return Convert.FromBase64String(existing);

            var key = new byte[32];
            RandomNumberGenerator.Fill(key);
            await SecureStorage.SetAsync(KeyStorageKey, Convert.ToBase64String(key));
            return key;
        }

        public static async Task<string> EncryptAsync(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return string.Empty;

            var key = await GetOrCreateKeyAsync();

            var nonce = new byte[12];
            RandomNumberGenerator.Fill(nonce);

            var plaintextBytes = Encoding.UTF8.GetBytes(plainText);
            var cipher = new byte[plaintextBytes.Length];
            var tag = new byte[16];

            using var aes = new AesGcm(key);
            aes.Encrypt(nonce, plaintextBytes, cipher, tag);

            var combined = new byte[nonce.Length + tag.Length + cipher.Length];
            Buffer.BlockCopy(nonce, 0, combined, 0, nonce.Length);
            Buffer.BlockCopy(tag, 0, combined, nonce.Length, tag.Length);
            Buffer.BlockCopy(cipher, 0, combined, nonce.Length + tag.Length, cipher.Length);

            return Convert.ToBase64String(combined);
        }

        public static async Task<string> DecryptAsync(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return string.Empty;

            var key = await GetOrCreateKeyAsync();
            var combined = Convert.FromBase64String(cipherText);

            var nonce = new byte[12];
            var tag = new byte[16];
            var cipher = new byte[combined.Length - nonce.Length - tag.Length];

            Buffer.BlockCopy(combined, 0, nonce, 0, nonce.Length);
            Buffer.BlockCopy(combined, nonce.Length, tag, 0, tag.Length);
            Buffer.BlockCopy(combined, nonce.Length + tag.Length, cipher, 0, cipher.Length);

            var plaintext = new byte[cipher.Length];
            using var aes = new AesGcm(key);
            aes.Decrypt(nonce, cipher, tag, plaintext);

            return Encoding.UTF8.GetString(plaintext);
        }
    }
}