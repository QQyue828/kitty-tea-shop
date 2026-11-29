using MilkTea.Data;
using Microsoft.EntityFrameworkCore;

namespace MilkTea.Services;

public class InventoryService
{
    private readonly MilkTeaContext _context;

    public InventoryService(MilkTeaContext context)
    {
        _context = context;
    }

    public async Task<List<Models.Inventory>> GetInventories()
    {
        return await _context.Inventories.Where(i => i.IsActive).ToListAsync();
    }

    public async Task<Models.Inventory?> GetInventory(int id)
    {
        return await _context.Inventories.FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task AddInventory(Models.Inventory inventory)
    {
        _context.Inventories.Add(inventory);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateInventory(Models.Inventory inventory)
    {
        _context.Inventories.Update(inventory);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteInventory(int id)
    {
        var inventory = await _context.Inventories.FirstOrDefaultAsync(i => i.Id == id);
        if (inventory != null)
        {
            inventory.IsActive = false;
            await _context.SaveChangesAsync();
        }
    }

    public async Task AdjustInventory(int id, decimal quantity)
    {
        var inventory = await _context.Inventories.FirstOrDefaultAsync(i => i.Id == id);
        if (inventory != null)
        {
            inventory.Quantity += quantity;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Models.Inventory>> GetLowStockItems()
    {
        return await _context.Inventories.Where(i => i.IsActive && i.Quantity <= i.MinQuantity).ToListAsync();
    }

    public async Task<decimal> CalculateDrinkCost(Models.Drink drink)
    {
        if (!drink.Recipes.Any())
            return drink.Price * 0.3m;
        
        var totalCost = 0m;
        foreach (var recipe in drink.Recipes)
        {
            var ingredient = await _context.Inventories.FirstOrDefaultAsync(i => i.Id == recipe.IngredientId);
            if (ingredient?.CostPerUnit != null)
            {
                totalCost += (recipe.Amount / GetUnitConversion(ingredient.Unit)) * ingredient.CostPerUnit.Value;
            }
        }
        return totalCost;
    }

    private decimal GetUnitConversion(string unit)
    {
        return unit switch
        {
            "L" => 1,
            "mL" => 1000,
            "kg" => 1,
            "g" => 1000,
            _ => 1
        };
    }

    public async Task DeductInventoryForOrder(Models.Order order)
    {
        foreach (var item in order.Items)
        {
            var drink = await _context.Drinks.Include(d => d.Recipes).FirstOrDefaultAsync(d => d.Id == item.DrinkId);
            if (drink != null)
            {
                foreach (var recipe in drink.Recipes)
                {
                    await AdjustInventory(recipe.IngredientId, -recipe.Amount * item.Quantity);
                }
            }
        }
    }
}
