using CinemaSite.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Data;

/// <summary>Ініціалізатор: застосовує міграції і додає дані, якщо таблиці порожні.</summary>
public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        db.Database.Migrate();

        if (!db.Halls.Any())
        {
            db.Halls.AddRange(
                new Hall { Name = "Зала 1 (IMAX)", Seats = 220, Is3D = true },
                new Hall { Name = "Зала 2", Seats = 120, Is3D = true },
                new Hall { Name = "Зала 3 (VIP)", Seats = 24 },
                new Hall { Name = "Зала 4", Seats = 80 });
            db.SaveChanges();
        }

        if (!db.Screenings.Any())
        {
            var hall = db.Halls.OrderBy(h => h.Id).First();
            var start = DateTime.Today.AddDays(1).AddHours(18);
            db.Screenings.AddRange(
                new Screening { MovieTitle = "Демонстраційний сеанс 1", HallId = hall.Id, StartTime = start, TicketPrice = 150, FreeSeats = 100 },
                new Screening { MovieTitle = "Демонстраційний сеанс 2", HallId = hall.Id, StartTime = start.AddHours(3), TicketPrice = 180, FreeSeats = 100 });
            db.SaveChanges();
        }
    }
}
