
using AttendanceManagement.API.DTOs;
using AttendanceManagement.API.Models;
using AttendanceManagement.API.Repositories.Interface;
using AttendanceManagement.API.Services.Interface;

namespace AttendanceManagement.API.Services.Implementation
{
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectService(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }

        public async Task<List<SubjectDto>> GetAllAsync()
        {
            var subjects = await _subjectRepository.GetAllAsync();

            return subjects.Select(s => new SubjectDto
            {
                SubjectId = s.SubjectId,
                SubjectName = s.SubjectName,
                SubjectCode = s.SubjectCode,
                DepartmentId = s.DepartmentId,
                DepartmentName = s.Department?.DepartmentName
            }).ToList();
        }

        public async Task<SubjectDto?> GetByIdAsync(int id)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);

            if (subject == null)
                return null;

            return new SubjectDto
            {
                SubjectId = subject.SubjectId,
                SubjectName = subject.SubjectName,
                SubjectCode = subject.SubjectCode,
                DepartmentId = subject.DepartmentId,
                DepartmentName = subject.Department?.DepartmentName
            };
        }

        public async Task<SubjectDto> CreateAsync(CreateSubjectDto dto)
        {
            var subject = new Subject
            {
                SubjectName = dto.SubjectName,
                SubjectCode = dto.SubjectCode,
                DepartmentId = dto.DepartmentId
            };

            var created = await _subjectRepository.AddAsync(subject);

            // Reload to get the related DepartmentName
            var savedSubject = await _subjectRepository.GetByIdAsync(created.SubjectId);

            return new SubjectDto
            {
                SubjectId = created.SubjectId,
                SubjectName = created.SubjectName,
                SubjectCode = created.SubjectCode,
                DepartmentId = created.DepartmentId,
                DepartmentName = savedSubject?.Department?.DepartmentName
            };
        }

        public async Task<SubjectDto?> UpdateAsync(int id, UpdateSubjectDto dto)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);

            if (subject == null)
                return null;

            subject.SubjectName = dto.SubjectName;
            subject.SubjectCode = dto.SubjectCode;
            subject.DepartmentId = dto.DepartmentId;

            await _subjectRepository.UpdateAsync(subject);

            return new SubjectDto
            {
                SubjectId = subject.SubjectId,
                SubjectName = subject.SubjectName,
                SubjectCode = subject.SubjectCode,
                DepartmentId = subject.DepartmentId,
                DepartmentName = subject.Department?.DepartmentName
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);

            if (subject == null)
                return false;

            await _subjectRepository.DeleteAsync(subject);

            return true;
        }
    }
}
