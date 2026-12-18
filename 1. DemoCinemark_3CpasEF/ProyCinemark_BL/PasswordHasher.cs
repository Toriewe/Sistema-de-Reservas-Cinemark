using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace ProyCinemark_BL
{
    internal static class PasswordHasher
    {
        private const int Iteraciones = 600_000;
        private const int LargoSal = 16;
        private const int LargoHash = 32;

        public static (byte[] Hash, byte[] Sal, int Iteraciones)
            Crear(string contrasena)
        {
            byte[] sal = RandomNumberGenerator.GetBytes(LargoSal);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                contrasena,
                sal,
                Iteraciones,
                HashAlgorithmName.SHA256,
                LargoHash);

            return (hash, sal, Iteraciones);
        }

        public static bool Verificar(
            string contrasena,
            byte[] hashGuardado,
            byte[] sal,
            int iteraciones)
        {
            if (hashGuardado.Length != LargoHash ||
                sal.Length != LargoSal ||
                iteraciones <= 0)
            {
                return false;
            }

            byte[] hashCalculado = Rfc2898DeriveBytes.Pbkdf2(
                contrasena,
                sal,
                iteraciones,
                HashAlgorithmName.SHA256,
                LargoHash);

            return CryptographicOperations.FixedTimeEquals(
                hashCalculado,
                hashGuardado);
        }
    }
}
