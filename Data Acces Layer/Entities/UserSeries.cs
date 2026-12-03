using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Data_Access.Entities
{
    public class UserSeries
    {
        [Key] public int UserSeriesId { get; set; }
        public int UserId { get; set; }
        public int SeriesId { get; set; }
        public DateTime? LastReadAt { get; set; }
        public int? ChaptersRead { get; set; }
        public string? Website {  get; set; }
        public string? Notes { get; set; }
        public int? UserRating { get; set; }

        public UserSeries(int userSeriesId, int userId, int seriesId, DateTime? lastReadAt, int? chaptersRead, string? website, string? notes, int? userRating)
        {
            this.UserSeriesId = userSeriesId;
            this.UserId = userId;
            this.SeriesId = seriesId;
            this.LastReadAt = lastReadAt;
            this.ChaptersRead = chaptersRead;
            this.Website = website;
            this.Notes = notes;
            this.UserRating = userRating;
        }

        public UserSeries(int userId, int seriesId, DateTime? lastReadAt, int? chaptersRead, string? website, string? notes, int? userRating)
        {
            this.UserId = userId;
            this.SeriesId = seriesId;
            this.LastReadAt = lastReadAt;
            this.ChaptersRead = chaptersRead;
            this.Website = website;
            this.Notes = notes;
            this.UserRating = userRating;
        }
    }
}
