using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Entities;
using EnYakin360.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.AdminPanel.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersController(UserManager<ApplicationUser> userManager) => _userManager = userManager;

    public async Task<IActionResult> Index(UserType? type, int page = 1)
    {
        var query = _userManager.Users.AsNoTracking().AsQueryable();

        if (type.HasValue)
            query = query.Where(u => u.UserType == type.Value);

        var totalCount = await query.CountAsync();
        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * 20)
            .Take(20)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / 20.0);
        ViewBag.Type = type;

        return View(users);
    }

    [HttpGet]
    public async Task<IActionResult> Get(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return Json(new { success = false, message = "Kullanıcı bulunamadı." });

        return Json(new { success = true, data = new {
            user.Id, user.FirstName, user.LastName, user.Email, user.PhoneNumber,
            UserType = user.UserType.ToString(), user.IsActive, user.EmailConfirmed,
            user.PhoneNumberConfirmed, CreatedAt = user.CreatedAt.ToString("dd.MM.yyyy HH:mm")
        }});
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive([FromBody] ToggleUserModel model)
    {
        var user = await _userManager.FindByIdAsync(model.Id.ToString());
        if (user is null) return Json(new { success = false, message = "Kullanıcı bulunamadı." });

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);
        var status = user.IsActive ? "aktif" : "pasif";
        return Json(new { success = true, message = $"Kullanıcı {status} yapıldı." });
    }
}

public record ToggleUserModel(Guid Id);
