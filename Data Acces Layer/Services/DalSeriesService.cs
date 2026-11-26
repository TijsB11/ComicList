using Data_Access.Data;
using Data_Access.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data_Access.Services
{
    public class DalSeriesService
    {
        private readonly ComicListContext _context;
        public DalSeriesService(ComicListContext context)
        {
            _context = context;
        }

        public async Task PostSeries(string title)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO series (title) VALUES ({title})"
            );
        }
        public async Task UpdateSeries(int seriesId, string? title, string? description, string? genre, string? cover)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE series SET title = {title}, description = {description}, genre = {genre}, cover = {cover} WHERE series_id = {seriesId}"
            );
        }
        public async Task<List<UserSeries>> GetSeriesByUserIdAsync(int userId)
        {
            List<UserSeries> seriesId = await _context.UserSeries.FromSqlInterpolated(
            $"SELECT * FROM users_series WHERE user_id = {userId}").ToListAsync();
            return seriesId;
        }

        public async Task PostUserSeries(int userId, int seriesId)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO users_series (user_id, series_id) VALUES ({userId}, {seriesId})"
            );
        }
    }
}
