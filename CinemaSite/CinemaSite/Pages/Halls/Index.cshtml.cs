using CinemaSite.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Halls;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public record HallRow(int Id, string Name, int Seats, bool Is3D, int ScreeningCount);
    public List<HallRow> Rows { get; private set; } = new();

    public async Task OnGetAsync()
    {
        // Проєкція Select з підрахунком: EF Core формує один SQL-запит з підзапитом COUNT(*)
        Rows = await _db.Halls
            .OrderBy(h => h.Name)
            .Select(h => new HallRow(h.Id, h.Name, h.Seats, h.Is3D, h.Screenings.Count))
            .ToListAsync();
    }
}
