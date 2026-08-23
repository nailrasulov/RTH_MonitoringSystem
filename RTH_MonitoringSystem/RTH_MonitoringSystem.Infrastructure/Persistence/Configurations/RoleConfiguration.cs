using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RTH_MonitoringSystem.Domain.Entities;

namespace RTH_MonitoringSystem.Infrastructure.Persistence.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(20);

            builder.HasData(
                new Role { Id = 1, Name = "Patient"},
                new Role { Id = 2, Name = "Doctor"},
                new Role { Id = 3, Name = "Admin"}
                );

        }
    }
}
