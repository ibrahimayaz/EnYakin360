using Microsoft.AspNetCore.Identity;
using EnYakin360.Domain.Enums;

namespace EnYakin360.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public UserType UserType { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public string? GoogleId { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
    public string? DeviceToken { get; set; }
    public string? Platform { get; set; }

    // Navigation properties
    public CustomerProfile? CustomerProfile { get; set; }
    public ServiceProviderProfile? ProviderProfile { get; set; }
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}

public class ApplicationRole : IdentityRole<Guid>
{
    public ApplicationRole() { }
    public ApplicationRole(string roleName) : base(roleName) { }
}
