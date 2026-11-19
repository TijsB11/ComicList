namespace Presentation.Entities
{
    public class Series
    {
        public int SeriesId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string? Genre { get; set; }
        public int? Rating { get; set; }
        public string? Cover { get; set; }

        public Series(int seriesId, string title, string description, string genre, string cover)
        {
            this.SeriesId = seriesId;
            this.Title = title;
            this.Description = description;
            this.Genre = genre;
            this.Cover = cover;
        }
    }
}
