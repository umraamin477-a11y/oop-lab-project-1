using System.ComponentModel.DataAnnotations;

namespace FintechEducation2.Dtos
{
    public class PersonDto
    {
        [Required, StringLength(100, MinimumLength = 3)] public string Name { get; set; } = "";
        [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = "";
    }

    public class StudentDto : PersonDto
    {
        [Required, StringLength(40, MinimumLength = 4)] public string StudentIdNumber { get; set; } = "";
        [StringLength(100)] public string Department { get; set; } = "";
        [Range(1, 8)] public int Semester { get; set; } = 1;
        public int? InstitutionId { get; set; }
    }
}