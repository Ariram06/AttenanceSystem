using AttendanceManagement.API.Models;

namespace AttendanceManagement.API.Repositories.Interface
{
    public interface IDepartmentRepository
    {
        Task<List<Department>> GetAllAsync();

        Task<Department?> GetByIdAsync(int id);

        Task<Department> AddAsync(Department department);

        Task<Department?> UpdateAsync(int id, Department department);

        Task<bool> DeleteAsync(int id);
    }
}