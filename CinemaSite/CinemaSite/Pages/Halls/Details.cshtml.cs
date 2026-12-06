using CinemaSite.Models;
using CinemaSite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Halls;

public class DetailsModel : PageModel
{
    private readonly IHallService _halls;
    public DetailsModel(IHallService halls) => _halls = halls;

    public Hall Hall { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var h = await _halls.GetWithScreeningsAsync(id);   // Include сеансів зали
        if (h == null) return NotFound();
        Hall = h;
        return Page();
    }
}
