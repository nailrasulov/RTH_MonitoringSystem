using MediatR;
using RTH_MonitoringSystem.Application.Common;
using RTH_MonitoringSystem.Application.DTO_s;

namespace RTH_MonitoringSystem.Application.Features.Auth.Me
{
    public record GetUserInformationQuery(int UserId) : IRequest<Result<UserResponseDto>>;
}
