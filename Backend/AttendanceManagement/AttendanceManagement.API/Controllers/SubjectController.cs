
using AttendanceManagement.API.DTOs;
using AttendanceManagement.API.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectService _subjectService;

        public SubjectController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        // GET: api/Subject
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var subjects = await _subjectService.GetAllAsync();
            return Ok(subjects);
        }

        // GET: api/Subject/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var subject = await _subjectService.GetByIdAsync(id);

            if (subject == null)
                return NotFound(new { message = "Subject not found." });

            return Ok(subject);
        }

        // POST: api/Subject
        [HttpPost]
        public async Task<IActionResult> Create(CreateSubjectDto dto)
        {
            var subject = await _subjectService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = subject.SubjectId },
                subject
            );
        }

        // PUT: api/Subject/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateSubjectDto dto)
        {
            var subject = await _subjectService.UpdateAsync(id, dto);

            if (subject == null)
                return NotFound(new { message = "Subject not found." });

            return Ok(subject);
        }

        // DELETE: api/Subject/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _subjectService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Subject not found." });

            return NoContent();
        }
    }
}
