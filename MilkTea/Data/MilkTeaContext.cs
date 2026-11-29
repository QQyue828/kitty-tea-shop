using MilkTea.Models;
using Microsoft.EntityFrameworkCore;

namespace MilkTea.Data;

public class MilkTeaContext : DbContext
{
    public MilkTeaContext(DbContextOptions<MilkTeaContext> options) : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Topping> Toppings { get; set; }
    public DbSet<Drink> Drinks { get; set; }
    public DbSet<DrinkSpec> DrinkSpecs { get; set; }
    public DbSet<DrinkRecipe> DrinkRecipes { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Inventory> Inventories { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Favorite> Favorites { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Drink>()
            .HasMany(d => d.Specs)
            .WithOne()
            .HasForeignKey(s => s.DrinkId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Drink>()
            .HasMany(d => d.Recipes)
            .WithOne()
            .HasForeignKey(r => r.DrinkId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Order>()
            .HasMany(o => o.Items)
            .WithOne()
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Favorites)
            .WithOne()
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Orders)
            .WithOne(o => o.User)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "珍珠奶茶", Description = "经典珍珠奶茶系列", SortOrder = 1, IsActive = true },
            new Category { Id = 2, Name = "果茶", Description = "新鲜水果茶系列", SortOrder = 2, IsActive = true },
            new Category { Id = 3, Name = "奶盖茶", Description = "芝士奶盖系列", SortOrder = 3, IsActive = true },
            new Category { Id = 4, Name = "鲜榨果汁", Description = "新鲜现榨果汁", SortOrder = 4, IsActive = true },
            new Category { Id = 5, Name = "咖啡", Description = "精选咖啡系列", SortOrder = 5, IsActive = true },
            new Category { Id = 6, Name = "特调饮品", Description = "创意特调系列", SortOrder = 6, IsActive = true }
        );

        modelBuilder.Entity<Topping>().HasData(
            new Topping { Id = 1, Name = "珍珠", Price = 3, IsActive = true },
            new Topping { Id = 2, Name = "椰果", Price = 3, IsActive = true },
            new Topping { Id = 3, Name = "布丁", Price = 4, IsActive = true },
            new Topping { Id = 4, Name = "红豆", Price = 3, IsActive = true },
            new Topping { Id = 5, Name = "芋圆", Price = 5, IsActive = true },
            new Topping { Id = 6, Name = "仙草", Price = 3, IsActive = true },
            new Topping { Id = 7, Name = "芝士奶盖", Price = 6, IsActive = true },
            new Topping { Id = 8, Name = "奥利奥碎", Price = 4, IsActive = true }
        );

        modelBuilder.Entity<Drink>().HasData(
            new Drink { Id = 1, Name = "经典珍珠奶茶", Description = "精选红茶搭配香浓鲜奶，Q弹珍珠", CategoryId = 1, Price = 15, ImageUrl = "/images/drink1.jpg", IsActive = true },
            new Drink { Id = 2, Name = "焦糖奶茶", Description = "浓郁焦糖香气，丝滑口感", CategoryId = 1, Price = 16, ImageUrl = "/images/drink2.jpg", IsActive = true },
            new Drink { Id = 3, Name = "抹茶拿铁", Description = "日本宇治抹茶，清新回甘", CategoryId = 1, Price = 18, ImageUrl = "/images/drink3.jpg", IsActive = true },
            new Drink { Id = 4, Name = "满杯百香果", Description = "新鲜百香果，酸甜可口", CategoryId = 2, Price = 19, ImageUrl = "/images/drink4.jpg", IsActive = true },
            new Drink { Id = 5, Name = "芝士草莓", Description = "新鲜草莓搭配芝士奶盖", CategoryId = 2, Price = 22, ImageUrl = "/images/drink5.jpg", IsActive = true },
            new Drink { Id = 6, Name = "芒果绿茶", Description = "香甜芒果配清香绿茶", CategoryId = 2, Price = 18, ImageUrl = "/images/drink6.jpg", IsActive = true },
            new Drink { Id = 7, Name = "芝士奶盖红茶", Description = "经典红茶配浓郁芝士奶盖", CategoryId = 3, Price = 20, ImageUrl = "/images/drink7.jpg", IsActive = true },
            new Drink { Id = 8, Name = "芝士奶盖绿", Description = "清新绿茶配绵密奶盖", CategoryId = 3, Price = 20, ImageUrl = "/images/drink8.jpg", IsActive = true },
            new Drink { Id = 9, Name = "鲜榨橙汁", Description = "100%新鲜橙子现榨", CategoryId = 4, Price = 16, ImageUrl = "/images/drink9.jpg", IsActive = true },
            new Drink { Id = 10, Name = "鲜榨西瓜汁", Description = "清甜西瓜，消暑解渴", CategoryId = 4, Price = 15, ImageUrl = "/images/drink10.jpg", IsActive = true },
            new Drink { Id = 11, Name = "拿铁咖啡", Description = "精选咖啡豆，香浓拿铁", CategoryId = 5, Price = 22, ImageUrl = "/images/drink11.jpg", IsActive = true },
            new Drink { Id = 12, Name = "美式咖啡", Description = "经典美式，醇厚香浓", CategoryId = 5, Price = 18, ImageUrl = "/images/drink12.jpg", IsActive = true },
            new Drink { Id = 13, Name = "杨枝甘露", Description = "芒果西柚西米露，港式经典", CategoryId = 6, Price = 22, ImageUrl = "/images/drink13.jpg", IsActive = true },
            new Drink { Id = 14, Name = "紫薯芋泥奶", Description = "香甜紫薯配软糯芋泥", CategoryId = 6, Price = 20, ImageUrl = "/images/drink14.jpg", IsActive = true },
            new Drink { Id = 15, Name = "生椰拿铁", Description = "生椰乳配浓缩咖啡，椰香浓郁", CategoryId = 6, Price = 24, ImageUrl = "/images/drink15.jpg", IsActive = true }
        );

        modelBuilder.Entity<DrinkSpec>().HasData(
            new DrinkSpec { Id = 1, DrinkId = 1, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 2, DrinkId = 1, Name = "大杯", PriceAdjustment = 3 },
            new DrinkSpec { Id = 3, DrinkId = 2, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 4, DrinkId = 2, Name = "大杯", PriceAdjustment = 3 },
            new DrinkSpec { Id = 5, DrinkId = 3, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 6, DrinkId = 3, Name = "大杯", PriceAdjustment = 3 },
            new DrinkSpec { Id = 7, DrinkId = 4, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 8, DrinkId = 4, Name = "大杯", PriceAdjustment = 3 },
            new DrinkSpec { Id = 9, DrinkId = 5, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 10, DrinkId = 5, Name = "大杯", PriceAdjustment = 3 },
            new DrinkSpec { Id = 11, DrinkId = 6, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 12, DrinkId = 6, Name = "大杯", PriceAdjustment = 3 },
            new DrinkSpec { Id = 13, DrinkId = 7, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 14, DrinkId = 7, Name = "大杯", PriceAdjustment = 3 },
            new DrinkSpec { Id = 15, DrinkId = 8, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 16, DrinkId = 8, Name = "大杯", PriceAdjustment = 3 },
            new DrinkSpec { Id = 17, DrinkId = 9, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 18, DrinkId = 9, Name = "大杯", PriceAdjustment = 3 },
            new DrinkSpec { Id = 19, DrinkId = 10, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 20, DrinkId = 10, Name = "大杯", PriceAdjustment = 3 },
            new DrinkSpec { Id = 21, DrinkId = 11, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 22, DrinkId = 11, Name = "大杯", PriceAdjustment = 3 },
            new DrinkSpec { Id = 23, DrinkId = 12, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 24, DrinkId = 12, Name = "大杯", PriceAdjustment = 3 },
            new DrinkSpec { Id = 25, DrinkId = 13, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 26, DrinkId = 13, Name = "大杯", PriceAdjustment = 3 },
            new DrinkSpec { Id = 27, DrinkId = 14, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 28, DrinkId = 14, Name = "大杯", PriceAdjustment = 3 },
            new DrinkSpec { Id = 29, DrinkId = 15, Name = "中杯", PriceAdjustment = 0 },
            new DrinkSpec { Id = 30, DrinkId = 15, Name = "大杯", PriceAdjustment = 3 }
        );

        modelBuilder.Entity<Inventory>().HasData(
            new Inventory { Id = 1, Name = "红茶茶底", Description = "精选红茶", Quantity = 50, Unit = "L", MinQuantity = 10, CostPerUnit = 80, IsActive = true },
            new Inventory { Id = 2, Name = "绿茶茶底", Description = "清香绿茶", Quantity = 40, Unit = "L", MinQuantity = 10, CostPerUnit = 75, IsActive = true },
            new Inventory { Id = 3, Name = "鲜奶", Description = "新鲜牛奶", Quantity = 100, Unit = "L", MinQuantity = 20, CostPerUnit = 120, IsActive = true },
            new Inventory { Id = 4, Name = "珍珠", Description = "黑糖珍珠", Quantity = 20, Unit = "kg", MinQuantity = 5, CostPerUnit = 60, IsActive = true },
            new Inventory { Id = 5, Name = "椰果", Description = "原味椰果", Quantity = 15, Unit = "kg", MinQuantity = 3, CostPerUnit = 45, IsActive = true },
            new Inventory { Id = 6, Name = "布丁", Description = "鸡蛋布丁", Quantity = 10, Unit = "kg", MinQuantity = 2, CostPerUnit = 80, IsActive = true },
            new Inventory { Id = 7, Name = "芒果", Description = "新鲜芒果", Quantity = 30, Unit = "kg", MinQuantity = 5, CostPerUnit = 40, IsActive = true },
            new Inventory { Id = 8, Name = "草莓", Description = "新鲜草莓", Quantity = 25, Unit = "kg", MinQuantity = 5, CostPerUnit = 50, IsActive = true },
            new Inventory { Id = 9, Name = "百香果", Description = "新鲜百香果", Quantity = 15, Unit = "kg", MinQuantity = 3, CostPerUnit = 35, IsActive = true },
            new Inventory { Id = 10, Name = "橙子", Description = "新鲜橙子", Quantity = 50, Unit = "kg", MinQuantity = 10, CostPerUnit = 15, IsActive = true },
            new Inventory { Id = 11, Name = "西瓜", Description = "新鲜西瓜", Quantity = 40, Unit = "kg", MinQuantity = 8, CostPerUnit = 12, IsActive = true },
            new Inventory { Id = 12, Name = "芝士奶盖粉", Description = "芝士奶盖原料", Quantity = 8, Unit = "kg", MinQuantity = 2, CostPerUnit = 200, IsActive = true },
            new Inventory { Id = 13, Name = "咖啡粉", Description = "精选咖啡豆研磨", Quantity = 10, Unit = "kg", MinQuantity = 2, CostPerUnit = 300, IsActive = true },
            new Inventory { Id = 14, Name = "抹茶粉", Description = "宇治抹茶粉", Quantity = 5, Unit = "kg", MinQuantity = 1, CostPerUnit = 400, IsActive = true },
            new Inventory { Id = 15, Name = "糖浆", Description = "果糖糖浆", Quantity = 20, Unit = "L", MinQuantity = 5, CostPerUnit = 60, IsActive = true },
            new Inventory { Id = 16, Name = "西米", Description = "小西米", Quantity = 10, Unit = "kg", MinQuantity = 2, CostPerUnit = 30, IsActive = true }
        );

        var adminPasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");
        var storePasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");
        var customerPasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "admin", Phone = "13800138000", PasswordHash = adminPasswordHash, Role = UserRole.Admin, IsActive = true },
            new User { Id = 2, Name = "store", Phone = "13800138001", PasswordHash = storePasswordHash, Role = UserRole.Store, IsActive = true },
            new User { Id = 3, Name = "customer", Phone = "13800138002", PasswordHash = customerPasswordHash, Role = UserRole.Customer, IsActive = true }
        );
    }
}
