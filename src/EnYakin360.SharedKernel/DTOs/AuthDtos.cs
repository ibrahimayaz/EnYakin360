namespace EnYakin360.SharedKernel.DTOs;

public record RegisterRequest(string FirstName, string LastName, string PhoneNumber, string Password, string? Email);
public record LoginRequest(string PhoneNumber, string Password);
public record VerifyOtpRequest(string PhoneNumber, string OtpCode);
public record ResendOtpRequest(string PhoneNumber);
public record GoogleLoginRequest(string IdToken);
public record RefreshTokenRequest(string RefreshToken);
public record AuthResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt, UserDto User);
public record UserDto(Guid Id, string FirstName, string LastName, string PhoneNumber, string? Email, string UserType, IEnumerable<string> Roles);
