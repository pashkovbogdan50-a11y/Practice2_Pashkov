using CinemaSite.Data;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Halls;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _db;
    public DetailsModel(AppDbContext db) => _db = db;

    public Hall Hall { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // Include завантажує сеанси зали одним запитом (зв'язок «один-до-багатьох»)
        var h = await _db.Halls.Include(x => x.Screenings.OrderBy(s => s.StartTime))
                               .AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (h == null) return NotFound();
        Hall = h;
        return Page();
    }
}
