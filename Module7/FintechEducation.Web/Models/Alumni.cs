namespace FintechEducation.Web.Models;

public class Alumni
{
    public int AlumniId { get; set; }
    public int UserId { get; set; }
    public int StudentProfileId { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string Degree { get; set; } = string.Empty;
    public int GraduationYear { get; set; }

    public DateTime MarkedAsAlumniOn { get; set; } = DateTime.UtcNow;
    public bool IsDonor { get; set; }
    public decimal TotalDonated { get; set; }

    public List<AlumniInvitation> Invitations { get; set; } = new();
    public List<Donation> Donations { get; set; } = new();
}