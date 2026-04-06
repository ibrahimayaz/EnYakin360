namespace EnYakin360.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? PhoneNumber { get; }
    IEnumerable<string> Roles { get; }
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
    bool IsServiceProvider { get; }
    bool IsCustomer { get; }
    Guid? ProviderId { get; }
}
