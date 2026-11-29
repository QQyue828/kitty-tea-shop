namespace MilkTea.Models;

public enum UserRole
{
    Customer = 0,
    Store = 1,
    Admin = 2
}

public enum MemberLevel
{
    Regular = 0,
    Silver = 1,
    Gold = 2,
    Diamond = 3
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Customer;
    public MemberLevel MemberLevel { get; set; } = MemberLevel.Regular;
    public int Points { get; set; } = 0;
    public DateTime? LastOrderDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsActive { get; set; } = true;
    public List<Favorite> Favorites { get; set; } = [];
    public List<Order> Orders { get; set; } = [];
}

public class Favorite
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int DrinkId { get; set; }
    public Drink? Drink { get; set; }
    public string? PreferredSugar { get; set; }
    public string? PreferredTemperature { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
