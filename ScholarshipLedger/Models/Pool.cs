namespace ScholarshipLedger.Models;

public class Pool
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public long Goal { get; set; }
    public long Raised { get; private set; }
    public long Released { get; private set; }

    public long Balance => Raised - Released;

    public void AddDonation(long amount) => Raised += amount;

    public void Release(long amount)
    {
        if (amount > Balance) throw new AppException("Not enough balance in this pool.");
        Released += amount;
    }

    public static List<Pool> Defaults() => new()
    {
        new() { Name = "Merit Excellence",      Icon = "🎓", Goal = 50000 },
        new() { Name = "Need-Based Aid",        Icon = "🤝", Goal = 60000 },
        new() { Name = "Women in Tech",         Icon = "💻", Goal = 40000 },
        new() { Name = "Rural Talent",          Icon = "🌾", Goal = 30000 },
        new() { Name = "Sports Excellence",     Icon = "🏅", Goal = 35000 },
        new() { Name = "Orphan Care",           Icon = "🧸", Goal = 30000 },
        new() { Name = "Research Grant",        Icon = "🔬", Goal = 45000 },
        new() { Name = "Alumni Give-Back",      Icon = "🏛️", Goal = 25000 },
        new() { Name = "Girls Education",       Icon = "📚", Goal = 40000 },
        new() { Name = "Special Needs Support", Icon = "♿", Goal = 25000 },
        new() { Name = "Engineering Excellence",Icon = "⚙️", Goal = 50000 },
        new() { Name = "Medical Students",      Icon = "🩺", Goal = 55000 },
        new() { Name = "Arts & Culture",        Icon = "🎨", Goal = 20000 },
        new() { Name = "Emergency Relief",      Icon = "🚨", Goal = 30000 },
    };
}
