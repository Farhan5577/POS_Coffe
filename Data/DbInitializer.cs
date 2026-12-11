using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using POSCoffe.Models;

namespace POSCoffe.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider, ILogger logger)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UserModel>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

            try
            {
                await context.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Database migration skipped or failed during startup. Ensure SQL Server / LocalDB is running.");
                return;
            }

            string[] roles = ["Admin", "Cashier"];
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                }
            }

            var adminUser = await EnsureUserAsync(userManager, "admin@poscoffe.local", "Admin123", "Farhan (Owner)", "Admin");
            var cashierUser = await EnsureUserAsync(userManager, "kasir@poscoffe.local", "Kasir123", "Raka Barista", "Cashier");

            if (!await context.Categories.AnyAsync())
            {
                var coffee = new CategoryModel { Id = Guid.NewGuid(), NameCategory = "Coffee", IsActive = true };
                var nonCoffee = new CategoryModel { Id = Guid.NewGuid(), NameCategory = "Non-Coffee", IsActive = true };
                var pastry = new CategoryModel { Id = Guid.NewGuid(), NameCategory = "Pastry", IsActive = true };
                var beans = new CategoryModel { Id = Guid.NewGuid(), NameCategory = "Beans", IsActive = true };

                context.Categories.AddRange(coffee, nonCoffee, pastry, beans);

                var products = new List<ProductModel>
                {
                    new() { Id = Guid.NewGuid(), IdCategory = coffee.Id, NameProduct = "Espresso", Price = 18000m, CostPrice = 6500m, Description = "Double shot arabika panggang sedang", IsActive = true },
                    new() { Id = Guid.NewGuid(), IdCategory = coffee.Id, NameProduct = "Americano", Price = 22000m, CostPrice = 7500m, Description = "Espresso dengan air panas atau es", IsActive = true },
                    new() { Id = Guid.NewGuid(), IdCategory = coffee.Id, NameProduct = "Caffe Latte", Price = 28000m, CostPrice = 11000m, Description = "Espresso lembut dengan susu segar", IsActive = true },
                    new() { Id = Guid.NewGuid(), IdCategory = coffee.Id, NameProduct = "Cappuccino", Price = 28000m, CostPrice = 11000m, Description = "Espresso, susu steamed, dan foam tebal", IsActive = true },
                    new() { Id = Guid.NewGuid(), IdCategory = coffee.Id, NameProduct = "Kopi Susu Gula Aren", Price = 25000m, CostPrice = 9500m, Description = "Signature kopi susu gula aren nusantara", IsActive = true },
                    new() { Id = Guid.NewGuid(), IdCategory = coffee.Id, NameProduct = "V60 Manual Brew", Price = 32000m, CostPrice = 13500m, Description = "Single origin seduh manual berkarakter", IsActive = true },
                    new() { Id = Guid.NewGuid(), IdCategory = nonCoffee.Id, NameProduct = "Matcha Latte", Price = 30000m, CostPrice = 13000m, Description = "Pure Uji matcha dengan susu creamy", IsActive = true },
                    new() { Id = Guid.NewGuid(), IdCategory = nonCoffee.Id, NameProduct = "Artisan Chocolate", Price = 28000m, CostPrice = 12000m, Description = "Dark chocolate pekat hangat atau dingin", IsActive = true },
                    new() { Id = Guid.NewGuid(), IdCategory = pastry.Id, NameProduct = "Butter Croissant", Price = 24000m, CostPrice = 11500m, Description = "Pastry renyah berlapis mentega Prancis", IsActive = true },
                    new() { Id = Guid.NewGuid(), IdCategory = pastry.Id, NameProduct = "Cinnamon Roll", Price = 22000m, CostPrice = 9500m, Description = "Roti gulung kayu manis hangat", IsActive = true },
                    new() { Id = Guid.NewGuid(), IdCategory = beans.Id, NameProduct = "House Blend 250g", Price = 85000m, CostPrice = 45000m, Description = "Biji kopi arabika robusta 70:30", IsActive = true }
                };

                context.Products.AddRange(products);
                await context.SaveChangesAsync();
            }
            else
            {
                // Backfill CostPrice for products created before CostPrice column was added
                var zeroCostProducts = await context.Products.Where(p => p.CostPrice == 0m).ToListAsync();
                if (zeroCostProducts.Count > 0)
                {
                    foreach (var p in zeroCostProducts)
                    {
                        p.CostPrice = Math.Round(p.Price * 0.42m, 0);
                    }
                    await context.SaveChangesAsync();
                }
            }

            if (!await context.Orders.AnyAsync() && cashierUser is not null)
            {
                var seededProducts = await context.Products.AsNoTracking().ToListAsync();
                if (seededProducts.Count >= 4)
                {
                    var customerNames = new[] { "Budi", "Sinta", "Meja 2 - Dimas", "Nadia", "Takeaway - Reza", "Alya", "Kevin" };
                    var now = DateTimeOffset.Now;
                    var sampleOrders = new List<OrderModel>();

                    for (int dayOffset = 6; dayOffset >= 0; dayOffset--)
                    {
                        var orderDate = new DateTimeOffset(now.Date.AddDays(-dayOffset).AddHours(10 + (dayOffset % 6)), now.Offset);
                        var countToday = (dayOffset % 2 == 0) ? 2 : 1;

                        for (int k = 0; k < countToday; k++)
                        {
                            var p1 = seededProducts[(dayOffset + k) % seededProducts.Count];
                            var p2 = seededProducts[(dayOffset + k + 3) % seededProducts.Count];
                            var q1 = 1 + ((dayOffset + k) % 2);
                            var q2 = 1;

                            var order = new OrderModel
                            {
                                Id = Guid.NewGuid(),
                                UserId = (dayOffset == 0 && adminUser is not null) ? adminUser.Id : cashierUser.Id,
                                CustomerName = customerNames[(dayOffset + k) % customerNames.Length],
                                CreatedAt = orderDate.AddMinutes(k * 45),
                                Status = "Paid",
                                TotalAmount = (p1.Price * q1) + (p2.Price * q2),
                                OrderItems =
                                [
                                    new OrderItemModel
                                    {
                                        Id = Guid.NewGuid(),
                                        ProductId = p1.Id,
                                        Name = p1.NameProduct,
                                        Quantity = q1,
                                        PriceAtPurchase = p1.Price,
                                        CostAtPurchase = p1.CostPrice
                                    },
                                    new OrderItemModel
                                    {
                                        Id = Guid.NewGuid(),
                                        ProductId = p2.Id,
                                        Name = p2.NameProduct,
                                        Quantity = q2,
                                        PriceAtPurchase = p2.Price,
                                        CostAtPurchase = p2.CostPrice
                                    }
                                ]
                            };

                            foreach (var item in order.OrderItems)
                            {
                                item.OrderId = order.Id;
                            }

                            sampleOrders.Add(order);
                        }
                    }

                    context.Orders.AddRange(sampleOrders);
                    await context.SaveChangesAsync();
                }
            }
            else
            {
                // Backfill CostAtPurchase for existing order items if needed
                var itemsMissingCost = await context.OrderItems
                    .Include(i => i.Product)
                    .Where(i => i.CostAtPurchase == 0m && i.Product != null)
                    .ToListAsync();

                if (itemsMissingCost.Count > 0)
                {
                    foreach (var item in itemsMissingCost)
                    {
                        item.CostAtPurchase = item.Product!.CostPrice;
                    }
                    await context.SaveChangesAsync();
                }
            }
        }

        private static async Task<UserModel?> EnsureUserAsync(
            UserManager<UserModel> userManager,
            string email,
            string password,
            string fullname,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is not null)
            {
                if (!await userManager.IsInRoleAsync(user, role))
                {
                    await userManager.AddToRoleAsync(user, role);
                }
                return user;
            }

            user = new UserModel
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                Fullname = fullname,
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);
                return user;
            }

            return null;
        }
    }
}
