using CinemaSite.Data;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Screenings;

public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Screening Screening { get; set; } = new() { StartTime = DateTime.Today.AddDays(1).AddHours(19), TicketPrice = 150 };

    public async Task OnGetAsync() => await LoadHallsAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid &&
            await _db.Screenings.AnyAsync(s => s.HallId == Screening.HallId && s.StartTime == Screening.StartTime))
            ModelState.AddModelError("Screening.StartTime", "У цій залі вже є сеанс на цей час.");

        if (!ModelState.IsValid)
        {
            await LoadHallsAsync();
            return Page();
        }
        _db.Screenings.Add(Screening);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Сеанс «{Screening.MovieTitle}» додано.";
        return RedirectToPage("Index");
    }

    private async Task LoadHallsAsync() =>
        ViewData["HallOptions"] = new SelectList(await _db.Halls.OrderBy(h => h.Name).ToListAsync(), "Id", "Name", Screening.HallId);
}
