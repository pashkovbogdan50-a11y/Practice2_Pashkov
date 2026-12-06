using CinemaSite.Data;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Halls;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _db;
    public DeleteModel(AppDbContext db) => _db = db;

    public Hall Hall { get; set; } = default!;
    public int ScreeningCount { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var h = await _db.Halls.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (h == null) return NotFound();
        Hall = h;
        ScreeningCount = await _db.Screenings.CountAsync(s => s.HallId == id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var h = await _db.Halls.FindAsync(id);
        if (h == null) return RedirectToPage("Index");

        // Бізнес-правило: залу з сеансами видаляти не можна (у БД ще й FK з ON DELETE NO ACTION)
        int count = await _db.Screenings.CountAsync(s => s.HallId == id);
        if (count > 0)
        {
            TempData["Error"] = $"Залу «{h.Name}» не можна видалити: у ній {count} сеанс(ів). Спочатку видаліть або перенесіть сеанси.";
            return RedirectToPage("Index");
        }
        try
        {
            _db.Halls.Remove(h);
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Залу «{h.Name}» видалено.";
        }
        catch (DbUpdateException)
        {
            // Якщо сеанс додали між перевіркою та видаленням – спрацює обмеження FK
            TempData["Error"] = "Не вдалося видалити залу: на неї посилаються сеанси.";
        }
        return RedirectToPage("Index");
    }
}
