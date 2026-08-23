using FluentValidation;

namespace RTH_MonitoringSystem.Application.Features.Auth.ResendConfirmation
{
    public class ResendConfirmationCommandValidator : AbstractValidator<ResendConfirmationCommand>
    {
        public ResendConfirmationCommandValidator()
        {
            RuleFor(x => x.Email).NotEmpty().WithMessage("Zəhmət olmasa e-poçt ünvanınızı daxil edin.")
                                 .EmailAddress().WithMessage("E-poçt ünvanı formatı yanlışdır.");
        }
    }
}
