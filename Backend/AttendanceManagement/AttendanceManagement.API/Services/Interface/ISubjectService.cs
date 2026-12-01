using AttendanceManagement.API.DTOs;

namespace AttendanceManagement.API.Services.Interface
{
    public interface ISubjectService
    {
        Task<List<SubjectDto>> GetAllAsync();

        Task<SubjectDto?> GetByIdAsync(int id);

        Task<SubjectDto> CreateAsync(CreateSubjectDto dto);

        Task<SubjectDto?> UpdateAsync(int id, UpdateSubjectDto dto);

        Task<bool> DeleteAsync(int id);
    }
}