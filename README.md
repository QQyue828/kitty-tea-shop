# Kitty 奶茶店 · 在线点单系统

一个基于 **Blazor Server** 的奶茶店点单管理系统：顾客端可以浏览饮品、加入购物车、下单结算、查看历史订单、收藏与会员积分；店员 / 管理员端可以维护分类、饮品、配料、库存和订单，并查看经营数据。

## 技术栈

| 层 | 选型 |
| --- | --- |
| 运行时 | .NET 8 / ASP.NET Core |
| UI | Blazor Server + BootstrapBlazor 8.0.5（FontAwesome 图标） |
| 数据访问 | EF Core 8 + SQL Server（Code First + Migrations） |
| 认证 | Cookie 认证 + 角色策略（`Admin` / `Store` / `Customer`） |
| 密码 | BCrypt.Net-Next 哈希存储 |

## 功能

**顾客端**
- 首页饮品推荐、分类筛选、饮品详情（规格 / 配料 / 甜度 / 温度）
- 购物车增删改、结算下单、订单列表与状态跟踪
- 收藏夹、会员等级与积分（Regular / Silver / Gold / Diamond）
- 个性化推荐页

**管理端**（`/Admin`，需 Admin 角色）
- 分类管理、饮品管理、配料管理、库存管理
- 订单管理与订单详情
- 用户管理与首页仪表盘

**店员端**（需 Store 或 Admin 角色）
- 门店看板 `StoreDashboard`，处理订单与库存

## 目录结构

```
Z13.sln
MilkTea/
├── Components/      # 布局与通用组件
├── Data/            # MilkTeaContext（DbSet、关系配置、种子数据）
├── Migrations/      # EF Core 迁移
├── Models/          # User / Drink / Category / Topping / Order / CartItem / Favorite ...
├── Pages/           # 顾客端与 Admin 子目录页面
├── Services/        # 业务服务
└── wwwroot/         # 静态资源（图片、Bootstrap、JS）
```

## 本地运行

```bash
# 1. 还原依赖
dotnet restore

# 2. 修改连接字符串（MilkTea/appsettings.json）
#    "DefaultConnection": "Server=localhost;Database=MilkTeaDB;Trusted_Connection=True;TrustServerCertificate=True;"

# 3. 启动（首次启动会自动执行 Migrate 并写入种子数据）
dotnet run --project MilkTea
```

默认地址 `https://localhost:7xxx`，可在 `Properties/launchSettings.json` 中查看。

## 演示账号

种子数据内置三个账号（**仅用于本地演示，请勿用于生产**）：

| 账号 | 手机号 | 密码 | 角色 |
| --- | --- | --- | --- |
| admin | 13800138000 | 123456 | 管理员 |
| store | 13800138001 | 123456 | 店员 |
| customer | 13800138002 | 123456 | 顾客 |

## 说明

- 连接字符串仅使用 Windows 本地 `LocalDB` + 集成认证，仓库中不含任何真实数据库密码；部署到其他机器时请改为自己的连接串，并通过环境变量或 User Secrets 注入。
- 项目为课程实践作品，未做生产级加固（如限流、审计日志、并发扣库存优化）。
