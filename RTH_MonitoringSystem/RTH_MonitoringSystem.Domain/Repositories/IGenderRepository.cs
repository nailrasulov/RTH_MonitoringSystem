using RTH_MonitoringSystem.Domain.Entities;

namespace RTH_MonitoringSystem.Domain.Repositories
{
    public interface IGenderRepository
    {
        Task<Gender?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}
