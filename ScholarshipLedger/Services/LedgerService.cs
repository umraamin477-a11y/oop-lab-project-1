using System.Text;
using Microsoft.EntityFrameworkCore;
using ScholarshipLedger.Data;
using ScholarshipLedger.Dtos;
using ScholarshipLedger.Models;

namespace ScholarshipLedger.Services;

public class LedgerService : ILedgerService
{
    // Only one write at a time, so two requests can never create the same block index
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static readonly HashSet<string> Semesters =
        Enumerable.Range(1, 8).Select(i => $"Semester {i}").ToHashSet();

    private readonly LedgerDbContext _db;
    public LedgerService(LedgerDbContext db) => _db = db;

    public async Task InitializeAsync()
    {
        await _db.Database.EnsureCreatedAsync();
        if (!await _db.Pools.AnyAsync()) await SeedAsync();
    }

    private async Task SeedAsync()
    {
        _db.Pools.AddRange(Pool.Defaults());
        _db.Blocks.Add(Block.Genesis());
        await _db.SaveChangesAsync();
    }

    public async Task<StateDto> GetStateAsync()
    {
        var pools = await _db.Pools.AsNoTracking().OrderBy(p => p.Id).ToListAsync();
        var ledger = await _db.Blocks.AsNoTracking().OrderBy(b => b.Index).ToListAsync();

        var donors = ledger.Where(b => b.Type == "DONATION")
            .GroupBy(b => b.Who)
            .Select(g => new TopDonor(g.Key, g.Sum(x => x.Amount)))
            .OrderByDescending(d => d.Total).ToList();

        var raised = pools.Sum(p => p.Raised);
        var released = pools.Sum(p => p.Released);
        return new StateDto(pools.Select(PoolDto.From).ToList(), ledger,
            new Stats(raised, released, raised - released, donors.Count), donors.Take(5).ToList());
    }

    public async Task<Block> DonateAsync(DonateRequest r)
    {
        var donor = RequireText(r.Donor, "Donor name");
        RequireAmount(r.Amount);

        await Gate.WaitAsync();
        try
        {
            var pool = await FindPoolAsync(r.PoolId);
            pool.AddDonation(r.Amount);
            var block = await AppendAsync("DONATION", pool.Name, donor, "-", r.Amount);
            await _db.SaveChangesAsync();   // pool + block saved together
            return block;
        }
        finally { Gate.Release(); }
    }

    public async Task<Block> ReleaseAsync(ReleaseRequest r)
    {
        var student = RequireText(r.Student, "Student name");
        RequireAmount(r.Amount);
        if (r.Semester is null || !Semesters.Contains(r.Semester))
            throw new AppException("Select a valid semester (Semester 1 to Semester 8).");

        await Gate.WaitAsync();
        try
        {
            var pool = await FindPoolAsync(r.PoolId);
            pool.Release(r.Amount);          // throws if balance is not enough
            var block = await AppendAsync("RELEASE", pool.Name, student, r.Semester, r.Amount);
            await _db.SaveChangesAsync();
            return block;
        }
        finally { Gate.Release(); }
    }

    public async Task<VerifyResult> VerifyAsync()
    {
        var ledger = await _db.Blocks.AsNoTracking().OrderBy(b => b.Index).ToListAsync();
        for (int i = 0; i < ledger.Count; i++)
        {
            var linked = i == 0 ? ledger[i].PrevHash == "0" : ledger[i].PrevHash == ledger[i - 1].Hash;
            if (ledger[i].Index != i || !linked || !ledger[i].HasValidHash())
                return new VerifyResult(false, i, $"TAMPERING DETECTED at block {i}!");
        }

        // Pool totals must match the ledger (catches deleted last blocks and edited pool totals)
        var pools = await _db.Pools.AsNoTracking().ToListAsync();
        foreach (var p in pools)
        {
            var raised = ledger.Where(b => b.Type == "DONATION" && b.Pool == p.Name).Sum(b => b.Amount);
            var released = ledger.Where(b => b.Type == "RELEASE" && b.Pool == p.Name).Sum(b => b.Amount);
            if (p.Raised != raised || p.Released != released)
                return new VerifyResult(false, -1, $"TAMPERING DETECTED: totals of '{p.Name}' do not match the ledger!");
        }
        return new VerifyResult(true, -1, "Ledger is valid. No tampering found.");
    }

    // Demo only: changes block 2's amount WITHOUT updating its hash
    public async Task TamperDemoAsync()
    {
        var block = await _db.Blocks.FirstOrDefaultAsync(b => b.Index == 2)
            ?? throw new AppException("Add at least 2 transactions first.");
        block.Amount += 1000;
        await _db.SaveChangesAsync();
    }

    public async Task ResetAsync()
    {
        await Gate.WaitAsync();
        try
        {
            _db.Blocks.RemoveRange(_db.Blocks);
            _db.Pools.RemoveRange(_db.Pools);
            await _db.SaveChangesAsync();
            await SeedAsync();
        }
        finally { Gate.Release(); }
    }

    public async Task<string> ExportCsvAsync()
    {
        var ledger = await _db.Blocks.AsNoTracking().OrderBy(b => b.Index).ToListAsync();
        var sb = new StringBuilder("Block,Time,Type,Pool,Who,Semester,Amount,Hash\n");
        foreach (var b in ledger)
            sb.AppendLine(string.Join(",", new object[] { b.Index, b.Time, b.Type, b.Pool, b.Who, b.Semester, b.Amount, b.Hash }
                .Select(CsvCell)));
        return sb.ToString();
    }

    // ---- helpers ----
    private static string CsvCell(object value)
    {
        var s = value.ToString()!;
        // stop Excel from running a typed name as a formula
        if (value is string && s.Length > 1 && "=+-@".Contains(s[0])) s = "'" + s;
        return "\"" + s.Replace("\"", "\"\"") + "\"";
    }

    private async Task<Block> AppendAsync(string type, string pool, string who, string semester, long amount)
    {
        var last = await _db.Blocks.OrderByDescending(b => b.Index).FirstAsync();
        var block = Block.Create(last, type, pool, who, semester, amount);
        _db.Blocks.Add(block);
        return block;
    }

    private async Task<Pool> FindPoolAsync(int id) =>
        await _db.Pools.FindAsync(id) ?? throw new AppException("Scholarship pool not found.", 404);

    private static string RequireText(string? value, string field)
    {
        var v = value?.Trim();
        if (string.IsNullOrEmpty(v)) throw new AppException($"{field} is required.");
        if (v.Length > 100) throw new AppException($"{field} is too long (max 100 characters).");
        return v;
    }

    private static void RequireAmount(long amount)
    {
        if (amount <= 0) throw new AppException("Enter a valid amount greater than 0.");
        if (amount > 10_000_000) throw new AppException("Amount cannot be more than Rs. 10,000,000.");
    }
}
