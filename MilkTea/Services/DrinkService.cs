using MilkTea.Data;
using Microsoft.EntityFrameworkCore;

namespace MilkTea.Services;

public class DrinkService
{
    private readonly MilkTeaContext _context;

    public DrinkService(MilkTeaContext context)
    {
        _context = context;
    }

    public async Task<List<Models.Category>> GetCategories()
    {
        return await _context.Categories.Where(c => c.IsActive).OrderBy(c => c.SortOrder).ToListAsync();
    }

    public async Task<Models.Category?> GetCategory(int id)
    {
        return await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AddCategory(Models.Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCategory(Models.Category category)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCategory(int id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category != null)
        {
            category.IsActive = false;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Models.Topping>> GetToppings()
    {
        return await _context.Toppings.Where(t => t.IsActive).ToListAsync();
    }

    public async Task<Models.Topping?> GetTopping(int id)
    {
        return await _context.Toppings.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task AddTopping(Models.Topping topping)
    {
        _context.Toppings.Add(topping);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateTopping(Models.Topping topping)
    {
        _context.Toppings.Update(topping);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteTopping(int id)
    {
        var topping = await _context.Toppings.FirstOrDefaultAsync(t => t.Id == id);
        if (topping != null)
        {
            topping.IsActive = false;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Models.Drink>> GetDrinks(int? categoryId = null, string? search = null)
    {
        var query = _context.Drinks.Where(d => d.IsActive).AsQueryable();
        
        if (categoryId.HasValue)
            query = query.Where(d => d.CategoryId == categoryId.Value);
        
        if (!string.IsNullOrEmpty(search))
            query = query.Where(d => d.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || 
                                    d.Description != null && d.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
        
        return await query.ToListAsync();
    }

    public async Task<Models.Drink?> GetDrink(int id)
    {
        return await _context.Drinks.Include(d => d.Specs).FirstOrDefaultAsync(d => d.Id == id && d.IsActive);
    }

    public async Task AddDrink(Models.Drink drink)
    {
        _context.Drinks.Add(drink);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateDrink(Models.Drink drink)
    {
        _context.Drinks.Update(drink);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteDrink(int id)
    {
        var drink = await _context.Drinks.FirstOrDefaultAsync(d => d.Id == id);
        if (drink != null)
        {
            drink.IsActive = false;
            await _context.SaveChangesAsync();
        }
    }
   
    public async Task<List<Models.DrinkSpec>> GetSpecsByDrinkId(int drinkId)
    {
        return await _context.DrinkSpecs
            .Where(s => s.DrinkId == drinkId)
            .OrderBy(s => s.PriceAdjustment) // 中杯在前
            .ToListAsync();
    }

    public async Task<List<Models.Drink>> GetRecommendations(int userId)
    {
        // 1. 获取用户收藏的饮品ID列表
        var favoriteIds = await _context.Favorites
            .Where(f => f.UserId == userId)
            .Select(f => f.DrinkId)
            .ToListAsync();

        // 2. 无收藏 → 推荐任意5款
        if (!favoriteIds.Any())
        {
            return await _context.Drinks
                .Where(d => d.IsActive)
                .Take(5)
                .ToListAsync();
        }

        // 3. 获取收藏饮品所属的分类ID（保持 int? 类型，不调用 .Value）
        var categoryIds = await _context.Drinks
            .Where(d => favoriteIds.Contains(d.Id) && d.IsActive && d.CategoryId != null)
            .Select(d => d.CategoryId) // 这里得到 List<int?>
            .Distinct()
            .ToListAsync();

        // 4. 如果收藏的饮品都没有分类（理论上不会发生）
        if (!categoryIds.Any())
        {
            return await _context.Drinks
                .Where(d => d.IsActive && !favoriteIds.Contains(d.Id))
                .Take(5)
                .ToListAsync();
        }

        // 5. 推荐同分类下、未被收藏的饮品（最多5个）
        return await _context.Drinks
            .Where(d => d.IsActive
                        && categoryIds.Contains(d.CategoryId) // int? 与 int? 比较，EF Core 能正确处理
                        && !favoriteIds.Contains(d.Id))
            .Take(5)
            .ToListAsync();
    }
}
