namespace FintechEducation2.Models
{
    public class OtpCode
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string CodeHash { get; set; } = "";
        public DateTime ExpiresAt { get; set; }
        public int Attempts { get; set; }
        public bool Used { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}