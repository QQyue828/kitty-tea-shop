namespace MilkTea.Services;

public static class MockData
{
    public static List<Models.Category> Categories = new()
    {
        new Models.Category { Id = 1, Name = "珍珠奶茶", Description = "经典珍珠奶茶系列", SortOrder = 1 },
        new Models.Category { Id = 2, Name = "果茶", Description = "新鲜水果茶系列", SortOrder = 2 },
        new Models.Category { Id = 3, Name = "奶盖茶", Description = "芝士奶盖系列", SortOrder = 3 },
        new Models.Category { Id = 4, Name = "鲜榨果汁", Description = "新鲜现榨果汁", SortOrder = 4 },
        new Models.Category { Id = 5, Name = "咖啡", Description = "精选咖啡系列", SortOrder = 5 },
        new Models.Category { Id = 6, Name = "特调饮品", Description = "创意特调系列", SortOrder = 6 }
    };

    public static List<Models.Topping> Toppings = new()
    {
        new Models.Topping { Id = 1, Name = "珍珠", Price = 3 },
        new Models.Topping { Id = 2, Name = "椰果", Price = 3 },
        new Models.Topping { Id = 3, Name = "布丁", Price = 4 },
        new Models.Topping { Id = 4, Name = "红豆", Price = 3 },
        new Models.Topping { Id = 5, Name = "芋圆", Price = 5 },
        new Models.Topping { Id = 6, Name = "仙草", Price = 3 },
        new Models.Topping { Id = 7, Name = "芝士奶盖", Price = 6 },
        new Models.Topping { Id = 8, Name = "奥利奥碎", Price = 4 }
    };

    public static List<Models.Drink> Drinks = new()
    {
        new Models.Drink
        {
            Id = 1, Name = "经典珍珠奶茶", Description = "精选红茶搭配香浓鲜奶，Q弹珍珠",
            CategoryId = 1, Price = 15, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=classic%20bubble%20milk%20tea%20with%20black%20pearls%20in%20clear%20cup&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 1, DrinkId = 1, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 2, DrinkId = 1, Name = "大杯", PriceAdjustment = 3 } }
        },
        new Models.Drink
        {
            Id = 2, Name = "焦糖奶茶", Description = "浓郁焦糖香气，丝滑口感",
            CategoryId = 1, Price = 16, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=caramel%20milk%20tea%20in%20glass%20cup&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 3, DrinkId = 2, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 4, DrinkId = 2, Name = "大杯", PriceAdjustment = 3 } }
        },
        new Models.Drink
        {
            Id = 3, Name = "抹茶拿铁", Description = "日本宇治抹茶，清新回甘",
            CategoryId = 1, Price = 18, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=matcha%20latte%20milk%20tea%20green%20color&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 5, DrinkId = 3, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 6, DrinkId = 3, Name = "大杯", PriceAdjustment = 3 } }
        },
        new Models.Drink
        {
            Id = 4, Name = "满杯百香果", Description = "新鲜百香果，酸甜可口",
            CategoryId = 2, Price = 19, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=passion%20fruit%20tea%20with%20fresh%20fruits%20in%20cup&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 7, DrinkId = 4, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 8, DrinkId = 4, Name = "大杯", PriceAdjustment = 3 } }
        },
        new Models.Drink
        {
            Id = 5, Name = "芝士草莓", Description = "新鲜草莓搭配芝士奶盖",
            CategoryId = 2, Price = 22, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=strawberry%20tea%20with%20cheese%20foam%20top&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 9, DrinkId = 5, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 10, DrinkId = 5, Name = "大杯", PriceAdjustment = 3 } }
        },
        new Models.Drink
        {
            Id = 6, Name = "芒果绿茶", Description = "香甜芒果配清香绿茶",
            CategoryId = 2, Price = 18, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=mango%20green%20tea%20fresh%20fruit&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 11, DrinkId = 6, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 12, DrinkId = 6, Name = "大杯", PriceAdjustment = 3 } }
        },
        new Models.Drink
        {
            Id = 7, Name = "芝士奶盖红茶", Description = "经典红茶配浓郁芝士奶盖",
            CategoryId = 3, Price = 20, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=black%20tea%20with%20thick%20cheese%20foam%20layer&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 13, DrinkId = 7, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 14, DrinkId = 7, Name = "大杯", PriceAdjustment = 3 } }
        },
        new Models.Drink
        {
            Id = 8, Name = "芝士奶盖绿", Description = "清新绿茶配绵密奶盖",
            CategoryId = 3, Price = 20, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=green%20tea%20with%20cheese%20foam&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 15, DrinkId = 8, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 16, DrinkId = 8, Name = "大杯", PriceAdjustment = 3 } }
        },
        new Models.Drink
        {
            Id = 9, Name = "鲜榨橙汁", Description = "100%新鲜橙子现榨",
            CategoryId = 4, Price = 16, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=fresh%20squeezed%20orange%20juice%20in%20glass&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 17, DrinkId = 9, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 18, DrinkId = 9, Name = "大杯", PriceAdjustment = 3 } }
        },
        new Models.Drink
        {
            Id = 10, Name = "鲜榨西瓜汁", Description = "清甜西瓜，消暑解渴",
            CategoryId = 4, Price = 15, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=fresh%20watermelon%20juice%20red%20color&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 19, DrinkId = 10, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 20, DrinkId = 10, Name = "大杯", PriceAdjustment = 3 } }
        },
        new Models.Drink
        {
            Id = 11, Name = "拿铁咖啡", Description = "精选咖啡豆，香浓拿铁",
            CategoryId = 5, Price = 22, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=latte%20coffee%20with%20milk%20foam%20art&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 21, DrinkId = 11, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 22, DrinkId = 11, Name = "大杯", PriceAdjustment = 3 } }
        },
        new Models.Drink
        {
            Id = 12, Name = "美式咖啡", Description = "经典美式，醇厚香浓",
            CategoryId = 5, Price = 18, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=americano%20black%20coffee%20in%20cup&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 23, DrinkId = 12, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 24, DrinkId = 12, Name = "大杯", PriceAdjustment = 3 } }
        },
        new Models.Drink
        {
            Id = 13, Name = "杨枝甘露", Description = "芒果西柚西米露，港式经典",
            CategoryId = 6, Price = 22, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=yang%20zhi%20gan%20lu%20mango%20pomelo%20sago%20dessert&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 25, DrinkId = 13, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 26, DrinkId = 13, Name = "大杯", PriceAdjustment = 3 } }
        },
        new Models.Drink
        {
            Id = 14, Name = "紫薯芋泥奶", Description = "香甜紫薯配软糯芋泥",
            CategoryId = 6, Price = 20, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=purple%20sweet%20potato%20taro%20milk%20drink&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 27, DrinkId = 14, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 28, DrinkId = 14, Name = "大杯", PriceAdjustment = 3 } }
        },
        new Models.Drink
        {
            Id = 15, Name = "生椰拿铁", Description = "生椰乳配浓缩咖啡，椰香浓郁",
            CategoryId = 6, Price = 24, ImageUrl = "https://neeko-copilot.bytedance.net/api/text_to_image?prompt=coconut%20latte%20coffee%20with%20coconut%20milk&image_size=square",
            Specs = { new Models.DrinkSpec { Id = 29, DrinkId = 15, Name = "中杯", PriceAdjustment = 0 }, new Models.DrinkSpec { Id = 30, DrinkId = 15, Name = "大杯", PriceAdjustment = 3 } }
        }
    };

    public static List<Models.Inventory> Inventories = new()
    {
        new Models.Inventory { Id = 1, Name = "红茶茶底", Description = "精选红茶", Quantity = 50, Unit = "L", MinQuantity = 10, CostPerUnit = 80 },
        new Models.Inventory { Id = 2, Name = "绿茶茶底", Description = "清香绿茶", Quantity = 40, Unit = "L", MinQuantity = 10, CostPerUnit = 75 },
        new Models.Inventory { Id = 3, Name = "鲜奶", Description = "新鲜牛奶", Quantity = 100, Unit = "L", MinQuantity = 20, CostPerUnit = 120 },
        new Models.Inventory { Id = 4, Name = "珍珠", Description = "黑糖珍珠", Quantity = 20, Unit = "kg", MinQuantity = 5, CostPerUnit = 60 },
        new Models.Inventory { Id = 5, Name = "椰果", Description = "原味椰果", Quantity = 15, Unit = "kg", MinQuantity = 3, CostPerUnit = 45 },
        new Models.Inventory { Id = 6, Name = "布丁", Description = "鸡蛋布丁", Quantity = 10, Unit = "kg", MinQuantity = 2, CostPerUnit = 80 },
        new Models.Inventory { Id = 7, Name = "芒果", Description = "新鲜芒果", Quantity = 30, Unit = "kg", MinQuantity = 5, CostPerUnit = 40 },
        new Models.Inventory { Id = 8, Name = "草莓", Description = "新鲜草莓", Quantity = 25, Unit = "kg", MinQuantity = 5, CostPerUnit = 50 },
        new Models.Inventory { Id = 9, Name = "百香果", Description = "新鲜百香果", Quantity = 15, Unit = "kg", MinQuantity = 3, CostPerUnit = 35 },
        new Models.Inventory { Id = 10, Name = "橙子", Description = "新鲜橙子", Quantity = 50, Unit = "kg", MinQuantity = 10, CostPerUnit = 15 },
        new Models.Inventory { Id = 11, Name = "西瓜", Description = "新鲜西瓜", Quantity = 40, Unit = "kg", MinQuantity = 8, CostPerUnit = 12 },
        new Models.Inventory { Id = 12, Name = "芝士奶盖粉", Description = "芝士奶盖原料", Quantity = 8, Unit = "kg", MinQuantity = 2, CostPerUnit = 200 },
        new Models.Inventory { Id = 13, Name = "咖啡粉", Description = "精选咖啡豆研磨", Quantity = 10, Unit = "kg", MinQuantity = 2, CostPerUnit = 300 },
        new Models.Inventory { Id = 14, Name = "抹茶粉", Description = "宇治抹茶粉", Quantity = 5, Unit = "kg", MinQuantity = 1, CostPerUnit = 400 },
        new Models.Inventory { Id = 15, Name = "糖浆", Description = "果糖糖浆", Quantity = 20, Unit = "L", MinQuantity = 5, CostPerUnit = 60 },
        new Models.Inventory { Id = 16, Name = "西米", Description = "小西米", Quantity = 10, Unit = "kg", MinQuantity = 2, CostPerUnit = 30 }
    };

    public static List<Models.User> Users = new()
    {
        new Models.User { Id = 1, Name = "管理员", Phone = "13800138000", Role = Models.UserRole.Admin, MemberLevel = Models.MemberLevel.Diamond, Points = 5000 },
        new Models.User { Id = 2, Name = "店员小王", Phone = "13900139000", Role = Models.UserRole.Store, MemberLevel = Models.MemberLevel.Silver, Points = 500 },
        new Models.User { Id = 3, Name = "张三", Phone = "13700137000", Role = Models.UserRole.Customer, MemberLevel = Models.MemberLevel.Gold, Points = 2000, LastOrderDate = DateTime.Now.AddDays(-1) },
        new Models.User { Id = 4, Name = "李四", Phone = "13600136000", Role = Models.UserRole.Customer, MemberLevel = Models.MemberLevel.Silver, Points = 800, LastOrderDate = DateTime.Now.AddDays(-3) },
        new Models.User { Id = 5, Name = "王五", Phone = "13500135000", Role = Models.UserRole.Customer, MemberLevel = Models.MemberLevel.Regular, Points = 200, LastOrderDate = DateTime.Now.AddDays(-7) }
    };

    public static List<Models.Order> Orders = new();

    public static List<Models.Favorite> Favorites = new()
    {
        new Models.Favorite { Id = 1, UserId = 3, DrinkId = 1, PreferredSugar = "七分糖", PreferredTemperature = "冰" },
        new Models.Favorite { Id = 2, UserId = 3, DrinkId = 5, PreferredSugar = "五分糖", PreferredTemperature = "冰" },
        new Models.Favorite { Id = 3, UserId = 4, DrinkId = 7, PreferredSugar = "三分糖", PreferredTemperature = "温" }
    };
}
