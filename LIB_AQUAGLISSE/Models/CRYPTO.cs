using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace LIB_AQUAGLISSE.Models
{
    public static class CRYPTO
    {
        public static int Iteration = 100_000;

        public static (byte[] Hash, byte[] Sel) Genere_Hash_Sel(string P_message)
        {
            var Generateur = RandomNumberGenerator.Create();
            byte[] Sel = new byte[64];
            Generateur.GetBytes(Sel);
            var hash = Rfc2898DeriveBytes.Pbkdf2(P_message, Sel, Iteration, HashAlgorithmName.SHA512, 64);
            return (hash, Sel);
        }

        public static byte[] Calcul_Hash(string P_message, byte[] P_sel)
        {
            return Rfc2898DeriveBytes.Pbkdf2(P_message, P_sel, Iteration, HashAlgorithmName.SHA512, 64);
        }

        public static bool Atteste_identiter(string P_message, byte[] P_Sel, byte[] P_Hash)
        {
            var Hash_calcul = Calcul_Hash(P_message, P_Sel);
            return Hash_calcul.SequenceEqual(P_Hash);
        }

        public static string HashToken(string token)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(token);
            var hashBytes = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hashBytes);
        }

        public static bool Atteste_token(string token, string P_Hash_token)
        {
            var hash = HashToken(token);
            return token == P_Hash_token;
        }
    }
}
