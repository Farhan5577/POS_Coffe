using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSCoffe.Data;
using POSCoffe.DTOs;

namespace POSCoffe.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController(AppDbContext _context) : Controller
    {
        // private readonly AppDbContext _context;

        // public AdminController(AppDbContext context)
        // {
        //     _context = context;
        // }

        [HttpGet]
        public async Task<IActionResult> Index(int days = 7)
        {
            var normalizedDays = days switch
            {
                14 => 14,
                30 => 30,
                _ => 7
            };

            var nowLocal = DateTimeOffset.Now;
            var endDate = nowLocal.Date;
            var startDate = endDate.AddDays(-(normalizedDays - 1));
            var startOffset = new DateTimeOffset(startDate, nowLocal.Offset);
            var endOffsetExclusive = new DateTimeOffset(endDate.AddDays(1), nowLocal.Offset);

            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                        .ThenInclude(p => p!.Category)
                .Where(o => o.CreatedAt >= startOffset && o.CreatedAt < endOffsetExclusive)
                .ToListAsync();

            var paidOrders = orders.Where(o => o.Status == "Paid").ToList();
            var pendingOrders = orders.Where(o => o.Status == "Pending").ToList();
            var cancelledOrders = orders.Where(o => o.Status == "Cancel").ToList();

            decimal totalRevenue = 0m;
            decimal totalCost = 0m;

            var dailyMap = new Dictionary<DateTime, DailySalesPointDto>();
            for (var d = startDate; d <= endDate; d = d.AddDays(1))
            {
                dailyMap[d] = new DailySalesPointDto
                {
                    DateLabel = d.ToString("dd MMM"),
                    IsoDate = d.ToString("yyyy-MM-dd")
                };
            }

            var productMap = new Dictionary<Guid, ProductProfitDto>();

            foreach (var order in paidOrders)
            {
                var localDay = order.CreatedAt.ToLocalTime().Date;
                if (dailyMap.TryGetValue(localDay, out var dayPoint))
                {
                    dayPoint.OrderCount += 1;
                }

                foreach (var item in order.OrderItems)
                {
                    var unitCost = item.CostAtPurchase > 0m
                        ? item.CostAtPurchase
                        : (item.Product?.CostPrice ?? 0m);

                    var itemRevenue = item.PriceAtPurchase * item.Quantity;
                    var itemCost = unitCost * item.Quantity;

                    totalRevenue += itemRevenue;
                    totalCost += itemCost;

                    if (dayPoint is not null)
                    {
                        dayPoint.Revenue += itemRevenue;
                        dayPoint.Cost += itemCost;
                    }

                    if (!productMap.TryGetValue(item.ProductId, out var prodPoint))
                    {
                        prodPoint = new ProductProfitDto
                        {
                            ProductName = item.Name,
                            CategoryName = item.Product?.Category?.NameCategory ?? "-"
                        };
                        productMap[item.ProductId] = prodPoint;
                    }

                    prodPoint.QuantitySold += item.Quantity;
                    prodPoint.Revenue += itemRevenue;
                    prodPoint.Cost += itemCost;
                }
            }

            var model = new AdminDashboardDto
            {
                Days = normalizedDays,
                StartDate = startDate,
                EndDate = endDate,
                TotalRevenue = totalRevenue,
                TotalCost = totalCost,
                PaidOrderCount = paidOrders.Count,
                PendingOrderCount = pendingOrders.Count,
                PendingAmount = pendingOrders.Sum(o => o.TotalAmount),
                CancelledOrderCount = cancelledOrders.Count,
                DailySales = dailyMap.OrderBy(kv => kv.Key).Select(kv => kv.Value).ToList(),
                ProductProfits = productMap.Values
                    .OrderByDescending(p => p.Profit)
                    .ThenByDescending(p => p.QuantitySold)
                    .ToList()
            };

            return View(model);
        }
    }
}
