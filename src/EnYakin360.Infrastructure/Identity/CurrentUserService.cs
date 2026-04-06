using System.Security.Claims;
using EnYakin360.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Infrastructure.Identity;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IApplicationDbContext _db;
    private Guid? _providerId;
    private bool _providerIdLoaded;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor, IApplicationDbContext db)
    {
        _httpContextAccessor = httpContextAccessor;
        _db = db;
    }

    public Guid? UserId
    {
        get
        {
            var id = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return id is not null ? Guid.Parse(id) : null;
        }
    }

    public string? UserName => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name);
    public string? PhoneNumber => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.MobilePhone);
    public IEnumerable<string> Roles => _httpContextAccessor.HttpContext?.User?.Claims
        .Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value) ?? Enumerable.Empty<string>();
    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
    public string? UserType => _httpContextAccessor.HttpContext?.User?.FindFirstValue("user_type");
    public bool IsAdmin => Roles.Contains("Admin") || Roles.Contains("SuperAdmin");
    public bool IsServiceProvider => Roles.Contains("ServiceProvider");
    public bool IsCustomer => Roles.Contains("Customer");

    public Guid? ProviderId
    {
        get
        {
            if (!_providerIdLoaded && UserId.HasValue)
            {
                _providerId = _db.ServiceProviderProfiles
                    .Where(p => p.UserId == UserId.Value)
                    .Select(p => (Guid?)p.Id)
                    .FirstOrDefault();
                _providerIdLoaded = true;
            }
            return _providerId;
        }
    }
}
