using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Module2.Services;
namespace Module2.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(ProfileService profiles, DocumentService docs) : Controller
{
    public IActionResult Index() => View(profiles.All());

    public IActionResult Details(int id)
    {
        var p = profiles.Get(id);
        if (p == null) return NotFound();
        ViewBag.Documents = docs.For(id);
        return View(p);
    }

    public IActionResult Download(int userId, int documentId)
    {
        var d = docs.For(userId).FirstOrDefault(x => x.DocumentId == documentId);
        return d == null ? NotFound()
            : PhysicalFile(docs.PathOf(d), "application/octet-stream", d.OriginalName);
    }

    [HttpPost]
    public IActionResult Review(int id, bool approve, string? remarks)
    {
        if (approve && docs.For(id).Count == 0) TempData["Message"] = "Cannot approve: no documents uploaded.";
        else if (!approve && string.IsNullOrWhiteSpace(remarks)) TempData["Message"] = "Write remarks to reject.";
        else
        {
            var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            TempData["Message"] = profiles.Review(id, adminId, approve, remarks)
                ? "Decision saved." : "This profile was already reviewed.";
        }
        return RedirectToAction("Details", new { id });
    }
}
