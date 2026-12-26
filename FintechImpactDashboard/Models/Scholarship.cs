namespace FINTECHIMPACTDASHBOARD.Models
{
    public class Scholarship
    {
        public int ScholarshipId { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public string Field { get; set; } = "";
        public decimal Amount { get; set; }
        public int Seats { get; set; }
        public decimal MinCgpa { get; set; }
        public DateTime Deadline { get; set; }
        public string? CreatedBy { get; set; }
        public bool IsActive { get; set; }
    }
}