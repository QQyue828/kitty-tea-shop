using MilkTea.Data;
using Microsoft.EntityFrameworkCore;

namespace MilkTea.Services;

public class OrderService
{
    private readonly MilkTeaContext _context;
    private readonly DrinkService _drinkService;
    private readonly UserService _userService;

    public OrderService(MilkTeaContext context, DrinkService drinkService, UserService userService)
    {
        _context = context;
        _drinkService = drinkService;
        _userService = userService;
    }

    public async Task<List<Models.Order>> GetOrders(int? userId = null, Models.OrderStatus? status = null)
    {
        var query = _context.Orders.Include(o => o.Items).AsQueryable();
        
        if (userId.HasValue)
            query = query.Where(o => o.UserId == userId.Value);
        
        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);
        
        return await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
    }

    public async Task<Models.Order?> GetOrder(int id)
    {
        return await _context.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<Models.Order> CreateOrder(int userId, Models.PickupType pickupType, List<Models.OrderItem> items, 
        string? deliveryAddress = null, string? deliveryPhone = null, string? notes = null)
    {
        var orderNumber = $"ORD{DateTime.Now:yyyyMMddHHmmss}{_context.Orders.Count() + 1:D4}";
        var totalAmount = items.Sum(item => item.Price * item.Quantity);
        // ===== 新增：应用会员折扣 =====
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user != null)
        {
            var discount = GetDiscount(user);
            totalAmount *= discount;
        }
        var pointsEarned = (int)(totalAmount / 10);

        var order = new Models.Order
        {
            OrderNumber = orderNumber,
            UserId = userId,
            PickupType = pickupType,
            Status = Models.OrderStatus.Pending,
            CreatedAt = DateTime.Now,
            TotalAmount = totalAmount,
            DeliveryAddress = deliveryAddress,
            DeliveryPhone = deliveryPhone,
            Notes = notes,
            PointsEarned = pointsEarned,
            Items = items
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        await _userService.AddPoints(userId, pointsEarned);
        
        return order;
    }
    private decimal GetDiscount(Models.User user)
    {
        return user.MemberLevel switch
        {
            Models.MemberLevel.Diamond => 0.85m,
            Models.MemberLevel.Gold => 0.90m,
            Models.MemberLevel.Silver => 0.95m,
            _ => 1.0m
        };
    }

    public async Task UpdateOrderStatus(int orderId, Models.OrderStatus status)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
        if (order != null)
        {
            order.Status = status;
            order.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }
    }

    public async Task CancelOrder(int orderId)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
        if (order != null && order.Status == Models.OrderStatus.Pending)
        {
            order.Status = Models.OrderStatus.Cancelled;
            order.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            await _userService.AddPoints(order.UserId, -order.PointsEarned);
        }
    }

    public async Task<List<Models.SalesStatistic>> GetSalesStatistics(DateTime startDate, DateTime endDate)
    {
        var orders = await _context.Orders.Where(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate && 
            o.Status != Models.OrderStatus.Cancelled).ToListAsync();
        
        return orders.GroupBy(o => o.CreatedAt.Date)
            .Select(g => new Models.SalesStatistic
            {
                Date = g.Key,
                TotalSales = g.Sum(o => o.TotalAmount),
                OrderCount = g.Count(),
                DrinkCount = g.Sum(o => o.Items.Sum(i => i.Quantity))
            })
            .OrderBy(s => s.Date)
            .ToList();
    }

    public async Task<List<Models.DrinkSalesStatistic>> GetTopDrinks(int count = 10)
    {
        var orders = await _context.Orders.Where(o => o.Status != Models.OrderStatus.Cancelled).ToListAsync();
        
        return orders.SelectMany(o => o.Items)
            .GroupBy(i => i.DrinkId)
            .Select(g => new Models.DrinkSalesStatistic
            {
                DrinkId = g.Key,
                DrinkName = _drinkService.GetDrink(g.Key).Result?.Name ?? "未知",
                SalesCount = g.Sum(i => i.Quantity),
                SalesAmount = g.Sum(i => i.Price * i.Quantity)
            })
            .OrderByDescending(s => s.SalesCount)
            .Take(count)
            .ToList();
    }

    public async Task<List<Models.CategorySalesStatistic>> GetCategorySales()
    {
        var orders = await _context.Orders.Where(o => o.Status != Models.OrderStatus.Cancelled).ToListAsync();
        
        return orders.SelectMany(o => o.Items)
            .GroupBy(i => _drinkService.GetDrink(i.DrinkId).Result?.CategoryId ?? 0)
            .Select(g => new Models.CategorySalesStatistic
            {
                CategoryId = g.Key,
                CategoryName = _drinkService.GetCategory(g.Key).Result?.Name ?? "其他",
                SalesAmount = g.Sum(i => i.Price * i.Quantity),
                SalesCount = g.Sum(i => i.Quantity)
            })
            .OrderByDescending(s => s.SalesAmount)
            .ToList();
    }

    public async Task<Models.DashboardSummary> GetDashboardSummary()
    {
        var today = DateTime.Today;
        var weekStart = today.AddDays(-7);
        var monthStart = new DateTime(today.Year, today.Month, 1);

        var todayOrders = await _context.Orders.Where(o => o.CreatedAt >= today && o.Status != Models.OrderStatus.Cancelled).ToListAsync();
        var weekOrders = await _context.Orders.Where(o => o.CreatedAt >= weekStart && o.Status != Models.OrderStatus.Cancelled).ToListAsync();
        var monthOrders = await _context.Orders.Where(o => o.CreatedAt >= monthStart && o.Status != Models.OrderStatus.Cancelled).ToListAsync();
        var lowStockCount = await _context.Inventories.CountAsync(i => i.IsActive && i.Quantity <= i.MinQuantity);
        var pendingOrders = await _context.Orders.CountAsync(o => o.Status == Models.OrderStatus.Pending);

        return new Models.DashboardSummary
        {
            TodaySales = todayOrders.Sum(o => o.TotalAmount),
            TodayOrders = todayOrders.Count,
            TodayDrinks = todayOrders.Sum(o => o.Items.Sum(i => i.Quantity)),
            WeekSales = weekOrders.Sum(o => o.TotalAmount),
            WeekOrders = weekOrders.Count,
            MonthSales = monthOrders.Sum(o => o.TotalAmount),
            MonthOrders = monthOrders.Count,
            LowStockCount = lowStockCount,
            PendingOrders = pendingOrders
        };
    }
}
