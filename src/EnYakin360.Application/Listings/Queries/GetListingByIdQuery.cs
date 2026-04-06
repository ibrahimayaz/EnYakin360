using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Exceptions;
using EnYakin360.SharedKernel.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Application.Listings.Queries;

public record GetListingByIdQuery(Guid Id) : IRequest<ListingDto>;

public class GetListingByIdQueryHandler : IRequestHandler<GetListingByIdQuery, ListingDto>
{
    private readonly IApplicationDbContext _db;

    public GetListingByIdQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<ListingDto> Handle(GetListingByIdQuery request, CancellationToken ct)
    {
        var listing = await _db.Listings
            .AsNoTracking()
            .Include(l => l.Category)
            .Include(l => l.Customer)
            .Include(l => l.Provider).ThenInclude(p => p!.User)
            .Include(l => l.Photos.OrderBy(p => p.SortOrder))
            .Include(l => l.Bids)
            .FirstOrDefaultAsync(l => l.Id == request.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Listing), request.Id);

        listing.ViewCount++;
        await _db.SaveChangesAsync(ct);

        return new ListingDto(
            listing.Id, listing.ListingType.ToString(), listing.RequestType.ToString(),
            listing.Title, listing.Description, listing.CategoryId, listing.Category.Name,
            listing.Status.ToString(),
            listing.CustomerId, listing.Customer != null ? $"{listing.Customer.FirstName} {listing.Customer.LastName}" : null,
            listing.ProviderId, listing.Provider?.CompanyName,
            listing.BidDeadline, listing.Budget,
            listing.FromCityId, null, listing.FromDistrictId, null,
            listing.ToCityId, null, listing.ToDistrictId, null,
            listing.PreferredDate, listing.PreferredTimeStart, listing.PreferredTimeEnd,
            listing.IsFeatured, listing.ViewCount, listing.Bids.Count,
            listing.Photos.Select(p => new ListingPhotoDto(p.Id, p.FileUrl, p.SortOrder)),
            listing.CreatedAt);
    }
}
