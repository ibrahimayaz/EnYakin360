using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Exceptions;
using EnYakin360.SharedKernel.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Application.ServiceProviders.Commands;

public record UpdateLocationCommand(double Latitude, double Longitude) : IRequest<Result>;

public class UpdateLocationCommandHandler : IRequestHandler<UpdateLocationCommand, Result>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IGeoLocationService _geoService;

    public UpdateLocationCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser, IGeoLocationService geoService)
    {
        _db = db;
        _currentUser = currentUser;
        _geoService = geoService;
    }

    public async Task<Result> Handle(UpdateLocationCommand request, CancellationToken ct)
    {
        var provider = await _db.ServiceProviderProfiles
            .Include(p => p.Categories)
            .FirstOrDefaultAsync(p => p.UserId == _currentUser.UserId, ct)
            ?? throw new NotFoundException("ServiceProviderProfile", _currentUser.UserId!);

        provider.CurrentLatitude = request.Latitude;
        provider.CurrentLongitude = request.Longitude;
        provider.LocationUpdatedAt = DateTime.UtcNow;
        provider.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        if (provider.IsAvailable)
        {
            foreach (var category in provider.Categories)
            {
                await _geoService.AddLocationAsync(
                    $"geo:providers:{category.CategoryId}",
                    provider.Id.ToString(), request.Latitude, request.Longitude, ct);
            }
            await _geoService.AddLocationAsync("geo:providers:all", provider.Id.ToString(), request.Latitude, request.Longitude, ct);
        }

        return Result.Success();
    }
}
