using System;
using System.Collections.Generic;
using System.Text;

using Logic.Models;
using Logic.Interfaces;

namespace Logic.Services
{
    public class SeriesService
    {
        private readonly ISeriesRepository _seriesRepository;
        public SeriesService(ISeriesRepository iSeriesRepository)
        {
            _seriesRepository = iSeriesRepository;
        }

        public async Task<Series> MakeNewSeriesAsync(string title)
        {
            Series series = await _seriesRepository.PostSeriesAsync(title);

            return series;
        }

        public async Task EditSeriesAsync(int seriesId, string? title, string? description, string? genre, string? cover)
        {
            await _seriesRepository.UpdateSeriesAsync(seriesId, title, description, genre, cover);
        }

        public async Task ConnectSeriesToUserAsync(int userId, int seriesId)
        {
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
            await _seriesRepository.DeleteUserSeriesByIdsAsync(userId, seriesId);
        }

        public async Task<List<Series>> GetAllSeriesByUserIdAsync(int userId)
        {
            List<Series> series = await _seriesRepository.GetSeriesByUserIdAsync(userId);
            return series;
        }

        public async Task UpdateChaptersReadAsync(int userId, int seriesId, int chaptersRead)
        {
            await _seriesRepository.UpdateChaptersReadAsync(userId, seriesId, chaptersRead);
        }

        public async Task<Series> GetSeriesPageInformationAsync(int userId, int seriesId)
        {
            Series? series = await _seriesRepository.GetSeriesByIdsAsync(userId, seriesId);

            if (series == null)
            {
                throw new Exception("Series not found");
            }

            return series;
        }

        public async Task<List<Series>> GetAllNonFollowedSeriesAsync(int userId)
        {
            List<Series> series = await _seriesRepository.GetUnfollowedSeriesByUserIdAsync(userId);

            return series;
        }
    }
}
