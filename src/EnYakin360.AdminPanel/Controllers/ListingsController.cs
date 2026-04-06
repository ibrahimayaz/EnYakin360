using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.AdminPanel.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class ListingsController : Controller
{
    private readonly IApplicationDbContext _db;

    public ListingsController(IApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(ListingStatus? status, int page = 1)
    {
        var query = _db.Listings.AsNoTracking()
            .Include(l => l.Customer)
            .Include(l => l.Provider)
            .Include(l => l.Category)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(l => l.Status == status.Value);

        var totalCount = await query.CountAsync();
        var listings = await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip((page - 1) * 20)
            .Take(20)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / 20.0);
        ViewBag.Status = status;

        return View(listings);
    }

    [HttpGet]
    public async Task<IActionResult> Get(Guid id)
    {
        var listing = await _db.Listings.AsNoTracking()
            .Include(l => l.Customer)
            .Include(l => l.Provider)
            .Include(l => l.Category)
            .FirstOrDefaultAsync(l => l.Id == id);
        if (listing is null) return Json(new { success = false, message = "İlan bulunamadı." });

        return Json(new { success = true, data = new {
            listing.Id, listing.Title, listing.Description,
            Status = listing.Status.ToString(),
            Type = listing.ListingType.ToString(),
            CustomerName = listing.Customer?.FirstName + " " + listing.Customer?.LastName,
            ProviderName = listing.Provider?.CompanyName,
            CategoryName = listing.Category?.Name,
            Budget = listing.Budget,
            PreferredDate = listing.PreferredDate?.ToString("dd.MM.yyyy"),
            CreatedAt = listing.CreatedAt.ToString("dd.MM.yyyy HH:mm")
        }});
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel([FromBody] CancelListingModel model)
    {
        var listing = await _db.Listings.FindAsync(model.Id);
        if (listing is null) return Json(new { success = false, message = "İlan bulunamadı." });

        listing.Status = ListingStatus.Cancelled;
        listing.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "İlan iptal edildi." });
    }
}

public record CancelListingModel(Guid Id);
