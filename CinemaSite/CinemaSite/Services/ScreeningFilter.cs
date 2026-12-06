namespace CinemaSite.Services;

/// <summary>Умови пошуку, сортування та сторінка списку сеансів.</summary>
public record ScreeningFilter(
    string? Search = null, int? HallId = null, DateTime? DateFrom = null, DateTime? DateTo = null,
    string? Sort = null, int PageIndex = 1, int PageSize = 10);
