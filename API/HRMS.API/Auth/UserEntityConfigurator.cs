using HRMS.Core.Postgres.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRMS.API.Auth
{
    // This tells EF Core how to map the User class to the "User" table.
    // The PostgresDbContext automatically picks up all IPostgresEntityConfigurator
    // implementations that are registered in DI, so registering this class is enough.
    public class UserEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("User");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.Email).HasMaxLength(256);
                entity.Property(e => e.Name).HasMaxLength(200);
                entity.Property(e => e.Role).HasMaxLength(50);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.DocumentType);
            });
        }
    }
}
