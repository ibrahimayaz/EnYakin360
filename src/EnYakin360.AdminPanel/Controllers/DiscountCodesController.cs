using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Entities;
using EnYakin360.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.AdminPanel.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class DiscountCodesController : Controller
{
    private readonly IApplicationDbContext _db;

    public DiscountCodesController(IApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(int page = 1)
    {
        var query = _db.DiscountCodes.AsNoTracking().AsQueryable();

        var totalCount = await query.CountAsync();
        var codes = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * 20)
            .Take(20)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / 20.0);

        return View(codes);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateDiscountModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Code))
            return Json(new { success = false, message = "Kod zorunludur." });

        var exists = await _db.DiscountCodes.AnyAsync(c => c.Code == model.Code);
        if (exists) return Json(new { success = false, message = "Bu kod zaten mevcut." });

        var code = new DiscountCode
        {
            Id = Guid.NewGuid(),
            Code = model.Code.ToUpperInvariant(),
            DiscountType = Enum.Parse<DiscountType>(model.DiscountType),
            DiscountValue = model.DiscountValue,
            ValidFrom = model.ValidFrom,
            ValidUntil = model.ValidUntil,
            MaxUsageCount = model.MaxUsageCount,
            CurrentUsageCount = 0,
            ApplicablePlanIds = model.ApplicablePlanIds,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.DiscountCodes.Add(code);
        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "İndirim kodu başarıyla oluşturuldu." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromBody] EditDiscountModel model)
    {
        var code = await _db.DiscountCodes.FindAsync(model.Id);
        if (code is null) return Json(new { success = false, message = "İndirim kodu bulunamadı." });

        code.Code = model.Code.ToUpperInvariant();
        code.DiscountType = Enum.Parse<DiscountType>(model.DiscountType);
        code.DiscountValue = model.DiscountValue;
        code.ValidFrom = model.ValidFrom;
        code.ValidUntil = model.ValidUntil;
        code.MaxUsageCount = model.MaxUsageCount;
        code.IsActive = model.IsActive;
        code.ApplicablePlanIds = model.ApplicablePlanIds;
        code.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "İndirim kodu başarıyla güncellendi." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete([FromBody] DeleteDiscountModel model)
    {
        var code = await _db.DiscountCodes.FindAsync(model.Id);
        if (code is null) return Json(new { success = false, message = "İndirim kodu bulunamadı." });

        _db.DiscountCodes.Remove(code);
        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "İndirim kodu başarıyla silindi." });
    }

    [HttpGet]
    public async Task<IActionResult> Get(Guid id)
    {
        var c = await _db.DiscountCodes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (c is null) return Json(new { success = false });
        return Json(new { success = true, data = new { c.Id, c.Code, DiscountType = c.DiscountType.ToString(), c.DiscountValue, ValidFrom = c.ValidFrom.ToString("yyyy-MM-dd"), ValidUntil = c.ValidUntil.ToString("yyyy-MM-dd"), c.MaxUsageCount, c.IsActive, c.ApplicablePlanIds } });
    }
}

public record CreateDiscountModel(string Code, string DiscountType, decimal DiscountValue, DateTime ValidFrom, DateTime ValidUntil, int MaxUsageCount, string? ApplicablePlanIds);
public record EditDiscountModel(Guid Id, string Code, string DiscountType, decimal DiscountValue, DateTime ValidFrom, DateTime ValidUntil, int MaxUsageCount, bool IsActive, string? ApplicablePlanIds);
public record DeleteDiscountModel(Guid Id);
