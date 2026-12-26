using FintechEducation.Web.Models;

namespace FintechEducation.Web.Services;

public record AlumniDto(int Id, string Name, string Degree, int Year, string Status, decimal Amount);
public record FunnelDto(int Invited, int Accepted, int Donated);
public record DonationDto(DateTime Date, string Scholarship, decimal Amount, bool PayItForward, string Hash);
public record AlumniDetailDto(int Id, string Name, string Degree, int Year, string InvitationStatus,
    string? Token, DateTime? ExpiryDate, bool IsDonor, decimal TotalDonated, List<DonationDto> Donations);

public interface IAlumniService
{
    Task<List<AlumniDto>> GetAllAsync(string? search, int? year, InvitationStatus? status);
    Task<AlumniDetailDto?> GetDetailAsync(int id);
    Task<AlumniDto> MarkAsAlumniAsync(string fullName, string degree, int graduationYear);
    Task AcceptInvitationAsync(string token);
    Task DeclineInvitationAsync(string token);
    Task ResendInvitationAsync(int alumniId);
    Task<DonationDto> DonateAsync(int alumniId, decimal amount, string scholarship, bool payItForward);
    Task<FunnelDto> GetFunnelAsync();
    Task<int> SeedSampleDataAsync();
}