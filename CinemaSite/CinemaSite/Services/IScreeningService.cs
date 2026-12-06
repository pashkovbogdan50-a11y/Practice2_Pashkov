using CinemaSite.Infrastructure;
using CinemaSite.Models;

namespace CinemaSite.Services;

/// <summary>Бізнес-логіка сеансів. Сторінки працюють лише з цим інтерфейсом, а не з DbContext.</summary>
public interface IScreeningService
{
    Task<ScreeningPage> GetPageAsync(ScreeningFilter filter);
    Task<List<Screening>> GetAllAsync(ScreeningFilter filter);
    Task<Screening?> GetAsync(int id);
    /// <summary>Відстежувана сутність для редагування (TryUpdateModelAsync на сторінці).</summary>
    Task<Screening?> GetForUpdateAsync(int id);
    Task<ServiceResult> CreateAsync(Screening screening);
    Task<ServiceResult> ValidateUniqueAsync(Screening screening);
    Task<(SaveOutcome Outcome, Screening? DbValues)> SaveAsync(Screening tracked, byte[]? originalRowVersion);
    Task<ServiceResult> DeleteAsync(int id);
    Task<ServiceResult> BuyTicketAsync(int id);
    /// <summary>Правило варіанта: чи ще відкритий продаж квитків.</summary>
    bool IsSaleOpen(Screening s);
    DateTime SalesCloseAt(Screening s);
    Task<StatsData> GetStatsAsync();
}

public record ScreeningPage(PaginatedList<Screening> Items, int TotalFreeSeats, decimal AveragePrice, int SoldOutCount, string Sql);
public record HallStat(string Hall, int Count, decimal AvgPrice, int FreeSeats, int SoldOut);
public record MovieStat(string Movie, int Count, decimal MinPrice, decimal MaxPrice);
public record DayStat(DateTime Day, int Count);
public record StatsData(int Total, List<HallStat> ByHall, List<MovieStat> ByMovie, List<DayStat> ByDay, string SqlByHall);
