namespace Logic.Models
{
    public class Series
    {
        public int SeriesId { get; set; }
        public bool Connected { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string? Genre { get; set; }
        public int? Rating { get; set; }
        public string? Cover { get; set; }
        public DateTime? LastReadAt { get; set; }
        public int? ChaptersRead { get; set; }
        public string? Website { get; set; }
        public string? Notes { get; set; }
        public int? UserRating { get; set; }

        public Series(int seriesId, bool connected, string title, string? description, string? genre, int? rating, string? cover, DateTime? lastReadAt, int? chaptersRead, string? website, string? notes, int? userRating)
        {
            this.SeriesId = seriesId;
            this.Connected = connected;
            this.Title = title;
            this.Description = description;
            this.Genre = genre;
            this.Rating = rating;
            this.Cover = cover;
            this.LastReadAt = lastReadAt;
            this.ChaptersRead = chaptersRead;
            this.Website = website;
            this.Notes = notes;
            this.UserRating = userRating;
        }

        public Series(int seriesId, bool connected, string title, string? description, string? genre, int? rating, string? cover)
        {
            this.SeriesId = seriesId;
            this.Connected = connected;
            this.Title = title;
            this.Description = description;
            this.Genre = genre;
            this.Rating = rating;
            this.Cover = cover;
        }
    }
}
