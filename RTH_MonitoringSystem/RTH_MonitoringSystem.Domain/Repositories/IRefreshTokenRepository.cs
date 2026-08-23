using RTH_MonitoringSystem.Domain.Entities;

namespace RTH_MonitoringSystem.Domain.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);

        Task<List<RefreshToken>> GetActiveTokenByUserIdAsync(int userId, CancellationToken cancellationToken = default);

        void Add(RefreshToken refreshToken);
    }
}
