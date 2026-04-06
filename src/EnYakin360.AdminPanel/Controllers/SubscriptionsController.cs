using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.AdminPanel.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class SubscriptionsController : Controller
{
    private readonly IApplicationDbContext _db;

    public SubscriptionsController(IApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(SubscriptionStatus? status, int page = 1)
    {
        var query = _db.Subscriptions.AsNoTracking()
            .Include(s => s.Provider).ThenInclude(p => p.User)
            .Include(s => s.Plan)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(s => s.Status == status.Value);

        var totalCount = await query.CountAsync();
        var subscriptions = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((page - 1) * 20)
            .Take(20)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / 20.0);
        ViewBag.Status = status;

        return View(subscriptions);
    }

    [HttpGet]
    public async Task<IActionResult> Get(Guid id)
    {
        var sub = await _db.Subscriptions.AsNoTracking()
            .Include(s => s.Provider).ThenInclude(p => p.User)
            .Include(s => s.Plan)
            .FirstOrDefaultAsync(s => s.Id == id);
        if (sub is null) return Json(new { success = false, message = "Abonelik bulunamadı." });

        return Json(new { success = true, data = new {
            sub.Id,
            ProviderName = sub.Provider?.User?.FirstName + " " + sub.Provider?.User?.LastName,
            CompanyName = sub.Provider?.CompanyName,
            PlanName = sub.Plan?.Name,
            Status = sub.Status.ToString(),
            StartDate = sub.StartDate.ToString("dd.MM.yyyy"),
            EndDate = sub.EndDate.ToString("dd.MM.yyyy"),
            sub.BillingPeriod,
            sub.PaidAmount,
            CreatedAt = sub.CreatedAt.ToString("dd.MM.yyyy HH:mm")
        }});
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel([FromBody] CancelSubscriptionModel model)
    {
        var sub = await _db.Subscriptions.FindAsync(model.Id);
        if (sub is null) return Json(new { success = false, message = "Abonelik bulunamadı." });

        sub.Status = SubscriptionStatus.Cancelled;
        sub.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Abonelik iptal edildi." });
    }
}

public record CancelSubscriptionModel(Guid Id);
