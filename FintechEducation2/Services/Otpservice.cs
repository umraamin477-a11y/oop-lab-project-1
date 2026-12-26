using System.Security.Cryptography;
using FintechEducation2.Data;
using FintechEducation2.Models;
using Microsoft.EntityFrameworkCore;

namespace FintechEducation2.Services
{
    public class OtpService
    {
        private readonly ApplicationDbContext _db;
        private readonly PasswordService _passwords;
        private readonly EmailService _email;

        public OtpService(ApplicationDbContext db, PasswordService passwords, EmailService email)
        {
            _db = db;
            _passwords = passwords;
            _email = email;
        }

        // Naya code banata hai (purane band ho jate hain) aur email par bhejta hai
        public async Task SendAsync(string email)
        {
            var old = await _db.OtpCodes.Where(o => o.Email == email && !o.Used).ToListAsync();
            foreach (var o in old) o.Used = true;

            string code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            _db.OtpCodes.Add(new OtpCode
            {
                Email = email,
                CodeHash = _passwords.Hash(code),   // code database mein hash ho kar jata hai
                ExpiresAt = DateTime.UtcNow.AddMinutes(5)
            });
            await _db.SaveChangesAsync();
            await _email.SendOtpAsync(email, code);
        }

        // null = code sahi, warna error ka message
        public async Task<string?> VerifyAsync(string email, string code)
        {
            var otp = await _db.OtpCodes
                .Where(o => o.Email == email && !o.Used)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();

            if (otp == null) return "Koi active code nahi hai. Naya code mangwayein.";

            if (otp.ExpiresAt < DateTime.UtcNow)
            {
                otp.Used = true;
                await _db.SaveChangesAsync();
                return "Code expire ho gaya. Naya code mangwayein.";
            }

            if (otp.Attempts >= 5)
            {
                otp.Used = true;
                await _db.SaveChangesAsync();
                return "Bohat zyada ghalat koshishen. Naya code mangwayein.";
            }

            if (!_passwords.Verify(code, otp.CodeHash))
            {
                otp.Attempts++;
                await _db.SaveChangesAsync();
                return "Code ghalat hai.";
            }

            otp.Used = true;
            await _db.SaveChangesAsync();
            return null;
        }
    }
}