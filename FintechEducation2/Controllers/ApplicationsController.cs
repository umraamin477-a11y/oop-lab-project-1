using FintechEducation2.Data;
using FintechEducation2.Dtos;
using FintechEducation2.Models;
using FintechEducation2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FintechEducation2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationsController : ControllerBase
    {
        private static readonly string[] AllowedStatuses = { "Submitted", "Under Review", "Approved", "Rejected" };
        private readonly ApplicationDbContext _db;
        private readonly ScoreCalculator _calc;

        public ApplicationsController(ApplicationDbContext db, ScoreCalculator calc)
        {
            _db = db;
            _calc = calc;
        }

        // GET api/applications?status=Approved&search=ali  (score ke hisaab se ranked)
        [HttpGet]
        public async Task<ActionResult<List<Application>>> GetAll(string? status, string? search)
        {
            var q = _db.Applications.Include(a => a.Student).AsQueryable();
            if (!string.IsNullOrWhiteSpace(status)) q = q.Where(a => a.Status == status);
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(a => a.Student!.Name.Contains(search) || a.ApplicationCode.Contains(search));
            return await q.OrderByDescending(a => a.TotalScore).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Application>> GetById(int id)
        {
            var app = await _db.Applications.Include(a => a.Student).FirstOrDefaultAsync(a => a.Id == id);
            return app == null ? NotFound() : app;
        }

        // POST api/applications  (naya application jama karna)
        [HttpPost]
        public async Task<ActionResult<Application>> Submit(SubmitApplicationDto dto)
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.Email == dto.Email);
            if (student == null)
            {
                if (await _db.Students.AnyAsync(s => s.StudentIdNumber == dto.StudentIdNumber))
                    return Conflict("Ye Student ID kisi aur email ke saath pehle se registered hai.");

                student = new Student
                {
                    Name = dto.Name, Email = dto.Email, StudentIdNumber = dto.StudentIdNumber,
                    Department = dto.Department, Semester = dto.Semester
                };
                _db.Students.Add(student);
            }

            var app = new Application
            {
                Student = student, ScholarshipName = dto.ScholarshipName,
                CGPA = dto.CGPA, Attendance = dto.Attendance, PreviousPerformance = dto.PreviousPerformance,
                MonthlyFamilyIncome = dto.MonthlyFamilyIncome, FamilyMembers = dto.FamilyMembers,
                FinancialNeedInfo = dto.FinancialNeedInfo, TechnicalSkills = dto.TechnicalSkills,
                Certifications = dto.Certifications, VolunteerExperience = dto.VolunteerExperience,
                Extracurriculars = dto.Extracurriculars, Status = "Submitted"
            };
            _calc.CalculateAll(app);

            _db.Applications.Add(app);
            await _db.SaveChangesAsync();

            app.ApplicationCode = $"FE-{DateTime.UtcNow.Year}-{1000 + app.Id}";
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = app.Id }, app);
        }

        // PUT api/applications/5/status
        [Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, StatusUpdateDto dto)
        {
            if (!AllowedStatuses.Contains(dto.Status))
                return BadRequest("Status ye mein se ek ho: Submitted, Under Review, Approved, Rejected.");

            var app = await _db.Applications.FindAsync(id);
            if (app == null) return NotFound();

            app.Status = dto.Status;
            app.ReviewRemarks = dto.Remarks;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // POST api/applications/5/recalculate  (score dobara nikalna)
        [Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
        [HttpPost("{id}/recalculate")]
        public async Task<ActionResult<Application>> Recalculate(int id)
        {
            var app = await _db.Applications.FindAsync(id);
            if (app == null) return NotFound();
            _calc.CalculateAll(app);
            await _db.SaveChangesAsync();
            return app;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var app = await _db.Applications.FindAsync(id);
            if (app == null) return NotFound();
            _db.Applications.Remove(app);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
