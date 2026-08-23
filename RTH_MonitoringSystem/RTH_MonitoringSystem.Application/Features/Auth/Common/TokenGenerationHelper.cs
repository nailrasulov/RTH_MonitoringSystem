using RTH_MonitoringSystem.Application.DTO_s;
using RTH_MonitoringSystem.Application.Interfaces;
using RTH_MonitoringSystem.Domain.Entities;
using RTH_MonitoringSystem.Domain.Repositories;

namespace RTH_MonitoringSystem.Application.Features.Auth.Common
{
    public class TokenGenerationHelper : ITokenGenerationHelper
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly ITokenService _tokenService;

        public TokenGenerationHelper(IRefreshTokenRepository refreshTokenRepository, ITokenService tokenService)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _tokenService = tokenService;
        }

        public Task<AuthResponseDto> GenerateAuthResponseAsync(User user, CancellationToken cancellationToken = default)
        {
            var accessToken = _tokenService.GenerateAccessToken(user.Id, user.UserName, user.FullName, user.Role.Name);
            var refreshTokenValue = _tokenService.GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                Token = refreshTokenValue,
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            _refreshTokenRepository.Add(refreshToken);

            return Task.FromResult(new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenValue,
            });
        }
    }
}
