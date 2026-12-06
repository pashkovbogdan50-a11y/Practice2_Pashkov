using CinemaSite.Models;
using CinemaSite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaSite.Pages.Screenings;

// TryUpdateModelAsync (перелік дозволених полів) + перевірка RowVersion у ScreeningService.SaveAsync
public class EditModel : PageModel
{
    private readonly IScreeningService _service;
    private readonly IHallService _halls;
    public EditModel(IScreeningService service, IHallService halls) { _service = service; _halls = halls; }

    public Screening Screening { get; set; } = default!;
    public Screening? DbValues { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await _service.GetAsync(id);
        if (s == null) return NotFound();
        Screening = s;
        await LoadHallsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, [FromForm(Name = "Screening.RowVersion")] byte[]? rowVersion)
    {
        var s = await _service.GetForUpdateAsync(id);
        if (s == null)
        {
            TempData["Error"] = "Сеанс не знайдено: його видалив інший користувач.";
            return RedirectToPage("Index");
        }
        Screening = s;

        bool ok = await TryUpdateModelAsync(s, "Screening",
            x => x.MovieTitle, x => x.HallId, x => x.StartTime, x => x.TicketPrice, x => x.FreeSeats);
        if (ok)
        {
            var unique = await _service.ValidateUniqueAsync(s);
            if (!unique.Ok) { ModelState.AddModelError("Screening." + unique.Field, unique.Error!); ok = false; }
        }
        if (!ok) { await LoadHallsAsync(); return Page(); }

        var (outcome, dbValues) = await _service.SaveAsync(s, rowVersion);
        switch (outcome)
        {
            case SaveOutcome.Saved:
                TempData["Message"] = $"Зміни в сеансі «{s.MovieTitle}» збережено.";
                return RedirectToPage("Index");
            case SaveOutcome.Deleted:
                TempData["Error"] = "Сеанс видалив інший користувач, поки ви його редагували.";
                return RedirectToPage("Index");
            case SaveOutcome.Conflict:
                DbValues = dbValues;
                ModelState.Remove("Screening.RowVersion");
                ModelState.AddModelError(string.Empty,
                    "Цей сеанс щойно змінив інший користувач. Нижче показано значення з бази. " +
                    "Натисніть «Зберегти» ще раз, щоб записати ваші зміни, або «Скасувати».");
                break;
            default:
                ModelState.AddModelError(string.Empty, "Не вдалося зберегти зміни через помилку бази даних.");
                break;
        }
        await LoadHallsAsync();
        return Page();
    }

    private async Task LoadHallsAsync() =>
        ViewData["HallOptions"] = new SelectList(await _halls.GetAllAsync(), "Id", "Name", Screening.HallId);
}
