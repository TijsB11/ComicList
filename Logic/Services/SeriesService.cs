using System;
using System.Collections.Generic;
using System.Text;

using Data_Access.Services;
using Data_Access.Entities;
using Logic.Models;

namespace Logic.Services
{
    public class SeriesService
    {
        private readonly DalSeriesService _dalSeriesService;
        public SeriesService(DalSeriesService dalSeriesService)
        {
            _dalSeriesService = dalSeriesService;
        }

        public async Task MakeNewSeriesAsync(string title)
        {
            await _dalSeriesService.PostSeriesAsync(title);
        }

        public async Task EditSeriesAsync(int seriesId, string? title, string? description, string? genre, string? cover)
        {
            await _dalSeriesService.UpdateSeriesAsync(seriesId, title, description, genre, cover);
        }

        public async Task ConnectSeriesToUserAsync(int userId, int seriesId)
        {
            List<UserSeries> dalseries = await _dalSeriesService.GetUserSeriesByUserIdAsync(userId);

            bool alreadyConnected = false;

            foreach (UserSeries series in dalseries)
            {
                if (series.SeriesId == seriesId)
                {
                    alreadyConnected = true;
                    break;
                }
            }

            if (alreadyConnected)
            {
                throw new Exception("already connected");
            }

            await _dalSeriesService.PostUserSeriesAsync(userId, seriesId);
        }

        public async Task DisconnectSeriesToUserAsync(int userId, int seriesId)
        {
            await _dalSeriesService.DeleteUserSeriesByIds(userId, seriesId);
        }

        public async Task<List<Series>> GetAllSeriesByUserIdAsync(int userId)
        {
            List<UserSeries> userSeries = await _dalSeriesService.GetUserSeriesByUserIdAsync(userId);

            if (userSeries.Count == 0)
            {
                return new List<Series>();
            }

            List<int> seriesIds = new List<int>();

            foreach (UserSeries us in userSeries)
            {
                seriesIds.Add(us.SeriesId);
            }

            List<DalSeries> dalSeries = await _dalSeriesService.GetMultipleSeriesByIdAsync(seriesIds);

            List<Series> series = new List<Series>();

            dalSeries = dalSeries.OrderBy(ds => ds.SeriesId).ToList();
            userSeries = userSeries.OrderBy(us => us.SeriesId).ToList();

            int i = 0;

            foreach (DalSeries ds in dalSeries)
            {
                UserSeries us = userSeries[i];
                series.Add(new Series(ds.SeriesId, true, ds.Title, ds.Description, ds.Genre, ds.Rating, ds.Cover, us.LastReadAt, us.ChaptersRead, us.Website, us.Notes, us.UserRating));
                i++;
            }
            return series;
        }

        public async Task UpdateChaptersReadAsync(int userId, int seriesId, int chaptersRead)
        {
            await _dalSeriesService.UpdateChaptersReadAsync(userId, seriesId, chaptersRead);
        }

        public async Task<Series> GetSeriesPageInformationAsync(int userId, int seriesId)
        {
            DalSeries? ds = await _dalSeriesService.GetSeriesByIdAsync(seriesId);

            if (ds == null)
            {
                throw new Exception("Series not found");
            }

            UserSeries? us = await _dalSeriesService.GetUserSeriesByIdsAsync(userId, seriesId);

            if (us == null)
            {
                Series series = new Series(ds.SeriesId, false, ds.Title, ds.Description, ds.Genre, ds.Rating, ds.Cover, null, null, null, null, null);
                return series;
            }
            else
            {
                Series series = new Series(ds.SeriesId, true, ds.Title, ds.Description, ds.Genre, ds.Rating, ds.Cover, us.LastReadAt, us.ChaptersRead, us.Website, us.Notes, us.UserRating);
                return series;
            }
        }
    }
}
