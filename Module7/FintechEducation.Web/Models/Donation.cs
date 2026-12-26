namespace FintechEducation.Web.Models;

public class Donation
{
    public int DonationId { get; set; }
    public int AlumniId { get; set; }
    public Alumni? Alumni { get; set; }

    public decimal Amount { get; set; }
    public string Scholarship { get; set; } = string.Empty;
    public bool PayItForward { get; set; }
    public DateTime DonatedOn { get; set; } = DateTime.UtcNow;

    // Hash-linked ledger (Module 5 can reuse this idea)
    public string PreviousHash { get; set; } = "GENESIS";
    public string Hash { get; set; } = string.Empty;
}