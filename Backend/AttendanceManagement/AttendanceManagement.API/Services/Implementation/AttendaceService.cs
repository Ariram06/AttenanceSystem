
using AttendanceManagement.API.DTOs;
using AttendanceManagement.API.Models;
using AttendanceManagement.API.Repositories.Interface;
using AttendanceManagement.API.Services.Interface;

namespace AttendanceManagement.API.Services.Implementation
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly ISubjectRepository _subjectRepository;

        public AttendanceService(
            IAttendanceRepository attendanceRepository,
            IStudentRepository studentRepository,
            ISubjectRepository subjectRepository)
        {
            _attendanceRepository = attendanceRepository;
            _studentRepository = studentRepository;
            _subjectRepository = subjectRepository;
        }

        // Get all attendance records
        public async Task<List<AttendanceDto>> GetAllAsync()
        {
            var records = await _attendanceRepository.GetAllAsync();

            return records.Select(a => new AttendanceDto
            {
                AttendanceId = a.AttendanceId,
                StudentId = a.StudentId,
                StudentName = a.Student?.StudentName,
                SubjectId = a.SubjectId,
                SubjectName = a.Subject?.SubjectName,
                AttendanceDate = a.AttendanceDate,
                Status = a.Status
            }).ToList();
        }

        // Get attendance by ID
        public async Task<AttendanceDto?> GetByIdAsync(int id)
        {
            var attendance = await _attendanceRepository.GetByIdAsync(id);

            if (attendance == null)
                return null;

            return new AttendanceDto
            {
                AttendanceId = attendance.AttendanceId,
                StudentId = attendance.StudentId,
                StudentName = attendance.Student?.StudentName,
                SubjectId = attendance.SubjectId,
                SubjectName = attendance.Subject?.SubjectName,
                AttendanceDate = attendance.AttendanceDate,
                Status = attendance.Status
            };
        }

        // Create attendance
        public async Task<AttendanceDto> CreateAsync(CreateAttendanceDto dto)
        {
            // Validate status
            if (dto.Status != "Present" && dto.Status != "Absent")
                throw new ArgumentException(
                    "Status must be either Present or Absent.");

            // Check student
            var student = await _studentRepository.GetByIdAsync(dto.StudentId);

            if (student == null)
                throw new ArgumentException("Student not found.");

            // Check subject
            var subject = await _subjectRepository.GetByIdAsync(dto.SubjectId);

            if (subject == null)
                throw new ArgumentException("Subject not found.");

            // Normalize date
            var attendanceDate = dto.AttendanceDate.Date;

            // Prevent duplicate attendance
            bool exists = await _attendanceRepository.ExistsAsync(
                dto.StudentId,
                dto.SubjectId,
                attendanceDate);

            if (exists)
                throw new InvalidOperationException(
                    "Attendance already exists for this student, subject and date.");

            var attendance = new Attendance
            {
                StudentId = dto.StudentId,
                SubjectId = dto.SubjectId,
                AttendanceDate = attendanceDate,
                Status = dto.Status
            };

            var created = await _attendanceRepository.AddAsync(attendance);

            return new AttendanceDto
            {
                AttendanceId = created.AttendanceId,
                StudentId = created.StudentId,
                StudentName = student.StudentName,
                SubjectId = created.SubjectId,
                SubjectName = subject.SubjectName,
                AttendanceDate = created.AttendanceDate,
                Status = created.Status
            };
        }

        // Update attendance status
        public async Task<AttendanceDto?> UpdateAsync(
            int id,
            UpdateAttendanceDto dto)
        {
            if (dto.Status != "Present" && dto.Status != "Absent")
                throw new ArgumentException(
                    "Status must be either Present or Absent.");

            var attendance = await _attendanceRepository.GetByIdAsync(id);

            if (attendance == null)
                return null;

            attendance.Status = dto.Status;

            await _attendanceRepository.UpdateAsync(attendance);

            return new AttendanceDto
            {
                AttendanceId = attendance.AttendanceId,
                StudentId = attendance.StudentId,
                StudentName = attendance.Student?.StudentName,
                SubjectId = attendance.SubjectId,
                SubjectName = attendance.Subject?.SubjectName,
                AttendanceDate = attendance.AttendanceDate,
                Status = attendance.Status
            };
        }

        // Delete attendance
        public async Task<bool> DeleteAsync(int id)
        {
            var attendance = await _attendanceRepository.GetByIdAsync(id);

            if (attendance == null)
                return false;

            await _attendanceRepository.DeleteAsync(attendance);

            return true;
        }
    }
}
