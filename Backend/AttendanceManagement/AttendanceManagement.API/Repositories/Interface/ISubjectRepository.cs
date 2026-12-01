using AttendanceManagement.API.Models;

namespace AttendanceManagement.API.Repositories.Interface
{
    public interface ISubjectRepository
    {
        Task<List<Subject>> GetAllAsync();

        Task<Subject?> GetByIdAsync(int id);

        Task<Subject> AddAsync(Subject subject);

        Task UpdateAsync(Subject subject);

        Task DeleteAsync(Subject subject);
    }
}