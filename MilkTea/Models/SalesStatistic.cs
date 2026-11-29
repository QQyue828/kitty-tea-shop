namespace MilkTea.Models;

public class SalesStatistic
{
    public DateTime Date { get; set; }
    public decimal TotalSales { get; set; }
    public int OrderCount { get; set; }
    public int DrinkCount { get; set; }
}

public class DrinkSalesStatistic
{
    public int DrinkId { get; set; }
    public string DrinkName { get; set; } = string.Empty;
    public int SalesCount { get; set; }
    public decimal SalesAmount { get; set; }
}

public class CategorySalesStatistic
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal SalesAmount { get; set; }
    public int SalesCount { get; set; }
}

public class DashboardSummary
{
    public decimal TodaySales { get; set; }
    public int TodayOrders { get; set; }
    public int TodayDrinks { get; set; }
    public decimal WeekSales { get; set; }
    public int WeekOrders { get; set; }
    public decimal MonthSales { get; set; }
    public int MonthOrders { get; set; }
    public int LowStockCount { get; set; }
    public int PendingOrders { get; set; }
}
