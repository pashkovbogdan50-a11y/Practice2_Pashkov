using CinemaSite.Models;
using CinemaSite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Halls;

public class DeleteModel : PageModel
{
    private readonly IHallService _halls;
    public DeleteModel(IHallService halls) => _halls = halls;

    public Hall Hall { get; set; } = default!;
    public int ScreeningCount { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var h = await _halls.GetAsync(id);
        if (h == null) return NotFound();
        Hall = h;
        ScreeningCount = await _halls.CountScreeningsAsync(id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var h = await _halls.GetAsync(id);
        var r = await _halls.DeleteAsync(id);   // правило «не видаляти залу з сеансами» – у сервісі
        if (r.Ok) TempData["Message"] = $"Залу «{h?.Name}» видалено.";
        else TempData["Error"] = r.Error;
        return RedirectToPage("Index");
    }
}
