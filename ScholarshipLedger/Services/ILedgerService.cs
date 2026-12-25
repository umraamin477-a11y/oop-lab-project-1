using ScholarshipLedger.Dtos;
using ScholarshipLedger.Models;

namespace ScholarshipLedger.Services;

public interface ILedgerService
{
    Task InitializeAsync();
    Task<StateDto> GetStateAsync();
    Task<Block> DonateAsync(DonateRequest request);
    Task<Block> ReleaseAsync(ReleaseRequest request);
    Task<VerifyResult> VerifyAsync();
    Task TamperDemoAsync();
    Task ResetAsync();
    Task<string> ExportCsvAsync();
}
