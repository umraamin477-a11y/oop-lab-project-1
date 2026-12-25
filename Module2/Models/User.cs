namespace Module2.Models;

public abstract class User
{
    public int UserId { get; init; }
    public string FullName { get; init; } = "";
    public string Email { get; init; } = "";
    public string PasswordHash { get; init; } = "";
    public abstract string Role { get; }
    public abstract string HomeController { get; }   // polymorphism
}
