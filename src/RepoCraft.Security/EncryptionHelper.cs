#nullable disable
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace RepoCraft.Security
{
    /// <summary>
    /// Provides AES-256 encryption and decryption for sensitive data.
    /// The key and IV must be managed securely (e.g., from SecureTokenStorage or environment variables).
    /// </summary>
    public static class EncryptionHelper
    {
        private const int KeySize = 256;
        private const int BlockSize = 128;

        /// <summary>
        /// Encrypts a plain text string using AES-256-CBC with a given key and IV.
        /// Returns Base64-encoded cipher text.
        /// </summary>
        public static string Encrypt(string plainText, byte[] key, byte[] iv)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentException("Value cannot be null or empty.", nameof(plainText));
            if (key == null || key.Length != KeySize / 8)
                throw new ArgumentException($"Key must be {KeySize / 8} bytes.", nameof(key));
            if (iv == null || iv.Length != BlockSize / 8)
                throw new ArgumentException($"IV must be {BlockSize / 8} bytes.", nameof(iv));

            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var encryptor = aes.CreateEncryptor())
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    using (var writer = new StreamWriter(cs, Encoding.UTF8))
                    {
                        writer.Write(plainText);
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        /// <summary>
        /// Decrypts a Base64-encoded cipher text back to the original plain text.
        /// </summary>
        public static string Decrypt(string cipherText, byte[] key, byte[] iv)
        {
            if (string.IsNullOrEmpty(cipherText))
                throw new ArgumentException("Value cannot be null or empty.", nameof(cipherText));
            if (key == null || key.Length != KeySize / 8)
                throw new ArgumentException($"Key must be {KeySize / 8} bytes.", nameof(key));
            if (iv == null || iv.Length != BlockSize / 8)
                throw new ArgumentException($"IV must be {BlockSize / 8} bytes.", nameof(iv));

            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var decryptor = aes.CreateDecryptor())
                using (var ms = new MemoryStream(Convert.FromBase64String(cipherText)))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (var reader = new StreamReader(cs, Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        /// <summary>
        /// Generates a cryptographically strong random key for AES-256.
        /// </summary>
        public static byte[] GenerateKey()
        {
            using (var aes = Aes.Create())
            {
                aes.KeySize = KeySize;
                aes.GenerateKey();
                return aes.Key;
            }
        }

        /// <summary>
        /// Generates a cryptographically strong random IV for AES-256-CBC.
        /// </summary>
        public static byte[] GenerateIV()
        {
            using (var aes = Aes.Create())
            {
                aes.BlockSize = BlockSize;
                aes.GenerateIV();
                return aes.IV;
            }
        }
    }
}