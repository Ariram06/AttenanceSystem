
using AttendanceManagement.API.Models;

namespace AttendanceManagement.API.Repositories.Interface
{
    public interface IAttendanceRepository
    {
        Task<List<Attendance>> GetAllAsync();

        Task<Attendance?> GetByIdAsync(int id);

        Task<Attendance> AddAsync(Attendance attendance);

        Task UpdateAsync(Attendance attendance);

        Task DeleteAsync(Attendance attendance);

        Task<bool> ExistsAsync(
            int studentId,
            int subjectId,
            DateTime attendanceDate);
    }
}
