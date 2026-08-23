using FluentValidation;

namespace RTH_MonitoringSystem.Application.Features.Auth.ForgotPassword
{
    public class ForgotPasswordCommandValidator : AbstractValidator<ForgotPasswordCommand>
    {
        public ForgotPasswordCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Zəhmət olmasa e-poçt ünvanınızı daxil edin.")
                .EmailAddress().WithMessage("E-poçt ünvanı formatı yanlışdır.");
        }
    }
}
