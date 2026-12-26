using System.Security.Claims;
using FintechEducation2.Data;
using FintechEducation2.Dtos;
using FintechEducation2.Models;
using FintechEducation2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FintechEducation2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly PasswordService _passwords;
        private readonly TokenService _tokens;
        private readonly OtpService _otp;

        public AuthController(ApplicationDbContext db, PasswordService passwords, TokenService tokens, OtpService otp)
        {
            _db = db;
            _passwords = passwords;
            _tokens = tokens;
            _otp = otp;
        }

        [HttpPost("register/student")]
        public Task<IActionResult> RegisterStudent(RegisterDto dto) => Register<Student>(dto);

        [HttpPost("register/donor")]
        public Task<IActionResult> RegisterDonor(RegisterDto dto) => Register<Donor>(dto);

        private async Task<IActionResult> Register<T>(RegisterDto dto) where T : User, new()
        {
            string email = dto.Email.Trim().ToLower();

            if (await _db.Users.AnyAsync(u => u.Email == email))
                return Conflict("Is email se account pehle se bana hua hai.");

            var user = new T
            {
                Name = dto.Name.Trim(),
                Email = email,
                Phone = dto.Phone,
                PasswordHash = _passwords.Hash(dto.Password),
                IsEmailVerified = false
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            try { await _otp.SendAsync(email); }
            catch
            {
                return StatusCode(502, "Account ban gaya lekin email nahi ja saki. Dobara code mangwayein.");
            }

            return Created("", new
            {
                user.Id, user.Name, user.Email, user.Role,
                message = "Verification code email par bhej diya gaya hai."
            });
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(VerifyOtpDto dto)
        {
            string email = dto.Email.Trim().ToLower();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return NotFound("Is email ka account nahi mila.");
            if (user.IsEmailVerified) return Ok(new { message = "Email pehle se verified hai." });

            var error = await _otp.VerifyAsync(email, dto.Code.Trim());
            if (error != null) return BadRequest(error);

            user.IsEmailVerified = true;
            await _db.SaveChangesAsync();
            return Ok(new { message = "Email verify ho gayi. Ab login karein." });
        }

        [HttpPost("resend-otp")]
        public async Task<IActionResult> ResendOtp(EmailDto dto)
        {
            string email = dto.Email.Trim().ToLower();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return NotFound("Is email ka account nahi mila.");
            if (user.IsEmailVerified) return BadRequest("Email pehle se verified hai.");

            try { await _otp.SendAsync(email); }
            catch { return StatusCode(502, "Email nahi ja saki. Thori der baad try karein."); }

            return Ok(new { message = "Naya code bhej diya gaya hai." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            string email = dto.Email.Trim().ToLower();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || !_passwords.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Email ya password ghalat hai.");

            if (!string.IsNullOrEmpty(dto.Role) && dto.Role != user.Role)
                return Unauthorized($"Ye {dto.Role} ka account nahi hai.");

            if (!user.IsEmailVerified)
                return StatusCode(403, "Pehle apni email verify karein (OTP).");

            return Ok(new
            {
                token = _tokens.Create(user),
                user = new { user.Id, user.Name, user.Email, user.Role }
            });
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me() => Ok(new
        {
            Id = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier),
            Email = HttpContext.User.FindFirstValue(ClaimTypes.Email),
            Role = HttpContext.User.FindFirstValue(ClaimTypes.Role)
        });
    }
}