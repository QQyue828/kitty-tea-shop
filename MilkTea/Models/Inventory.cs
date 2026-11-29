namespace MilkTea.Models;

public class Inventory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal MinQuantity { get; set; }
    public decimal? CostPerUnit { get; set; }
    public bool IsActive { get; set; } = true;
}
