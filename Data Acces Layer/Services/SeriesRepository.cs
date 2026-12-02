using Data_Access.Data;
using Data_Access.Entities;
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

        public async Task<Series> PostSeriesAsync(string title)
        {
            DalSeries ds = await _context.DalSeries.FromSqlInterpolated(
                $"INSERT INTO series (title) VALUES ({title})").SingleAsync();

            Series series = new Series(ds.SeriesId, false, ds.Title, ds.Description, ds.Genre, ds.Rating, ds.Cover);

            return series;
        }

        public async Task UpdateSeriesAsync(int seriesId, string? title, string? description, string? genre, string? cover)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE series SET title = {title}, description = {description}, genre = {genre}, cover = {cover} WHERE series_id = {seriesId}");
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
            {
                return new List<Series>();
            }

            List<int> seriesIds = new List<int>();

            foreach (UserSeries us in userSeries)
            {
                seriesIds.Add(us.SeriesId);
            }

            List<DalSeries> dalSeries = await _context.DalSeries.FromSqlInterpolated(
                $"SELECT * FROM series WHERE series_id = ANY ({seriesIds.ToArray()})").ToListAsync();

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
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE users_series SET chapters_read = {chaptersRead}, last_read_at = {DateTime.UtcNow} WHERE user_id = {userId} AND series_id = {seriesId};");
        }

        public async Task<Series?> GetSeriesByIdAsync(int seriesId)
        {
            DalSeries? ds = await _context.DalSeries.FromSqlInterpolated(
                $"SELECT * FROM series WHERE series_id = {seriesId}").FirstOrDefaultAsync();

            if (ds == null)
            {
                throw new Exception("Series not found");
            }
            
            Series series = new Series(ds.SeriesId, false, ds.Title, ds.Description, ds.Genre, ds.Rating, ds.Cover);
            return series;
        }

        public async Task<Series> GetSeriesByIdsAsync(int userId, int seriesId)
        {
            DalSeries? ds = await _context.DalSeries.FromSqlInterpolated(
                $"SELECT * FROM series WHERE series_id = {seriesId}").FirstOrDefaultAsync();

            if (ds == null)
            {
                throw new Exception("Series not found");
            }

            UserSeries? us = await _context.UserSeries.FromSqlInterpolated(
                $"SELECT * FROM users_series WHERE user_id = {userId} AND series_id = {seriesId}").FirstOrDefaultAsync();
            
            if (us == null)
            {
                Series series = new Series(ds.SeriesId, false, ds.Title, ds.Description, ds.Genre, ds.Rating, ds.Cover);
                return series;
            }
            else
            {
                Series series = new Series(ds.SeriesId, true, ds.Title, ds.Description, ds.Genre, ds.Rating, ds.Cover, us.LastReadAt, us.ChaptersRead, us.Website, us.Notes, us.UserRating);
                return series;
            }
        }

        public async Task<List<Series>> GetUnfollowedSeriesByUserIdAsync(int userId)
        {
            List<DalSeries> dalSeries = await _context.DalSeries.FromSqlInterpolated(
                $" SELECT * FROM series s WHERE NOT EXISTS (SELECT 1 FROM users_series us WHERE us.series_id = s.series_id AND us.user_id = {userId})").ToListAsync();

            List<Series> series = new List<Series>();

            foreach(DalSeries ds in dalSeries)
            {
                series.Add(new Series(ds.SeriesId, false, ds.Title, ds.Description, ds.Genre, ds.Rating, ds.Cover));
            }

            return series;
        }
    }
}
