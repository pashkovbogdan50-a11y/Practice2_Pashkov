using System.Security.Claims;
using CinemaSite.Models;
using CinemaSite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages;

// Доступ лише після входу: конвенція AuthorizePage("/MyTickets") у Program.cs
public class MyTicketsModel : PageModel
{
    private readonly IBookingService _bookings;
    private readonly IScreeningService _screenings;
    public MyTicketsModel(IBookingService bookings, IScreeningService screenings) { _bookings = bookings; _screenings = screenings; }

    public List<Booking> Bookings { get; private set; } = new();
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public bool CanCancel(Booking b) => b.Screening != null && _screenings.IsSaleOpen(b.Screening);

    public async Task OnGetAsync() => Bookings = await _bookings.GetForUserAsync(UserId);

    public async Task<IActionResult> OnPostCancelAsync(int id)
    {
        var r = await _bookings.CancelAsync(id, UserId);
        if (r.Ok) TempData["Message"] = "Бронювання скасовано, місця повернуто в продаж.";
        else TempData["Error"] = r.Error;
        return RedirectToPage();
    }
}
