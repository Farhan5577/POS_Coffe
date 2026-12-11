using POSCoffe.Models;

namespace POSCoffe.DTOs
{
    public class OrderIndexDto
    {
        public string? StatusFilter { get; set; }
        public string? SearchQuery { get; set; }
        public decimal TodayRevenue { get; set; }
        public int TodayOrderCount { get; set; }
        public int PendingOrderCount { get; set; }
        public List<OrderModel> Orders { get; set; } = [];
    }
}
