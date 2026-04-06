using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.AdminPanel.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class CallCenterController : Controller
{
    private readonly IApplicationDbContext _db;

    public CallCenterController(IApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(DispatchStatus? status, int page = 1)
    {
        var query = _db.CallCenterDispatches.AsNoTracking()
            .Include(d => d.OperatorUser)
            .Include(d => d.Category)
            .Include(d => d.City)
            .Include(d => d.District)
            .Include(d => d.AssignedProvider)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(d => d.Status == status.Value);

        var totalCount = await query.CountAsync();
        var dispatches = await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((page - 1) * 20)
            .Take(20)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / 20.0);
        ViewBag.Status = status;

        return View(dispatches);
    }

    [HttpGet]
    public async Task<IActionResult> Get(Guid id)
    {
        var dispatch = await _db.CallCenterDispatches.AsNoTracking()
            .Include(d => d.OperatorUser)
            .Include(d => d.Category)
            .Include(d => d.City)
            .Include(d => d.District)
            .Include(d => d.AssignedProvider)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (dispatch is null) return Json(new { success = false, message = "Kayıt bulunamadı." });

        return Json(new { success = true, data = new {
            dispatch.Id,
            CallerPhone = dispatch.CustomerPhoneNumber,
            CallerName = dispatch.CustomerName,
            Description = dispatch.Notes,
            Status = dispatch.Status.ToString(),
            Category = dispatch.Category?.Name,
            City = dispatch.City?.Name,
            District = dispatch.District?.Name,
            Operator = dispatch.OperatorUser?.FirstName + " " + dispatch.OperatorUser?.LastName,
            AssignedProvider = dispatch.AssignedProvider?.CompanyName,
            CreatedAt = dispatch.CreatedAt.ToString("dd.MM.yyyy HH:mm")
        }});
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus([FromBody] UpdateDispatchModel model)
    {
        var dispatch = await _db.CallCenterDispatches.FindAsync(model.Id);
        if (dispatch is null) return Json(new { success = false, message = "Kayıt bulunamadı." });

        if (!Enum.TryParse<DispatchStatus>(model.Status, out var newStatus))
            return Json(new { success = false, message = "Geçersiz durum." });

        dispatch.Status = newStatus;
        dispatch.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Durum güncellendi." });
    }
}

public record UpdateDispatchModel(Guid Id, string Status);
