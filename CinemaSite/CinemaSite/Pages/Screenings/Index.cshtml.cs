using System.Text;
using CinemaSite.Infrastructure;
using CinemaSite.Models;
using CinemaSite.Options;
using CinemaSite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;

namespace CinemaSite.Pages.Screenings;

// Сторінка лише збирає параметри і показує результат; запити до БД – у ScreeningService
public class IndexModel : PageModel
{
    private readonly IScreeningService _screenings;
    private readonly IHallService _halls;
    private readonly PagingOptions _paging;

    public IndexModel(IScreeningService screenings, IHallService halls, IOptions<PagingOptions> paging)
    {
        _screenings = screenings; _halls = halls; _paging = paging.Value;
        PageSize = _paging.DefaultPageSize;
    }

    public int[] PageSizes => _paging.AllowedPageSizes;

    // ---- Параметри з рядка запиту (GET-форма фільтрів) ----
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public int? HallId { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? DateFrom { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? DateTo { get; set; }
    /// <summary>time, time_desc, price, price_desc</summary>
    [BindProperty(SupportsGet = true)] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true)] public int PageIndex { get; set; } = 1;
    [BindProperty(SupportsGet = true)] public int PageSize { get; set; }
    [BindProperty(SupportsGet = true)] public string? View { get; set; }

    public PaginatedList<Screening> Screenings { get; private set; } = new(new(), 0, 1, 10);
    public SelectList HallOptions { get; private set; } = default!;
    public string SqlText { get; private set; } = "";
    public int TotalFreeSeats { get; private set; }
    public decimal AveragePrice { get; private set; }
    public int SoldOutCount { get; private set; }

    public bool HasFilter => !string.IsNullOrWhiteSpace(Search) || HallId != null || DateFrom != null || DateTo != null;

    private ScreeningFilter Filter => new(Search, HallId, DateFrom, DateTo, Sort, PageIndex, PageSize);

    public async Task OnGetAsync()
    {
        if (!PageSizes.Contains(PageSize)) PageSize = _paging.DefaultPageSize;
        HallOptions = new SelectList(await _halls.GetAllAsync(), "Id", "Name", HallId);

        var page = await _screenings.GetPageAsync(Filter);
        Screenings = page.Items;
        PageIndex = page.Items.PageIndex;
        TotalFreeSeats = page.TotalFreeSeats;
        AveragePrice = page.AveragePrice;
        SoldOutCount = page.SoldOutCount;
        SqlText = page.Sql;
    }

    /// <summary>Поточні параметри для посилань (сортування, сторінки, подання).</summary>
    public Dictionary<string, string> RouteWith(string key, string? value)
    {
        var d = new Dictionary<string, string>();
        void Add(string k, string? v) { if (!string.IsNullOrEmpty(v)) d[k] = v; }
        Add("Search", Search); Add("HallId", HallId?.ToString());
        Add("DateFrom", DateFrom?.ToString("yyyy-MM-dd")); Add("DateTo", DateTo?.ToString("yyyy-MM-dd"));
        Add("Sort", Sort); Add("PageSize", PageSize.ToString()); Add("View", View);
        Add("PageIndex", PageIndex.ToString());
        if (key != "PageIndex") d.Remove("PageIndex");               // нове сортування/подання → з 1-ї сторінки
        if (value == null) d.Remove(key); else d[key] = value;
        return d;
    }

    /// <summary>Наступний стан сортування для заголовка колонки та стрілка ▲▼.</summary>
    public (string next, string arrow) SortLink(string field)
    {
        var cur = string.IsNullOrEmpty(Sort) ? "time" : Sort;     // за замовчуванням – за часом ▲
        return cur == field ? (field + "_desc", " ▲")
             : cur == field + "_desc" ? (field, " ▼")
             : (field, "");
    }

    public async Task<IActionResult> OnGetExportAsync()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id;Фільм;Зала;Дата і час;Ціна;Вільні місця");
        foreach (var s in await _screenings.GetAllAsync(Filter))
            sb.AppendLine($"{s.Id};{s.MovieTitle};{s.Hall?.Name};{s.StartTime:dd.MM.yyyy HH:mm};{s.TicketPrice:F2};{s.FreeSeats}");
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", "screenings.csv");
    }
}
