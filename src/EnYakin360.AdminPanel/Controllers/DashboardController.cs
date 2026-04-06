using EnYakin360.Application.Admin.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EnYakin360.AdminPanel.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class DashboardController : Controller
{
    private readonly ISender _sender;

    public DashboardController(ISender sender) => _sender = sender;

    public async Task<IActionResult> Index()
    {
        var dashboard = await _sender.Send(new GetDashboardQuery());
        return View(dashboard);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
