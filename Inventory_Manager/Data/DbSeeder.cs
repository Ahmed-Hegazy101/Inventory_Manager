using Inventory_Manager.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Manager.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await context.Database.MigrateAsync();

        if (!await context.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new() { Name = "Electronics", Description = "Devices, cables, and accessories" },
                new() { Name = "Home & Kitchen", Description = "Appliances and daily household items" },
                new() { Name = "Office Supplies", Description = "Desks, stationery, and workspace gear" },
                new() { Name = "Personal Care", Description = "Grooming and daily wellness items" },
                new() { Name = "Sports & Fitness", Description = "Training gear and active essentials" },
                new() { Name = "Unused Category", Description = "Unreferenced category for delete test" }
            };
            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }

        if (!await context.Brands.AnyAsync())
        {
            var brands = new List<Brand>
            {
                new() { Name = "ApexTech", Description = "Consumer electronics and peripherals" },
                new() { Name = "PureHome", Description = "Practical home and kitchen goods" },
                new() { Name = "WorkCraft", Description = "Office organization and supplies" },
                new() { Name = "VitalCare", Description = "Everyday care essentials" },
                new() { Name = "IronPulse", Description = "Fitness and outdoor accessories" },
                new() { Name = "Unused Brand", Description = "Unreferenced brand for delete test" }
            };
            await context.Brands.AddRangeAsync(brands);
            await context.SaveChangesAsync();
        }

        if (!await context.Suppliers.AnyAsync())
        {
            var suppliers = new List<Supplier>
            {
                new() { Name = "Delta Distribution", Email = "orders@deltadist.example.com", Phone = "+201001110001" },
                new() { Name = "Nile Supply Co.", Email = "sales@nilesupply.example.com", Phone = "+201001110002" },
                new() { Name = "Cairo Wholesale", Email = "info@cairowholesale.example.com", Phone = "+201001110003" },
                new() { Name = "Metro Trade Group", Email = "support@metrotrade.example.com", Phone = "+201001110004" },
                new() { Name = "Prime Goods Hub", Email = "contact@primegoods.example.com", Phone = "+201001110005" },
                new() { Name = "Unused Supplier", Email = "unused@supplier.example.com", Phone = "+201001110006" }
            };
            await context.Suppliers.AddRangeAsync(suppliers);
            await context.SaveChangesAsync();
        }

        if (!await context.Products.AnyAsync())
        {
            var categories = await context.Categories.OrderBy(c => c.Id).ToListAsync();
            var brands = await context.Brands.OrderBy(b => b.Id).ToListAsync();
            var suppliers = await context.Suppliers.OrderBy(s => s.Id).ToListAsync();

            var products = new List<Product>
            {
                new() { Name = "Wireless Optical Mouse", SKU = "SKU-1001", Price = 18.50m, StockQuantity = 0, CategoryId = categories[0].Id, BrandId = brands[0].Id, SupplierId = suppliers[0].Id },
                new() { Name = "Mechanical Mini Keyboard", SKU = "SKU-1002", Price = 64.00m, StockQuantity = 3, CategoryId = categories[0].Id, BrandId = brands[0].Id, SupplierId = suppliers[0].Id },
                new() { Name = "USB-C Fast Charger 45W", SKU = "SKU-1003", Price = 29.99m, StockQuantity = 24, CategoryId = categories[0].Id, BrandId = brands[0].Id, SupplierId = suppliers[1].Id },
                new() { Name = "Stainless Steel Kettle", SKU = "SKU-1004", Price = 42.00m, StockQuantity = 2, CategoryId = categories[1].Id, BrandId = brands[1].Id, SupplierId = suppliers[1].Id },
                new() { Name = "Ceramic Coffee Mug Set", SKU = "SKU-1005", Price = 19.50m, StockQuantity = 15, CategoryId = categories[1].Id, BrandId = brands[1].Id, SupplierId = suppliers[2].Id },
                new() { Name = "Adjustable Desk Lamp", SKU = "SKU-1006", Price = 34.75m, StockQuantity = 5, CategoryId = categories[2].Id, BrandId = brands[2].Id, SupplierId = suppliers[2].Id },
                new() { Name = "A4 Ruled Notebook Pack", SKU = "SKU-1007", Price = 12.00m, StockQuantity = 40, CategoryId = categories[2].Id, BrandId = brands[2].Id, SupplierId = suppliers[3].Id },
                new() { Name = "Gel Pens Box (12 pcs)", SKU = "SKU-1008", Price = 9.25m, StockQuantity = 1, CategoryId = categories[2].Id, BrandId = brands[2].Id, SupplierId = suppliers[3].Id },
                new() { Name = "Daily Face Cleanser", SKU = "SKU-1009", Price = 14.80m, StockQuantity = 18, CategoryId = categories[3].Id, BrandId = brands[3].Id, SupplierId = suppliers[4].Id },
                new() { Name = "Hand Cream 100ml", SKU = "SKU-1010", Price = 7.50m, StockQuantity = 4, CategoryId = categories[3].Id, BrandId = brands[3].Id, SupplierId = suppliers[4].Id },
                new() { Name = "Resistance Band Set", SKU = "SKU-1011", Price = 22.00m, StockQuantity = 12, CategoryId = categories[4].Id, BrandId = brands[4].Id, SupplierId = suppliers[0].Id },
                new() { Name = "Insulated Water Bottle", SKU = "SKU-1012", Price = 16.90m, StockQuantity = 30, CategoryId = categories[4].Id, BrandId = brands[4].Id, SupplierId = suppliers[1].Id }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }
    }
}