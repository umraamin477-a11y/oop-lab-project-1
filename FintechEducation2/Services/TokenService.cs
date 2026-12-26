using System.Security.Claims;
using System.Text;
using FintechEducation2.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FintechEducation2.Services
{
    public class TokenService
    {
        private readonly string _key;

        public TokenService(IConfiguration config)
        {
            _key = config["Jwt:Key"]
                ?? throw new InvalidOperationException("Jwt:Key appsettings.Development.json mein nahi hai.");
        }

        public string Create(User user)
        {
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key)),
                    SecurityAlgorithms.HmacSha256)
            };
            return new JsonWebTokenHandler().CreateToken(descriptor);
        }
    }
}