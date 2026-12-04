using Logic.DTOs;
using Logic.Models;

namespace Logic.Interfaces
{
    public interface ISeriesRepository
    {
        Task DeleteUserSeriesByIdsAsync(int userId, int seriesId);
        Task<bool> DoesSeriesExist(int seriesId);
        Task<Series> GetSeriesByIdsAsync(int userId, int seriesId);
        Task<Series?> GetSeriesByIdAsync(int seriesId);
        Task<List<Series>> GetSeriesByUserIdAsync(int userId);
        Task<List<Series>> GetUnfollowedSeriesByUserIdAsync(int userId);
        Task<Series> PostSeriesAsync(string title);
        Task PostUserSeriesAsync(int userId, int seriesId);
        Task UpdateChaptersReadAsync(int userId, int seriesId, int chaptersRead);
        Task UpdateSeriesAsync(int userId, UpdateSeries series);
    }
}