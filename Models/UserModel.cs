using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace POSCoffe.Models
{
    public class UserModel : IdentityUser<Guid>
    {
        [Required]
        [MaxLength(50)]
        public required string Fullname { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public bool IsActive { get; set; }

        public ICollection<OrderModel> Orders { get; set; } = new List<OrderModel>();


    }
    
}