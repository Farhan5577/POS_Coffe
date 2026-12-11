using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace POSCoffe.Models
{
    public class OrderModel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        [MaxLength(50)]
        public string? CustomerName { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        [Column(TypeName ="decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        [MaxLength(10)]
        public required string Status { get; set; } //pending,paid,cancel

        public List<OrderItemModel> OrderItems { get; set; } = new List<OrderItemModel>();
        public UserModel? User { get; set; } 

        public class OrderConfiguration : IEntityTypeConfiguration<OrderModel>
        {
            public void Configure(EntityTypeBuilder<OrderModel> builder)
            {
                builder.HasOne(x => x.User).WithMany(o => o.Orders).HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
            }
        }
    }
}