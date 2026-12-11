using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSCoffe.Data;
using POSCoffe.DTOs;
using POSCoffe.Models;
 
namespace POSCoffe.Controllers
{
    [Authorize(Roles = "Admin,Cashier")]
    public class PosController : Controller
    {
        private readonly AppDbContext _context;

        public PosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(Guid? categoryId, string? q)
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.NameCategory)
                .ToListAsync();

            var productsQuery = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.Category != null && p.Category.IsActive);

            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.IdCategory == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                productsQuery = productsQuery.Where(p =>
                    p.NameProduct.Contains(term) ||
                    (p.Description != null && p.Description.Contains(term)));
            }

            var products = await productsQuery
                .OrderBy(p => p.Category!.NameCategory)
                .ThenBy(p => p.NameProduct)
                .ToListAsync();

            var viewModel = new PosIndexDto
            {
                ActiveCategoryId = categoryId,
                SearchQuery = q,
                Categories = categories,
                Products = products
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
        {
            if (request?.Items is null || request.Items.Count == 0)
            {
                return BadRequest(new { success = false, message = "Keranjang masih kosong." });
            }

            var customerName = request.CustomerName?.Trim();
            if (string.IsNullOrWhiteSpace(customerName))
            {
                return BadRequest(new { success = false, message = "Nama pemesan wajib diisi." });
            }
            if (customerName.Length > 50)
            {
                customerName = customerName[..50];
            }

            var validItems = request.Items
                .Where(i => i.ProductId != Guid.Empty && i.Quantity > 0)
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            if (validItems.Count == 0)
            {
                return BadRequest(new { success = false, message = "Jumlah item tidak valid." });
            }

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdStr, out var userId))
            {
                return Unauthorized(new { success = false, message = "Sesi login tidak valid." });
            }

            var productIds = validItems.Select(i => i.ProductId).ToList();
            var dbProducts = await _context.Products
                .AsNoTracking()
                .Where(p => productIds.Contains(p.Id) && p.IsActive)
                .ToDictionaryAsync(p => p.Id);

            if (dbProducts.Count != productIds.Count)
            {
                return BadRequest(new { success = false, message = "Sebagian produk tidak tersedia atau nonaktif." });
            }

            var allowedStatus = request.Status == "Pending" ? "Pending" : "Paid";
            var order = new OrderModel
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                CustomerName = customerName,
                CreatedAt = DateTimeOffset.UtcNow,
                Status = allowedStatus
            };

            decimal total = 0m;
            foreach (var item in validItems)
            {
                var product = dbProducts[item.ProductId];
                var lineTotal = product.Price * item.Quantity;
                total += lineTotal;

                order.OrderItems.Add(new OrderItemModel
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    ProductId = product.Id,
                    Name = product.NameProduct,
                    Quantity = item.Quantity,
                    PriceAtPurchase = product.Price,
                    CostAtPurchase = product.CostPrice
                });
            }

            order.TotalAmount = total;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                orderId = order.Id,
                redirectUrl = Url.Action("Receipt", "Orders", new { id = order.Id })
            });
        }
    }
}
