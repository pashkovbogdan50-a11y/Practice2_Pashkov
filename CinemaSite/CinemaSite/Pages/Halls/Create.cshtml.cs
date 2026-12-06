using CinemaSite.Data;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Halls;

// Згенеровано: dotnet aspnet-codegenerator razorpage -m Hall -dc AppDbContext -udl; доопрацьовано
public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Hall Hall { get; set; } = new() { Seats = 100 };

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid && await _db.Halls.AnyAsync(h => h.Name == Hall.Name.Trim()))
            ModelState.AddModelError("Hall.Name", "Зала з такою назвою вже існує.");
        if (!ModelState.IsValid) return Page();

        Hall.Name = Hall.Name.Trim();
        _db.Halls.Add(Hall);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Залу «{Hall.Name}» додано.";
        return RedirectToPage("Index");
    }
}
