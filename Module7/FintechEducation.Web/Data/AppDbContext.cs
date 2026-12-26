using FintechEducation.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FintechEducation.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Alumni> Alumni => Set<Alumni>();
    public DbSet<AlumniInvitation> AlumniInvitations => Set<AlumniInvitation>();
    public DbSet<Donation> Donations => Set<Donation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alumni>(e =>
        {
            e.HasKey(a => a.AlumniId);
            e.Property(a => a.FullName).IsRequired().HasMaxLength(100);
            e.Property(a => a.Degree).IsRequired().HasMaxLength(100);
            e.Property(a => a.TotalDonated).HasPrecision(18, 2);
        });

        modelBuilder.Entity<AlumniInvitation>(e =>
        {
            e.HasKey(i => i.InvitationId);
            e.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(i => i.Token).IsUnique();
            e.HasOne(i => i.Alumni)
             .WithMany(a => a.Invitations)
             .HasForeignKey(i => i.AlumniId);
        });

        modelBuilder.Entity<Donation>(e =>
        {
            e.HasKey(d => d.DonationId);
            e.Property(d => d.Amount).HasPrecision(18, 2);
            e.Property(d => d.Scholarship).IsRequired().HasMaxLength(100);
            e.Property(d => d.Hash).HasMaxLength(64);
            e.Property(d => d.PreviousHash).HasMaxLength(64);
            e.HasOne(d => d.Alumni)
             .WithMany(a => a.Donations)
             .HasForeignKey(d => d.AlumniId);
        });
    }
}