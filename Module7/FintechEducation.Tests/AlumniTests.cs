using FintechEducation.Web.Data;
using FintechEducation.Web.Models;
using FintechEducation.Web.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FintechEducation.Tests;

public class InvitationTests
{
    [Fact]
    public void NewInvitation_IsPending_AndExpiresIn30Days()
    {
        var invitation = new AlumniInvitation();

        Assert.Equal(InvitationStatus.Pending, invitation.Status);
        Assert.True(invitation.ExpiryDate > DateTime.UtcNow.AddDays(29));
    }

    [Fact]
    public void Accept_ChangesStatusToAccepted()
    {
        var invitation = new AlumniInvitation();
        invitation.Accept();

        Assert.Equal(InvitationStatus.Accepted, invitation.Status);
        Assert.NotNull(invitation.RespondedDate);
    }

    [Fact]
    public void Decline_AfterAccept_Throws()
    {
        var invitation = new AlumniInvitation();
        invitation.Accept();

        Assert.Throws<InvalidOperationException>(() => invitation.Decline());
    }
}

public class AlumniServiceTests : IDisposable
{
    private readonly SqliteConnection _conn;
    private readonly AppDbContext _db;
    private readonly AlumniService _service;

    public AlumniServiceTests()
    {
        _conn = new SqliteConnection("DataSource=:memory:");
        _conn.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_conn).Options;
        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
        _service = new AlumniService(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _conn.Dispose();
    }

    [Fact]
    public async Task MarkAsAlumni_CreatesAlumniWithPendingInvitation()
    {
        var dto = await _service.MarkAsAlumniAsync("Test User", "BSc Software Eng.", 2026);

        Assert.Equal("Pending", dto.Status);
        Assert.Equal(1, await _db.AlumniInvitations.CountAsync());
    }

    [Fact]
    public async Task Donate_BeforeAccepting_Throws()
    {
        var dto = await _service.MarkAsAlumniAsync("Test User", "BSc Software Eng.", 2026);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DonateAsync(dto.Id, 5000, "General Merit Fund", false));
    }

    [Fact]
    public async Task AcceptThenDonate_UpdatesTotal()
    {
        var dto = await _service.MarkAsAlumniAsync("Test User", "BSc Software Eng.", 2026);
        var token = (await _db.AlumniInvitations.SingleAsync()).Token;

        await _service.AcceptInvitationAsync(token);
        await _service.DonateAsync(dto.Id, 5000, "General Merit Fund", false);

        var detail = await _service.GetDetailAsync(dto.Id);
        Assert.True(detail!.IsDonor);
        Assert.Equal(5000m, detail.TotalDonated);
    }

    [Fact]
    public async Task Donations_AreHashLinked()
    {
        var dto = await _service.MarkAsAlumniAsync("Test User", "BSc Software Eng.", 2026);
        await _service.AcceptInvitationAsync((await _db.AlumniInvitations.SingleAsync()).Token);

        await _service.DonateAsync(dto.Id, 5000, "General Merit Fund", false);
        await _service.DonateAsync(dto.Id, 1000, "Engineering Need Fund", true);

        var all = await _db.Donations.OrderBy(d => d.DonationId).ToListAsync();
        Assert.Equal("GENESIS", all[0].PreviousHash);
        Assert.Equal(all[0].Hash, all[1].PreviousHash);
    }

    [Fact]
    public async Task Resend_WhileInvitationIsValid_Throws()
    {
        var dto = await _service.MarkAsAlumniAsync("Test User", "BSc Software Eng.", 2026);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ResendInvitationAsync(dto.Id));
    }
}s