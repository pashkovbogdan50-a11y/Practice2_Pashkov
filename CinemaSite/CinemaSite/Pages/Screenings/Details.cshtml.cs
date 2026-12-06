using CinemaSite.Data;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Screenings;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _db;
    public DetailsModel(AppDbContext db) => _db = db;

    public Screening Screening { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await _db.Screenings.Include(x => x.Hall).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) return NotFound();
        Screening = s;
        return Page();
    }

    // Іменований обробник варіанта 14: купівля квитка зменшує FreeSeats на 1
    public async Task<IActionResult> OnPostBuyAsync(int id)
    {
        var s = await _db.Screenings.FindAsync(id);
        if (s == null) return NotFound();
        if (s.FreeSeats <= 0)
            TempData["Error"] = "Вільних місць немає – аншлаг.";
        else
        {
            s.FreeSeats--;
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Квиток куплено. Залишилось місць: {s.FreeSeats}.";
        }
        return RedirectToPage(new { id });
    }
}
