using RTH_MonitoringSystem.Application.DTO_s;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RTH_MonitoringSystem.Application.Features.Auth.Me
{
    public record GetMeQuery(int UserId) : IRequest<UserResponseDto>;
}
