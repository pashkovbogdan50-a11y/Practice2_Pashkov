using CinemaSite.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages;

/// <summary>Статистика: групування GroupBy виконує SQL Server (GROUP BY) у ScreeningService.</summary>
public class StatsModel : PageModel
{
    private readonly IScreeningService _service;
    public StatsModel(IScreeningService service) => _service = service;

    public StatsData Data { get; private set; } = default!;
    public List<HallStat> ByHall => Data.ByHall;
    public List<MovieStat> ByMovie => Data.ByMovie;
    public List<DayStat> ByDay => Data.ByDay;
    public int Total => Data.Total;
    public string SqlByHall => Data.SqlByHall;

    public async Task OnGetAsync() => Data = await _service.GetStatsAsync();
}
