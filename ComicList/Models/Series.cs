namespace ComicList.Models
{
    public class Series
    {
        public int SeriesId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; } = "";
        public string Genre { get; set; } = "";
        public int Rating { get; set; }
        public DateTime PublishDate { get; set; } = new DateTime(2000, 10, 10);
        public string Cover { get; set; } ="";

        public Series(int seriesId, string title, string description, string genre, DateTime publishDate, string cover)
        {
            this.SeriesId = seriesId;
            this.Title = title;
            this.Description = description;
            this.Genre = genre;
            this.PublishDate = publishDate;
            this.Cover = cover;
        }
    }
}
