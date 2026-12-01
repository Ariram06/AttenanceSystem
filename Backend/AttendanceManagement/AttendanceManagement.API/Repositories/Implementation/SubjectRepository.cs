using AttendanceManagement.API.Data;
using AttendanceManagement.API.Models;
using AttendanceManagement.API.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace AttendanceManagement.API.Repositories.Implementation
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly AppDbContext _context;

        public SubjectRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get all subjects with department details
        public async Task<List<Subject>> GetAllAsync()
        {
            return await _context.Subjects
                .Include(s => s.Department)
                .ToListAsync();
        }

        // Get subject by ID
        public async Task<Subject?> GetByIdAsync(int id)
        {
            return await _context.Subjects
                .Include(s => s.Department)
                .FirstOrDefaultAsync(s => s.SubjectId == id);
        }

        // Add subject
        public async Task<Subject> AddAsync(Subject subject)
        {
            await _context.Subjects.AddAsync(subject);
            await _context.SaveChangesAsync();

            return subject;
        }

        // Update subject
        public async Task UpdateAsync(Subject subject)
        {
            _context.Subjects.Update(subject);
            await _context.SaveChangesAsync();
        }

        // Delete subject
        public async Task DeleteAsync(Subject subject)
        {
            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();
        }
    }
}