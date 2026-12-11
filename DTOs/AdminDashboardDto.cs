namespace POSCoffe.DTOs
{
    public class AdminDashboardDto
    {
        public int Days { get; set; } = 7;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Laba Rugi (Profit & Loss) Metrics for Paid orders in selected period
        public decimal TotalRevenue { get; set; }
        public decimal TotalCost { get; set; }
        public decimal GrossProfit => TotalRevenue - TotalCost;
        public decimal ProfitMarginPercent => TotalRevenue > 0 ? Math.Round((GrossProfit / TotalRevenue) * 100m, 1) : 0m;

        public int PaidOrderCount { get; set; }
        public int PendingOrderCount { get; set; }
        public decimal PendingAmount { get; set; }
        public int CancelledOrderCount { get; set; }
        public decimal AverageOrderValue => PaidOrderCount > 0 ? Math.Round(TotalRevenue / PaidOrderCount, 0) : 0m;

        public List<DailySalesPointDto> DailySales { get; set; } = [];
        public List<ProductProfitDto> ProductProfits { get; set; } = [];
    }

    public class DailySalesPointDto
    {
        public string DateLabel { get; set; } = string.Empty;
        public string IsoDate { get; set; } = string.Empty;
        public int OrderCount { get; set; }
        public decimal Revenue { get; set; }
        public decimal Cost { get; set; }
        public decimal Profit => Revenue - Cost;
    }

    public class ProductProfitDto
    {
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
        public decimal Cost { get; set; }
        public decimal Profit => Revenue - Cost;
        public decimal MarginPercent => Revenue > 0 ? Math.Round((Profit / Revenue) * 100m, 1) : 0m;
    }
}
