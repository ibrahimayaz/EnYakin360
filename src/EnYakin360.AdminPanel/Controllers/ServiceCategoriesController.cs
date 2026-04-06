using EnYakin360.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.AdminPanel.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class ServiceCategoriesController : Controller
{
    private readonly IApplicationDbContext _db;

    public ServiceCategoriesController(IApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.ServiceCategories.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.Name.Contains(search) || (c.Slug != null && c.Slug.Contains(search)));

        var categories = await query.OrderBy(c => c.SortOrder).ToListAsync();
        ViewBag.Search = search;
        return View(categories);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateCategoryModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
            return Json(new { success = false, message = "Kategori adı zorunludur." });

        var category = new Domain.Entities.ServiceCategory
        {
            Name = model.Name,
            Slug = model.Slug ?? model.Name.ToLower().Replace(" ", "-"),
            IconUrl = model.IconUrl,
            Description = model.Description,
            IsEmergency = model.IsEmergency,
            IsActive = true,
            SortOrder = model.SortOrder,
            CreatedAt = DateTime.UtcNow
        };

        _db.ServiceCategories.Add(category);
        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Kategori başarıyla oluşturuldu." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromBody] EditCategoryModel model)
    {
        var category = await _db.ServiceCategories.FindAsync(model.Id);
        if (category is null)
            return Json(new { success = false, message = "Kategori bulunamadı." });

        category.Name = model.Name;
        category.Slug = model.Slug ?? model.Name.ToLower().Replace(" ", "-");
        category.IconUrl = model.IconUrl;
        category.Description = model.Description;
        category.IsEmergency = model.IsEmergency;
        category.IsActive = model.IsActive;
        category.SortOrder = model.SortOrder;
        category.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Kategori başarıyla güncellendi." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete([FromBody] DeleteModel model)
    {
        var category = await _db.ServiceCategories.FindAsync(model.Id);
        if (category is null)
            return Json(new { success = false, message = "Kategori bulunamadı." });

        _db.ServiceCategories.Remove(category);
        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Kategori başarıyla silindi." });
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var c = await _db.ServiceCategories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (c is null) return Json(new { success = false });
        return Json(new { success = true, data = new { c.Id, c.Name, c.Slug, c.IconUrl, c.Description, c.IsEmergency, c.IsActive, c.SortOrder } });
    }
}

public record CreateCategoryModel(string Name, string? Slug, string? IconUrl, string? Description, bool IsEmergency, int SortOrder);
public record EditCategoryModel(int Id, string Name, string? Slug, string? IconUrl, string? Description, bool IsEmergency, bool IsActive, int SortOrder);
public record DeleteModel(int Id);
