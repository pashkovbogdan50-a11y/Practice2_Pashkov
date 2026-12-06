namespace CinemaSite.Models;

/// <summary>Сховище сеансів у пам'яті (до підключення бази даних у день 6).</summary>
public static class ScreeningStore
{
    private static readonly object _lock = new();
    private static int _nextId = 8;
    private static readonly List<Screening> _items = Seed();

    private static List<Screening> Seed()
    {
        var today = DateTime.Today;
        return new List<Screening>
        {
            new() { Id = 1, MovieTitle = "Дюна: Частина друга", HallName = "Зала 1 (IMAX)", StartTime = today.AddHours(18).AddMinutes(30), TicketPrice = 320m, FreeSeats = 0, Is3D = true },
            new() { Id = 2, MovieTitle = "Мавка. Справжній міф", HallName = "Зала 2", StartTime = today.AddHours(12), TicketPrice = 150m, FreeSeats = 47 },
            new() { Id = 3, MovieTitle = "Оппенгеймер", HallName = "Зала 3 (VIP)", StartTime = today.AddHours(20).AddMinutes(15), TicketPrice = 450m, FreeSeats = 6 },
            new() { Id = 4, MovieTitle = "Головоломка 2", HallName = "Зала 2", StartTime = today.AddDays(1).AddHours(10), TicketPrice = 135.5m, FreeSeats = 82, Is3D = true },
            new() { Id = 5, MovieTitle = "Довбуш", HallName = "Зала 1 (IMAX)", StartTime = today.AddDays(1).AddHours(19), TicketPrice = 280m, FreeSeats = 0 },
            new() { Id = 6, MovieTitle = "Інтерстеллар", HallName = "Зала 4", StartTime = today.AddDays(2).AddHours(21), TicketPrice = 199.99m, FreeSeats = 15 },
            new() { Id = 7, MovieTitle = "Аватар: Шлях води", HallName = "Зала 1 (IMAX)", StartTime = today.AddDays(3).AddHours(16).AddMinutes(45), TicketPrice = 350m, FreeSeats = 112, Is3D = true },
        };
    }

    public static readonly string[] Halls = { "Зала 1 (IMAX)", "Зала 2", "Зала 3 (VIP)", "Зала 4" };

    public static List<Screening> GetAll()
    {
        lock (_lock) return _items.OrderBy(s => s.StartTime).ToList();
    }

    public static Screening? Find(int id)
    {
        lock (_lock) return _items.FirstOrDefault(s => s.Id == id);
    }

    public static void Add(Screening s)
    {
        lock (_lock)
        {
            s.Id = _nextId++;
            _items.Add(s);
        }
    }

    public static void Update(Screening s)
    {
        lock (_lock)
        {
            var i = _items.FindIndex(x => x.Id == s.Id);
            if (i >= 0) _items[i] = s;
        }
    }

    /// <summary>Перевірка унікальності: у залі не може бути двох сеансів з однаковим часом початку.</summary>
    public static bool HallTimeTaken(string hall, DateTime start, int exceptId = 0)
    {
        lock (_lock) return _items.Any(s => s.Id != exceptId && s.HallName == hall && s.StartTime == start);
    }

    public static bool Remove(int id)
    {
        lock (_lock) return _items.RemoveAll(s => s.Id == id) > 0;
    }
}
