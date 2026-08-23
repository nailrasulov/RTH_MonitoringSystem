using MediatR;
using Microsoft.Extensions.Options;
using RTH_MonitoringSystem.Application.Common;
using RTH_MonitoringSystem.Application.Interfaces;
using RTH_MonitoringSystem.Domain.Repositories;
using RTH_MonitoringSystem.Domain.ValueObjects;

namespace RTH_MonitoringSystem.Application.Features.Auth.ResendConfirmation
{
    public class ResendConfirmationCommandHandler : IRequestHandler<ResendConfirmationCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecureTokenGenerator _secureTokenGenerator;       
        private readonly ClientAppSettings _frontendSettings;
        public ResendConfirmationCommandHandler(IUserRepository userRepository, IEmailService emailService, IOptions<ClientAppSettings> frontendSettings, IUnitOfWork unitOfWork, ISecureTokenGenerator secureTokenGenerator)
        {
            _userRepository = userRepository;
            _emailService = emailService;
            _frontendSettings = frontendSettings.Value;
            _unitOfWork = unitOfWork;
            _secureTokenGenerator = secureTokenGenerator;
        }

        public async Task<Result> Handle(ResendConfirmationCommand request, CancellationToken cancellationToken)
        {
            var email = Email.Create(request.Email);
            var user = await _userRepository.GetByEmailAsync(email, cancellationToken);

            if (user == null || user.EmailConfirmed)
            {
                return Result.Success();
            }

            var confirmationToken = _secureTokenGenerator.GenerateToken();

            user.EmailConfirmationToken = confirmationToken;
            user.EmailConfirmationTokenExpiresAt = DateTime.UtcNow.AddHours(24);
            await _unitOfWork.SaveChangesAsync(cancellationToken); 
            
            var confirmationLink = $"{_frontendSettings.BaseUrl}/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(confirmationToken)}";

            await _emailService.SendEmailConfirmationAsync(user.Email, user.FullName, confirmationLink);

            return Result.Success();
        }

       
    }
}
