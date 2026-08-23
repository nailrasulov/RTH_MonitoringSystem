namespace RTH_MonitoringSystem.Application.Interfaces
{
    public interface ITokenService
    {
        string GenerateAccessToken(int userId, string username, string fullName, string role);
        string GenerateRefreshToken();

    }
}
