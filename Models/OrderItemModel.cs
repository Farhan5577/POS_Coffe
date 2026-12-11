using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSCoffe.Models
{
    public class OrderItemModel
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        [MaxLength(20)]
        public required string Name { get; set; }
        public required int Quantity { get; set; }
        [Column(TypeName="decimal(18,2)")]
        public required decimal PriceAtPurchase { get; set; }
        [Column(TypeName="decimal(18,2)")]
        public decimal CostAtPurchase { get; set; }
        public OrderModel? Order { get; set; }
        public ProductModel? Product { get; set; }

        public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItemModel>
        {
            public void Configure(EntityTypeBuilder<OrderItemModel> builder)
            {
                builder.HasOne(x => x.Order).WithMany(x => x.OrderItems).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Restrict);
                builder.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            }
        }
    }
}