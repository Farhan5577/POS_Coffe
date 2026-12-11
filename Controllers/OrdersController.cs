using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSCoffe.Data;
using POSCoffe.DTOs;

namespace POSCoffe.Controllers
{
    [Authorize(Roles = "Admin,Cashier")]
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? status, string? q)
        {
            var todayStart = new DateTimeOffset(DateTimeOffset.Now.Date, DateTimeOffset.Now.Offset);

            var todayPaidQuery = _context.Orders
                .AsNoTracking()
                .Where(o => o.CreatedAt >= todayStart && o.Status == "Paid");

            var query = _context.Orders
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status) && status is "Paid" or "Pending" or "Cancel")
            {
                query = query.Where(o => o.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                query = query.Where(o =>
                    (o.CustomerName != null && o.CustomerName.Contains(term)) ||
                    (o.User != null && o.User.Fullname.Contains(term)));
            }

            var orders = await query
                .OrderByDescending(o => o.CreatedAt)
                .Take(50)
                .ToListAsync();

            var viewModel = new OrderIndexDto
            {
                StatusFilter = status,
                SearchQuery = q,
                TodayRevenue = await todayPaidQuery.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m,
                TodayOrderCount = await todayPaidQuery.CountAsync(),
                PendingOrderCount = await _context.Orders.AsNoTracking().CountAsync(o => o.Status == "Pending"),
                Orders = orders
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Receipt(Guid id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order is null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(Guid id, string status)
        {
            if (status is not ("Paid" or "Pending" or "Cancel"))
            {
                return BadRequest();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order is null)
            {
                return NotFound();
            }

            order.Status = status;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Status order #{order.Id.ToString()[..8].ToUpper()} diubah menjadi {status}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
