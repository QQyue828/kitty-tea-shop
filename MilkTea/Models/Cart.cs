namespace MilkTea.Models;

public class CartItem
{
    public int Id { get; set; }
    public int DrinkId { get; set; }
    public Drink? Drink { get; set; }
    public string DrinkName { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public string SugarLevel { get; set; } = "五分糖";
    public string Temperature { get; set; } = "冰";
    public List<int> ToppingIds { get; set; } = [];
    public string? DrinkSpec { get; set; }
    public decimal Price { get; set; }

    public decimal GetTotalPrice(List<Topping> toppings)
    {
        var toppingTotal = ToppingIds.Sum(id => toppings.FirstOrDefault(t => t.Id == id)?.Price ?? 0);
        return Price * Quantity + toppingTotal * Quantity;
    }
}

public class Cart
{
    public List<CartItem> Items { get; set; } = [];

    public decimal GetTotalAmount(List<Topping> toppings)
    {
        return Items.Sum(item => item.GetTotalPrice(toppings));
    }

    public int GetTotalCount()
    {
        return Items.Sum(item => item.Quantity);
    }

    public void AddItem(CartItem item)
    {
        var existing = Items.FirstOrDefault(i => i.DrinkId == item.DrinkId && 
            i.SugarLevel == item.SugarLevel && 
            i.Temperature == item.Temperature &&
            i.DrinkSpec == item.DrinkSpec &&
            i.ToppingIds.SequenceEqual(item.ToppingIds));
        
        if (existing != null)
        {
            existing.Quantity += item.Quantity;
        }
        else
        {
            Items.Add(item);
        }
    }

    public void RemoveItem(int id)
    {
        Items.RemoveAll(i => i.Id == id);
    }

    public void UpdateQuantity(int id, int quantity)
    {
        var item = Items.FirstOrDefault(i => i.Id == id);
        if (item != null)
        {
            if (quantity <= 0)
                RemoveItem(id);
            else
                item.Quantity = quantity;
        }
    }

    public void Clear()
    {
        Items.Clear();
    }
}
