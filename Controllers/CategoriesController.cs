using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSCoffe.Data;
using POSCoffe.DTOs;
using POSCoffe.Models;

namespace POSCoffe.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .Include(c => c.Products)
                .OrderBy(c => c.NameCategory)
                .ToListAsync();

            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CategoryFormDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryFormDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var normalized = model.NameCategory.Trim();
            var exists = await _context.Categories.AnyAsync(c => c.NameCategory == normalized);
            if (exists)
            {
                ModelState.AddModelError(nameof(model.NameCategory), "Nama kategori sudah ada.");
                return View(model);
            }

            var entity = new CategoryModel
            {
                Id = Guid.NewGuid(),
                NameCategory = normalized,
                IsActive = model.IsActive
            };

            _context.Categories.Add(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Kategori \"{entity.NameCategory}\" berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category is null)
            {
                return NotFound();
            }

            return View(new CategoryFormDto
            {
                Id = category.Id,
                NameCategory = category.NameCategory,
                IsActive = category.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, CategoryFormDto model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var category = await _context.Categories.FindAsync(id);
            if (category is null)
            {
                return NotFound();
            }

            var normalized = model.NameCategory.Trim();
            var duplicate = await _context.Categories.AnyAsync(c => c.Id != id && c.NameCategory == normalized);
            if (duplicate)
            {
                ModelState.AddModelError(nameof(model.NameCategory), "Nama kategori sudah digunakan.");
                return View(model);
            }

            category.NameCategory = normalized;
            category.IsActive = model.IsActive;

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Kategori \"{category.NameCategory}\" berhasil diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category is null)
            {
                return NotFound();
            }

            category.IsActive = !category.IsActive;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Status kategori \"{category.NameCategory}\" diubah menjadi {(category.IsActive ? "Aktif" : "Nonaktif")}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
