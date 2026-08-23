using MediatR;
using RTH_MonitoringSystem.Application.Common;

namespace RTH_MonitoringSystem.Application.Features.Auth.ResetPassword
{
    public record ResetPasswordCommand(int UserId, string Token, string NewPassword, string ConfirmNewPassword) : IRequest<Result>; 
}
