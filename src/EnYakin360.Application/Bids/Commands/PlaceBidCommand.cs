using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Entities;
using EnYakin360.Domain.Enums;
using EnYakin360.Domain.Exceptions;
using EnYakin360.SharedKernel.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Application.Bids.Commands;

public record PlaceBidCommand(Guid ListingId, decimal Price, string? Note) : IRequest<Result<Guid>>;

public class PlaceBidCommandHandler : IRequestHandler<PlaceBidCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IMessagePublisher _publisher;

    public PlaceBidCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser, IMessagePublisher publisher)
    {
        _db = db;
        _currentUser = currentUser;
        _publisher = publisher;
    }

    public async Task<Result<Guid>> Handle(PlaceBidCommand request, CancellationToken ct)
    {
        var listing = await _db.Listings.FirstOrDefaultAsync(l => l.Id == request.ListingId, ct)
            ?? throw new NotFoundException(nameof(Listing), request.ListingId);

        if (listing.Status != ListingStatus.Active)
            return Result.Failure<Guid>("Bu ilan artık aktif değil.");

        if (listing.BidDeadline.HasValue && listing.BidDeadline < DateTime.UtcNow)
            return Result.Failure<Guid>("Teklif süresi dolmuş.");

        var provider = await _db.ServiceProviderProfiles
            .FirstOrDefaultAsync(p => p.UserId == _currentUser.UserId, ct)
            ?? throw new NotFoundException("ServiceProviderProfile", _currentUser.UserId!);

        var bid = new Bid
        {
            Id = Guid.NewGuid(),
            ListingId = request.ListingId,
            ProviderId = provider.Id,
            Price = request.Price,
            Note = request.Note,
            Status = BidStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _db.Bids.Add(bid);
        await _db.SaveChangesAsync(ct);

        await _publisher.PublishAsync("enyakin360.listings", "listing.bid.placed",
            new { BidId = bid.Id, ListingId = listing.Id, CustomerId = listing.CustomerId }, ct);

        return Result.Success(bid.Id);
    }
}
