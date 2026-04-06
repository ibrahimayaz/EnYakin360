using EnYakin360.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.AdminPanel.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class InvoicesController : Controller
{
    private readonly IApplicationDbContext _db;

    public InvoicesController(IApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(int page = 1)
    {
        var query = _db.Invoices.AsNoTracking()
            .Include(i => i.Subscription).ThenInclude(s => s.Provider).ThenInclude(p => p.User)
            .Include(i => i.Subscription).ThenInclude(s => s.Plan)
            .AsQueryable();

        var totalCount = await query.CountAsync();
        var invoices = await query
            .OrderByDescending(i => i.IssuedAt)
            .Skip((page - 1) * 20)
            .Take(20)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / 20.0);

        return View(invoices);
    }

    [HttpGet]
    public async Task<IActionResult> Get(Guid id)
    {
        var invoice = await _db.Invoices.AsNoTracking()
            .Include(i => i.Subscription).ThenInclude(s => s.Provider).ThenInclude(p => p.User)
            .Include(i => i.Subscription).ThenInclude(s => s.Plan)
            .FirstOrDefaultAsync(i => i.Id == id);
        if (invoice is null) return Json(new { success = false, message = "Fatura bulunamadı." });

        return Json(new { success = true, data = new {
            invoice.Id, invoice.InvoiceNumber,
            ProviderName = invoice.Subscription?.Provider?.User?.FirstName + " " + invoice.Subscription?.Provider?.User?.LastName,
            CompanyName = invoice.Subscription?.Provider?.CompanyName,
            PlanName = invoice.Subscription?.Plan?.Name,
            invoice.Amount, invoice.TaxAmount, invoice.TotalAmount,
            invoice.Description,
            IssuedAt = invoice.IssuedAt.ToString("dd.MM.yyyy"),
            PdfUrl = invoice.PdfUrl
        }});
    }
}
