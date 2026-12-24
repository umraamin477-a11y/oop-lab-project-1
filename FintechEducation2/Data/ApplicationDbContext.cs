using Microsoft.EntityFrameworkCore;
using FintechEducation2.Models;

namespace FintechEducation2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Application> Applications { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Donor> Donors { get; set; }
        public DbSet<Institution> Institutions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>().HasIndex(s => s.Email).IsUnique();
            modelBuilder.Entity<Student>().HasIndex(s => s.StudentIdNumber).IsUnique();
            modelBuilder.Entity<Donor>().HasIndex(d => d.Email).IsUnique();
            modelBuilder.Entity<Institution>().HasIndex(i => i.Email).IsUnique();

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Institution)
                .WithMany(i => i.Students)
                .HasForeignKey(s => s.InstitutionId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Application>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Applications)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}