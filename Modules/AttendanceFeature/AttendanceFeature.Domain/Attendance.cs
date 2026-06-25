using HRMS.Core.Postgres.Common;
using HRMS.Shared.Domain.Entity;

namespace AttendanceFeature.Domain
{
    public class Attendance : BaseEntity
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime? AttendanceDate { get; set; }
        public DateTime? ClockIn { get; set; }
        public DateTime? ClockOut { get; set; }
        public string? Status { get; set; }       // Present, Absent, Late, Half-Day, Holiday
        public string? ShiftType { get; set; }    // Morning, Evening, Night
        public string? Location { get; set; }
        public string? IpAddress { get; set; }
        public int? OvertimeMinutes { get; set; }
        public string? Notes { get; set; }
        public UserBase? UserContext { get; set; }
    }
}
