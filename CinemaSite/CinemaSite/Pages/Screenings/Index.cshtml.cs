using System.Text;
using CinemaSite.Data;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Screenings;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<Screening> Screenings { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public int TotalFreeSeats { get; private set; }
    public decimal AveragePrice { get; private set; }
    public int SoldOutCount { get; private set; }

    public async Task OnGetAsync(bool empty = false)
    {
        Screenings = empty ? new() : await Query().ToListAsync();
        TotalFreeSeats = Screenings.Sum(s => s.FreeSeats);
        AveragePrice = Screenings.Any() ? Screenings.Average(s => s.TicketPrice) : 0m;
        SoldOutCount = Screenings.Count(s => s.IsSoldOut);
    }

    // Запит до бази: сеанси разом із залою (Include → LEFT/INNER JOIN), відсортовані за часом
    private IQueryable<Screening> Query()
    {
        var q = _db.Screenings.Include(s => s.Hall).AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Search))
            q = q.Where(s => s.MovieTitle.Contains(Search.Trim()));
        return q.OrderBy(s => s.StartTime);
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var s = await _db.Screenings.FindAsync(id);
        if (s != null)
        {
            _db.Screenings.Remove(s);
            await _db.SaveChangesAsync();
        }
        TempData["Message"] = s != null ? "Сеанс видалено." : "Сеанс не знайдено.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnGetExportAsync()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id;Фільм;Зала;Дата і час;Ціна;Вільні місця");
        foreach (var s in await Query().ToListAsync())
            sb.AppendLine($"{s.Id};{s.MovieTitle};{s.Hall?.Name};{s.StartTime:dd.MM.yyyy HH:mm};{s.TicketPrice:F2};{s.FreeSeats}");
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", "screenings.csv");
    }
}
