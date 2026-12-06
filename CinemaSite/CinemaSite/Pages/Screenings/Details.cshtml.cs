using CinemaSite.Models;
using CinemaSite.Services;
using System.Security.Claims;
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

    // Іменований обробник: бронювання місць (потрібен вхід; правила – у BookingService)
    public async Task<IActionResult> OnPostBookAsync(int id, int seats, [FromServices] IBookingService bookings)
    {
        // Атрибути [Authorize] на окремих обробниках Razor Pages не діють, тому перевіряємо тут:
        // Challenge() перенаправить на сторінку входу
        if (User.Identity?.IsAuthenticated != true) return Challenge();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var r = await bookings.BookAsync(id, userId, seats);
        if (r.Ok) TempData["Message"] = $"Заброньовано місць: {seats}. Бронювання – на сторінці «Мої квитки».";
        else TempData["Error"] = r.Error;
        return RedirectToPage(new { id });
    }
}
