using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Screenings;

public class IndexModel : PageModel
{
    /// <summary>Список сеансів (поки що в пам'яті).</summary>
    public List<Screening> Screenings { get; set; } = new();

    // Підсумки, обчислені засобами LINQ
    public int TotalFreeSeats { get; private set; }
    public decimal AveragePrice { get; private set; }
    public int SoldOutCount { get; private set; }

    /// <param name="empty">?empty=true – показати порожній список (перевірка «Записів немає»).</param>
    public void OnGet(bool empty = false)
    {
        if (!empty)
        {
            var today = DateTime.Today;
            Screenings = new List<Screening>
            {
                new() { Id = 1, MovieTitle = "Дюна: Частина друга", HallName = "Зала 1 (IMAX)", StartTime = today.AddHours(18).AddMinutes(30), TicketPrice = 320m, FreeSeats = 0,  Is3D = true  },
                new() { Id = 2, MovieTitle = "Мавка. Справжній міф", HallName = "Зала 2",        StartTime = today.AddHours(12),               TicketPrice = 150m, FreeSeats = 47, Is3D = false },
                new() { Id = 3, MovieTitle = "Оппенгеймер",          HallName = "Зала 3 (VIP)",  StartTime = today.AddHours(20).AddMinutes(15), TicketPrice = 450m, FreeSeats = 6,  Is3D = false },
                new() { Id = 4, MovieTitle = "Головоломка 2",        HallName = "Зала 2",        StartTime = today.AddDays(1).AddHours(10),    TicketPrice = 135.5m, FreeSeats = 82, Is3D = true },
                new() { Id = 5, MovieTitle = "Довбуш",               HallName = "Зала 1 (IMAX)", StartTime = today.AddDays(1).AddHours(19),    TicketPrice = 280m, FreeSeats = 0,  Is3D = false },
                new() { Id = 6, MovieTitle = "Інтерстеллар",         HallName = "Зала 4",        StartTime = today.AddDays(2).AddHours(21),    TicketPrice = 199.99m, FreeSeats = 15, Is3D = false },
                new() { Id = 7, MovieTitle = "Аватар: Шлях води",    HallName = "Зала 1 (IMAX)", StartTime = today.AddDays(3).AddHours(16).AddMinutes(45), TicketPrice = 350m, FreeSeats = 112, Is3D = true },
            };
        }

        TotalFreeSeats = Screenings.Sum(s => s.FreeSeats);
        AveragePrice = Screenings.Any() ? Screenings.Average(s => s.TicketPrice) : 0m;
        SoldOutCount = Screenings.Count(s => s.IsSoldOut);
    }
}
