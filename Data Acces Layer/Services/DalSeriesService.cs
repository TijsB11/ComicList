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
        public async Task UpdateSeries(int seriesId, string? title, string? description, string? genre, DateOnly? publishDate, string? cover)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE series SET title = {title}, description = {description}, genre = {genre}, publish_date = {publishDate}, cover = {cover} WHERE series_id = {seriesId}"
            );
        }
        /*
        public async Task<DalSeries?> GetSeriesIdByUserIdAsync(int userId)
        {
            List<int> seriesId = await _context.Series.FromSqlInterpolated(
            $"SELECT series_id FROM users_series WHERE user_id = {userId}").ToListAsync();
            return seriesId;
        }*/
    }
}
