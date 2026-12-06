using System.Text;
using CinemaSite.Data;
using CinemaSite.Infrastructure;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Screenings;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly ILogger<IndexModel> _log;
    public IndexModel(AppDbContext db, ILogger<IndexModel> log) { _db = db; _log = log; }

    public static readonly int[] PageSizes = { 5, 10, 20 };

    // ---- Параметри з рядка запиту (GET-форма фільтрів) ----
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public int? HallId { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? DateFrom { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? DateTo { get; set; }
    /// <summary>time, time_desc, price, price_desc</summary>
    [BindProperty(SupportsGet = true)] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true)] public int PageIndex { get; set; } = 1;
    [BindProperty(SupportsGet = true)] public int PageSize { get; set; } = 10;
    [BindProperty(SupportsGet = true)] public string? View { get; set; }

    public PaginatedList<Screening> Screenings { get; private set; } = new(new(), 0, 1, 10);
    public SelectList HallOptions { get; private set; } = default!;
    public string SqlText { get; private set; } = "";

    // Підсумки по всіх знайдених (а не лише по поточній сторінці)
    public int TotalFreeSeats { get; private set; }
    public decimal AveragePrice { get; private set; }
    public int SoldOutCount { get; private set; }

    public bool HasFilter => !string.IsNullOrWhiteSpace(Search) || HallId != null || DateFrom != null || DateTo != null;

    public async Task OnGetAsync(bool empty = false)
    {
        if (!PageSizes.Contains(PageSize)) PageSize = 10;
        HallOptions = new SelectList(await _db.Halls.AsNoTracking().OrderBy(h => h.Name).ToListAsync(), "Id", "Name", HallId);

        var q = Sorted(Filtered());
        if (empty) q = q.Where(s => false);

        // ToQueryString() показує SQL, який EF Core згенерує для запиту (без виконання)
        SqlText = q.Skip((PageIndex - 1) * PageSize).Take(PageSize).ToQueryString();
        _log.LogInformation("SQL списку сеансів:\n{Sql}", SqlText);

        Screenings = await PaginatedList<Screening>.CreateAsync(q, PageIndex, PageSize);
        PageIndex = Screenings.PageIndex;

        // Агрегати рахує SQL Server (SUM, AVG, COUNT), а не C#
        var f = empty ? Filtered().Where(s => false) : Filtered();
        TotalFreeSeats = await f.SumAsync(s => (int?)s.FreeSeats) ?? 0;
        AveragePrice = await f.AverageAsync(s => (decimal?)s.TicketPrice) ?? 0m;
        SoldOutCount = await f.CountAsync(s => s.FreeSeats == 0);
    }

    // Фільтри накладаються ланцюжком Where → один WHERE … AND … у SQL
    private IQueryable<Screening> Filtered()
    {
        var q = _db.Screenings.Include(s => s.Hall).AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Search))
            q = q.Where(s => s.MovieTitle.Contains(Search.Trim()));
        if (HallId is int hid)
            q = q.Where(s => s.HallId == hid);
        if (DateFrom is DateTime from)
            q = q.Where(s => s.StartTime >= from.Date);
        if (DateTo is DateTime to)
            q = q.Where(s => s.StartTime < to.Date.AddDays(1));     // включно з усім днем «до»
        return q;
    }

    private IQueryable<Screening> Sorted(IQueryable<Screening> q) => Sort switch
    {
        "time_desc"  => q.OrderByDescending(s => s.StartTime),
        "price"      => q.OrderBy(s => s.TicketPrice).ThenBy(s => s.StartTime),
        "price_desc" => q.OrderByDescending(s => s.TicketPrice).ThenBy(s => s.StartTime),
        _            => q.OrderBy(s => s.StartTime),
    };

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
        foreach (var s in await Sorted(Filtered()).ToListAsync())
            sb.AppendLine($"{s.Id};{s.MovieTitle};{s.Hall?.Name};{s.StartTime:dd.MM.yyyy HH:mm};{s.TicketPrice:F2};{s.FreeSeats}");
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", "screenings.csv");
    }
}
