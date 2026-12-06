using CinemaSite.Data;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Screenings;

// Основу згенеровано scaffolding'ом; замість Attach(...).State = Modified використано
// TryUpdateModelAsync з переліком полів (захист від overposting) та перевірку RowVersion.
public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db) => _db = db;

    // Не [BindProperty]: значення з форми переносимо в сутність через TryUpdateModelAsync
    public Screening Screening { get; set; } = default!;

    /// <summary>Значення з бази, якщо хтось змінив сеанс раніше (для конфлікту).</summary>
    public Screening? DbValues { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await _db.Screenings.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) return NotFound();
        Screening = s;
        await LoadHallsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, [FromForm(Name = "Screening.RowVersion")] byte[]? rowVersion)
    {
        var s = await _db.Screenings.FirstOrDefaultAsync(x => x.Id == id);
        if (s == null)
        {
            TempData["Error"] = "Сеанс не знайдено: його видалив інший користувач.";
            return RedirectToPage("Index");
        }
        Screening = s;

        // Версія, яку бачив користувач, коли відкрив форму. EF Core додасть її у WHERE оператора UPDATE
        _db.Entry(s).Property(x => x.RowVersion).OriginalValue = rowVersion;

        // Оновлюємо лише дозволені поля (Id, CreatedAt, RowVersion з форми не беруться)
        bool ok = await TryUpdateModelAsync(s, "Screening",
            x => x.MovieTitle, x => x.HallId, x => x.StartTime, x => x.TicketPrice, x => x.FreeSeats);

        if (ok && await _db.Screenings.AnyAsync(x => x.Id != id && x.HallId == s.HallId && x.StartTime == s.StartTime))
        {
            ModelState.AddModelError("Screening.StartTime", "У цій залі вже є сеанс на цей час.");
            ok = false;
        }
        if (!ok)
        {
            await LoadHallsAsync();
            return Page();
        }

        try
        {
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Зміни в сеансі «{s.MovieTitle}» збережено.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateConcurrencyException ex)
        {
            // UPDATE ... WHERE Id = @id AND RowVersion = @old змінив 0 рядків → запис уже інший
            var entry = ex.Entries.Single();
            var current = await entry.GetDatabaseValuesAsync();
            if (current == null)
            {
                TempData["Error"] = "Сеанс видалив інший користувач, поки ви його редагували.";
                return RedirectToPage("Index");
            }
            DbValues = (Screening)current.ToObject();
            DbValues.Hall = await _db.Halls.FindAsync(DbValues.HallId);
            // Нова версія – щоб повторне «Зберегти» перезаписало чужі зміни свідомо
            s.RowVersion = DbValues.RowVersion;
            ModelState.Remove("Screening.RowVersion");
            ModelState.AddModelError(string.Empty,
                "Цей сеанс щойно змінив інший користувач. Нижче показано значення з бази. " +
                "Натисніть «Зберегти» ще раз, щоб записати ваші зміни, або «Скасувати».");
            await LoadHallsAsync();
            return Page();
        }
    }

    private async Task LoadHallsAsync() =>
        ViewData["HallOptions"] = new SelectList(await _db.Halls.OrderBy(h => h.Name).ToListAsync(), "Id", "Name", Screening.HallId);
}
