using MediatR;
using RTH_MonitoringSystem.Application.Common;

namespace RTH_MonitoringSystem.Application.Features.Auth.ConfirmEmail
{
    public record ConfirmEmailCommand(int UserId, string Token) : IRequest<Result>;
}
