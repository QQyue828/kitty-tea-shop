namespace MilkTea.Models;

public enum OrderStatus
{
    Pending = 0,
    Accepted = 1,
    Making = 2,
    Completed = 3,
    PickedUp = 4,
    Delivered = 5,
    Cancelled = 6
}

public enum PickupType
{
    InStore = 0,
    Delivery = 1
}

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int UserId { get; set; }
    public User? User { get; set; }
    public PickupType PickupType { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public string? DeliveryAddress { get; set; }
    public string? DeliveryPhone { get; set; }
    public string? Notes { get; set; }
    public int PointsEarned { get; set; }
    public List<OrderItem> Items { get; set; } = [];
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int DrinkId { get; set; }
    public Drink? Drink { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public string SugarLevel { get; set; } = string.Empty;
    public string Temperature { get; set; } = string.Empty;
    public List<int> ToppingIds { get; set; } = [];
    public string? ToppingNames { get; set; }
    public string? DrinkSpec { get; set; }
}
