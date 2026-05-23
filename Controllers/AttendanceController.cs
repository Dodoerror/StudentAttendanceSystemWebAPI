using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAttendanceSystemWebAPI.Data;
using StudentAttendanceSystemWebAPI.Models;

namespace StudentAttendanceSystemWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Attendance
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttendanceRecord>>> GetAttendanceRecords()
        {
            return await _context.AttendanceRecords.ToListAsync();
        }

        // GET: api/Attendance/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AttendanceRecord>> GetAttendanceRecord(int id)
        {
            var record = await _context.AttendanceRecords.FindAsync(id);

            if (record == null)
            {
                return NotFound($"Attendance record with ID {id} not found.");
            }

            return Ok(record);
        }
    }
}