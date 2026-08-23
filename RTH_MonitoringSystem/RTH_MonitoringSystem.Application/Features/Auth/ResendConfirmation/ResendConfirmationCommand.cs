using MediatR;
using RTH_MonitoringSystem.Application.Common;

namespace RTH_MonitoringSystem.Application.Features.Auth.ResendConfirmation
{
    public record ResendConfirmationCommand(string Email) : IRequest<Result>;
}
