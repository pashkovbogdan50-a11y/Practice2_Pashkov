using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Screenings;

public class CreateModel : PageModel
{
    [BindProperty]
    public Screening Screening { get; set; } = new() { StartTime = DateTime.Today.AddDays(1).AddHours(19), TicketPrice = 150 };

    public void OnGet() { }

    public IActionResult OnPost()
    {
        // 1. Правила з атрибутів Data Annotations
        if (!ModelState.IsValid) return Page();

        // 2. Унікальність варіанта 14: зала + час початку
        if (ScreeningStore.HallTimeTaken(Screening.HallName, Screening.StartTime))
            ModelState.AddModelError("Screening.StartTime", "У цій залі вже є сеанс на цей час.");

        // 3. Правило, що стосується всієї форми (виводиться в asp-validation-summary)
        if (Screening.Is3D && Screening.HallName == "Зала 4")
            ModelState.AddModelError(string.Empty, "Зала 4 не має обладнання для показу 3D.");

        if (!ModelState.IsValid) return Page();

        ScreeningStore.Add(Screening);
        TempData["Message"] = $"Сеанс «{Screening.MovieTitle}» додано.";
        return RedirectToPage("Index");
    }
}
