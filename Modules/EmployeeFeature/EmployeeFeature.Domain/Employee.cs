using HRMS.Core.Postgres.Common;
using HRMS.Shared.Domain.Entity;

namespace EmployeeFeature.Domain
{
    public class Employee : BaseEntity
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? EmploymentStatus { get; set; }
        public string? EmploymentType { get; set; }
        public DateTime? JoiningDate { get; set; }
        public string? ManagerId { get; set; }
        public string? ManagerName { get; set; }
        public UserBase? UserContext { get; set; }
    }
}
