using Microsoft.EntityFrameworkCore;
using RTH_MonitoringSystem.Domain.Entities;
using RTH_MonitoringSystem.Domain.Repositories;

namespace RTH_MonitoringSystem.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
        }

        public Task<bool> ExistsByEmailAsync(Domain.ValueObjects.Email email, CancellationToken cancellationToken = default)
        {
            var exists =  _context.Users.AnyAsync(x => x.Email == email.Value, cancellationToken); 
            return exists;
        }

        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            var exists =  _context.Users.AnyAsync(x => x.UserName == username, cancellationToken);
            return exists;
        }

        public  Task<User?> GetByEmailAsync(Domain.ValueObjects.Email email, CancellationToken cancellationToken = default)
        {
            var user =  _context.Users
                                    .Include(x => x.Gender)
                                    .Include(x => x.Role)
                                    .FirstOrDefaultAsync(x => x.Email == email.Value, cancellationToken);
            return user;
        }

        public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var user = _context.Users
                              .Include(x => x.Gender)
                              .Include(x => x.Role)   
                              .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            return user;
        }

        public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            var user = _context.Users
                                    .Include(x => x.Gender)
                                    .Include(x => x.Role)
                                    .FirstOrDefaultAsync(x => x.UserName == username, cancellationToken);
            return user;
        }
    }
}
