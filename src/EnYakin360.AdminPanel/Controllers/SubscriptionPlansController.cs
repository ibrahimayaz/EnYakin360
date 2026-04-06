using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.AdminPanel.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class SubscriptionPlansController : Controller
{
    private readonly IApplicationDbContext _db;

    public SubscriptionPlansController(IApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var plans = await _db.SubscriptionPlans.AsNoTracking().OrderBy(p => p.SortOrder).ToListAsync();
        return View(plans);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreatePlanModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
            return Json(new { success = false, message = "Plan adı zorunludur." });

        var plan = new SubscriptionPlan
        {
            Name = model.Name, Description = model.Description, MonthlyPrice = model.MonthlyPrice, YearlyPrice = model.YearlyPrice,
            MonthlyListingQuota = model.MonthlyListingQuota, IsPhoneNumberVisible = model.IsPhoneNumberVisible,
            FeaturedListingQuota = model.FeaturedListingQuota, PhotoUploadLimit = model.PhotoUploadLimit,
            HasStatisticsAccess = model.HasStatisticsAccess, HasCallCenterAccess = model.HasCallCenterAccess,
            IsActive = true, SortOrder = model.SortOrder, CreatedAt = DateTime.UtcNow
        };

        _db.SubscriptionPlans.Add(plan);
        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Plan başarıyla oluşturuldu." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromBody] EditPlanModel model)
    {
        var plan = await _db.SubscriptionPlans.FindAsync(model.Id);
        if (plan is null) return Json(new { success = false, message = "Plan bulunamadı." });

        plan.Name = model.Name; plan.Description = model.Description; plan.MonthlyPrice = model.MonthlyPrice;
        plan.YearlyPrice = model.YearlyPrice; plan.MonthlyListingQuota = model.MonthlyListingQuota;
        plan.IsPhoneNumberVisible = model.IsPhoneNumberVisible; plan.FeaturedListingQuota = model.FeaturedListingQuota;
        plan.PhotoUploadLimit = model.PhotoUploadLimit; plan.HasStatisticsAccess = model.HasStatisticsAccess;
        plan.HasCallCenterAccess = model.HasCallCenterAccess; plan.IsActive = model.IsActive;
        plan.SortOrder = model.SortOrder; plan.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Plan başarıyla güncellendi." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete([FromBody] DeletePlanModel model)
    {
        var plan = await _db.SubscriptionPlans.FindAsync(model.Id);
        if (plan is null) return Json(new { success = false, message = "Plan bulunamadı." });

        var hasSubscriptions = await _db.Subscriptions.AnyAsync(s => s.PlanId == model.Id);
        if (hasSubscriptions) return Json(new { success = false, message = "Bu plana ait aktif abonelikler var, silinemez." });

        _db.SubscriptionPlans.Remove(plan);
        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Plan başarıyla silindi." });
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var p = await _db.SubscriptionPlans.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return Json(new { success = false });
        return Json(new { success = true, data = new { p.Id, p.Name, p.Description, p.MonthlyPrice, p.YearlyPrice, p.MonthlyListingQuota, p.IsPhoneNumberVisible, p.FeaturedListingQuota, p.PhotoUploadLimit, p.HasStatisticsAccess, p.HasCallCenterAccess, p.IsActive, p.SortOrder } });
    }
}

public record CreatePlanModel(string Name, string? Description, decimal MonthlyPrice, decimal YearlyPrice, int MonthlyListingQuota, bool IsPhoneNumberVisible, int FeaturedListingQuota, int PhotoUploadLimit, bool HasStatisticsAccess, bool HasCallCenterAccess, int SortOrder);
public record EditPlanModel(int Id, string Name, string? Description, decimal MonthlyPrice, decimal YearlyPrice, int MonthlyListingQuota, bool IsPhoneNumberVisible, int FeaturedListingQuota, int PhotoUploadLimit, bool HasStatisticsAccess, bool HasCallCenterAccess, bool IsActive, int SortOrder);
public record DeletePlanModel(int Id);
