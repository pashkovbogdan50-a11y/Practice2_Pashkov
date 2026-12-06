using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Screenings;

public class CreateModel : PageModel
{
    [BindProperty]
    public Screening Screening { get; set; } = new() { StartTime = DateTime.Today.AddDays(1).AddHours(19), TicketPrice = 150 };

    public string[] Halls => ScreeningStore.Halls;

    public void OnGet() { }

    public IActionResult OnPost()
    {
        // Обов'язкова перевірка варіанта 14: FreeSeats ≥ 0
        if (Screening.FreeSeats < 0)
            ModelState.AddModelError("Screening.FreeSeats", "Кількість вільних місць не може бути від'ємною.");
        if (string.IsNullOrWhiteSpace(Screening.MovieTitle))
            ModelState.AddModelError("Screening.MovieTitle", "Вкажіть назву фільму.");

        if (!ModelState.IsValid)
            return Page();                          // показуємо форму повторно з помилками

        ScreeningStore.Add(Screening);
        TempData["Message"] = $"Сеанс «{Screening.MovieTitle}» додано.";
        return RedirectToPage("Index");             // Post-Redirect-Get
    }
}
