namespace Presentation.Entities
{
    public class UserSeries
    {
        public int UserSeriesId { get; set; }
        public int UserId { get; set; }
        public int SeriesId { get; set; }
        public DateOnly LastReadAt { get; set; }
        public string Website { get; set; }
        public int ChaptersRead { get; set; }
        public string Notes { get; set; }
        public int UserRating { get; set; }

        public UserSeries(string website, int chaptersRead, string notes, int userRating)
        {
            Website = website;
            ChaptersRead = chaptersRead;
            Notes = notes;
            UserRating = userRating;
        }
    }
}
