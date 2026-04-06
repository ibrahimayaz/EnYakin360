using EnYakin360.Application.Admin.Commands;
using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Entities;
using EnYakin360.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.AdminPanel.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class ProvidersController : Controller
{
    private readonly IApplicationDbContext _db;
    private readonly ISender _sender;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProvidersController(IApplicationDbContext db, ISender sender, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _sender = sender;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(ProviderStatus? status, int page = 1)
    {
        var query = _db.ServiceProviderProfiles
            .AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.Categories).ThenInclude(c => c.Category)
            .Include(p => p.Subscription).ThenInclude(s => s!.Plan)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        var totalCount = await query.CountAsync();
        var providers = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * 20)
            .Take(20)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / 20.0);
        ViewBag.Status = status;

        return View(providers);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var provider = await _db.ServiceProviderProfiles
            .AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.Categories).ThenInclude(c => c.Category)
            .Include(p => p.Documents).ThenInclude(d => d.DocumentType)
            .Include(p => p.Photos.OrderBy(ph => ph.SortOrder))
            .Include(p => p.ServiceAreas).ThenInclude(a => a.City)
            .Include(p => p.ServiceAreas).ThenInclude(a => a.District)
            .Include(p => p.Subscription).ThenInclude(s => s!.Plan)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (provider is null) return NotFound();
        return View(provider);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve([FromBody] ProviderActionModel model)
    {
        await _sender.Send(new ApproveProviderCommand(model.Id));
        return Json(new { success = true, message = "Sağlayıcı başarıyla onaylandı." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject([FromBody] ProviderRejectModel model)
    {
        var provider = await _db.ServiceProviderProfiles.FindAsync(model.Id);
        if (provider is null) return Json(new { success = false, message = "Sağlayıcı bulunamadı." });

        provider.Status = ProviderStatus.Passive;
        provider.SuspensionReason = model.Reason;
        provider.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Sağlayıcı reddedildi." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Suspend([FromBody] ProviderActionModel model)
    {
        var provider = await _db.ServiceProviderProfiles.FindAsync(model.Id);
        if (provider is null) return Json(new { success = false, message = "Sağlayıcı bulunamadı." });

        provider.Status = ProviderStatus.Suspended;
        provider.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Sağlayıcı askıya alındı." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] ProviderCreateModel model)
    {
        if (string.IsNullOrWhiteSpace(model.CompanyName))
            return Json(new { success = false, message = "Firma adı zorunludur." });

        if (string.IsNullOrWhiteSpace(model.PhoneNumber))
            return Json(new { success = false, message = "Telefon numarası zorunludur." });

        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber);
        if (user is null)
            return Json(new { success = false, message = "Bu telefon numarasına ait kullanıcı bulunamadı." });

        var existingProfile = await _db.ServiceProviderProfiles.AnyAsync(p => p.UserId == user.Id);
        if (existingProfile)
            return Json(new { success = false, message = "Bu kullanıcının zaten bir sağlayıcı profili var." });

        TimeOnly? workStart = null, workEnd = null;
        if (!string.IsNullOrWhiteSpace(model.WorkingHoursStart) && TimeOnly.TryParse(model.WorkingHoursStart, out var ws))
            workStart = ws;
        if (!string.IsNullOrWhiteSpace(model.WorkingHoursEnd) && TimeOnly.TryParse(model.WorkingHoursEnd, out var we))
            workEnd = we;

        var providerType = Enum.TryParse<ProviderType>(model.ProviderType, out var pt) ? pt : ProviderType.Individual;

        var provider = new ServiceProviderProfile
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            CompanyName = model.CompanyName.Trim(),
            Description = model.Description?.Trim(),
            ProviderType = providerType,
            TaxNumber = model.TaxNumber?.Trim(),
            VehiclePlate = model.VehiclePlate?.Trim(),
            VehicleInfo = model.VehicleInfo?.Trim(),
            WorkingHoursStart = workStart,
            WorkingHoursEnd = workEnd,
            Status = ProviderStatus.PendingApproval,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.ServiceProviderProfiles.Add(provider);
        await _db.SaveChangesAsync(default);

        return Json(new { success = true, message = "Sağlayıcı başarıyla oluşturuldu." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update([FromBody] ProviderUpdateModel model)
    {
        if (string.IsNullOrWhiteSpace(model.CompanyName))
            return Json(new { success = false, message = "Firma adı zorunludur." });

        var provider = await _db.ServiceProviderProfiles.FindAsync(model.Id);
        if (provider is null)
            return Json(new { success = false, message = "Sağlayıcı bulunamadı." });

        provider.CompanyName = model.CompanyName.Trim();
        provider.Description = model.Description?.Trim();
        provider.TaxNumber = model.TaxNumber?.Trim();
        provider.VehiclePlate = model.VehiclePlate?.Trim();
        provider.VehicleInfo = model.VehicleInfo?.Trim();

        if (!string.IsNullOrWhiteSpace(model.WorkingHoursStart) && TimeOnly.TryParse(model.WorkingHoursStart, out var ws2))
            provider.WorkingHoursStart = ws2;
        if (!string.IsNullOrWhiteSpace(model.WorkingHoursEnd) && TimeOnly.TryParse(model.WorkingHoursEnd, out var we2))
            provider.WorkingHoursEnd = we2;

        if (Enum.TryParse<ProviderType>(model.ProviderType, out var pt2))
            provider.ProviderType = pt2;

        provider.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(default);

        return Json(new { success = true, message = "Sağlayıcı başarıyla güncellendi." });
    }
}

public record ProviderActionModel(Guid Id);
public record ProviderRejectModel(Guid Id, string Reason);
public record ProviderCreateModel(string CompanyName, string? Description, string? ProviderType, string? TaxNumber, string? VehiclePlate, string? VehicleInfo, string? WorkingHoursStart, string? WorkingHoursEnd, string PhoneNumber);
public record ProviderUpdateModel(Guid Id, string CompanyName, string? Description, string? ProviderType, string? TaxNumber, string? VehiclePlate, string? VehicleInfo, string? WorkingHoursStart, string? WorkingHoursEnd);
