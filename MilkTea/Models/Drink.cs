namespace MilkTea.Models;

public class Drink
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public List<DrinkSpec> Specs { get; set; } = [];
    public List<DrinkRecipe> Recipes { get; set; } = [];
}

public class DrinkSpec
{
    public int Id { get; set; }
    public int DrinkId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal PriceAdjustment { get; set; }
}

public class DrinkRecipe
{
    public int Id { get; set; }
    public int DrinkId { get; set; }
    public int IngredientId { get; set; }
    public Inventory? Ingredient { get; set; }
    public decimal Amount { get; set; }
    public string Unit { get; set; } = string.Empty;
}
