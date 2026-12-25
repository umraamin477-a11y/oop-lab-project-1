using System.ComponentModel.DataAnnotations;

namespace FintechEducation2.Models
{
    public class Application
    {
        public int Id { get; set; }

        [StringLength(30)]
        public string ApplicationCode { get; set; } = "";

        public int StudentId { get; set; }
        public Student? Student { get; set; }

        [Required, StringLength(150)]
        public string ScholarshipName { get; set; } = "";

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        // Academic
        [Range(0, 4)] public double CGPA { get; set; }
        [Range(0, 100)] public double Attendance { get; set; }
        [StringLength(1000)] public string PreviousPerformance { get; set; } = "";

        // Financial
        [Range(0, 100000000)] public double MonthlyFamilyIncome { get; set; }
        [Range(1, 20)] public int FamilyMembers { get; set; } = 1;
        [StringLength(1000)] public string FinancialNeedInfo { get; set; } = "";

        // Skills (comma-separated, jaise frontend mein)
        [StringLength(500)] public string TechnicalSkills { get; set; } = "";
        [StringLength(500)] public string Certifications { get; set; } = "";
        [StringLength(500)] public string VolunteerExperience { get; set; } = "";
        [StringLength(500)] public string Extracurriculars { get; set; } = "";

        // Scores (0-100 normalized: need aur skills)
        public double FinancialNeedScore { get; set; }
        public double SkillsActivitiesScore { get; set; }
        public double TotalScore { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Submitted";

        [StringLength(500)]
        public string ReviewRemarks { get; set; } = "";
    }
}