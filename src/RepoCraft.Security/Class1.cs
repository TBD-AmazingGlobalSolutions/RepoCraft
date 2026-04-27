#nullable disable
#pragma warning disable CA1416 // Windows-only API (expected)
using System;
using System.Security.Cryptography;
using System.Text;

namespace RepoCraft.Security
{
    /// <summary>
    /// Encrypts and decrypts sensitive strings using Windows DPAPI.
    /// The data can only be decrypted by the same user on the same machine.
    /// </summary>
    public static class SecureTokenStorage
    {
        /// <summary>
        /// Encrypts a plain text token. Returns Base64-encoded cipher text.
        /// </summary>
        public static string Protect(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentException("Value cannot be null or empty.", nameof(plainText));

            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] cipherBytes = ProtectedData.Protect(plainBytes, null, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(cipherBytes);
        }

        /// <summary>
        /// Decrypts a Base64-encoded cipher text back to the original token.
        /// </summary>
        public static string Unprotect(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                throw new ArgumentException("Value cannot be null or empty.", nameof(cipherText));

            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            byte[] plainBytes = ProtectedData.Unprotect(cipherBytes, null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(plainBytes);
        }
    }
}
#pragma warning restore CA1416