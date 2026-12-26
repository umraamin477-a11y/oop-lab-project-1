using System.ComponentModel.DataAnnotations;
using FintechEducation.Web.Models;
using FintechEducation.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FintechEducation.Web.Controllers;

public class MarkAlumniRequest
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Degree { get; set; } = string.Empty;

    [Range(2000, 2100)]
    public int GraduationYear { get; set; }
}

public class DonateRequest
{
    [Range(500, 10000000)]
    public decimal Amount { get; set; }

    [Required, StringLength(100)]
    public string Scholarship { get; set; } = string.Empty;

    public bool PayItForward { get; set; }
}

[ApiController]
[Route("api/alumni")]
public class AlumniController : ControllerBase
{
    private readonly IAlumniService _service;

    public AlumniController(IAlumniService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll(string? search, int? year, InvitationStatus? status)
        => Ok(await _service.GetAllAsync(search, year, status));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detail(int id)
    {
        var detail = await _service.GetDetailAsync(id);
        return detail == null ? NotFound() : Ok(detail);
    }

    [HttpGet("funnel")]
    public async Task<IActionResult> Funnel()
        => Ok(await _service.GetFunnelAsync());

    [HttpPost]
    public async Task<IActionResult> Mark(MarkAlumniRequest request)
        => Ok(await _service.MarkAsAlumniAsync(request.FullName, request.Degree, request.GraduationYear));

    [HttpPost("invitations/{token}/accept")]
    public Task<IActionResult> Accept(string token)
        => Respond(() => _service.AcceptInvitationAsync(token));

    [HttpPost("invitations/{token}/decline")]
    public Task<IActionResult> Decline(string token)
        => Respond(() => _service.DeclineInvitationAsync(token));

    [HttpPost("{id:int}/resend")]
    public Task<IActionResult> Resend(int id)
        => Respond(() => _service.ResendInvitationAsync(id));

    [HttpPost("{id:int}/donations")]
    public async Task<IActionResult> Donate(int id, DonateRequest request)
    {
        try
        {
            return Ok(await _service.DonateAsync(id, request.Amount, request.Scholarship, request.PayItForward));
        }
        catch (KeyNotFoundException ex) { return NotFound(new { error = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

  

    private async Task<IActionResult> Respond(Func<Task> action)
    {
        try
        {
            await action();
            return Ok();
        }
        catch (KeyNotFoundException ex) { return NotFound(new { error = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }
}