using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RTH_MonitoringSystem.Application.DTO_s;
using RTH_MonitoringSystem.Domain.Entities;

namespace RTH_MonitoringSystem.Application.Interfaces
{
    public interface ITokenService
    {
        string GenerateAccessToken(int userId, string username, string fullName, string role);
        string GenerateRefreshToken();

    }
}
