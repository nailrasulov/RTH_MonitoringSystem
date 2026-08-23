using FluentValidation;

namespace RTH_MonitoringSystem.Application.Features.Auth.ConfirmEmail
{
    public class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>  
    {
        public ConfirmEmailCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.Token).NotEmpty().WithMessage("Təsdiqləmə linki etibarsızdır.");
        }
    }
}
