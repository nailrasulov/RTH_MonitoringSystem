using MediatR;
using RTH_MonitoringSystem.Application.Common;
using RTH_MonitoringSystem.Application.DTO_s;

namespace RTH_MonitoringSystem.Application.Features.Auth.Register
{
    public record RegisterUserCommand(
        string Fullname,
        DateTime DateOfBirth,
        int GenderId,
        string Username,
        string Email,
        string Password,
        string ConfirmPassword) : IRequest<Result<UserResponseDto>>;
}
