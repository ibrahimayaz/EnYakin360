using System.Security.Claims;
using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Entities;
using EnYakin360.Domain.Enums;
using EnYakin360.Domain.Exceptions;
using EnYakin360.SharedKernel.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtService _jwtService;
    private readonly ICacheService _cacheService;
    private readonly ISmsService _smsService;
    private readonly IApplicationDbContext _db;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        JwtService jwtService,
        ICacheService cacheService,
        ISmsService smsService,
        IApplicationDbContext db)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _cacheService = cacheService;
        _smsService = smsService;
        _db = db;
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        var existingUser = await _userManager.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber, ct);

        if (existingUser != null)
            return Result.Failure<AuthResponse>("Bu telefon numarası zaten kayıtlı.");

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            UserName = request.PhoneNumber,
            PhoneNumber = request.PhoneNumber,
            Email = request.Email,
            UserType = UserType.Customer,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return Result.Failure<AuthResponse>(string.Join(", ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, "Customer");

        // Create customer profile
        var profile = new CustomerProfile
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            CreatedAt = DateTime.UtcNow
        };
        _db.CustomerProfiles.Add(profile);
        await _db.SaveChangesAsync(ct);

        // Generate OTP
        var otp = GenerateOtp();
        await _cacheService.SetAsync($"otp:{request.PhoneNumber}", otp, TimeSpan.FromMinutes(5), ct);
        await _smsService.SendOtpAsync(request.PhoneNumber, otp, ct);

        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _jwtService.GenerateAccessToken(user, roles);
        var refreshToken = _jwtService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(30);
        await _userManager.UpdateAsync(user);

        return Result.Success(new AuthResponse(
            accessToken, refreshToken, DateTime.UtcNow.AddMinutes(60),
            new UserDto(user.Id, user.FirstName, user.LastName, user.PhoneNumber!, user.Email,
                user.UserType.ToString(), roles)));
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber, ct);

        if (user is null || !user.IsActive)
            return Result.Failure<AuthResponse>("Geçersiz kimlik bilgileri.");

        var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordValid)
            return Result.Failure<AuthResponse>("Geçersiz kimlik bilgileri.");

        if (!user.PhoneNumberConfirmed)
            return Result.Failure<AuthResponse>("Telefon numaranız henüz doğrulanmamış.");

        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _jwtService.GenerateAccessToken(user, roles);
        var refreshToken = _jwtService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(30);
        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        return Result.Success(new AuthResponse(
            accessToken, refreshToken, DateTime.UtcNow.AddMinutes(60),
            new UserDto(user.Id, user.FirstName, user.LastName, user.PhoneNumber!, user.Email,
                user.UserType.ToString(), roles)));
    }

    public async Task<Result<AuthResponse>> GoogleLoginAsync(GoogleLoginRequest request, CancellationToken ct)
    {
        // This would be implemented with Google authentication validation
        // For now, return a placeholder
        return Result.Failure<AuthResponse>("Google login henüz yapılandırılmadı.");
    }

    public async Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken, ct);

        if (user is null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            return Result.Failure<AuthResponse>("Geçersiz veya süresi dolmuş refresh token.");

        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _jwtService.GenerateAccessToken(user, roles);
        var refreshToken = _jwtService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(30);
        await _userManager.UpdateAsync(user);

        return Result.Success(new AuthResponse(
            accessToken, refreshToken, DateTime.UtcNow.AddMinutes(60),
            new UserDto(user.Id, user.FirstName, user.LastName, user.PhoneNumber!, user.Email,
                user.UserType.ToString(), roles)));
    }

    public async Task<Result> VerifyOtpAsync(VerifyOtpRequest request, CancellationToken ct)
    {
        var cachedOtp = await _cacheService.GetAsync<string>($"otp:{request.PhoneNumber}", ct);
        if (cachedOtp is null || cachedOtp != request.OtpCode)
            return Result.Failure("Geçersiz veya süresi dolmuş OTP kodu.");

        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber, ct);

        if (user is null)
            return Result.Failure("Kullanıcı bulunamadı.");

        user.PhoneNumberConfirmed = true;
        await _userManager.UpdateAsync(user);
        await _cacheService.RemoveAsync($"otp:{request.PhoneNumber}", ct);

        return Result.Success();
    }

    public async Task<Result> ResendOtpAsync(ResendOtpRequest request, CancellationToken ct)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber, ct);

        if (user is null)
            return Result.Failure("Kullanıcı bulunamadı.");

        var otp = GenerateOtp();
        await _cacheService.SetAsync($"otp:{request.PhoneNumber}", otp, TimeSpan.FromMinutes(5), ct);
        await _smsService.SendOtpAsync(request.PhoneNumber, otp, ct);

        return Result.Success();
    }

    public async Task LogoutAsync(Guid userId, CancellationToken ct)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is not null)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;
            await _userManager.UpdateAsync(user);
        }
    }

    public async Task<UserDto?> GetCurrentUserAsync(Guid userId, CancellationToken ct)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null) return null;

        var roles = await _userManager.GetRolesAsync(user);
        return new UserDto(user.Id, user.FirstName, user.LastName, user.PhoneNumber!, user.Email,
            user.UserType.ToString(), roles);
    }

    private static string GenerateOtp()
    {
        using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
        var bytes = new byte[4];
        rng.GetBytes(bytes);
        var code = BitConverter.ToUInt32(bytes, 0) % 900000 + 100000;
        return code.ToString();
    }
}
