using AttendanceManagement.API.DTOs;
using AttendanceManagement.API.Models;
using AttendanceManagement.API.Repositories.Interface;
using AttendanceManagement.API.Services.Interface;

namespace AttendanceManagement.API.Services.Implementation
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<List<DepartmentDto>> GetAllAsync()
        {
            var departments = await _departmentRepository.GetAllAsync();

            return departments.Select(d => new DepartmentDto
            {
                DepartmentId = d.DepartmentId,
                DepartmentName = d.DepartmentName,
                Description = d.Description
            }).ToList();
        }

        public async Task<DepartmentDto?> GetByIdAsync(int id)
        {
            var department = await _departmentRepository.GetByIdAsync(id);

            if (department == null)
            {
                return null;
            }

            return new DepartmentDto
            {
                DepartmentId = department.DepartmentId,
                DepartmentName = department.DepartmentName,
                Description = department.Description
            };
        }

        public async Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto)
        {
            var department = new Department
            {
                DepartmentName = dto.DepartmentName,
                Description = dto.Description
            };

            var createdDepartment = await _departmentRepository.AddAsync(department);

            return new DepartmentDto
            {
                DepartmentId = createdDepartment.DepartmentId,
                DepartmentName = createdDepartment.DepartmentName,
                Description = createdDepartment.Description
            };
        }

        public async Task<DepartmentDto?> UpdateAsync(int id, UpdateDepartmentDto dto)
        {
            var department = new Department
            {
                DepartmentName = dto.DepartmentName,
                Description = dto.Description
            };

            var updatedDepartment = await _departmentRepository.UpdateAsync(id, department);

            if (updatedDepartment == null)
            {
                return null;
            }

            return new DepartmentDto
            {
                DepartmentId = updatedDepartment.DepartmentId,
                DepartmentName = updatedDepartment.DepartmentName,
                Description = updatedDepartment.Description
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _departmentRepository.DeleteAsync(id);
        }
    }
}