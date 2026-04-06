namespace EnYakin360.SharedKernel.DTOs;

public record ProviderStatisticsDto(int TotalViews, int TotalCalls, int TotalBids,
    IEnumerable<DailyStatDto> DailyViews, IEnumerable<DailyStatDto> DailyCalls);

public record DailyStatDto(DateTime Date, int Count);
