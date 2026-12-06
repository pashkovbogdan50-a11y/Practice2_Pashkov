using CinemaSite.Data;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Screenings;

// Основу згенеровано: dotnet aspnet-codegenerator razorpage -m Screening -dc AppDbContext -udl
// Доопрацьовано: Include(Hall), повідомлення TempData, обробка помилки бази.
public class DeleteModel : PageModel
{
    private readonly AppDbContext _db;
    public DeleteModel(AppDbContext db) => _db = db;

    public Screening Screening { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await _db.Screenings.Include(x => x.Hall).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) return NotFound();
        Screening = s;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var s = await _db.Screenings.FindAsync(id);
        if (s == null)
        {
            // Запис уже видалив хтось інший – не падаємо, а повідомляємо
            TempData["Error"] = "Сеанс не знайдено: можливо, його вже видалено.";
            return RedirectToPage("Index");
        }
        try
        {
            _db.Screenings.Remove(s);
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Сеанс «{s.MovieTitle}» ({s.StartTime:dd.MM.yyyy HH:mm}) видалено.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Не вдалося видалити сеанс через помилку бази даних.";
        }
        return RedirectToPage("Index");
    }
}
