using CinemaSite.Data;
using CinemaSite.Infrastructure;
using CinemaSite.Models;
using CinemaSite.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CinemaSite.Services;

public class ScreeningService : IScreeningService
{
    private readonly AppDbContext _db;
    private readonly ILogger<ScreeningService> _log;
    private readonly CinemaOptions _cinema;
    private readonly TimeProvider _clock;

    public ScreeningService(AppDbContext db, ILogger<ScreeningService> log, IOptions<CinemaOptions> cinema, TimeProvider clock)
    {
        _db = db; _log = log; _cinema = cinema.Value; _clock = clock;
    }

    private DateTime Now => _clock.GetLocalNow().DateTime;

    // ---------- Читання ----------
    private IQueryable<Screening> Filtered(ScreeningFilter f)
    {
        var q = _db.Screenings.Include(s => s.Hall).AsNoTracking();
        if (!string.IsNullOrWhiteSpace(f.Search)) q = q.Where(s => s.MovieTitle.Contains(f.Search.Trim()));
        if (f.HallId is int hid) q = q.Where(s => s.HallId == hid);
        if (f.DateFrom is DateTime from) q = q.Where(s => s.StartTime >= from.Date);
        if (f.DateTo is DateTime to) q = q.Where(s => s.StartTime < to.Date.AddDays(1));
        return q;
    }

    private static IQueryable<Screening> Sorted(IQueryable<Screening> q, string? sort) => sort switch
    {
        "time_desc"  => q.OrderByDescending(s => s.StartTime),
        "price"      => q.OrderBy(s => s.TicketPrice).ThenBy(s => s.StartTime),
        "price_desc" => q.OrderByDescending(s => s.TicketPrice).ThenBy(s => s.StartTime),
        _            => q.OrderBy(s => s.StartTime),
    };

    public async Task<ScreeningPage> GetPageAsync(ScreeningFilter f)
    {
        var q = Sorted(Filtered(f), f.Sort);
        var sql = q.Skip((Math.Max(1, f.PageIndex) - 1) * f.PageSize).Take(f.PageSize).ToQueryString();
        _log.LogDebug("SQL списку сеансів:\n{Sql}", sql);

        var page = await PaginatedList<Screening>.CreateAsync(q, f.PageIndex, f.PageSize);
        var all = Filtered(f);
        var free = await all.SumAsync(s => (int?)s.FreeSeats) ?? 0;
        var avg = await all.AverageAsync(s => (decimal?)s.TicketPrice) ?? 0m;
        var sold = await all.CountAsync(s => s.FreeSeats == 0);
        _log.LogInformation("Список сеансів: знайдено {Count}, сторінка {Page}/{Pages}", page.TotalCount, page.PageIndex, page.TotalPages);
        return new ScreeningPage(page, free, avg, sold, sql);
    }

    public Task<List<Screening>> GetAllAsync(ScreeningFilter f) => Sorted(Filtered(f), f.Sort).ToListAsync();

    public Task<Screening?> GetAsync(int id) =>
        _db.Screenings.Include(s => s.Hall).AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);

    public Task<Screening?> GetForUpdateAsync(int id) => _db.Screenings.FirstOrDefaultAsync(s => s.Id == id);

    // ---------- Запис ----------
    public async Task<ServiceResult> ValidateUniqueAsync(Screening s) =>
        await _db.Screenings.AnyAsync(x => x.Id != s.Id && x.HallId == s.HallId && x.StartTime == s.StartTime)
            ? ServiceResult.Fail("У цій залі вже є сеанс на цей час.", "StartTime")
            : ServiceResult.Success();

    public async Task<ServiceResult> CreateAsync(Screening s)
    {
        var unique = await ValidateUniqueAsync(s);
        if (!unique.Ok) return unique;
        s.CreatedAt = Now;
        _db.Screenings.Add(s);
        try
        {
            await _db.SaveChangesAsync();
            _log.LogInformation("Додано сеанс {Id} «{Title}» на {Start:g}", s.Id, s.MovieTitle, s.StartTime);
            return ServiceResult.Success();
        }
        catch (DbUpdateException ex)
        {
            // Наприклад, хтось одночасно додав сеанс у ту ж залу на той самий час (унікальний індекс)
            _log.LogError(ex, "Помилка БД під час додавання сеансу «{Title}»", s.MovieTitle);
            _db.Entry(s).State = EntityState.Detached;
            return ServiceResult.Fail("Не вдалося зберегти сеанс: конфлікт даних у базі. Перевірте залу і час.");
        }
    }

    public async Task<(SaveOutcome, Screening?)> SaveAsync(Screening tracked, byte[]? originalRowVersion)
    {
        _db.Entry(tracked).Property(x => x.RowVersion).OriginalValue = originalRowVersion;
        try
        {
            await _db.SaveChangesAsync();
            _log.LogInformation("Змінено сеанс {Id} «{Title}»", tracked.Id, tracked.MovieTitle);
            return (SaveOutcome.Saved, null);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var current = await ex.Entries.Single().GetDatabaseValuesAsync();
            if (current == null)
            {
                _log.LogWarning("Сеанс {Id} видалено іншим користувачем під час редагування", tracked.Id);
                return (SaveOutcome.Deleted, null);
            }
            var dbValues = (Screening)current.ToObject();
            dbValues.Hall = await _db.Halls.AsNoTracking().FirstOrDefaultAsync(h => h.Id == dbValues.HallId);
            tracked.RowVersion = dbValues.RowVersion;            // наступне «Зберегти» – свідомий перезапис
            _log.LogWarning("Конфлікт одночасного редагування сеансу {Id}", tracked.Id);
            return (SaveOutcome.Conflict, dbValues);
        }
        catch (DbUpdateException ex)
        {
            _log.LogError(ex, "Помилка БД під час зміни сеансу {Id}", tracked.Id);
            return (SaveOutcome.DbError, null);
        }
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var s = await _db.Screenings.FindAsync(id);
        if (s == null) return ServiceResult.Fail("Сеанс не знайдено: можливо, його вже видалено.");
        try
        {
            _db.Screenings.Remove(s);
            await _db.SaveChangesAsync();
            _log.LogInformation("Видалено сеанс {Id} «{Title}»", id, s.MovieTitle);
            return ServiceResult.Success();
        }
        catch (DbUpdateException ex)
        {
            _log.LogError(ex, "Помилка БД під час видалення сеансу {Id}", id);
            return ServiceResult.Fail("Не вдалося видалити сеанс через помилку бази даних.");
        }
    }

    // ---------- Правило варіанта 14 ----------
    public DateTime SalesCloseAt(Screening s) => s.StartTime.AddMinutes(-_cinema.SalesCloseMinutes);
    public bool IsSaleOpen(Screening s) => Now < SalesCloseAt(s);

    public async Task<ServiceResult> BuyTicketAsync(int id)
    {
        var s = await _db.Screenings.FindAsync(id);
        if (s == null) return ServiceResult.Fail("Сеанс не знайдено.");
        if (!IsSaleOpen(s))
        {
            _log.LogInformation("Відмова в продажу: сеанс {Id} починається о {Start:t}, продаж закрито", id, s.StartTime);
            return ServiceResult.Fail($"Продаж закрито: квитки продаються не пізніше ніж за {_cinema.SalesCloseMinutes} хв до початку.");
        }
        if (s.FreeSeats <= 0) return ServiceResult.Fail("Вільних місць немає – аншлаг.");
        s.FreeSeats--;
        await _db.SaveChangesAsync();
        _log.LogInformation("Продано квиток на сеанс {Id}, залишилось {Free}", id, s.FreeSeats);
        return ServiceResult.Success();
    }

    // ---------- Статистика (GROUP BY на боці SQL Server) ----------
    public async Task<StatsData> GetStatsAsync()
    {
        var byHallQuery = _db.Screenings.GroupBy(s => s.HallId)
            .Select(g => new { HallId = g.Key, Count = g.Count(), Avg = g.Average(s => s.TicketPrice),
                               Free = g.Sum(s => s.FreeSeats), Sold = g.Sum(s => s.FreeSeats == 0 ? 1 : 0) })
            .OrderByDescending(x => x.Count);
        var sql = byHallQuery.ToQueryString();
        var names = await _db.Halls.ToDictionaryAsync(h => h.Id, h => h.Name);
        var byHall = (await byHallQuery.ToListAsync())
            .Select(x => new HallStat(names[x.HallId], x.Count, x.Avg, x.Free, x.Sold)).ToList();

        var byMovie = await _db.Screenings.GroupBy(s => s.MovieTitle)
            .Select(g => new { Movie = g.Key, Count = g.Count(), Min = g.Min(s => s.TicketPrice), Max = g.Max(s => s.TicketPrice) })
            .OrderByDescending(x => x.Count).ThenBy(x => x.Movie)
            .Select(x => new MovieStat(x.Movie, x.Count, x.Min, x.Max)).ToListAsync();

        var byDay = await _db.Screenings.GroupBy(s => s.StartTime.Date)
            .Select(g => new { Day = g.Key, Count = g.Count() }).OrderBy(x => x.Day)
            .Select(x => new DayStat(x.Day, x.Count)).ToListAsync();

        return new StatsData(await _db.Screenings.CountAsync(), byHall, byMovie, byDay, sql);
    }
}
