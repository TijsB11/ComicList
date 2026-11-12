namespace ComicList.Models
{
    public class Series
    {
        public int SeriesId;
        public string Title;
        public string Description;
        public string Genre;
        public int Rating;
        public DateTime PublishDate;
        public string Cover;
        
        //public List<Producer> Producers;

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
