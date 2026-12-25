using Microsoft.EntityFrameworkCore;
using ScholarshipLedger.Models;

namespace ScholarshipLedger.Data;

public class LedgerDbContext : DbContext
{
    public LedgerDbContext(DbContextOptions<LedgerDbContext> options) : base(options) { }

    public DbSet<Pool> Pools => Set<Pool>();
    public DbSet<Block> Blocks => Set<Block>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Pool>().Ignore(p => p.Balance);
        mb.Entity<Pool>().Property(p => p.Raised);
        mb.Entity<Pool>().Property(p => p.Released);
    }
}
