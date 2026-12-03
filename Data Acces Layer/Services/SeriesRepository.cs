using Data_Access.Data;
using Data_Access.Entities;
using Logic.DTOs;
using Logic.Interfaces;
using Logic.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Data_Access.Services
{
    public class SeriesRepository : ISeriesRepository
    {
        private readonly ComicListContext _context;
        public SeriesRepository(ComicListContext context)
        {
            _context = context;
        }

        //private converters
        private Series ConvertToSeries(SeriesRepo dalSeries)
        {
            return new Series(dalSeries.SeriesId, false, dalSeries.Title, dalSeries.Description, dalSeries.Genre, dalSeries.Rating, dalSeries.Cover);
        }

        private Series ConvertToSeries(SeriesRepo dalSeries, UserSeries? userSeries = null)
        {
            if (userSeries == null)
                return ConvertToSeries(dalSeries);

            return new Series(dalSeries.SeriesId, true, dalSeries.Title, dalSeries.Description, dalSeries.Genre, dalSeries.Rating, dalSeries.Cover, userSeries.LastReadAt, userSeries.ChaptersRead, userSeries.Website, userSeries.Notes, userSeries.UserRating);
        }

        private Series ConvertToSeries(UpdateSeries updateSeries)
        {
            return new Series(updateSeries.SeriesId, false, updateSeries.Title, updateSeries.Description, updateSeries.Genre, updateSeries.Rating, updateSeries.Cover);
        }

        private SeriesRepo ConvertToDalSeries(Series series)
        {
            return new SeriesRepo(series.SeriesId, series.Title, series.Description, series.Genre, series.Rating, series.Cover);
        }

        private UserSeries ConvertToUserSeries(int userId, Series series)
        {
            return new UserSeries(userId, series.SeriesId, series.LastReadAt, series.ChaptersRead, series.Website, series.Notes, series.UserRating);
        }

        //public methods
        public async Task<bool> DoesSeriesExist(int seriesId)
        {
            SeriesRepo? seriesRepo = await _context.DalSeries.FromSqlInterpolated(
                $"SELECT * FROM series WHERE series_id = {seriesId}").FirstOrDefaultAsync();

            if (seriesRepo == null)
                return false;
            return true;
        }
        public async Task<Series> PostSeriesAsync(string title)
        {
            return ConvertToSeries(_context.DalSeries.FromSqlInterpolated(
                $"INSERT INTO series (title) VALUES ({title}) RETURNING *").AsEnumerable().Single());
        }

        public async Task UpdateSeriesAsync(UpdateSeries series)
        {
            Series dalSeries = ConvertToSeries(series);
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE series SET title = {dalSeries.Title}, description = {dalSeries.Description}, genre = {dalSeries.Genre}, cover = {dalSeries.Cover} WHERE series_id = {dalSeries.SeriesId}");
        }

        public async Task PostUserSeriesAsync(int userId, int seriesId)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO users_series (user_id, series_id, chapters_read) VALUES ({userId}, {seriesId}, 0)");
        }

        public async Task DeleteUserSeriesByIdsAsync(int userId, int seriesId)
        {
            int affectedRows = await _context.Database.ExecuteSqlInterpolatedAsync(
                $"DELETE FROM users_series WHERE user_id = {userId} AND series_id = {seriesId}");
        }

        public async Task<List<Series>> GetSeriesByUserIdAsync(int userId)
        {
            List<UserSeries> userSeries = await _context.UserSeries.FromSqlInterpolated(
                $"SELECT * FROM users_series WHERE user_id = {userId}").ToListAsync();

            if (userSeries.Count == 0)
                return new List<Series>();

            List<int> seriesIds = new List<int>();

            foreach (UserSeries us in userSeries)
                seriesIds.Add(us.SeriesId);

            List<SeriesRepo> dalSeries = await _context.DalSeries.FromSqlInterpolated(
                $"SELECT * FROM series WHERE series_id = ANY ({seriesIds.ToArray()})").ToListAsync();

            List<Series> series = new List<Series>();

            dalSeries = dalSeries.OrderBy(ds => ds.SeriesId).ToList();
            userSeries = userSeries.OrderBy(us => us.SeriesId).ToList();

            int i = 0;

            foreach (SeriesRepo dalseries in dalSeries)
            {
                series.Add(ConvertToSeries(dalseries, userSeries[i]));
                i++;
            }

            return series;
        }

        public async Task UpdateChaptersReadAsync(int userId, int seriesId, int chaptersRead)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE users_series SET chapters_read = {chaptersRead}, last_read_at = {DateTime.UtcNow} WHERE user_id = {userId} AND series_id = {seriesId};");
        }

        public async Task<Series?> GetSeriesByIdAsync(int seriesId)
        {
            SeriesRepo? dalSeries = await _context.DalSeries.FromSqlInterpolated(
                $"SELECT * FROM series WHERE series_id = {seriesId}").FirstOrDefaultAsync();

            if (dalSeries == null)
                throw new Exception("Series not found");
            
            return ConvertToSeries(dalSeries);
        }

        public async Task<Series> GetSeriesByIdsAsync(int userId, int seriesId)
        {
            SeriesRepo? dalSeries = await _context.DalSeries.FromSqlInterpolated(
                $"SELECT * FROM series WHERE series_id = {seriesId}").FirstOrDefaultAsync();

            if (dalSeries == null)
                throw new Exception("Series not found");

            UserSeries? userSeries = await _context.UserSeries.FromSqlInterpolated(
                $"SELECT * FROM users_series WHERE user_id = {userId} AND series_id = {seriesId}").FirstOrDefaultAsync();

            return ConvertToSeries(dalSeries, userSeries);
        }

        public async Task<List<Series>> GetUnfollowedSeriesByUserIdAsync(int userId)
        {
            List<SeriesRepo> dalSeries = await _context.DalSeries.FromSqlInterpolated(
                $" SELECT * FROM series s WHERE NOT EXISTS (SELECT 1 FROM users_series userSeries WHERE userSeries.series_id = s.series_id AND userSeries.user_id = {userId})").ToListAsync();

            List<Series> series = new List<Series>();

            foreach(SeriesRepo dalseries in dalSeries)
                series.Add(ConvertToSeries(dalseries));

            return series;
        }
    }
}
