using System.Security.Cryptography;
using System.Text;
using FintechEducation.Web.Data;
using FintechEducation.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FintechEducation.Web.Services;

public class AlumniService : IAlumniService
{
    private readonly AppDbContext _db;

    public AlumniService(AppDbContext db) => _db = db;

    public async Task<List<AlumniDto>> GetAllAsync(string? search, int? year, InvitationStatus? status)
    {
        var query = _db.Alumni.Include(a => a.Invitations).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(a => a.FullName.Contains(search) || a.Degree.Contains(search));

        if (year.HasValue)
            query = query.Where(a => a.GraduationYear == year.Value);

        var list = await query.OrderBy(a => a.FullName).ToListAsync();

        return list.Select(ToAlumniDto)
                   .Where(d => status == null || d.Status == status.ToString())
                   .ToList();
    }

    public async Task<AlumniDetailDto?> GetDetailAsync(int id)
    {
        var a = await _db.Alumni
            .Include(x => x.Invitations)
            .Include(x => x.Donations)
            .FirstOrDefaultAsync(x => x.AlumniId == id);

        if (a == null) return null;

        var latest = a.Invitations.OrderByDescending(i => i.SentDate).FirstOrDefault();

        return new AlumniDetailDto(
            a.AlumniId, a.FullName, a.Degree, a.GraduationYear,
            StatusOf(latest), latest?.Token, latest?.ExpiryDate,
            a.IsDonor, a.TotalDonated,
            a.Donations.OrderByDescending(d => d.DonationId).Select(d => ToDonationDto(d)).ToList());
    }

    public async Task<AlumniDto> MarkAsAlumniAsync(string fullName, string degree, int graduationYear)
    {
        var alumni = new Alumni { FullName = fullName, Degree = degree, GraduationYear = graduationYear };
        alumni.Invitations.Add(new AlumniInvitation());

        _db.Alumni.Add(alumni);
        await _db.SaveChangesAsync();
        return ToAlumniDto(alumni);
    }

    // Status change and donor flag are saved together in one SaveChanges (one transaction).
    public async Task AcceptInvitationAsync(string token)
    {
        var invitation = await FindInvitationAsync(token);
        invitation.Accept();
        invitation.Alumni!.IsDonor = true;
        await _db.SaveChangesAsync();
    }

    public async Task DeclineInvitationAsync(string token)
    {
        var invitation = await FindInvitationAsync(token);
        invitation.Decline();
        await _db.SaveChangesAsync();
    }

    public async Task ResendInvitationAsync(int alumniId)
    {
        var alumni = await _db.Alumni.Include(a => a.Invitations)
            .FirstOrDefaultAsync(a => a.AlumniId == alumniId)
            ?? throw new KeyNotFoundException("Alumni not found.");

        if (alumni.IsDonor)
            throw new InvalidOperationException("This alumnus is already a donor.");

        var latest = alumni.Invitations.OrderByDescending(i => i.SentDate).FirstOrDefault();
        if (latest != null && latest.Status == InvitationStatus.Pending && latest.ExpiryDate > DateTime.UtcNow)
            throw new InvalidOperationException("A valid invitation is already pending.");

        alumni.Invitations.Add(new AlumniInvitation());
        await _db.SaveChangesAsync();
    }

    public async Task<DonationDto> DonateAsync(int alumniId, decimal amount, string scholarship, bool payItForward)
    {
        if (amount < 500)
            throw new InvalidOperationException("Minimum donation is Rs 500.");

        var alumni = await _db.Alumni.FirstOrDefaultAsync(a => a.AlumniId == alumniId)
            ?? throw new KeyNotFoundException("Alumni not found.");

        if (!alumni.IsDonor)
            throw new InvalidOperationException("Accept the invitation before donating.");

        var last = await _db.Donations.OrderByDescending(d => d.DonationId).FirstOrDefaultAsync();

        var donation = new Donation
        {
            AlumniId = alumniId,
            Amount = amount,
            Scholarship = scholarship,
            PayItForward = payItForward,
            PreviousHash = last?.Hash ?? "GENESIS"
        };
        donation.Hash = ComputeHash(donation);

        alumni.TotalDonated += amount;
        _db.Donations.Add(donation);
        await _db.SaveChangesAsync();

        return ToDonationDto(donation);
    }

    public async Task<FunnelDto> GetFunnelAsync()
    {
        var invited = await _db.Alumni.CountAsync();
        var accepted = await _db.AlumniInvitations.CountAsync(i => i.Status == InvitationStatus.Accepted);
        var donated = await _db.Alumni.CountAsync(a => a.TotalDonated > 0);
        return new FunnelDto(invited, accepted, donated);
    }

    public async Task<int> SeedSampleDataAsync()
    {
        if (await _db.Alumni.AnyAsync()) return 0;

        var samples = new[]
        {
            ("Sana Iqbal", "BSc Computer Science", 2022),
            ("Faizan Ali", "BSc Software Eng.", 2022),
            ("Zainab Malik", "BSc Software Eng.", 2024)
        };

        foreach (var (name, degree, year) in samples)
        {
            var alumni = new Alumni { FullName = name, Degree = degree, GraduationYear = year };
            alumni.Invitations.Add(new AlumniInvitation());
            _db.Alumni.Add(alumni);
        }

        await _db.SaveChangesAsync();
        return samples.Length;
    }

    private async Task<AlumniInvitation> FindInvitationAsync(string token)
    {
        return await _db.AlumniInvitations.Include(i => i.Alumni)
                   .FirstOrDefaultAsync(i => i.Token == token)
               ?? throw new KeyNotFoundException("Invitation not found.");
    }

    private static string StatusOf(AlumniInvitation? i) =>
        i == null ? "None"
        : i.Status == InvitationStatus.Pending && i.ExpiryDate < DateTime.UtcNow ? "Expired"
        : i.Status.ToString();

    private static AlumniDto ToAlumniDto(Alumni a)
    {
        var latest = a.Invitations.OrderByDescending(i => i.SentDate).FirstOrDefault();
        return new AlumniDto(a.AlumniId, a.FullName, a.Degree, a.GraduationYear, StatusOf(latest), a.TotalDonated);
    }

    private static DonationDto ToDonationDto(Donation d) =>
        new(d.DonatedOn, d.Scholarship, d.Amount, d.PayItForward, d.Hash);

    private static string ComputeHash(Donation d)
    {
        var text = $"{d.PreviousHash}|{d.AlumniId}|{d.Amount}|{d.Scholarship}|{d.DonatedOn:O}";
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
    }
}