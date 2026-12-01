namespace AttendanceManagement.API.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public int DepartmentId { get; set; }

        // Navigation property
        public Department? Department { get; set; }
    }
}