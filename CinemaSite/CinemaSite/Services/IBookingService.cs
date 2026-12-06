using CinemaSite.Models;

namespace CinemaSite.Services;

public interface IBookingService
{
    Task<ServiceResult> BookAsync(int screeningId, string userId, int seats);
    Task<List<Booking>> GetForUserAsync(string userId);
    Task<ServiceResult> CancelAsync(int bookingId, string userId);
    Task<Dictionary<string, int>> CountByUserAsync();
}
