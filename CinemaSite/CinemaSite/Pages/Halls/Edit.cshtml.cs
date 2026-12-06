using CinemaSite.Data;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Halls;

public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db) => _db = db;

    public Hall Hall { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var h = await _db.Halls.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (h == null) return NotFound();
        Hall = h;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var h = await _db.Halls.FindAsync(id);
        if (h == null) return NotFound();
        Hall = h;
        // TryUpdateModelAsync: беремо з форми лише Name, Seats, Is3D
        bool ok = await TryUpdateModelAsync(h, "Hall", x => x.Name, x => x.Seats, x => x.Is3D);
        if (ok && await _db.Halls.AnyAsync(x => x.Id != id && x.Name == h.Name.Trim()))
        {
            ModelState.AddModelError("Hall.Name", "Зала з такою назвою вже існує.");
            ok = false;
        }
        if (!ok) return Page();
        h.Name = h.Name.Trim();
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Зміни в залі «{h.Name}» збережено.";
        return RedirectToPage("Index");
    }
}
