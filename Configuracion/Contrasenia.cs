using System;
using System.Security.Cryptography;

namespace WinFormsScc.Configuracion
{
    public static class Contrasenia
    {
        // Generar hash seguro con PBKDF2
        public static string HashPassword(string password)
        {
            // Generar salt aleatorio de 16 bytes
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // Derivar clave con PBKDF2 (100,000 iteraciones, SHA256)
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(32); // hash de 32 bytes

            // Combinar salt + hash en un solo arreglo
            byte[] hashBytes = new byte[48];
            Array.Copy(salt, 0, hashBytes, 0, 16);
            Array.Copy(hash, 0, hashBytes, 16, 32);

            // Guardar como Base64
            return Convert.ToBase64String(hashBytes);
        }

        // Verificar contraseña contra hash almacenado
        public static bool VerifyPassword(string password, string storedHash)
        {
            // Convertir Base64 a bytes
            byte[] hashBytes = Convert.FromBase64String(storedHash);

            // Extraer salt (primeros 16 bytes)
            byte[] salt = new byte[16];
            Array.Copy(hashBytes, 0, salt, 0, 16);

            // Derivar clave con el mismo salt
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(32);

            // Comparar byte a byte
            for (int i = 0; i < 32; i++)
            {
                if (hashBytes[i + 16] != hash[i])
                    return false;
            }
            return true;
        }
    }
}
