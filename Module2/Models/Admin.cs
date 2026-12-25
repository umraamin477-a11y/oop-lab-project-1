namespace Module2.Models;

public class Admin : User
{
    public override string Role => "Admin";
    public override string HomeController => "Admin";
}
