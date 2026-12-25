using System.ComponentModel.DataAnnotations;

namespace FintechEducation2.Models
{
    public class Institution
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = "";

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = "";

        public bool IsVerified { get; set; } = false;
        public DateTime? VerifiedAt { get; set; }

        public List<Student> Students { get; set; } = new();
    }
}