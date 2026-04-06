using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.AdminPanel.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class DocumentTypesController : Controller
{
    private readonly IApplicationDbContext _db;

    public DocumentTypesController(IApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var types = await _db.DocumentTypes.AsNoTracking().OrderBy(d => d.SortOrder).ToListAsync();
        return View(types);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateDocTypeModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
            return Json(new { success = false, message = "Belge türü adı zorunludur." });

        var docType = new DocumentType
        {
            Name = model.Name,
            Description = model.Description,
            IsRequired = model.IsRequired,
            IsActive = true,
            SortOrder = model.SortOrder,
            CreatedAt = DateTime.UtcNow
        };

        _db.DocumentTypes.Add(docType);
        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Belge türü başarıyla oluşturuldu." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromBody] EditDocTypeModel model)
    {
        var docType = await _db.DocumentTypes.FindAsync(model.Id);
        if (docType is null) return Json(new { success = false, message = "Belge türü bulunamadı." });

        docType.Name = model.Name;
        docType.Description = model.Description;
        docType.IsRequired = model.IsRequired;
        docType.IsActive = model.IsActive;
        docType.SortOrder = model.SortOrder;
        docType.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Belge türü başarıyla güncellendi." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete([FromBody] DeleteDocTypeModel model)
    {
        var docType = await _db.DocumentTypes.FindAsync(model.Id);
        if (docType is null) return Json(new { success = false, message = "Belge türü bulunamadı." });

        _db.DocumentTypes.Remove(docType);
        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Belge türü başarıyla silindi." });
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var d = await _db.DocumentTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (d is null) return Json(new { success = false });
        return Json(new { success = true, data = new { d.Id, d.Name, d.Description, d.IsRequired, d.IsActive, d.SortOrder } });
    }
}

public record CreateDocTypeModel(string Name, string? Description, bool IsRequired, int SortOrder);
public record EditDocTypeModel(int Id, string Name, string? Description, bool IsRequired, bool IsActive, int SortOrder);
public record DeleteDocTypeModel(int Id);
