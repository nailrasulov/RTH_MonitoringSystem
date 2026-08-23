using Microsoft.EntityFrameworkCore;
using RTH_MonitoringSystem.Domain.Entities;
using RTH_MonitoringSystem.Domain.Repositories;

namespace RTH_MonitoringSystem.Infrastructure.Persistence.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDbContext _context;

        public RoleRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<Role?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var role = _context.Roles.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
            return role;
        }

        public Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            var role = _context.Roles.FirstOrDefaultAsync(r => r.Name == name, cancellationToken);
            return role;
        }
    }
}
