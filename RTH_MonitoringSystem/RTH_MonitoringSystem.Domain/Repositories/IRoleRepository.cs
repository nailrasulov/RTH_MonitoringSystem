using RTH_MonitoringSystem.Domain.Entities;

namespace RTH_MonitoringSystem.Domain.Repositories
{
    public interface IRoleRepository
    {
        Task<Role?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    }
}
