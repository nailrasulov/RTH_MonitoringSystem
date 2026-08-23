using FluentValidation;

namespace RTH_MonitoringSystem.Application.Features.Auth.Logout
{
    public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
    {
        public LogoutCommandValidator()
        {
            RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token boş ola bilməz.");
        }
    }
}
