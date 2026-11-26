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
            List<UserSeries> dalseries = await _dalSeriesService.GetSeriesByUserIdAsync(userId);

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
        /*
        public async Task<List<DalSeries?>> GetAllSeriesByUserIdAsync(int userId)
        {
            //Maak lijst aan van series ids
            List<int> seriesId = 
            //Lijst maken van alle series en opsturen
        }
        */
    }
}
