using Data_Access.Data;
using Data_Access.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Data_Access.Services
{
    public class DalSeriesService
    {
        private readonly ComicListContext _context;
        public DalSeriesService(ComicListContext context)
        {
            _context = context;
        }

        public async Task PostSeriesAsync(string title)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO series (title) VALUES ({title})");
        }

        public async Task UpdateSeriesAsync(int seriesId, string? title, string? description, string? genre, string? cover)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE series SET title = {title}, description = {description}, genre = {genre}, cover = {cover} WHERE series_id = {seriesId}");
        }

        public async Task PostUserSeriesAsync(int userId, int seriesId)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO users_series (user_id, series_id, chapters_read, last_read_at) VALUES ({userId}, {seriesId}, 0, {DateTime.UtcNow})");
        }

        public async Task DeleteUserSeriesByIds(int userId, int seriesId)
        {
            int affectedRows = await _context.Database.ExecuteSqlInterpolatedAsync(
            $"DELETE FROM users_series WHERE user_id = {userId} AND series_id = {seriesId}");

            Console.WriteLine($"userId: {userId} seriesId: {seriesId}");
            Console.WriteLine($"Verwijderde records: {affectedRows}");
        }

        public async Task<List<UserSeries>> GetUserSeriesByUserIdAsync(int userId)
        {
            List<UserSeries> userSeries = await _context.UserSeries.FromSqlInterpolated(
            $"SELECT * FROM users_series WHERE user_id = {userId}").ToListAsync();
            return userSeries;
        }

        public async Task<List<DalSeries>> GetMultipleSeriesByIdAsync(List<int> serieIds)
        {
            List<DalSeries> dalSeries = await _context.DalSeries.FromSqlInterpolated(
            $"SELECT * FROM series WHERE series_id = ANY ({serieIds.ToArray()})").ToListAsync();
            return dalSeries;
        }

        public async Task UpdateChaptersReadAsync(int userId, int seriesId, int chaptersRead)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE users_series SET chapters_read = {chaptersRead}, last_read_at = {DateTime.UtcNow} WHERE user_id = {userId} AND series_id = {seriesId};" );
        }

        public async Task<DalSeries?> GetSeriesByIdAsync(int seriesId)
        {
            DalSeries? dalSeries = await _context.DalSeries.FromSqlInterpolated(
            $"SELECT * FROM series WHERE series_id = {seriesId}").FirstOrDefaultAsync();
            return dalSeries;
        }

        public async Task<UserSeries?> GetUserSeriesByIdsAsync(int userId, int seriesId)
        {
            UserSeries? userSeries = await _context.UserSeries.FromSqlInterpolated(
            $"SELECT * FROM users_series WHERE user_id = {userId} AND series_id = {seriesId}").FirstOrDefaultAsync();
            return userSeries;
        }
    }
}
