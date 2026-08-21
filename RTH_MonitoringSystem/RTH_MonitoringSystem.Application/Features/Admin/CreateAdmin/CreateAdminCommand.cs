using RTH_MonitoringSystem.Application.DTO_s;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RTH_MonitoringSystem.Application.Features.Admin.CreateAdmin
{
    public record CreateAdminCommand(
        string FullName,
        DateTime DateOfBirth,
        int GenderId,
        string Email,
        string Username,
        string Password
    ) : IRequest<UserResponseDto>;
}
