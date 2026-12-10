using System.Security.Cryptography;
using System.Text;

namespace WinterStats.Common.Services;

public class CryptoService
{
    public string HashToken(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);
        var hash = HMACSHA256.HashData(bytes, bytes);
        return Convert.ToBase64String(hash);
    }

    public string GenerateSecureToken()
    {
        var bytes = new byte[64];
        RandomNumberGenerator.Fill(bytes);
        return Convert.ToBase64String(bytes);
    }
}
