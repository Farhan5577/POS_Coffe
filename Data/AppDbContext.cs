using POSCoffe.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Reflection;
namespace POSCoffe.Data
{
    public class AppDbContext : IdentityDbContext<UserModel, IdentityRole<Guid>, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
        public DbSet<CategoryModel> Categories {get; set;}
        public DbSet<OrderItemModel> OrderItems {get; set;}
        public DbSet<OrderModel> Orders {get; set;}
        public DbSet<ProductModel> Products {get; set;}
        
        protected override void OnModelCreating (ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}