using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Screenings;

public class DetailsModel : PageModel
{
    public Screening Screening { get; private set; } = default!;

    public IActionResult OnGet(int id)
    {
        var s = ScreeningStore.Find(id);
        if (s == null) return NotFound();
        Screening = s;
        return Page();
    }

    // Іменований обробник варіанта 14: купівля квитка зменшує FreeSeats на 1
    public IActionResult OnPostBuy(int id)
    {
        var s = ScreeningStore.Find(id);
        if (s == null) return NotFound();
        if (s.FreeSeats <= 0)
        {
            TempData["Error"] = "Вільних місць немає – аншлаг.";
        }
        else
        {
            s.FreeSeats--;
            TempData["Message"] = $"Квиток куплено. Залишилось місць: {s.FreeSeats}.";
        }
        return RedirectToPage(new { id });
    }
}
