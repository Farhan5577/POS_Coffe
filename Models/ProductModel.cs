using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace POSCoffe.Models
{
    public class ProductModel
    {
        public Guid Id {get; set;}
        public Guid IdCategory {get;set;}
        [MaxLength(20)]
        public required string NameProduct {get;set;}
        [Column(TypeName = "decimal(18,2)")]
        public required decimal Price {get;set;}
        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPrice {get;set;}
        [MaxLength(50)]
        public string? Description {get;set;}
        public DateTimeOffset CreatedAt {get;set;} = DateTimeOffset.UtcNow;
        public bool IsActive {get;set;} = true;
        public string? Photo {get;set;}
        
        public CategoryModel? Category {get;set;}


    }
}