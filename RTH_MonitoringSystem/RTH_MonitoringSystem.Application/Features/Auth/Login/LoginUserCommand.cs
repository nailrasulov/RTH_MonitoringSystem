using MediatR;
using RTH_MonitoringSystem.Application.Common;
using RTH_MonitoringSystem.Application.DTO_s;

namespace RTH_MonitoringSystem.Application.Features.Auth.Login
{
    public record LoginUserCommand(string Username, string Password) : IRequest<Result<AuthResponseDto>>;

}
