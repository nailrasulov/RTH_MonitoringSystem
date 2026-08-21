using RTH_MonitoringSystem.Application.DTO_s;
using RTH_MonitoringSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RTH_MonitoringSystem.Application.Features.Auth.Common
{
    public interface ITokenGenerationHelper
    {
        Task<AuthResponseDto> GenerateAuthResponseAsync(User user);
    }
}
