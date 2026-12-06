using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Screenings;

public class EditModel : PageModel
{
    [BindProperty]
    public Screening Screening { get; set; } = default!;

    public IActionResult OnGet(int id)
    {
        var s = ScreeningStore.Find(id);
        if (s == null) return NotFound();
        Screening = new Screening
        {
            Id = s.Id, MovieTitle = s.MovieTitle, HallName = s.HallName, StartTime = s.StartTime,
            TicketPrice = s.TicketPrice, FreeSeats = s.FreeSeats, Is3D = s.Is3D
        };
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        if (ScreeningStore.Find(id) == null) return NotFound();
        Screening.Id = id;
        if (!ModelState.IsValid) return Page();
        if (ScreeningStore.HallTimeTaken(Screening.HallName, Screening.StartTime, id))
            ModelState.AddModelError("Screening.StartTime", "У цій залі вже є сеанс на цей час.");
        if (!ModelState.IsValid) return Page();

        ScreeningStore.Update(Screening);
        TempData["Message"] = $"Зміни в сеансі «{Screening.MovieTitle}» збережено.";
        return RedirectToPage("Index");
    }
}
