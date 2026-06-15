using ProdazhaKnig.Models;
using Microsoft.EntityFrameworkCore;

using Order = ProdazhaKnig.Models.Order;
namespace ProdazhaKnig.Data;

/// <summary>
/// Заполняет базу данных демонстрационными данными (продажа книг + Manufacturer).
/// Сгенерировано автоматически из текста ТЗ.
/// </summary>
public static class DbSeeder
{
    private const string SeedSignature = "4F5DDED44971C90C";

    public static async Task SeedAsync(AppDbContext db, IWebHostEnvironment env, ShopSettings settings)
    {
        var forcePath = Path.Combine(env.ContentRootPath, "Data", ".force-db-reseed");
        var signaturePath = Path.Combine(env.ContentRootPath, "Data", "seed-signature.txt");
        var forceReseed = File.Exists(forcePath);
        var storedSignature = File.Exists(signaturePath) ? await File.ReadAllTextAsync(signaturePath) : "";
        var needsReseed = forceReseed || storedSignature.Trim() != SeedSignature;

        if (needsReseed)
        {
            await db.Database.EnsureDeletedAsync();
            await db.Database.EnsureCreatedAsync();
        }
        else
        {
            await db.Database.EnsureCreatedAsync();
            if (await db.Products.AnyAsync())
                return;
        }

        await EnsureUsersAsync(db);

        var manufacturers = new[]
        {
            new Manufacturer { Name = "Производитель А" },
            new Manufacturer { Name = "Производитель Б" },
            new Manufacturer { Name = "Производитель В" },
        };
        await db.Manufacturers.AddRangeAsync(manufacturers);

        var suppliers = new[]
        {
            new Supplier { Name = "ООО «Книжный склад»" },
            new Supplier { Name = "ИП Петров" },
        };
        await db.Suppliers.AddRangeAsync(suppliers);

        var categories = new[]
        {
            new Category { Name = "Роман" },
            new Category { Name = "Хрестоматия" },
            new Category { Name = "Учебник" },
        };
        await db.Categories.AddRangeAsync(categories);

        var pickupPoints = new[]
        {
            new PickupPoint { Address = "г. Москва, ул. Тверская, д. 1" },
            new PickupPoint { Address = "г. Санкт-Петербург, Невский пр., д. 10" }
        };
        await db.PickupPoints.AddRangeAsync(pickupPoints);

        await db.SaveChangesAsync();

        var products = new[]
        {
            new Product
            {
                Article = "BK-001",
                Name = "Товар 1",
                CategoryId = categories[0].Id,
                Description = "Демонстрационный товар.",
                ManufacturerId = manufacturers[0].Id,
                SupplierId = suppliers[0].Id,
                Price = 890m,
                Unit = "шт.",
                QuantityOnStock = 25,
                Discount = 15m,
                ImagePath = "images/products/item-1.png"
            },
            new Product
            {
                Article = "BK-002",
                Name = "Товар 2",
                CategoryId = categories[1].Id,
                Description = "Демонстрационный товар.",
                ManufacturerId = manufacturers[1].Id,
                SupplierId = suppliers[0].Id,
                Price = 450m,
                Unit = "шт.",
                QuantityOnStock = 40,
                Discount = 0m,
                ImagePath = "images/products/item-2.png"
            },
            new Product
            {
                Article = "BK-003",
                Name = "Товар 3",
                CategoryId = categories[2].Id,
                Description = "Демонстрационный товар.",
                ManufacturerId = manufacturers[2].Id,
                SupplierId = suppliers[0].Id,
                Price = 1200m,
                Unit = "шт.",
                QuantityOnStock = 10,
                Discount = 8m,
                ImagePath = "images/products/item-3.png"
            },
        };
        await db.Products.AddRangeAsync(products);
        await db.SaveChangesAsync();

        if (!await db.Orders.AnyAsync())
        {
            var client = await db.Users.FirstOrDefaultAsync(u => u.Role == UserRole.Client);
            var today = DateTime.UtcNow.Date;
            var orders = new[]
            {
                new Order
                {
                    Article = "ORD-1001",
                    Status = OrderStatus.New,
                    OrderDate = today,
                    DeliveryDate = null,
                    PickupCode = "482913",
                    PickupPointId = pickupPoints[0].Id,
                    ClientId = client?.Id
                },
                new Order
                {
                    Article = "ORD-1002",
                    Status = OrderStatus.New,
                    OrderDate = today.AddDays(-1),
                    DeliveryDate = today.AddDays(2),
                    PickupCode = "739154",
                    PickupPointId = pickupPoints[Math.Min(1, pickupPoints.Length - 1)].Id,
                    ClientId = client?.Id
                },
                new Order
                {
                    Article = "ORD-1003",
                    Status = OrderStatus.Completed,
                    OrderDate = today.AddDays(-4),
                    DeliveryDate = today.AddDays(-1),
                    PickupCode = "165802",
                    PickupPointId = pickupPoints[0].Id,
                    ClientId = client?.Id
                }
            };
            await db.Orders.AddRangeAsync(orders);
            await db.SaveChangesAsync();
        }

        Directory.CreateDirectory(Path.GetDirectoryName(signaturePath)!);
        await File.WriteAllTextAsync(signaturePath, SeedSignature);
        if (File.Exists(forcePath))
            File.Delete(forcePath);
    }

    private static async Task EnsureUsersAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync())
            return;

        var users = new[]
        {
            new AppUser { FullName = "Администратор Системы", Login = "admin", Password = "admin123", Role = UserRole.Administrator, Email = "admin@kodshop.local" },
            new AppUser { FullName = "Менеджер Склада", Login = "manager", Password = "manager123", Role = UserRole.Manager, Email = "manager@kodshop.local" },
            new AppUser { FullName = "Иванов Иван Иванович", Login = "client", Password = "client123", Role = UserRole.Client, Email = "client@kodshop.local" }
        };

        await db.Users.AddRangeAsync(users);
        await db.SaveChangesAsync();
    }
}
