namespace FintechEducation.Web.Models;

public class AlumniInvitation
{
    public int InvitationId { get; set; }
    public int AlumniId { get; set; }
    public Alumni? Alumni { get; set; }

    public string Token { get; private set; } = Guid.NewGuid().ToString("N");
    public DateTime SentDate { get; private set; } = DateTime.UtcNow;
    public DateTime ExpiryDate { get; private set; } = DateTime.UtcNow.AddDays(30);
    public DateTime? RespondedDate { get; private set; }
    public InvitationStatus Status { get; private set; } = InvitationStatus.Pending;

    public void Accept()
    {
        EnsureCanRespond();
        Status = InvitationStatus.Accepted;
        RespondedDate = DateTime.UtcNow;
    }

    public void Decline()
    {
        EnsureCanRespond();
        Status = InvitationStatus.Declined;
        RespondedDate = DateTime.UtcNow;
    }

    private void EnsureCanRespond()
    {
        if (Status != InvitationStatus.Pending)
            throw new InvalidOperationException("Only a pending invitation can be answered.");

        if (DateTime.UtcNow > ExpiryDate)
        {
            Status = InvitationStatus.Expired;
            throw new InvalidOperationException("This invitation has expired.");
        }
    }
}