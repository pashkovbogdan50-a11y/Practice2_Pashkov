using CinemaSite.Models;
using CinemaSite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaSite.Pages.Screenings;

public class CreateModel : PageModel
{
    private readonly IScreeningService _service;
    private readonly IHallService _halls;
    public CreateModel(IScreeningService service, IHallService halls) { _service = service; _halls = halls; }

    [BindProperty]
    public Screening Screening { get; set; } = new() { StartTime = DateTime.Today.AddDays(1).AddHours(19), TicketPrice = 150 };

    public async Task OnGetAsync() => await LoadHallsAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            var r = await _service.CreateAsync(Screening);
            if (r.Ok)
            {
                TempData["Message"] = $"Сеанс «{Screening.MovieTitle}» додано.";
                return RedirectToPage("Index");
            }
            ModelState.AddModelError(r.Field == null ? string.Empty : "Screening." + r.Field, r.Error!);
        }
        await LoadHallsAsync();
        return Page();
    }

    private async Task LoadHallsAsync() =>
        ViewData["HallOptions"] = new SelectList(await _halls.GetAllAsync(), "Id", "Name", Screening.HallId);
}
