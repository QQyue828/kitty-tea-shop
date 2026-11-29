namespace MilkTea.Services;

public class CartService
{
    private readonly Models.Cart _cart = new();

    public Models.Cart GetCart() => _cart;

    public void AddToCart(Models.CartItem item)
    {
        item.Id = _cart.Items.Any() ? _cart.Items.Max(i => i.Id) + 1 : 1;
        _cart.AddItem(item);
    }
    public void AddToCart(Models.Drink drink, string specName, List<int> toppingIds, int quantity = 1)
    {
        var item = new Models.CartItem
        {
            DrinkId = drink.Id,
            Drink = drink,                     // 保留导航属性，方便取图片
            DrinkName = drink.Name,
            Price = drink.Price,               // 基础价格（不加料）
            Quantity = quantity,
            SugarLevel = "五分糖",             // 后续可让用户选
            Temperature = "冰",
            DrinkSpec = specName,
            ToppingIds = toppingIds ?? new List<int>()
        };
        AddToCart(item); 
    }

    public void RemoveFromCart(int itemId) => _cart.RemoveItem(itemId);

    public void UpdateQuantity(int itemId, int quantity) => _cart.UpdateQuantity(itemId, quantity);

    public void ClearCart() => _cart.Clear();

    public decimal GetTotalAmount(List<Models.Topping> toppings) => _cart.GetTotalAmount(toppings);

    public int GetTotalCount() => _cart.GetTotalCount();
}
