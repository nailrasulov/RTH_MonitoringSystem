using FluentValidation;

namespace RTH_MonitoringSystem.Application.Features.Admin.CreateStaffUser
{
    public class CreateStaffUserCommandValidator : AbstractValidator<CreateStaffUserCommand>
    {
        public CreateStaffUserCommandValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Zəhmət olmasa ad və soyadı daxil edin.")
                .Matches(@"^[a-zA-ZəƏüÜöÖğĞıİşŞçÇ\s]+$")
                    .WithMessage("Ad və soyad yalnız hərflərdən ibarət olmalıdır.");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("Zəhmət olmasa doğum tarixini seçin.")
                .LessThan(DateTime.UtcNow.Date)
                    .WithMessage("Seçilmiş doğum tarixi gələcək tarix ola bilməz.");

            RuleFor(x => x.GenderId)
                .GreaterThan(0)
                .WithMessage("Zəhmət olmasa cinsinizi seçin.");

            RuleFor(x => x.RoleId)
                .GreaterThan(0)
                .WithMessage("Zəhmət olmasa rolunuzu seçin.");

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Zəhmət olmasa istifadəçi adını daxil edin.")
                .MinimumLength(3).WithMessage("İstifadəçi adı minimum 3 xarakter olmalıdır.")
                .Matches(@"^[a-zA-Z0-9_]+$")
                    .WithMessage("İstifadəçi adında xüsusi simvollar və ya boşluq istifadə edilə bilməz.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Zəhmət olmasa e-poçt ünvanınızı daxil edin.")
                .EmailAddress().WithMessage("E-poçt ünvanı formatı yanlışdır.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Zəhmət olmasa şifrəni daxil edin.")
                .MinimumLength(10).WithMessage("Admin şifrəsi minimum 10 simvoldan ibarət olmalıdır.")
                .Matches("[A-Z]").WithMessage("Şifrədə ən azı 1 böyük hərf olmalıdır.")
                .Matches("[a-z]").WithMessage("Şifrədə ən azı 1 kiçik hərf olmalıdır.")
                .Matches("[0-9]").WithMessage("Şifrədə ən azı 1 rəqəm olmalıdır.")
                .Matches(@"[@#$!]").WithMessage("Şifrədə ən azı 1 xüsusi simvol (@, #, $, !) olmalıdır.");
        }
    }
}
