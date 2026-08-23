using RTH_MonitoringSystem.Application.DTO_s;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RTH_MonitoringSystem.Application.Common;

namespace RTH_MonitoringSystem.Application.Features.Auth.Refresh
{
    public record RefreshTokenCommand(string RefreshToken) : IRequest<Result<AuthResponseDto>>;
}
