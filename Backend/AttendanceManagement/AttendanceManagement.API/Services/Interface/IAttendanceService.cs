
using AttendanceManagement.API.DTOs;

namespace AttendanceManagement.API.Services.Interface
{
    public interface IAttendanceService
    {
        Task<List<AttendanceDto>> GetAllAsync();

        Task<AttendanceDto?> GetByIdAsync(int id);

        Task<AttendanceDto> CreateAsync(CreateAttendanceDto dto);

        Task<AttendanceDto?> UpdateAsync(int id, UpdateAttendanceDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
