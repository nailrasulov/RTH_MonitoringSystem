using MediatR;
using RTH_MonitoringSystem.Application.Common;

namespace RTH_MonitoringSystem.Application.Features.Auth.ForgotPassword
{
    public record ForgotPasswordCommand(string Email) : IRequest<Result>;
}
