using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Entities;
using EnYakin360.Domain.Enums;
using EnYakin360.Domain.Exceptions;
using EnYakin360.SharedKernel.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Application.Bids.Commands;

public record AcceptBidCommand(Guid BidId) : IRequest<Result>;

public class AcceptBidCommandHandler : IRequestHandler<AcceptBidCommand, Result>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IMessagePublisher _publisher;

    public AcceptBidCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser, IMessagePublisher publisher)
    {
        _db = db;
        _currentUser = currentUser;
        _publisher = publisher;
    }

    public async Task<Result> Handle(AcceptBidCommand request, CancellationToken ct)
    {
        var bid = await _db.Bids
            .Include(b => b.Listing)
            .FirstOrDefaultAsync(b => b.Id == request.BidId, ct)
            ?? throw new NotFoundException(nameof(Bid), request.BidId);

        if (bid.Listing.CustomerId != _currentUser.UserId)
            throw new ForbiddenException();

        bid.Status = BidStatus.Accepted;
        bid.RespondedAt = DateTime.UtcNow;
        bid.UpdatedAt = DateTime.UtcNow;

        bid.Listing.Status = ListingStatus.Accepted;
        bid.Listing.UpdatedAt = DateTime.UtcNow;

        // Auto-reject other bids
        var otherBids = await _db.Bids
            .Where(b => b.ListingId == bid.ListingId && b.Id != bid.Id && b.Status == BidStatus.Pending)
            .ToListAsync(ct);

        foreach (var other in otherBids)
        {
            other.Status = BidStatus.AutoRejected;
            other.RespondedAt = DateTime.UtcNow;
            other.UpdatedAt = DateTime.UtcNow;
        }

        // Create service history
        var history = new ServiceHistory
        {
            Id = Guid.NewGuid(),
            CustomerId = _currentUser.UserId!.Value,
            ProviderId = bid.ProviderId,
            CategoryId = bid.Listing.CategoryId,
            InteractionType = InteractionType.ListingBidAccepted,
            ListingId = bid.ListingId,
            BidId = bid.Id,
            Status = ServiceHistoryStatus.InProgress,
            ServiceDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        _db.ServiceHistories.Add(history);

        await _db.SaveChangesAsync(ct);

        await _publisher.PublishAsync("enyakin360.listings", "listing.bid.accepted",
            new { BidId = bid.Id, ListingId = bid.ListingId, ProviderId = bid.ProviderId }, ct);

        return Result.Success();
    }
}
