using System.ComponentModel.DataAnnotations;

namespace POSCoffe.DTOs
{
    public class CategoryFormDto
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Nama kategori wajib diisi.")]
        [MaxLength(40, ErrorMessage = "Nama kategori maksimal 40 karakter.")]
        [Display(Name = "Nama Kategori")]
        public string NameCategory { get; set; } = string.Empty;

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
