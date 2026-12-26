using System.ComponentModel.DataAnnotations;

namespace FintechEducation2.Models
{
    public class Student : User
    {
        public Student() { Role = "Student"; }

        [StringLength(40)]
        public string? StudentIdNumber { get; set; }

        [StringLength(100)]
        public string Department { get; set; } = "";

        [Range(1, 8)]
        public int Semester { get; set; } = 1;

        public int? InstitutionId { get; set; }
        public Institution? Institution { get; set; }

        public List<Application> Applications { get; set; } = new();
    }
}