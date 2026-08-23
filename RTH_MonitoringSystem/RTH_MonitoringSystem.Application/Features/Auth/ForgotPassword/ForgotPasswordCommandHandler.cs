using MediatR;
using Microsoft.Extensions.Options;
using RTH_MonitoringSystem.Application.Common;
using RTH_MonitoringSystem.Application.Interfaces;
using RTH_MonitoringSystem.Domain.Repositories;
using RTH_MonitoringSystem.Domain.ValueObjects;

namespace RTH_MonitoringSystem.Application.Features.Auth.ForgotPassword
{
    public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, Result>
    {
        private readonly IEmailService _emailService;
        private readonly IUserRepository _userRepository;
        private readonly ISecureTokenGenerator _secureTokenGenerator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ClientAppSettings _frontendSettings;

        public ForgotPasswordCommandHandler(IEmailService emailService, IUserRepository userRepository, IOptions<ClientAppSettings> frontendSettings, ISecureTokenGenerator secureTokenGenerator, IUnitOfWork unitOfWork)
        {
            _emailService = emailService;
            _userRepository = userRepository;
            _frontendSettings = frontendSettings.Value;
            _secureTokenGenerator = secureTokenGenerator;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var email = Email.Create(request.Email);
            var user = await _userRepository.GetByEmailAsync(email, cancellationToken);

            if(user == null)
            {
                return Result.Success();
            }

            var token = _secureTokenGenerator.GenerateToken();

            user.PasswordResetToken = token;
            user.PasswordResetTokenExpiresAt = DateTime.UtcNow.AddMinutes(15);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resetlink = $"{_frontendSettings.BaseUrl}/reset-password?userId={user.Id}&token={Uri.EscapeDataString(token)};";

            await _emailService.SendPasswordResetEmailAsync(user.Email, user.FullName, resetlink);

            return Result.Success();
        }
    }
}
