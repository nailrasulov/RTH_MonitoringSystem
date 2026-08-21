using RTH_MonitoringSystem.Application.Common;
using RTH_MonitoringSystem.Application.Interfaces;
using RTH_MonitoringSystem.Domain.Repositories;
using RTH_MonitoringSystem.Infrastructure.Email;
using RTH_MonitoringSystem.Infrastructure.Persistence;
using RTH_MonitoringSystem.Infrastructure.Persistence.Repositories;
using RTH_MonitoringSystem.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace RTH_MonitoringSystem.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUserRepository, UserRepository>();  
            services.AddScoped<IGenderRepository, GenderRepository>();      
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();      
            services.AddScoped<ITokenService, JwtTokenService>();
            services.AddScoped<IEmailService, SmtpEmailService>();

            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
            services.Configure<SmtpSettings>(configuration.GetSection("SmtpSettings"));
            services.Configure<FrontendSettings>(configuration.GetSection("FrontendSettings"));

            return services;
        }
    }
}
