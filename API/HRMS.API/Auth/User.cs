using HRMS.Core.Postgres.Common;

namespace HRMS.API.Auth
{
    // User entity — stored in the "User" table in PostgreSQL.
    // Extends BaseEntity so it gets Id, CreatedOn, ModifiedOn, etc. for free.
    public class User : BaseEntity
    {
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }
        public string? Name { get; set; }
        public string? Role { get; set; }          // Admin, HR, Employee
        public bool IsActive { get; set; } = true;

        // Refresh token is stored here so we can validate it on /auth/refresh
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiresAt { get; set; }
    }
}
