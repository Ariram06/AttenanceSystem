
namespace AttendanceManagement.API.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }

        public int StudentId { get; set; }

        public int SubjectId { get; set; }

        public DateTime AttendanceDate { get; set; }

        public string Status { get; set; } = string.Empty;

        // Navigation properties
        public Student? Student { get; set; }

        public Subject? Subject { get; set; }
    }
}
