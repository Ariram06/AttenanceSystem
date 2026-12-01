
using AttendanceManagement.API.DTOs;
using AttendanceManagement.API.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        // GET: api/Attendance
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var records = await _attendanceService.GetAllAsync();

            return Ok(records);
        }

        // GET: api/Attendance/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var attendance = await _attendanceService.GetByIdAsync(id);

            if (attendance == null)
                return NotFound(new { message = "Attendance record not found." });

            return Ok(attendance);
        }

        // POST: api/Attendance
        [HttpPost]
        public async Task<IActionResult> Create(CreateAttendanceDto dto)
        {
            try
            {
                var attendance = await _attendanceService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = attendance.AttendanceId },
                    attendance
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // PUT: api/Attendance/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateAttendanceDto dto)
        {
            try
            {
                var attendance = await _attendanceService.UpdateAsync(id, dto);

                if (attendance == null)
                    return NotFound(new { message = "Attendance record not found." });

                return Ok(attendance);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/Attendance/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _attendanceService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Attendance record not found." });

            return NoContent();
        }
    }
}
