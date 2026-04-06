namespace EnYakin360.SharedKernel.DTOs;

public record BidDto(Guid Id, Guid ListingId, Guid ProviderId, string? ProviderName,
    double? ProviderRating, decimal Price, string? Note, string Status, DateTime CreatedAt);

public record PlaceBidRequest(decimal Price, string? Note);
