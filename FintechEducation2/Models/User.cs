using System.ComponentModel.DataAnnotations;

namespace FintechEducation2.Models
{
    public abstract class User
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = "";

        [StringLength(20)]
        public string Phone { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        [StringLength(20)]
        public string Role { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsEmailVerified { get; set; } = false;
    }
}