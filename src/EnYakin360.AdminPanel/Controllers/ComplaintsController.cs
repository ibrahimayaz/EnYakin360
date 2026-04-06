using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EnYakin360.AdminPanel.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class ComplaintsController : Controller
{
    private readonly IApplicationDbContext _db;

    public ComplaintsController(IApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(ComplaintStatus? status, int page = 1)
    {
        var query = _db.Complaints.AsNoTracking()
            .Include(c => c.ComplainantUser)
            .Include(c => c.TargetProvider)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(c => c.Status == status.Value);

        var totalCount = await query.CountAsync();
        var complaints = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * 20)
            .Take(20)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / 20.0);
        ViewBag.Status = status;

        return View(complaints);
    }

    [HttpGet]
    public async Task<IActionResult> Get(Guid id)
    {
        var c = await _db.Complaints.AsNoTracking()
            .Include(x => x.ComplainantUser)
            .Include(x => x.TargetProvider)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (c is null) return Json(new { success = false });
        return Json(new { success = true, data = new { c.Id, c.TicketNumber, c.Subject, c.Description, Status = c.Status.ToString(), c.Resolution, ComplainantName = $"{c.ComplainantUser.FirstName} {c.ComplainantUser.LastName}", TargetProviderName = c.TargetProvider.CompanyName, CreatedAt = c.CreatedAt.ToString("dd.MM.yyyy HH:mm"), ResolvedAt = c.ResolvedAt?.ToString("dd.MM.yyyy HH:mm") } });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus([FromBody] UpdateComplaintStatusModel model)
    {
        var complaint = await _db.Complaints.FindAsync(model.Id);
        if (complaint is null) return Json(new { success = false, message = "Şikayet bulunamadı." });

        complaint.Status = Enum.Parse<ComplaintStatus>(model.Status);
        complaint.Resolution = model.Resolution;
        complaint.UpdatedAt = DateTime.UtcNow;

        if (complaint.Status == ComplaintStatus.Resolved || complaint.Status == ComplaintStatus.Dismissed)
        {
            complaint.ResolvedAt = DateTime.UtcNow;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(userId, out var uid))
                complaint.ResolvedByUserId = uid;
        }

        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Şikayet durumu güncellendi." });
    }
}

public record UpdateComplaintStatusModel(Guid Id, string Status, string? Resolution);
