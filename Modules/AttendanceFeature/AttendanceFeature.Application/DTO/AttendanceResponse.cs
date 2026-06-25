using HRMS.Shared.Application.DTOs;

namespace AttendanceFeature.Application.DTO
{
    public class CreateAttendanceResponse
    {
        public string? AttendanceId { get; set; }
    }

    public class UpdateAttendanceResponse
    {
        public string? AttendanceId { get; set; }
    }

    public class DeleteAttendanceResponse
    {
        public string? AttendanceId { get; set; }
    }

    public class GetAllAttendanceItem
    {
        public string? AttendanceId { get; set; }
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime? AttendanceDate { get; set; }
        public DateTime? ClockIn { get; set; }
        public DateTime? ClockOut { get; set; }
        public string? Status { get; set; }
        public string? ShiftType { get; set; }
        public string? Location { get; set; }
        public string? IpAddress { get; set; }
        public int? OvertimeMinutes { get; set; }
        public string? Notes { get; set; }
        public UserBaseItem? UserContext { get; set; }
    }

    public class GetAllAttendanceResponse
    {
        public List<GetAllAttendanceItem>? AttendanceRecords { get; set; }
    }
}
