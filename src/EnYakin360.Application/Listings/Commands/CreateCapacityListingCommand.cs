using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Entities;
using EnYakin360.Domain.Enums;
using EnYakin360.Domain.Exceptions;
using EnYakin360.SharedKernel.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Application.Listings.Commands;

public record CreateCapacityListingCommand(
    string Title, string Description, int CategoryId,
    int? FromCityId, int? FromDistrictId, int? ToCityId, int? ToDistrictId,
    DateTime? PreferredDate, TimeOnly? PreferredTimeStart, TimeOnly? PreferredTimeEnd) : IRequest<Result<Guid>>;

public class CreateCapacityListingCommandHandler : IRequestHandler<CreateCapacityListingCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IMessagePublisher _publisher;

    public CreateCapacityListingCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser, IMessagePublisher publisher)
    {
        _db = db;
        _currentUser = currentUser;
        _publisher = publisher;
    }

    public async Task<Result<Guid>> Handle(CreateCapacityListingCommand request, CancellationToken ct)
    {
        var provider = await _db.ServiceProviderProfiles
            .Include(p => p.Subscription)
            .FirstOrDefaultAsync(p => p.UserId == _currentUser.UserId, ct)
            ?? throw new NotFoundException("ServiceProviderProfile", _currentUser.UserId!);

        if (provider.Status != ProviderStatus.Active)
            return Result.Failure<Guid>("Hesabınız aktif değil.");

        var listing = new Listing
        {
            Id = Guid.NewGuid(),
            ListingType = ListingType.CapacityAnnouncement,
            RequestType = RequestType.Planned,
            Title = request.Title,
            Description = request.Description,
            CategoryId = request.CategoryId,
            Status = ListingStatus.Active,
            ProviderId = provider.Id,
            FromCityId = request.FromCityId,
            FromDistrictId = request.FromDistrictId,
            ToCityId = request.ToCityId,
            ToDistrictId = request.ToDistrictId,
            PreferredDate = request.PreferredDate,
            PreferredTimeStart = request.PreferredTimeStart,
            PreferredTimeEnd = request.PreferredTimeEnd,
            CreatedAt = DateTime.UtcNow
        };

        _db.Listings.Add(listing);
        await _db.SaveChangesAsync(ct);

        await _publisher.PublishAsync("enyakin360.listings", "listing.created.capacity",
            new { ListingId = listing.Id, CategoryId = listing.CategoryId }, ct);

        return Result.Success(listing.Id);
    }
}
