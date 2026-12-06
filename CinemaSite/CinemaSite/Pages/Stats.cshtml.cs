using CinemaSite.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages;

/// <summary>Статистика: групування GroupBy виконує SQL Server (GROUP BY).</summary>
public class StatsModel : PageModel
{
    private readonly AppDbContext _db;
    public StatsModel(AppDbContext db) => _db = db;

    public record HallStat(string Hall, int Count, decimal AvgPrice, int FreeSeats, int SoldOut);
    public record MovieStat(string Movie, int Count, decimal MinPrice, decimal MaxPrice);
    public record DayStat(DateTime Day, int Count);

    public List<HallStat> ByHall { get; private set; } = new();
    public List<MovieStat> ByMovie { get; private set; } = new();
    public List<DayStat> ByDay { get; private set; } = new();
    public int Total { get; private set; }
    public string SqlByHall { get; private set; } = "";

    public async Task OnGetAsync()
    {
        // GROUP BY HallId; назви зал підставляємо з довідника (так EF Core гарантовано перекладає запит у SQL)
        var byHall = _db.Screenings
            .GroupBy(s => s.HallId)
            .Select(g => new
            {
                HallId = g.Key,
                Count = g.Count(),
                AvgPrice = g.Average(s => s.TicketPrice),
                FreeSeats = g.Sum(s => s.FreeSeats),
                SoldOut = g.Sum(s => s.FreeSeats == 0 ? 1 : 0)
            })
            .OrderByDescending(x => x.Count);
        SqlByHall = byHall.ToQueryString();
        var names = await _db.Halls.ToDictionaryAsync(h => h.Id, h => h.Name);
        ByHall = (await byHall.ToListAsync())
            .Select(x => new HallStat(names[x.HallId], x.Count, x.AvgPrice, x.FreeSeats, x.SoldOut))
            .ToList();

        ByMovie = await _db.Screenings
            .GroupBy(s => s.MovieTitle)
            .Select(g => new { Movie = g.Key, Count = g.Count(), Min = g.Min(s => s.TicketPrice), Max = g.Max(s => s.TicketPrice) })
            .OrderByDescending(x => x.Count).ThenBy(x => x.Movie)
            .Select(x => new MovieStat(x.Movie, x.Count, x.Min, x.Max))
            .ToListAsync();

        ByDay = await _db.Screenings
            .GroupBy(s => s.StartTime.Date)
            .Select(g => new { Day = g.Key, Count = g.Count() })
            .OrderBy(x => x.Day)
            .Select(x => new DayStat(x.Day, x.Count))
            .ToListAsync();

        Total = await _db.Screenings.CountAsync();
    }
}
