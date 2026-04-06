namespace EnYakin360.Application.Common.Interfaces;

public interface ISmsService
{
    Task<bool> SendOtpAsync(string phoneNumber, string otpCode, CancellationToken ct = default);
    Task<bool> SendNotificationAsync(string phoneNumber, string message, CancellationToken ct = default);
    Task<bool> SendBulkAsync(IEnumerable<string> phoneNumbers, string message, CancellationToken ct = default);
}
