using Microsoft.EntityFrameworkCore;
using RTH_MonitoringSystem.Domain.Entities;
using RTH_MonitoringSystem.Domain.Repositories;

namespace RTH_MonitoringSystem.Infrastructure.Persistence.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _context;

        public RefreshTokenRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Add(refreshToken);
        }

        public Task<List<RefreshToken>> GetActiveTokenByUserIdAsync(int userId, CancellationToken cancellationToken)
        {
            var tokens =  _context.RefreshTokens
                                    .Where(rt=>rt.UserId == userId 
                                            && !rt.IsRevoked
                                            && rt.ExpiresAt > DateTime.UtcNow
                                    ).ToListAsync(cancellationToken);
            return tokens;

        }

        public Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken)
        {
            var refreshToken =  _context.RefreshTokens
                                .FirstOrDefaultAsync(rt=>rt.Token==token, cancellationToken);
            return refreshToken;
        }
    }
}
