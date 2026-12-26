using System.ComponentModel.DataAnnotations;

namespace FintechEducation2.Dtos
{
    public class RegisterDto
    {
        [Required, StringLength(100, MinimumLength = 3)] public string Name { get; set; } = "";
        [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = "";
        [StringLength(20)] public string Phone { get; set; } = "";
        [Required, MinLength(6)] public string Password { get; set; } = "";
    }

    public class LoginDto
    {
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required] public string Password { get; set; } = "";
        public string? Role { get; set; }
    }

    public class VerifyOtpDto
    {
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, StringLength(6, MinimumLength = 6)] public string Code { get; set; } = "";
    }

    public class EmailDto
    {
        [Required, EmailAddress] public string Email { get; set; } = "";
    }
}