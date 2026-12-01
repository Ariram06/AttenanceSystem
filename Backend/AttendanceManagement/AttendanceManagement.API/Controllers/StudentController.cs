using AttendanceManagement.API.DTOs;
using AttendanceManagement.API.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: api/Student
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _studentService.GetAllAsync();
            return Ok(students);
        }

        // GET: api/Student/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _studentService.GetByIdAsync(id);

            if (student == null)
                return NotFound("Student not found.");

            return Ok(student);
        }

        // POST: api/Student
        [HttpPost]
        public async Task<IActionResult> Create(CreateStudentDto dto)
        {
            var student = await _studentService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = student.StudentId },
                student
            );
        }

        // PUT: api/Student/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateStudentDto dto)
        {
            var student = await _studentService.UpdateAsync(id, dto);

            if (student == null)
                return NotFound("Student not found.");

            return Ok(student);
        }

        // DELETE: api/Student/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _studentService.DeleteAsync(id);

            if (!result)
                return NotFound("Student not found.");

            return NoContent();
        }
    }
}