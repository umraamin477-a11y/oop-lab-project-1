using FintechEducation2.Data;
using FintechEducation2.Dtos;
using FintechEducation2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FintechEducation2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public StudentsController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetAll() =>
            await _db.Students.OrderBy(s => s.Name).ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetById(int id)
        {
            var s = await _db.Students.FindAsync(id);
            return s == null ? NotFound() : s;
        }

        [HttpPost]
        public async Task<ActionResult<Student>> Register(StudentDto dto)
        {
            if (await _db.Students.AnyAsync(s => s.Email == dto.Email || s.StudentIdNumber == dto.StudentIdNumber))
                return Conflict("Is email ya Student ID ka student pehle se maujood hai.");
            if (dto.InstitutionId != null && !await _db.Institutions.AnyAsync(i => i.Id == dto.InstitutionId))
                return BadRequest("Institution nahi mila.");

            var s = new Student
            {
                Name = dto.Name, Email = dto.Email, StudentIdNumber = dto.StudentIdNumber,
                Department = dto.Department, Semester = dto.Semester, InstitutionId = dto.InstitutionId
            };
            _db.Students.Add(s);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = s.Id }, s);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, StudentDto dto)
        {
            var s = await _db.Students.FindAsync(id);
            if (s == null) return NotFound();
            if (await _db.Students.AnyAsync(x => x.Id != id && (x.Email == dto.Email || x.StudentIdNumber == dto.StudentIdNumber)))
                return Conflict("Ye email ya Student ID kisi aur student ki hai.");
            if (dto.InstitutionId != null && !await _db.Institutions.AnyAsync(i => i.Id == dto.InstitutionId))
                return BadRequest("Institution nahi mila.");

            s.Name = dto.Name; s.Email = dto.Email; s.StudentIdNumber = dto.StudentIdNumber;
            s.Department = dto.Department; s.Semester = dto.Semester; s.InstitutionId = dto.InstitutionId;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // Dhyan: student delete karne se uski saari applications bhi delete ho jati hain
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var s = await _db.Students.FindAsync(id);
            if (s == null) return NotFound();
            _db.Students.Remove(s);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}