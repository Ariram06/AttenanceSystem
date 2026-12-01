namespace AttendanceManagement.API.DTOs
{
    // Used to return subject details
    public class SubjectDto
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public string SubjectCode { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
    }

    // Used when creating a subject
    public class CreateSubjectDto
    {
        public string SubjectName { get; set; } = string.Empty;
        public string SubjectCode { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
    }

    // Used when updating a subject
    public class UpdateSubjectDto
    {
        public string SubjectName { get; set; } = string.Empty;
        public string SubjectCode { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
    }
}