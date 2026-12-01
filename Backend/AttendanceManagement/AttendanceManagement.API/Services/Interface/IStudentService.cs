using AttendanceManagement.API.DTOs;

namespace AttendanceManagement.API.Services.Interface
{
    public interface IStudentService
    {
        Task<List<StudentDto>> GetAllAsync();

        Task<StudentDto?> GetByIdAsync(int id);

        Task<StudentDto> CreateAsync(CreateStudentDto dto);

        Task<StudentDto?> UpdateAsync(int id, UpdateStudentDto dto);

        Task<bool> DeleteAsync(int id);
    }
}