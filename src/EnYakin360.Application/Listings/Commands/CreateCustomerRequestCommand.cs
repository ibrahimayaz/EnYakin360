using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Entities;
using EnYakin360.Domain.Enums;
using EnYakin360.SharedKernel.DTOs;
using MediatR;

namespace EnYakin360.Application.Listings.Commands;

public record CreateCustomerListingCommand(
    string Title, string Description, int CategoryId, string RequestType,
    int? FromCityId, int? FromDistrictId, double? FromLatitude, double? FromLongitude,
    int? ToCityId, int? ToDistrictId, double? ToLatitude, double? ToLongitude,
    DateTime? PreferredDate, TimeOnly? PreferredTimeStart, TimeOnly? PreferredTimeEnd,
    decimal? Budget, DateTime? BidDeadline) : IRequest<Result<Guid>>;

public class CreateCustomerListingCommandHandler : IRequestHandler<CreateCustomerListingCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IMessagePublisher _publisher;

    public CreateCustomerListingCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser, IMessagePublisher publisher)
    {
        _db = db;
        _currentUser = currentUser;
        _publisher = publisher;
    }

    public async Task<Result<Guid>> Handle(CreateCustomerListingCommand request, CancellationToken ct)
    {
        var listing = new Listing
        {
            Id = Guid.NewGuid(),
            ListingType = ListingType.CustomerRequest,
            RequestType = Enum.Parse<RequestType>(request.RequestType),
            Title = request.Title,
            Description = request.Description,
            CategoryId = request.CategoryId,
            Status = ListingStatus.Active,
            CustomerId = _currentUser.UserId,
            BidDeadline = request.BidDeadline,
            Budget = request.Budget,
            FromCityId = request.FromCityId,
            FromDistrictId = request.FromDistrictId,
            FromLatitude = request.FromLatitude,
            FromLongitude = request.FromLongitude,
            ToCityId = request.ToCityId,
            ToDistrictId = request.ToDistrictId,
            ToLatitude = request.ToLatitude,
            ToLongitude = request.ToLongitude,
            PreferredDate = request.PreferredDate,
            PreferredTimeStart = request.PreferredTimeStart,
            PreferredTimeEnd = request.PreferredTimeEnd,
            CreatedAt = DateTime.UtcNow
        };

        _db.Listings.Add(listing);
        await _db.SaveChangesAsync(ct);

        await _publisher.PublishAsync("enyakin360.listings", "listing.created.request",
            new { ListingId = listing.Id, CategoryId = listing.CategoryId, CityId = listing.FromCityId }, ct);

        return Result.Success(listing.Id);
    }
}
