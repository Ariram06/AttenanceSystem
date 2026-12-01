namespace AttendanceManagement.API.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }

        public string SubjectName { get; set; } = string.Empty;

        public string SubjectCode { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        // Navigation property
        public Department? Department { get; set; }
    }
}