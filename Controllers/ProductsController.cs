using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using POSCoffe.Data;
using POSCoffe.DTOs;
using POSCoffe.Models;

namespace POSCoffe.Controllers
{
    [Authorize(Roles = "Admin,Cashier")]
    public class ProductsController : Controller
    {
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> Index(Guid? categoryId)
        {
            ViewBag.Categories = await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.NameCategory)
                .ToListAsync();
            ViewBag.ActiveCategoryId = categoryId;

            var query = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.IdCategory == categoryId.Value);
            }

            var products = await query
                .OrderBy(p => p.Category!.NameCategory)
                .ThenBy(p => p.NameProduct)
                .ToListAsync();

            return View(products);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var model = new ProductFormDto
            {
                Categories = await GetCategoryOptionsAsync()
            };
            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductFormDto model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategoryOptionsAsync();
                return View(model);
            }

            var photoPath = await ResolvePhotoPathAsync(model.ImageFile, model.Photo);
            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategoryOptionsAsync();
                return View(model);
            }

            var product = new ProductModel
            {
                Id = Guid.NewGuid(),
                IdCategory = model.IdCategory,
                NameProduct = model.NameProduct.Trim(),
                Price = model.Price,
                CostPrice = model.CostPrice,
                Description = model.Description?.Trim(),
                IsActive = model.IsActive,
                Photo = photoPath,
                CreatedAt = DateTimeOffset.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Menu \"{product.NameProduct}\" berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product is null)
            {
                return NotFound();
            }

            var model = new ProductFormDto
            {
                Id = product.Id,
                IdCategory = product.IdCategory,
                NameProduct = product.NameProduct,
                Price = product.Price,
                CostPrice = product.CostPrice,
                Description = product.Description,
                IsActive = product.IsActive,
                Photo = product.Photo,
                Categories = await GetCategoryOptionsAsync()
            };

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ProductFormDto model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategoryOptionsAsync();
                return View(model);
            }

            var product = await _context.Products.FindAsync(id);
            if (product is null)
            {
                return NotFound();
            }

            var photoPath = await ResolvePhotoPathAsync(model.ImageFile, model.Photo);
            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategoryOptionsAsync();
                return View(model);
            }

            product.IdCategory = model.IdCategory;
            product.NameProduct = model.NameProduct.Trim();
            product.Price = model.Price;
            product.CostPrice = model.CostPrice;
            product.Description = model.Description?.Trim();
            product.IsActive = model.IsActive;
            product.Photo = photoPath;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Menu \"{product.NameProduct}\" berhasil diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(Guid id, string? returnUrl = null)
        {
            var product = await _context.Products.FindAsync(id);
            if (product is null)
            {
                return NotFound();
            }

            product.IsActive = !product.IsActive;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Menu \"{product.NameProduct}\" sekarang {(product.IsActive ? "Tersedia" : "Habis")}.";

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> GetCategoryOptionsAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.NameCategory)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.IsActive ? c.NameCategory : $"{c.NameCategory} (Nonaktif)"
                })
                .ToListAsync();
        }

        private async Task<string?> ResolvePhotoPathAsync(IFormFile? imageFile, string? photoUrl)
        {
            if (imageFile is null || imageFile.Length == 0)
            {
                return string.IsNullOrWhiteSpace(photoUrl) ? null : photoUrl.Trim();
            }

            if (imageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError(nameof(ProductFormDto.ImageFile), "Ukuran foto maksimal 2 MB.");
                return photoUrl;
            }

            var extension = Path.GetExtension(imageFile.FileName);
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(nameof(ProductFormDto.ImageFile), "Format foto harus .jpg, .jpeg, .png, atau .webp.");
                return photoUrl;
            }

            var uploadFolder = Path.Combine(_environment.WebRootPath, "uploads", "products");
            Directory.CreateDirectory(uploadFolder);

            var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
            var fullPath = Path.Combine(uploadFolder, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return $"/uploads/products/{fileName}";
        }
    }
}
