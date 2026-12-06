using CinemaSite.Data;
using CinemaSite.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Services;

public class HallService : IHallService
{
    private readonly AppDbContext _db;
    private readonly ILogger<HallService> _log;
    public HallService(AppDbContext db, ILogger<HallService> log) { _db = db; _log = log; }

    public Task<List<HallSummary>> GetSummariesAsync() =>
        _db.Halls.OrderBy(h => h.Name)
           .Select(h => new HallSummary(h.Id, h.Name, h.Seats, h.Is3D, h.Screenings.Count)).ToListAsync();

    public Task<List<Hall>> GetAllAsync() => _db.Halls.AsNoTracking().OrderBy(h => h.Name).ToListAsync();
    public Task<Hall?> GetAsync(int id) => _db.Halls.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id);
    public Task<Hall?> GetWithScreeningsAsync(int id) =>
        _db.Halls.Include(h => h.Screenings.OrderBy(s => s.StartTime)).AsNoTracking().FirstOrDefaultAsync(h => h.Id == id);
    public Task<Hall?> GetForUpdateAsync(int id) => _db.Halls.FirstOrDefaultAsync(h => h.Id == id);
    public Task<int> CountScreeningsAsync(int hallId) => _db.Screenings.CountAsync(s => s.HallId == hallId);

    private async Task<bool> NameTakenAsync(Hall h) =>
        await _db.Halls.AnyAsync(x => x.Id != h.Id && x.Name == h.Name.Trim());

    public async Task<ServiceResult> CreateAsync(Hall h)
    {
        if (await NameTakenAsync(h)) return ServiceResult.Fail("Зала з такою назвою вже існує.", "Name");
        h.Name = h.Name.Trim();
        _db.Halls.Add(h);
        await _db.SaveChangesAsync();
        _log.LogInformation("Додано залу {Id} «{Name}»", h.Id, h.Name);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> SaveAsync(Hall h)
    {
        if (await NameTakenAsync(h)) return ServiceResult.Fail("Зала з такою назвою вже існує.", "Name");
        h.Name = h.Name.Trim();
        await _db.SaveChangesAsync();
        _log.LogInformation("Змінено залу {Id} «{Name}»", h.Id, h.Name);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var h = await _db.Halls.FindAsync(id);
        if (h == null) return ServiceResult.Fail("Залу не знайдено.");
        int count = await CountScreeningsAsync(id);
        if (count > 0)
        {
            _log.LogWarning("Спроба видалити залу {Id} з {Count} сеансами відхилена", id, count);
            return ServiceResult.Fail($"Залу «{h.Name}» не можна видалити: у ній {count} сеанс(ів). Спочатку видаліть або перенесіть сеанси.");
        }
        try
        {
            _db.Halls.Remove(h);
            await _db.SaveChangesAsync();
            _log.LogInformation("Видалено залу {Id} «{Name}»", id, h.Name);
            return ServiceResult.Success();
        }
        catch (DbUpdateException ex)
        {
            _log.LogError(ex, "Помилка БД під час видалення зали {Id}", id);
            return ServiceResult.Fail("Не вдалося видалити залу: на неї посилаються сеанси.");
        }
    }
}
