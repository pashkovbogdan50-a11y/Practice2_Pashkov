using CinemaSite.Models;
using CinemaSite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Screenings;

// Основу згенеровано scaffolding'ом; доопрацьовано: сервіс, TempData, обробка помилок
public class DeleteModel : PageModel
{
    private readonly IScreeningService _service;
    public DeleteModel(IScreeningService service) => _service = service;

    public Screening Screening { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await _service.GetAsync(id);
        if (s == null) return NotFound();
        Screening = s;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var s = await _service.GetAsync(id);
        var r = await _service.DeleteAsync(id);
        if (r.Ok) TempData["Message"] = $"Сеанс «{s?.MovieTitle}» ({s?.StartTime:dd.MM.yyyy HH:mm}) видалено.";
        else TempData["Error"] = r.Error;
        return RedirectToPage("Index");
    }
}
