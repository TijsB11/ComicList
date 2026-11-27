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
            await _dalSeriesService.PostSeries(title);
        }

        public async Task EditSeriesAsync(int seriesId, string? title, string? description, string? genre, string? cover)
        {
            await _dalSeriesService.UpdateSeries(seriesId, title, description, genre, cover);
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

            await _dalSeriesService.PostUserSeries(userId, seriesId);
        }

        List<Series> Series;
        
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

            dalSeries = dalSeries.OrderBy(s => s.SeriesId).ToList();
            userSeries = userSeries.OrderBy(s => s.SeriesId).ToList();

            int i = 0;

            foreach (DalSeries ds in dalSeries)
            {
                UserSeries us = userSeries[i];
                series.Add(new Series(ds.SeriesId, ds.Title, ds.Description, ds.Genre, ds.Rating, ds.Cover, us.LastReadAt, us.ChaptersRead, us.Website, us.Notes, us.UserRating));
                i++;
            }
            return series;
        }

        public async Task UpdateChaptersRead(int userId, int seriesId, int chaptersRead)
        {
            _dalSeriesService.UpdateChaptersRead(userId, seriesId, chaptersRead);
        }
    }
}
