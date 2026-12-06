using CinemaSite.Models;

namespace CinemaSite.Services;

public interface IHallService
{
    Task<List<HallSummary>> GetSummariesAsync();
    Task<List<Hall>> GetAllAsync();
    Task<Hall?> GetAsync(int id);
    Task<Hall?> GetWithScreeningsAsync(int id);
    Task<Hall?> GetForUpdateAsync(int id);
    Task<int> CountScreeningsAsync(int hallId);
    Task<ServiceResult> CreateAsync(Hall hall);
    Task<ServiceResult> SaveAsync(Hall tracked);
    Task<ServiceResult> DeleteAsync(int id);
}

public record HallSummary(int Id, string Name, int Seats, bool Is3D, int ScreeningCount);
