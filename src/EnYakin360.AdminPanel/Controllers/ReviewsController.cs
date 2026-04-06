using EnYakin360.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.AdminPanel.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class ReviewsController : Controller
{
    private readonly IApplicationDbContext _db;

    public ReviewsController(IApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(int? rating, int page = 1)
    {
        var query = _db.Reviews.AsNoTracking()
            .Include(r => r.ReviewerUser)
            .Include(r => r.TargetUser)
            .Include(r => r.ServiceHistory).ThenInclude(sh => sh.Category)
            .AsQueryable();

        if (rating.HasValue)
            query = query.Where(r => r.Rating == rating.Value);

        var totalCount = await query.CountAsync();
        var reviews = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * 20)
            .Take(20)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / 20.0);
        ViewBag.Rating = rating;

        return View(reviews);
    }

    [HttpGet]
    public async Task<IActionResult> Get(Guid id)
    {
        var review = await _db.Reviews.AsNoTracking()
            .Include(r => r.ReviewerUser)
            .Include(r => r.TargetUser)
            .Include(r => r.ServiceHistory).ThenInclude(sh => sh.Category)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (review is null) return Json(new { success = false, message = "Değerlendirme bulunamadı." });

        return Json(new { success = true, data = new {
            review.Id, review.Rating, review.Comment,
            ReviewerName = review.ReviewerUser?.FirstName + " " + review.ReviewerUser?.LastName,
            TargetName = review.TargetUser?.FirstName + " " + review.TargetUser?.LastName,
            Category = review.ServiceHistory?.Category?.Name,
            CreatedAt = review.CreatedAt.ToString("dd.MM.yyyy HH:mm")
        }});
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete([FromBody] DeleteReviewModel model)
    {
        var review = await _db.Reviews.FindAsync(model.Id);
        if (review is null) return Json(new { success = false, message = "Değerlendirme bulunamadı." });

        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync(default);
        return Json(new { success = true, message = "Değerlendirme silindi." });
    }
}

public record DeleteReviewModel(Guid Id);
