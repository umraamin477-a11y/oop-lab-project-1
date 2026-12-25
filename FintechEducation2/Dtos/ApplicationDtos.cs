using System.ComponentModel.DataAnnotations;

namespace FintechEducation2.Dtos
{
    public class SubmitApplicationDto
    {
        [Required, StringLength(100, MinimumLength = 3)] public string Name { get; set; } = "";
        [Required, StringLength(40, MinimumLength = 4)] public string StudentIdNumber { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required] public string Department { get; set; } = "";
        [Range(1, 8)] public int Semester { get; set; } = 1;
        [Required] public string ScholarshipName { get; set; } = "";

        [Range(0, 4)] public double CGPA { get; set; }
        [Range(0, 100)] public double Attendance { get; set; }
        [Required, MinLength(10)] public string PreviousPerformance { get; set; } = "";

        [Range(0, 100000000)] public double MonthlyFamilyIncome { get; set; }
        [Range(1, 20)] public int FamilyMembers { get; set; } = 1;
        [Required, MinLength(10)] public string FinancialNeedInfo { get; set; } = "";

        public string TechnicalSkills { get; set; } = "";
        public string Certifications { get; set; } = "";
        public string VolunteerExperience { get; set; } = "";
        public string Extracurriculars { get; set; } = "";
    }

    public class StatusUpdateDto
    {
        [Required] public string Status { get; set; } = "";
        public string Remarks { get; set; } = "";
    }
}