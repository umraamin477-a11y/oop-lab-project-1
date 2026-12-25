using ScholarshipLedger.Models;

namespace ScholarshipLedger.Dtos;

public record DonateRequest(string? Donor, int PoolId, long Amount);
public record ReleaseRequest(string? Student, int PoolId, string? Semester, long Amount);

public record Stats(long TotalRaised, long TotalReleased, long TotalBalance, int TotalDonors);
public record TopDonor(string Name, long Total);
public record VerifyResult(bool Valid, int BrokenAt, string Message);
public record StateDto(List<PoolDto> Pools, List<Block> Ledger, Stats Stats, List<TopDonor> TopDonors);

public record PoolDto(int Id, string Name, string Icon, long Goal, long Raised, long Released, long Balance)
{
    public static PoolDto From(Pool p) => new(p.Id, p.Name, p.Icon, p.Goal, p.Raised, p.Released, p.Balance);
}
