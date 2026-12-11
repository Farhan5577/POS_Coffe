using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POSCoffe.Models;

namespace POSCoffe.Models
{
    public class CategoryModel
    {
        public Guid Id {get;set;}
        public required string NameCategory{get;set;}
        public bool IsActive{get;set;} = true;
        public ICollection<ProductModel> Products {get; set;} =new List<ProductModel>();

        public class CategoryConfiguration : IEntityTypeConfiguration<CategoryModel>
        {
            public void Configure(EntityTypeBuilder<CategoryModel> builder)
            {
                //builder.HasKey(x => x.Id);
                //builder.Property(x => x.NameCategory).IsRequired().HasMaxLength(20);
                builder.HasMany(p => p.Products).WithOne(c => c.Category).HasForeignKey(c => c.IdCategory).OnDelete(DeleteBehavior.Restrict);
            }
        }
    }
}