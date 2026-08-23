using MediatR;
using RTH_MonitoringSystem.Application.Common;
using RTH_MonitoringSystem.Application.DTO_s;

namespace RTH_MonitoringSystem.Application.Features.Admin.CreateStaffUser
{
    public record CreateStaffUserCommand(
        string FullName,
        DateTime DateOfBirth,
        int GenderId,
        int RoleId,
        string Email,
        string Username,
        string Password
    ) : IRequest<Result<UserResponseDto>>;
}
