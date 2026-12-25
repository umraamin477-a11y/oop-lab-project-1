using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Module2.Services;
namespace Module2.Controllers;

// Temporary login: replace with Module 1 later
public class AccountController(UserService users) : Controller
{
    public IActionResult Login() => View();
    public IActionResult Register() => View();

    [HttpPost]
    public IActionResult Register(string fullName, string email, string password, string? phone)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || (password?.Length ?? 0) < 8)
            ViewBag.Error = "Fill all fields. Password needs 8 characters or more.";
        else if (users.FindByEmail(email) != null)
            ViewBag.Error = "This email is already registered.";
        else
        {
            users.Add(fullName, email, password!, "Student", phone);
            return RedirectToAction("Login");
        }
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var user = users.Login(email ?? "", password ?? "");
        if (user == null) { ViewBag.Error = "Wrong email or password."; return View(); }
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role)
        ], CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return RedirectToAction("Index", user.HomeController);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Login");
    }
}
