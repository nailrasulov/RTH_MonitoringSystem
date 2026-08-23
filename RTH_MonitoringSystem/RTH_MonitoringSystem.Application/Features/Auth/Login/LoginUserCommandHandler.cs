using MediatR;
using RTH_MonitoringSystem.Application.Common;
using RTH_MonitoringSystem.Application.DTO_s;
using RTH_MonitoringSystem.Application.Features.Auth.Common;
using RTH_MonitoringSystem.Application.Interfaces;
using RTH_MonitoringSystem.Domain.Exceptions;
using RTH_MonitoringSystem.Domain.Repositories;

namespace RTH_MonitoringSystem.Application.Features.Auth.Login
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, Result<AuthResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenGenerationHelper _tokenGenerationHelper;
        private readonly IUnitOfWork _unitOfWork;   

        private const int MaxFailedAttempts = 5;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

        public LoginUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenGenerationHelper tokenGenerationHelper, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenGenerationHelper = tokenGenerationHelper;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<AuthResponseDto>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
            if(user==null || !user.IsActive)
            {
                return Result<AuthResponseDto>.Failure(ErrorCode.InvalidCredentials, "İstifadəçi adı və ya şifrə yanlışdır.");
            }

            if(user.IsLockedOut)
            {
                return Result<AuthResponseDto>.Failure(ErrorCode.AccountLockedOut, "Çoxsaylı yanlış cəhd! Hesabınız 15 dəqiqəlik bloklanib.");
            }

            var isValid = _passwordHasher.Verify(request.Password, user.PasswordHash);
            if(!isValid)
            {
                user.FailedLoginAttempts++;
                if(user.FailedLoginAttempts >= MaxFailedAttempts)
                {
                    user.LockoutEnd = DateTime.UtcNow.Add(LockoutDuration);
                    user.FailedLoginAttempts = 0;
                }
                await _unitOfWork.SaveChangesAsync();
                return Result<AuthResponseDto>.Failure(ErrorCode.InvalidCredentials, "İstifadəçi adı və ya şifrə yanlışdır.");
            }

            if(!user.EmailConfirmed)
            {
                return Result<AuthResponseDto>.Failure(ErrorCode.EmailNotConfirmed, "Email ünvanınız təsdiqlənməyib. Zəhmət olmasa email-inizi yoxlayın.");
            }

            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null; 

            var authResponse = await _tokenGenerationHelper.GenerateAuthResponseAsync(user, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<AuthResponseDto>.Success(authResponse);
        }
    }
}
