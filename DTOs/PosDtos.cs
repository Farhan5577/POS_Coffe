using POSCoffe.Models;

namespace POSCoffe.DTOs
{
    public class HomeOverviewDto
    {
        public bool IsAuthenticated { get; set; }
        public string? UserFullname { get; set; }
        public int ActiveProductCount { get; set; }
        public int ActiveCategoryCount { get; set; }
        public int TodayOrderCount { get; set; }
        public decimal TodayRevenue { get; set; }
        public List<CategoryModel> Categories { get; set; } = [];
        public List<ProductModel> FeaturedProducts { get; set; } = [];
    }

    public class PosIndexDto
    {
        public Guid? ActiveCategoryId { get; set; }
        public string? SearchQuery { get; set; }
        public List<CategoryModel> Categories { get; set; } = [];
        public List<ProductModel> Products { get; set; } = [];
    }

    public class CheckoutRequestDto
    {
        public string CustomerName { get; set; } = string.Empty;
        public string Status { get; set; } = "Paid";
        public List<CheckoutItemDto> Items { get; set; } = [];
    }

    public class CheckoutItemDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
