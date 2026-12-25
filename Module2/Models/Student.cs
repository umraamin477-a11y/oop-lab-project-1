namespace Module2.Models;

public class Student : User
{
    public override string Role => "Student";
    public override string HomeController => "Student";
}
