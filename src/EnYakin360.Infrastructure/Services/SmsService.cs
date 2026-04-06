using EnYakin360.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace EnYakin360.Infrastructure.Services;

public class SmsService : ISmsService
{
    private readonly ILogger<SmsService> _logger;

    public SmsService(ILogger<SmsService> logger) => _logger = logger;

    public Task<bool> SendOtpAsync(string phoneNumber, string otpCode, CancellationToken ct)
    {
        // TODO: Integrate with SMS provider (Netgsm, Iletimerkezi, etc.)
        _logger.LogInformation("OTP sent to {Phone}: {Otp}", phoneNumber, otpCode);
        return Task.FromResult(true);
    }

    public Task<bool> SendNotificationAsync(string phoneNumber, string message, CancellationToken ct)
    {
        _logger.LogInformation("SMS notification sent to {Phone}: {Message}", phoneNumber, message);
        return Task.FromResult(true);
    }

    public Task<bool> SendBulkAsync(IEnumerable<string> phoneNumbers, string message, CancellationToken ct)
    {
        _logger.LogInformation("Bulk SMS sent to {Count} numbers: {Message}", phoneNumbers.Count(), message);
        return Task.FromResult(true);
    }
}
