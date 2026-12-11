using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace POSCoffe.DTOs
{
    public class ProductFormDto
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Kategori wajib dipilih.")]
        [Display(Name = "Kategori")]
        public Guid IdCategory { get; set; }

        [Required(ErrorMessage = "Nama menu wajib diisi.")]
        [MaxLength(20, ErrorMessage = "Nama menu maksimal 20 karakter.")]
        [Display(Name = "Nama Menu")]
        public string NameProduct { get; set; } = string.Empty;

        [Required(ErrorMessage = "Harga jual wajib diisi.")]
        [Range(1000, 10000000, ErrorMessage = "Harga jual minimal Rp 1.000.")]
        [Display(Name = "Harga Jual (Rp)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Harga modal (HPP) wajib diisi.")]
        [Range(0, 10000000, ErrorMessage = "Harga modal tidak boleh negatif.")]
        [Display(Name = "Harga Modal / HPP (Rp)")]
        public decimal CostPrice { get; set; }

        [MaxLength(50, ErrorMessage = "Deskripsi maksimal 50 karakter.")]
        [Display(Name = "Deskripsi Singkat")]
        public string? Description { get; set; }

        [Display(Name = "Aktif di Menu")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "URL Foto (Opsional)")]
        public string? Photo { get; set; }

        [Display(Name = "Upload Foto")]
        public IFormFile? ImageFile { get; set; }

        public List<SelectListItem> Categories { get; set; } = [];
    }
}
