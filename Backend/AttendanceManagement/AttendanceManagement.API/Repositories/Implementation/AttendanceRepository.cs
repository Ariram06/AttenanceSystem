
using AttendanceManagement.API.Data;
using AttendanceManagement.API.Models;
using AttendanceManagement.API.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace AttendanceManagement.API.Repositories.Implementation
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly AppDbContext _context;

        public AttendanceRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get all attendance records
        public async Task<List<Attendance>> GetAllAsync()
        {
            return await _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Subject)
                .ToListAsync();
        }

        // Get attendance by ID
        public async Task<Attendance?> GetByIdAsync(int id)
        {
            return await _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Subject)
                .FirstOrDefaultAsync(a => a.AttendanceId == id);
        }

        // Add attendance
        public async Task<Attendance> AddAsync(Attendance attendance)
        {
            await _context.Attendances.AddAsync(attendance);
            await _context.SaveChangesAsync();

            return attendance;
        }

        // Update attendance
        public async Task UpdateAsync(Attendance attendance)
        {
            _context.Attendances.Update(attendance);
            await _context.SaveChangesAsync();
        }

        // Delete attendance
        public async Task DeleteAsync(Attendance attendance)
        {
            _context.Attendances.Remove(attendance);
            await _context.SaveChangesAsync();
        }

        // Check duplicate attendance
        public async Task<bool> ExistsAsync(
            int studentId,
            int subjectId,
            DateTime attendanceDate)
        {
            return await _context.Attendances.AnyAsync(a =>
                a.StudentId == studentId &&
                a.SubjectId == subjectId &&
                a.AttendanceDate == attendanceDate.Date);
        }
    }
}
