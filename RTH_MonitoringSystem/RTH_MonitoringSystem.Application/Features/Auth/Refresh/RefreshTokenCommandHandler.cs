using RTH_MonitoringSystem.Application.DTO_s;
using RTH_MonitoringSystem.Application.Features.Auth.Common;
using RTH_MonitoringSystem.Application.Interfaces;
using RTH_MonitoringSystem.Domain.Exceptions;
using RTH_MonitoringSystem.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RTH_MonitoringSystem.Application.Common;
using Newtonsoft.Json.Linq;

namespace RTH_MonitoringSystem.Application.Features.Auth.Refresh
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<AuthResponseDto>>
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IUserRepository _userRepository;
        private readonly ITokenGenerationHelper _tokenGenerationHelper;
        private readonly IUnitOfWork _unitOfWork;

        public RefreshTokenCommandHandler(
            IRefreshTokenRepository refreshTokenRepository,
            IUserRepository userRepository,
            ITokenGenerationHelper tokenGenerationHelper,
            IUnitOfWork unitOfWork)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _userRepository = userRepository;
            _tokenGenerationHelper = tokenGenerationHelper;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<AuthResponseDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var existingToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken, cancellationToken);

            if (existingToken is null)
            {
                return Result<AuthResponseDto>.Failure(ErrorCode.InvalidRefreshToken, "Refresh token etibarsızdır və ya vaxtı bitib.");
            }

            if (existingToken.IsRevoked)
            {
                var activeTokens = await _refreshTokenRepository.GetActiveTokenByUserIdAsync(existingToken.UserId, cancellationToken);
                foreach (var token in activeTokens)
                {
                    token.IsRevoked = true;           
                }
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return Result<AuthResponseDto>.Failure(ErrorCode.RefreshTokenReuse, "Refresh token artıq istifadə olunub. Bütün sessiyalar ləğv edildi.");
            }

            if (existingToken.IsExpired)
                return Result<AuthResponseDto>.Failure(ErrorCode.InvalidRefreshToken, "Refresh token etibarsızdır və ya vaxtı bitib.");

            var user = await _userRepository.GetByIdAsync(existingToken.UserId, cancellationToken);
            if (user is null)
                return Result<AuthResponseDto>.Failure(ErrorCode.InvalidRefreshToken, "Refresh token etibarsızdır və ya vaxtı bitib.");

            existingToken.IsRevoked = true;
            
            var response = await _tokenGenerationHelper.GenerateAuthResponseAsync(user, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<AuthResponseDto>.Success(response);
        }
    }
}

