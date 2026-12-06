using CinemaSite.Data;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Screenings;

public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Screening Screening { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await _db.Screenings.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) return NotFound();
        Screening = s;
        await LoadHallsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var s = await _db.Screenings.FindAsync(id);
        if (s == null) return NotFound();
        if (ModelState.IsValid &&
            await _db.Screenings.AnyAsync(x => x.Id != id && x.HallId == Screening.HallId && x.StartTime == Screening.StartTime))
            ModelState.AddModelError("Screening.StartTime", "У цій залі вже є сеанс на цей час.");
        if (!ModelState.IsValid)
        {
            await LoadHallsAsync();
            return Page();
        }
        s.MovieTitle = Screening.MovieTitle; s.HallId = Screening.HallId; s.StartTime = Screening.StartTime;
        s.TicketPrice = Screening.TicketPrice; s.FreeSeats = Screening.FreeSeats;
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Зміни в сеансі «{s.MovieTitle}» збережено.";
        return RedirectToPage("Index");
    }

    private async Task LoadHallsAsync() =>
        ViewData["HallOptions"] = new SelectList(await _db.Halls.OrderBy(h => h.Name).ToListAsync(), "Id", "Name", Screening.HallId);
}
