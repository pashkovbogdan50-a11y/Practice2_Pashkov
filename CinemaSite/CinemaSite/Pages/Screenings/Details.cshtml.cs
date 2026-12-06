using CinemaSite.Models;
using CinemaSite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Screenings;

public class DetailsModel : PageModel
{
    private readonly IScreeningService _service;
    public DetailsModel(IScreeningService service) => _service = service;

    public Screening Screening { get; private set; } = default!;
    public bool SaleOpen { get; private set; }
    public DateTime SalesCloseAt { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await _service.GetAsync(id);
        if (s == null) return NotFound();
        Screening = s;
        SaleOpen = _service.IsSaleOpen(s);
        SalesCloseAt = _service.SalesCloseAt(s);
        return Page();
    }

    // Іменований обробник: купівля квитка (правила – у сервісі)
    public async Task<IActionResult> OnPostBuyAsync(int id)
    {
        var r = await _service.BuyTicketAsync(id);
        if (r.Ok) TempData["Message"] = "Квиток куплено.";
        else TempData["Error"] = r.Error;
        return RedirectToPage(new { id });
    }
}
