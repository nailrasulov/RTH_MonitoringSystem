using MediatR;
using RTH_MonitoringSystem.Application.Common;

namespace RTH_MonitoringSystem.Application.Features.Auth.Logout
{
    public record LogoutCommand(string RefreshToken) : IRequest<Result>;
}
