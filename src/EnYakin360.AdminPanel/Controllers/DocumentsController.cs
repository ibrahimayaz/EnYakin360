using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EnYakin360.AdminPanel.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class DocumentsController : Controller
{
    private readonly IApplicationDbContext _db;

    public DocumentsController(IApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(DocumentStatus? status, int page = 1)
    {
        var query = _db.ServiceProviderDocuments.AsNoTracking()
            .Include(d => d.Provider).ThenInclude(p => p.User)
            .Include(d => d.DocumentType)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(d => d.Status == status.Value);

        var totalCount = await query.CountAsync();
        var documents = await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((page - 1) * 20)
            .Take(20)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / 20.0);
        ViewBag.Status = status;

        return View(documents);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve([FromBody] ApproveDocModel model)
    {
        var doc = await _db.ServiceProviderDocuments.FindAsync(model.Id);
        if (doc is null) return Json(new { success = false, message = "Belge bulunamadı." });

        doc.Status = DocumentStatus.Approved;
        doc.ReviewedAt = DateTime.UtcNow;
        doc.RejectionReason = null;
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(userId, out var uid)) doc.ReviewedByUserId = uid;
        doc.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Belge onaylandı." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject([FromBody] RejectDocModel model)
    {
        var doc = await _db.ServiceProviderDocuments.FindAsync(model.Id);
        if (doc is null) return Json(new { success = false, message = "Belge bulunamadı." });

        doc.Status = DocumentStatus.Rejected;
        doc.RejectionReason = model.Reason;
        doc.ReviewedAt = DateTime.UtcNow;
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(userId, out var uid)) doc.ReviewedByUserId = uid;
        doc.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Belge reddedildi." });
    }
}

public record ApproveDocModel(Guid Id);
public record RejectDocModel(Guid Id, string Reason);
