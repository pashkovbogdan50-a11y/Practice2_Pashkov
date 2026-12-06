using CinemaSite.Data;
using CinemaSite.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Services;

public class BookingService : IBookingService
{
    private readonly AppDbContext _db;
    private readonly IScreeningService _screenings;
    private readonly ILogger<BookingService> _log;
    private readonly TimeProvider _clock;

    public BookingService(AppDbContext db, IScreeningService screenings, ILogger<BookingService> log, TimeProvider clock)
    { _db = db; _screenings = screenings; _log = log; _clock = clock; }

    public async Task<ServiceResult> BookAsync(int screeningId, string userId, int seats)
    {
        if (seats is < 1 or > 10) return ServiceResult.Fail("Можна забронювати від 1 до 10 місць.");
        var s = await _db.Screenings.FindAsync(screeningId);
        if (s == null) return ServiceResult.Fail("Сеанс не знайдено.");
        if (!_screenings.IsSaleOpen(s))
            return ServiceResult.Fail("Продаж на цей сеанс уже закрито.");
        if (s.FreeSeats < seats)
            return ServiceResult.Fail(s.FreeSeats == 0 ? "Вільних місць немає – аншлаг." : $"Залишилось лише {s.FreeSeats} місць.");

        s.FreeSeats -= seats;                                        // FreeSeats і бронювання – в одній транзакції SaveChanges
        _db.Bookings.Add(new Booking { ScreeningId = s.Id, UserId = userId, Seats = seats, CreatedAt = _clock.GetLocalNow().DateTime });
        await _db.SaveChangesAsync();
        _log.LogInformation("Бронювання: сеанс {Id}, місць {Seats}, користувач {User}", s.Id, seats, userId);
        return ServiceResult.Success();
    }

    public Task<List<Booking>> GetForUserAsync(string userId) =>
        _db.Bookings.Include(b => b.Screening!).ThenInclude(s => s.Hall)
            .Where(b => b.UserId == userId)                          // лише власні бронювання
            .OrderBy(b => b.Screening!.StartTime).AsNoTracking().ToListAsync();

    public async Task<ServiceResult> CancelAsync(int bookingId, string userId)
    {
        // Шукаємо за Id І власником: чуже бронювання скасувати не можна, навіть знаючи його Id
        var b = await _db.Bookings.Include(x => x.Screening).FirstOrDefaultAsync(x => x.Id == bookingId && x.UserId == userId);
        if (b == null) return ServiceResult.Fail("Бронювання не знайдено.");
        b.Screening!.FreeSeats += b.Seats;                           // повертаємо місця
        _db.Bookings.Remove(b);
        await _db.SaveChangesAsync();
        _log.LogInformation("Скасовано бронювання {Id} користувачем {User}", bookingId, userId);
        return ServiceResult.Success();
    }

    public Task<Dictionary<string, int>> CountByUserAsync() =>
        _db.Bookings.GroupBy(b => b.UserId).Select(g => new { g.Key, N = g.Sum(b => b.Seats) })
           .ToDictionaryAsync(x => x.Key, x => x.N);
}
