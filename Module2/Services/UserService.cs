using Microsoft.AspNetCore.Identity;
using Module2.Models;
namespace Module2.Services;

public class UserService(Db db)
{
    private readonly PasswordHasher<string> hasher = new();

    public User? FindByEmail(string email) => db.Query<User?>(
        "SELECT UserId,FullName,Email,PasswordHash,Role FROM Users WHERE Email=@e",
        r => r.GetString(4) switch
        {
            "Student" => new Student { UserId = r.GetInt32(0), FullName = r.GetString(1), Email = r.GetString(2), PasswordHash = r.GetString(3) },
            "Admin" => new Admin { UserId = r.GetInt32(0), FullName = r.GetString(1), Email = r.GetString(2), PasswordHash = r.GetString(3) },
            _ => null
        }, ("@e", email)).FirstOrDefault();

    public void Add(string name, string email, string password, string role, string? phone = null) => db.Execute(
        "INSERT INTO Users(FullName,Email,PasswordHash,Role,Phone) VALUES(@n,@e,@p,@r,@ph)",
        ("@n", name), ("@e", email), ("@p", hasher.HashPassword(email, password)), ("@r", role), ("@ph", phone));

    public User? Login(string email, string password)
    {
        var user = FindByEmail(email);
        return user != null && hasher.VerifyHashedPassword(user.Email, user.PasswordHash, password)
            != PasswordVerificationResult.Failed ? user : null;
    }

    public void SeedAdmin()
    {
        if (FindByEmail("admin@scholarship.com") == null)
            Add("Admin", "admin@scholarship.com", "Admin@123", "Admin");
    }
}
