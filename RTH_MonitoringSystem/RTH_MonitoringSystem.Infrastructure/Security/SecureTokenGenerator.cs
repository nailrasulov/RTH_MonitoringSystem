using RTH_MonitoringSystem.Application.Interfaces;
using System.Security.Cryptography;

namespace RTH_MonitoringSystem.Infrastructure.Security
{
    public class SecureTokenGenerator : ISecureTokenGenerator
    {
        public string GenerateToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(bytes);
        }
    }
}
