namespace FintechImpactDashboard.Models
{
    public class StudentProgress
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = "";
        public string Department { get; set; } = "";
        public decimal TotalReceived { get; set; }
        public decimal LatestGpa { get; set; }
        public string GpaHistory { get; set; } = "";
    }

    public class DashboardViewModel
    {
        public decimal TotalRaised { get; set; }
        public decimal TotalDisbursed { get; set; }
        public int StudentsSupported { get; set; }
        public decimal RemainingBalance { get; set; }
        public List<StudentProgress> Students { get; set; } = new List<StudentProgress>();
    }
}