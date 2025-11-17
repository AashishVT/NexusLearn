using System.Security.Cryptography;
using System.Text;

namespace SkillForge.Infrastructure.Security
{
    public interface ITokenHashService
    {
        string Hash(string token);
    }

    public class TokenHashService : ITokenHashService
    {
        private readonly byte[] _key;

        public TokenHashService(string secret)
        {
            // Use UTF8 bytes of secret as HMAC key (for demo). In prod use a proper key store.
            _key = Encoding.UTF8.GetBytes(secret ?? string.Empty);
        }

        public string Hash(string token)
        {
            using var hmac = new HMACSHA256(_key);
            var bytes = Encoding.UTF8.GetBytes(token ?? string.Empty);
            var hash = hmac.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
