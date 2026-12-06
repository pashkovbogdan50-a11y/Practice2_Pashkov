using CinemaSite.Models;
using CinemaSite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Halls;

public class EditModel : PageModel
{
    private readonly IHallService _halls;
    public EditModel(IHallService halls) => _halls = halls;

    public Hall Hall { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var h = await _halls.GetAsync(id);
        if (h == null) return NotFound();
        Hall = h;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var h = await _halls.GetForUpdateAsync(id);
        if (h == null) return NotFound();
        Hall = h;
        // TryUpdateModelAsync: беремо з форми лише Name, Seats, Is3D
        if (!await TryUpdateModelAsync(h, "Hall", x => x.Name, x => x.Seats, x => x.Is3D)) return Page();
        var r = await _halls.SaveAsync(h);
        if (!r.Ok) { ModelState.AddModelError("Hall." + r.Field, r.Error!); return Page(); }
        TempData["Message"] = $"Зміни в залі «{h.Name}» збережено.";
        return RedirectToPage("Index");
    }
}
