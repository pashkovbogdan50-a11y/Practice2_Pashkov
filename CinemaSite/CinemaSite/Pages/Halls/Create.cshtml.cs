using CinemaSite.Models;
using CinemaSite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Halls;

// Згенеровано: dotnet aspnet-codegenerator razorpage -m Hall -dc AppDbContext -udl; доопрацьовано
public class CreateModel : PageModel
{
    private readonly IHallService _halls;
    public CreateModel(IHallService halls) => _halls = halls;

    [BindProperty]
    public Hall Hall { get; set; } = new() { Seats = 100 };

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var r = await _halls.CreateAsync(Hall);
        if (!r.Ok) { ModelState.AddModelError("Hall." + r.Field, r.Error!); return Page(); }
        TempData["Message"] = $"Залу «{Hall.Name}» додано.";
        return RedirectToPage("Index");
    }
}
