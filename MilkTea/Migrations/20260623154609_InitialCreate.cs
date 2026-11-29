using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MilkTea.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Inventories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MinQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostPerUnit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Toppings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Toppings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    MemberLevel = table.Column<int>(type: "int", nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false),
                    LastOrderDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Drinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Drinks_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PickupType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DeliveryAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeliveryPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PointsEarned = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DrinkRecipes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DrinkId = table.Column<int>(type: "int", nullable: false),
                    IngredientId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DrinkRecipes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DrinkRecipes_Drinks_DrinkId",
                        column: x => x.DrinkId,
                        principalTable: "Drinks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DrinkRecipes_Inventories_IngredientId",
                        column: x => x.IngredientId,
                        principalTable: "Inventories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DrinkSpecs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DrinkId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PriceAdjustment = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DrinkSpecs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DrinkSpecs_Drinks_DrinkId",
                        column: x => x.DrinkId,
                        principalTable: "Drinks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DrinkId = table.Column<int>(type: "int", nullable: false),
                    PreferredSugar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PreferredTemperature = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favorites_Drinks_DrinkId",
                        column: x => x.DrinkId,
                        principalTable: "Drinks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favorites_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    DrinkId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SugarLevel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Temperature = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ToppingIds = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ToppingNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DrinkSpec = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Drinks_DrinkId",
                        column: x => x.DrinkId,
                        principalTable: "Drinks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "经典珍珠奶茶系列", true, "珍珠奶茶", 1 },
                    { 2, "新鲜水果茶系列", true, "果茶", 2 },
                    { 3, "芝士奶盖系列", true, "奶盖茶", 3 },
                    { 4, "新鲜现榨果汁", true, "鲜榨果汁", 4 },
                    { 5, "精选咖啡系列", true, "咖啡", 5 },
                    { 6, "创意特调系列", true, "特调饮品", 6 }
                });

            migrationBuilder.InsertData(
                table: "Inventories",
                columns: new[] { "Id", "CostPerUnit", "Description", "IsActive", "MinQuantity", "Name", "Quantity", "Unit" },
                values: new object[,]
                {
                    { 1, 80m, "精选红茶", true, 10m, "红茶茶底", 50m, "L" },
                    { 2, 75m, "清香绿茶", true, 10m, "绿茶茶底", 40m, "L" },
                    { 3, 120m, "新鲜牛奶", true, 20m, "鲜奶", 100m, "L" },
                    { 4, 60m, "黑糖珍珠", true, 5m, "珍珠", 20m, "kg" },
                    { 5, 45m, "原味椰果", true, 3m, "椰果", 15m, "kg" },
                    { 6, 80m, "鸡蛋布丁", true, 2m, "布丁", 10m, "kg" },
                    { 7, 40m, "新鲜芒果", true, 5m, "芒果", 30m, "kg" },
                    { 8, 50m, "新鲜草莓", true, 5m, "草莓", 25m, "kg" },
                    { 9, 35m, "新鲜百香果", true, 3m, "百香果", 15m, "kg" },
                    { 10, 15m, "新鲜橙子", true, 10m, "橙子", 50m, "kg" },
                    { 11, 12m, "新鲜西瓜", true, 8m, "西瓜", 40m, "kg" },
                    { 12, 200m, "芝士奶盖原料", true, 2m, "芝士奶盖粉", 8m, "kg" },
                    { 13, 300m, "精选咖啡豆研磨", true, 2m, "咖啡粉", 10m, "kg" },
                    { 14, 400m, "宇治抹茶粉", true, 1m, "抹茶粉", 5m, "kg" },
                    { 15, 60m, "果糖糖浆", true, 5m, "糖浆", 20m, "L" },
                    { 16, 30m, "小西米", true, 2m, "西米", 10m, "kg" }
                });

            migrationBuilder.InsertData(
                table: "Toppings",
                columns: new[] { "Id", "IsActive", "Name", "Price" },
                values: new object[,]
                {
                    { 1, true, "珍珠", 3m },
                    { 2, true, "椰果", 3m },
                    { 3, true, "布丁", 4m },
                    { 4, true, "红豆", 3m },
                    { 5, true, "芋圆", 5m },
                    { 6, true, "仙草", 3m },
                    { 7, true, "芝士奶盖", 6m },
                    { 8, true, "奥利奥碎", 4m }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "IsActive", "LastOrderDate", "MemberLevel", "Name", "PasswordHash", "Phone", "Points", "Role" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 6, 23, 23, 46, 9, 272, DateTimeKind.Local).AddTicks(3408), true, null, 0, "admin", "$2a$11$Jk8Avep//gCYIgk6gS7kw.StGb6gYURffjDSznlx/WgI2r4ydegrG", "13800138000", 0, 2 },
                    { 2, new DateTime(2026, 6, 23, 23, 46, 9, 272, DateTimeKind.Local).AddTicks(3429), true, null, 0, "store", "$2a$11$tJUucCN9MbpjxM0BTblaOeMcBOhONUZ8NwfbWsmcWOBZydZPVsuXK", "13800138001", 0, 1 },
                    { 3, new DateTime(2026, 6, 23, 23, 46, 9, 272, DateTimeKind.Local).AddTicks(3430), true, null, 0, "customer", "$2a$11$Pw3vFAI8VeOWTJCA3IxbKOSH5zNVrKlSFxaS5bbrV677IE0UCkYzq", "13800138002", 0, 0 }
                });

            migrationBuilder.InsertData(
                table: "Drinks",
                columns: new[] { "Id", "CategoryId", "Description", "ImageUrl", "IsActive", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, "精选红茶搭配香浓鲜奶，Q弹珍珠", "/images/drink1.jpg", true, "经典珍珠奶茶", 15m },
                    { 2, 1, "浓郁焦糖香气，丝滑口感", "/images/drink2.jpg", true, "焦糖奶茶", 16m },
                    { 3, 1, "日本宇治抹茶，清新回甘", "/images/drink3.jpg", true, "抹茶拿铁", 18m },
                    { 4, 2, "新鲜百香果，酸甜可口", "/images/drink4.jpg", true, "满杯百香果", 19m },
                    { 5, 2, "新鲜草莓搭配芝士奶盖", "/images/drink5.jpg", true, "芝士草莓", 22m },
                    { 6, 2, "香甜芒果配清香绿茶", "/images/drink6.jpg", true, "芒果绿茶", 18m },
                    { 7, 3, "经典红茶配浓郁芝士奶盖", "/images/drink7.jpg", true, "芝士奶盖红茶", 20m },
                    { 8, 3, "清新绿茶配绵密奶盖", "/images/drink8.jpg", true, "芝士奶盖绿", 20m },
                    { 9, 4, "100%新鲜橙子现榨", "/images/drink9.jpg", true, "鲜榨橙汁", 16m },
                    { 10, 4, "清甜西瓜，消暑解渴", "/images/drink10.jpg", true, "鲜榨西瓜汁", 15m },
                    { 11, 5, "精选咖啡豆，香浓拿铁", "/images/drink11.jpg", true, "拿铁咖啡", 22m },
                    { 12, 5, "经典美式，醇厚香浓", "/images/drink12.jpg", true, "美式咖啡", 18m },
                    { 13, 6, "芒果西柚西米露，港式经典", "/images/drink13.jpg", true, "杨枝甘露", 22m },
                    { 14, 6, "香甜紫薯配软糯芋泥", "/images/drink14.jpg", true, "紫薯芋泥奶", 20m },
                    { 15, 6, "生椰乳配浓缩咖啡，椰香浓郁", "/images/drink15.jpg", true, "生椰拿铁", 24m }
                });

            migrationBuilder.InsertData(
                table: "DrinkSpecs",
                columns: new[] { "Id", "DrinkId", "Name", "PriceAdjustment" },
                values: new object[,]
                {
                    { 1, 1, "中杯", 0m },
                    { 2, 1, "大杯", 3m },
                    { 3, 2, "中杯", 0m },
                    { 4, 2, "大杯", 3m },
                    { 5, 3, "中杯", 0m },
                    { 6, 3, "大杯", 3m },
                    { 7, 4, "中杯", 0m },
                    { 8, 4, "大杯", 3m },
                    { 9, 5, "中杯", 0m },
                    { 10, 5, "大杯", 3m },
                    { 11, 6, "中杯", 0m },
                    { 12, 6, "大杯", 3m },
                    { 13, 7, "中杯", 0m },
                    { 14, 7, "大杯", 3m },
                    { 15, 8, "中杯", 0m },
                    { 16, 8, "大杯", 3m },
                    { 17, 9, "中杯", 0m },
                    { 18, 9, "大杯", 3m },
                    { 19, 10, "中杯", 0m },
                    { 20, 10, "大杯", 3m },
                    { 21, 11, "中杯", 0m },
                    { 22, 11, "大杯", 3m },
                    { 23, 12, "中杯", 0m },
                    { 24, 12, "大杯", 3m },
                    { 25, 13, "中杯", 0m },
                    { 26, 13, "大杯", 3m },
                    { 27, 14, "中杯", 0m },
                    { 28, 14, "大杯", 3m },
                    { 29, 15, "中杯", 0m },
                    { 30, 15, "大杯", 3m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_DrinkRecipes_DrinkId",
                table: "DrinkRecipes",
                column: "DrinkId");

            migrationBuilder.CreateIndex(
                name: "IX_DrinkRecipes_IngredientId",
                table: "DrinkRecipes",
                column: "IngredientId");

            migrationBuilder.CreateIndex(
                name: "IX_Drinks_CategoryId",
                table: "Drinks",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_DrinkSpecs_DrinkId",
                table: "DrinkSpecs",
                column: "DrinkId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_DrinkId",
                table: "Favorites",
                column: "DrinkId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_UserId",
                table: "Favorites",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_DrinkId",
                table: "OrderItems",
                column: "DrinkId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DrinkRecipes");

            migrationBuilder.DropTable(
                name: "DrinkSpecs");

            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Toppings");

            migrationBuilder.DropTable(
                name: "Inventories");

            migrationBuilder.DropTable(
                name: "Drinks");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
