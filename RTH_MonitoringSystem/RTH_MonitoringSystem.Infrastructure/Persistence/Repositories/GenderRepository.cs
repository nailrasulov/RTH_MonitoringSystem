using Microsoft.EntityFrameworkCore;
using RTH_MonitoringSystem.Domain.Entities;
using RTH_MonitoringSystem.Domain.Repositories;

namespace RTH_MonitoringSystem.Infrastructure.Persistence.Repositories
{
    public class GenderRepository : IGenderRepository
    {
        private readonly AppDbContext _context;
        public GenderRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<Gender?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var gender =  _context.Genders.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            return gender;
        }
    }
}
