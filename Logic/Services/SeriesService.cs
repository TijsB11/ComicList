using Logic.Models;
using Logic.Interfaces;
using Logic.DTOs;

namespace Logic.Services
{
    public class SeriesService
    {
        private readonly ISeriesRepository _seriesRepository;
        private readonly IUserRepository _userRepository;

        public SeriesService(ISeriesRepository seriesRepository, IUserRepository userRepository)
        {
            _seriesRepository = seriesRepository;
            _userRepository = userRepository;
        }

        public async Task<Series> MakeNewSeriesAsync(string title)
        {
            Series series = await _seriesRepository.PostSeriesAsync(title);

            return series;
        }

        public async Task UpdateSeriesAsync(int userId, UpdateSeries series)
        {
            if (!await _seriesRepository.DoesSeriesExist(series.SeriesId))
                throw new Exception("Series not found");

            await _seriesRepository.UpdateSeriesAsync(userId, series);
        }

        public async Task ConnectSeriesToUserAsync(int userId, int seriesId)
        {
            if (!await _seriesRepository.DoesSeriesExist(seriesId))
                throw new Exception("Series not found");
            if (!await _userRepository.DoesUserExist(userId))
                throw new Exception("User not found");

            List<Series> seriesList = await _seriesRepository.GetSeriesByUserIdAsync(userId);

            foreach (Series series in seriesList)
            {
                if (series.SeriesId == seriesId)
                {
                    throw new Exception("already connected");
                }
            }

            await _seriesRepository.PostUserSeriesAsync(userId, seriesId);
        }

        public async Task DisconnectSeriesToUserAsync(int userId, int seriesId)
        {
            if (!await _seriesRepository.DoesSeriesExist(seriesId))
                throw new Exception("Series not found");
            if (!await _userRepository.DoesUserExist(userId))
                throw new Exception("User not found");

            await _seriesRepository.DeleteUserSeriesByIdsAsync(userId, seriesId);
        }

        public async Task<List<Series>> GetAllSeriesByUserIdAsync(int userId)
        {
            if (!await _userRepository.DoesUserExist(userId))
                throw new Exception("User not found");

            List<Series> series = await _seriesRepository.GetSeriesByUserIdAsync(userId);

            return series;
        }

        public async Task UpdateChaptersReadAsync(int userId, int seriesId, int chaptersRead)
        {
            if (!await _seriesRepository.DoesSeriesExist(seriesId))
                throw new Exception("Series not found");
            if (!await _userRepository.DoesUserExist(userId))
                throw new Exception("User not found");

            await _seriesRepository.UpdateChaptersReadAsync(userId, seriesId, chaptersRead);
        }

        public async Task<Series> GetSeriesPageInformationAsync(int userId, int seriesId)
        {
            if (!await _userRepository.DoesUserExist(userId))
                throw new Exception("User not found");

            Series? series = await _seriesRepository.GetSeriesByIdsAsync(userId, seriesId);

            if (series == null)
            {
                throw new Exception("Series not found");
            }

            return series;
        }

        public async Task<List<Series>> GetAllNonFollowedSeriesAsync(int userId)
        {
            if (!await _userRepository.DoesUserExist(userId))
                throw new Exception("User not found");

           return await _seriesRepository.GetUnfollowedSeriesByUserIdAsync(userId);
        }
    }
}
