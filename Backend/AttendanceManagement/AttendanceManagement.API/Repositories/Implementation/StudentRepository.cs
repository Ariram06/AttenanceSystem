using AttendanceManagement.API.Data;
using AttendanceManagement.API.Models;
using AttendanceManagement.API.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace AttendanceManagement.API.Repositories.Implementation
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get all students with their department details
        public async Task<List<Student>> GetAllAsync()
        {
            return await _context.Students
                .Include(s => s.Department)
                .ToListAsync();
        }

        // Get student by ID
        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students
                .Include(s => s.Department)
                .FirstOrDefaultAsync(s => s.StudentId == id);
        }

        // Add student
        public async Task<Student> AddAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            return student;
        }

        // Update student
        public async Task UpdateAsync(Student student)
        {
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
        }

        // Delete student
        public async Task DeleteAsync(Student student)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }
}