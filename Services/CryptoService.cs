using System.Security.Cryptography;
using System.Text;

namespace SGH.Web.Services;

public static class CryptoService
{
    // Compatibilidad con Usuarios.Password existente (MD5 hex minúsculas sobre ASCII).
    // TODO: migrar a un hash con sal (PBKDF2/Argon2) en una etapa posterior.
    public static string Md5Legacy(string text) =>
        Convert.ToHexStringLower(MD5.HashData(Encoding.ASCII.GetBytes(text)));
}
