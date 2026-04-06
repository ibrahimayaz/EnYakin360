namespace EnYakin360.SharedKernel.DTOs;

public record CityDto(int Id, string Name, int PlateCode);
public record DistrictDto(int Id, int CityId, string Name);
public record ServiceCategoryDto(int Id, string Name, string Slug, string? IconUrl, string? Description, bool IsEmergency);
public record DocumentTypeDto(int Id, string Name, string? Description, bool IsRequired);
public record NotificationDto(Guid Id, string Title, string Body, string Type, string Category, string Priority, bool IsRead, DateTime SentAt);
public record DispatchDto(Guid Id, string CustomerPhoneNumber, string? CustomerName, string CategoryName, string CityName, string? DistrictName, string Status, Guid? AssignedProviderId, string? AssignedProviderName, int? EstimatedArrivalMinutes, DateTime CreatedAt);
public record ServiceHistoryDto(Guid Id, string CategoryName, string InteractionType, string Status, DateTime ServiceDate, string? ProviderName, DateTime? CompletedAt);
public record InvoiceDto(Guid Id, string InvoiceNumber, decimal Amount, decimal TaxAmount, decimal TotalAmount, string Description, DateTime IssuedAt, string? PdfUrl);
