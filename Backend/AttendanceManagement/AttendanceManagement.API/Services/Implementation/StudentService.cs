using AttendanceManagement.API.DTOs;
using AttendanceManagement.API.Models;
using AttendanceManagement.API.Repositories.Interface;
using AttendanceManagement.API.Services.Interface;

namespace AttendanceManagement.API.Services.Implementation
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        // Get all students
        public async Task<List<StudentDto>> GetAllAsync()
        {
            var students = await _studentRepository.GetAllAsync();

            return students.Select(s => new StudentDto
            {
                StudentId = s.StudentId,
                StudentName = s.StudentName,
                Email = s.Email,
                Phone = s.Phone,
                DepartmentId = s.DepartmentId,
                DepartmentName = s.Department?.DepartmentName
            }).ToList();
        }

        // Get student by ID
        public async Task<StudentDto?> GetByIdAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
                return null;

            return new StudentDto
            {
                StudentId = student.StudentId,
                StudentName = student.StudentName,
                Email = student.Email,
                Phone = student.Phone,
                DepartmentId = student.DepartmentId,
                DepartmentName = student.Department?.DepartmentName
            };
        }

        // Create student
        public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
        {
            var student = new Student
            {
                StudentName = dto.StudentName,
                Email = dto.Email,
                Phone = dto.Phone,
                DepartmentId = dto.DepartmentId
            };

            var createdStudent = await _studentRepository.AddAsync(student);

            return new StudentDto
            {
                StudentId = createdStudent.StudentId,
                StudentName = createdStudent.StudentName,
                Email = createdStudent.Email,
                Phone = createdStudent.Phone,
                DepartmentId = createdStudent.DepartmentId
            };
        }

        // Update student
        public async Task<StudentDto?> UpdateAsync(int id, UpdateStudentDto dto)
        {
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
                return null;

            student.StudentName = dto.StudentName;
            student.Email = dto.Email;
            student.Phone = dto.Phone;
            student.DepartmentId = dto.DepartmentId;

            await _studentRepository.UpdateAsync(student);

            return new StudentDto
            {
                StudentId = student.StudentId,
                StudentName = student.StudentName,
                Email = student.Email,
                Phone = student.Phone,
                DepartmentId = student.DepartmentId,
                DepartmentName = student.Department?.DepartmentName
            };
        }

        // Delete student
        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
                return false;

            await _studentRepository.DeleteAsync(student);

            return true;
        }
    }
}