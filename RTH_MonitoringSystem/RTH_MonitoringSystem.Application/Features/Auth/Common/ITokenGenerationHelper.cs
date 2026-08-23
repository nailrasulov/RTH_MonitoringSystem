using RTH_MonitoringSystem.Application.DTO_s;
using RTH_MonitoringSystem.Domain.Entities;

namespace RTH_MonitoringSystem.Application.Features.Auth.Common
{
    public interface ITokenGenerationHelper
    {
        Task<AuthResponseDto> GenerateAuthResponseAsync(User user, CancellationToken cancellationToken = default);
    }
}
