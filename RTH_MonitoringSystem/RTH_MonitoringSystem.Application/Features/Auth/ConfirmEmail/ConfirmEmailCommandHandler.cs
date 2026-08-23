using MediatR;
using RTH_MonitoringSystem.Application.Common;
using RTH_MonitoringSystem.Application.Interfaces;
using RTH_MonitoringSystem.Domain.Exceptions;
using RTH_MonitoringSystem.Domain.Repositories;

namespace RTH_MonitoringSystem.Application.Features.Auth.ConfirmEmail
{
    public class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ConfirmEmailCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);

            if (user == null || user.EmailConfirmationToken != request.Token)
            {
                return Result.Failure(ErrorCode.InvalidConfirmationToken, "Təsdiqləmə linki etibarsızdır və ya vaxtı bitib.");
            }

            if(user.EmailConfirmed)
            {
                return Result.Failure(ErrorCode.EmailAlreadyConfirmed, "Email artıq təsdiqlənib.");
            }

            if (user.EmailConfirmationTokenExpiresAt == null || user.EmailConfirmationTokenExpiresAt<DateTime.UtcNow)
            {
                return Result.Failure(ErrorCode.InvalidConfirmationToken, "Təsdiqləmə linki etibarsızdır və ya vaxtı bitib.");
            }

            user.EmailConfirmed = true;
            user.EmailConfirmationToken = null;
            user.EmailConfirmationTokenExpiresAt = null;

            await _unitOfWork.SaveChangesAsync(cancellationToken);  

            return Result.Success();
        }
    }
}
