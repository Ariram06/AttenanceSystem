
namespace AttendanceManagement.API.DTOs
{
    // Used when displaying attendance records
    public class AttendanceDto
    {
        public int AttendanceId { get; set; }

        public int StudentId { get; set; }

        public string? StudentName { get; set; }

        public int SubjectId { get; set; }

        public string? SubjectName { get; set; }

        public DateTime AttendanceDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }

    // Used when creating attendance
    public class CreateAttendanceDto
    {
        public int StudentId { get; set; }

        public int SubjectId { get; set; }

        public DateTime AttendanceDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }

    // Used when updating attendance
    public class UpdateAttendanceDto
    {
        public string Status { get; set; } = string.Empty;
    }
}
