using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using Module2.Models;
using Module2.Services;
namespace Module2.Controllers;

[Authorize(Roles = "Student")]
public class StudentController(ProfileService profiles, DocumentService docs) : Controller
{
    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public IActionResult Index()
    {
        ViewBag.Documents = docs.For(Me);
        var p = profiles.Get(Me);
        ViewBag.HasProfile = p != null;
        ViewBag.Status = p?.Status;
        return View(p ?? new StudentProfile());
    }

    [HttpPost]
    public IActionResult Index(StudentProfile model)
    {
        model.UserId = Me;
        ModelState.Remove("StudentName");
        if (ModelState.IsValid)
        {
            try
            {
                profiles.Save(model);
                TempData["Message"] = "Profile saved. It is waiting for admin verification.";
                return RedirectToAction("Index");
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                ModelState.AddModelError("Cnic", "This CNIC is already registered.");
            }
        }
        ViewBag.Documents = docs.For(Me);
        var old = profiles.Get(Me);
        ViewBag.HasProfile = old != null;
        ViewBag.Status = old?.Status;
        return View(model);
    }

    [HttpPost]
    public IActionResult Upload(string docType, IFormFile? file)
    {
        TempData["Message"] = profiles.Get(Me) != null && docs.Upload(Me, docType, file)
            ? "Document uploaded."
            : "Upload failed. Save your profile first, then choose a PDF, PNG or JPG under 5 MB.";
        return RedirectToAction("Index");
    }
}
