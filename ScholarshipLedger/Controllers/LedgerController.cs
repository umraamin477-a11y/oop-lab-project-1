using System.Text;
using Microsoft.AspNetCore.Mvc;
using ScholarshipLedger.Dtos;
using ScholarshipLedger.Services;

namespace ScholarshipLedger.Controllers;

[ApiController]
[Route("api")]
public class LedgerController : ControllerBase
{
    private readonly ILedgerService _service;
    public LedgerController(ILedgerService service) => _service = service;

    [HttpGet("state")]
    public async Task<IActionResult> State() => Ok(await _service.GetStateAsync());

    [HttpPost("donate")]
    public async Task<IActionResult> Donate([FromBody] DonateRequest r) => Ok(await _service.DonateAsync(r));

    [HttpPost("release")]
    public async Task<IActionResult> Release([FromBody] ReleaseRequest r) => Ok(await _service.ReleaseAsync(r));

    [HttpGet("verify")]
    public async Task<IActionResult> Verify() => Ok(await _service.VerifyAsync());

    [HttpPost("tamper")]
    public async Task<IActionResult> Tamper()
    {
        await _service.TamperDemoAsync();
        return Ok(await _service.VerifyAsync());
    }

    [HttpPost("reset")]
    public async Task<IActionResult> Reset()
    {
        await _service.ResetAsync();
        return NoContent();
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export() =>
        File(Encoding.UTF8.GetBytes(await _service.ExportCsvAsync()), "text/csv", "ledger.csv");
}
